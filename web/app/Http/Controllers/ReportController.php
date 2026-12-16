<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\View\View;

class ReportController extends Controller
{
    public function generalLedger(Request $request): View
    {
        $period = $this->period($request);
        $accounts = $this->api->get('accounts');
        $accountId = $request->integer('account_id') ?: $accounts[0]['id'];

        return view('reports.ledger', [
            ...$period,
            'accounts' => $accounts,
            'accountId' => $accountId,
            'ledger' => $this->api->get('reports/general-ledger', ['accountId' => $accountId, ...$period]),
        ]);
    }

    public function trialBalance(Request $request): View
    {
        $period = $this->period($request);

        return view('reports.trial', [
            ...$period,
            'report' => $this->api->get('reports/trial-balance', $period),
        ]);
    }

    public function profitLoss(Request $request): View
    {
        $period = $this->period($request);

        return view('reports.profit', [
            ...$period,
            'report' => $this->api->get('reports/profit-loss', $period),
        ]);
    }

    public function balanceSheet(Request $request): View
    {
        $data = $request->validate(['as_of' => ['nullable', 'date']]);
        $asOf = $data['as_of'] ?? today()->toDateString();

        return view('reports.balance', [
            'asOf' => $asOf,
            'report' => $this->api->get('reports/balance-sheet', ['asOf' => $asOf]),
        ]);
    }

    public function aging(): View
    {
        return view('reports.aging', [
            'sections' => [
                'Piutang pelanggan' => $this->api->get('reports/aging', ['type' => 'Sales']),
                'Utang pemasok' => $this->api->get('reports/aging', ['type' => 'Purchase']),
            ],
        ]);
    }

    /** @return array{from: string, to: string} */
    private function period(Request $request): array
    {
        $data = $request->validate([
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
        ]);

        return [
            'from' => $data['from'] ?? today()->startOfMonth()->toDateString(),
            'to' => $data['to'] ?? today()->toDateString(),
        ];
    }
}
