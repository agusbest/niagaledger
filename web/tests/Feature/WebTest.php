<?php

namespace Tests\Feature;

use Illuminate\Http\Client\Request;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Str;
use Tests\TestCase;

class WebTest extends TestCase
{
    protected function setUp(): void
    {
        parent::setUp();
        Http::preventStrayRequests();
    }

    private function signedInAs(string $role): static
    {
        return $this->withSession(['api_token' => 'token-uji', 'user' => ['name' => 'Penguji', 'role' => $role]]);
    }

    private function journalForm(array $changes = []): array
    {
        return [
            'request_id' => (string) Str::uuid(),
            'date' => today()->toDateString(),
            'description' => 'Bayar listrik',
            'lines' => [
                ['account_id' => '1', 'debit' => '500000', 'credit' => ''],
                ['account_id' => '2', 'debit' => '', 'credit' => '500000'],
            ],
            ...$changes,
        ];
    }

    public function test_demo_buttons_are_hidden_by_default(): void
    {
        $this->get('/login')->assertOk()->assertDontSee('demo-fill');
    }

    public function test_demo_buttons_show_when_enabled(): void
    {
        config(['demo.enabled' => true, 'demo.password' => '']);

        $this->get('/login')->assertOk()
            ->assertSee('data-username="akuntan"', false)
            ->assertSee('Manajer');
    }

    public function test_guest_is_sent_to_login(): void
    {
        $this->get('/jurnal')->assertRedirect('/login');
    }

    public function test_login_keeps_the_token_in_the_session(): void
    {
        Http::fake(['*/api/auth/login' => Http::response([
            'token' => 'abc', 'fullName' => 'Demo Akuntan', 'role' => 'Accountant',
        ])]);

        $this->post('/login', ['username' => 'akuntan', 'password' => 'rahasia'])
            ->assertRedirect('/')
            ->assertSessionHas('api_token', 'abc');
    }

    public function test_demo_notice_shows_once_after_login(): void
    {
        Http::fake([
            '*/api/auth/login' => Http::response(['token' => 'abc', 'fullName' => 'Demo Staff', 'role' => 'Staff']),
            '*' => Http::response(['data' => [], 'total' => 0, 'page' => 1, 'pageSize' => 20, 'totalPages' => 1]),
        ]);

        $this->post('/login', ['username' => 'staff', 'password' => 'rahasia']);

        $this->get('/faktur/penjualan')->assertSee('bukan data sebenarnya');
        $this->get('/faktur/penjualan')->assertDontSee('bukan data sebenarnya');
    }

    public function test_wrong_password_shows_the_api_message(): void
    {
        Http::fake(['*' => Http::response(['detail' => 'Username atau password salah.'], 401)]);

        $this->from('/login')->post('/login', ['username' => 'akuntan', 'password' => 'salah'])
            ->assertRedirect('/login')
            ->assertSessionHasErrors(['api' => 'Username atau password salah.'])
            ->assertSessionMissing('api_token');
    }

    public function test_staff_cannot_open_reports(): void
    {
        $this->signedInAs('Staff')->get('/laporan/neraca')->assertForbidden();
    }

    public function test_journal_is_sent_to_the_api_with_the_token(): void
    {
        Http::fake(['*/api/journals' => Http::response(['id' => 7, 'number' => 'JV-202601-0007'], 201)]);

        $this->signedInAs('Accountant')->post('/jurnal', $this->journalForm())
            ->assertRedirect('/jurnal/7');

        Http::assertSent(fn (Request $request) => $request->hasHeader('Authorization', 'Bearer token-uji')
            && $request['lines'][0] == ['accountId' => 1, 'debit' => 500000, 'credit' => 0]
            && $request['lines'][1] == ['accountId' => 2, 'debit' => 0, 'credit' => 500000]);
    }

    public function test_business_error_returns_to_the_form_with_its_input(): void
    {
        Http::fake(['*' => Http::response(['detail' => 'Periode 01/2026 sudah ditutup.'], 422)]);

        $this->signedInAs('Accountant')->from('/jurnal/baru')->post('/jurnal', $this->journalForm())
            ->assertRedirect('/jurnal/baru')
            ->assertSessionHasErrors(['api' => 'Periode 01/2026 sudah ditutup.'])
            ->assertSessionHasInput('description', 'Bayar listrik');
    }

    public function test_invalid_form_never_reaches_the_api(): void
    {
        Http::fake();

        $this->signedInAs('Accountant')->post('/jurnal', $this->journalForm(['description' => '']))
            ->assertSessionHasErrors(['description' => 'Keterangan wajib diisi.']);

        Http::assertNothingSent();
    }

    public function test_expired_token_ends_the_session(): void
    {
        Http::fake(['*' => Http::response(null, 401)]);

        $this->signedInAs('Accountant')->get('/jurnal')
            ->assertRedirect('/login')
            ->assertSessionMissing('api_token');
    }
}
