<?php

namespace App\Http\Controllers;

use Illuminate\Http\RedirectResponse;
use Illuminate\View\View;

class DashboardController extends Controller
{
    public function __invoke(): View|RedirectResponse
    {
        // Staff work with invoices and cannot read financial reports
        if (session('user.role') === 'Staff') {
            return redirect()->route('invoices.index', 'penjualan');
        }

        $today = today()->toDateString();

        return view('dashboard', [
            'profit' => $this->api->get('reports/profit-loss', [
                'from' => today()->startOfMonth()->toDateString(),
                'to' => $today,
            ]),
            'balance' => $this->api->get('reports/balance-sheet', ['asOf' => $today]),
            'reconciliation' => $this->api->get('reports/reconciliation'),
            'receivables' => $this->api->get('reports/aging', ['type' => 'Sales']),
        ]);
    }
}
