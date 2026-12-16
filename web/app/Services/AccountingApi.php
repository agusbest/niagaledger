<?php

namespace App\Services;

use App\Exceptions\ApiException;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Log;

/** The only class that talks to the .NET API. */
class AccountingApi
{
    public function get(string $path, array $query = []): array
    {
        return $this->send('GET', $path, ['query' => array_filter($query, fn ($v) => $v !== null && $v !== '')]);
    }

    public function post(string $path, array $data = []): array
    {
        return $this->send('POST', $path, ['json' => $data ?: new \stdClass]);
    }

    private function send(string $method, string $path, array $options): array
    {
        try {
            $response = Http::baseUrl(config('services.accounting.url').'/api')
                ->timeout(config('services.accounting.timeout'))
                ->acceptJson()
                // The token stays in the server-side session and never reaches the browser
                ->withToken((string) session('api_token'))
                ->send($method, $path, $options);
        } catch (ConnectionException $e) {
            Log::error('Accounting API is unreachable', ['error' => $e->getMessage()]);

            throw new ApiException('API akuntansi tidak dapat dihubungi. Coba lagi sebentar lagi.', 503);
        }

        if ($response->failed()) {
            throw new ApiException($this->message($response), $response->status());
        }

        return $response->json() ?? [];
    }

    /** Reads the message from a ProblemDetails body. */
    private function message(Response $response): string
    {
        if ($response->status() === 429) {
            return 'Terlalu banyak percobaan. Tunggu satu menit lalu coba lagi.';
        }

        if ($errors = $response->json('errors')) {
            return implode(' ', Arr::flatten($errors));
        }

        return $response->json('detail') ?? match ($response->status()) {
            403 => 'Anda tidak punya akses ke fitur ini.',
            default => 'Permintaan tidak dapat diproses.',
        };
    }
}
