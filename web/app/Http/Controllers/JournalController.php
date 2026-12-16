<?php

namespace App\Http\Controllers;

use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\View\View;

class JournalController extends Controller
{
    public function index(Request $request): View
    {
        $filter = $request->validate([
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date'],
            'source' => ['nullable', 'in:Manual,Sales,Purchase,Receipt,Disbursement,Reversal'],
        ]);

        return view('journals.index', [
            'filter' => $filter,
            'journals' => $this->api->get('journals', [
                ...$filter,
                'page' => $request->integer('page', 1),
            ]),
        ]);
    }

    public function create(): View
    {
        return view('journals.create', [
            // Receivables, payables and inventory only move through invoices
            'accounts' => collect($this->api->get('accounts'))
                ->where('isActive', true)
                ->where('isControl', false),
        ]);
    }

    public function store(Request $request): RedirectResponse
    {
        $data = $request->validate([
            'request_id' => ['required', 'uuid'],
            'date' => ['required', 'date', 'before_or_equal:today'],
            'description' => ['required', 'string', 'min:3', 'max:200'],
            'lines' => ['required', 'array', 'min:2', 'max:100'],
            'lines.*.account_id' => ['required', 'integer'],
            'lines.*.debit' => ['nullable', 'numeric', 'min:0'],
            'lines.*.credit' => ['nullable', 'numeric', 'min:0'],
        ]);

        $journal = $this->api->post('journals', [
            'requestId' => $data['request_id'],
            'date' => $data['date'],
            'description' => $data['description'],
            'lines' => collect($data['lines'])->map(fn (array $line) => [
                'accountId' => (int) $line['account_id'],
                'debit' => (float) ($line['debit'] ?? 0),
                'credit' => (float) ($line['credit'] ?? 0),
            ])->values()->all(),
        ]);

        return redirect()->route('journals.show', $journal['id'])
            ->with('success', "Jurnal {$journal['number']} tersimpan.");
    }

    public function show(int $id): View
    {
        return view('journals.show', ['journal' => $this->api->get("journals/$id")]);
    }

    public function reverse(Request $request, int $id): RedirectResponse
    {
        $data = $request->validate([
            'request_id' => ['required', 'uuid'],
            'date' => ['required', 'date', 'before_or_equal:today'],
        ]);

        $reversal = $this->api->post("journals/$id/reverse", [
            'requestId' => $data['request_id'],
            'date' => $data['date'],
        ]);

        return redirect()->route('journals.show', $reversal['id'])
            ->with('success', "Jurnal {$reversal['reversalOf']} sudah dibalik.");
    }
}
