<?php

namespace App\Http\Controllers;

use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\View\View;

class InvoiceController extends Controller
{
    private const API_TYPES = ['penjualan' => 'Sales', 'pembelian' => 'Purchase'];

    public function index(Request $request, string $type): View
    {
        return view('invoices.index', [
            'type' => $type,
            'openOnly' => $request->boolean('belum_lunas'),
            'invoices' => $this->api->get('invoices', [
                'type' => self::API_TYPES[$type],
                'openOnly' => $request->boolean('belum_lunas') ? 'true' : 'false',
                'page' => $request->integer('page', 1),
            ]),
        ]);
    }

    public function create(string $type): View
    {
        return view('invoices.create', [
            'type' => $type,
            'partners' => $this->api->get('partners', [
                'type' => $type === 'penjualan' ? 'Customer' : 'Supplier',
            ]),
            'products' => $this->api->get('products'),
        ]);
    }

    public function store(Request $request, string $type): RedirectResponse
    {
        $data = $request->validate([
            'request_id' => ['required', 'uuid'],
            'partner_id' => ['required', 'integer'],
            'date' => ['required', 'date', 'before_or_equal:today'],
            'due_date' => ['required', 'date', 'after_or_equal:date'],
            'with_vat' => ['boolean'],
            'lines' => ['required', 'array', 'min:1', 'max:100'],
            'lines.*.product_id' => ['required', 'integer'],
            'lines.*.quantity' => ['required', 'integer', 'min:1'],
            'lines.*.unit_price' => ['required', 'numeric', 'min:0.01'],
        ]);

        $invoice = $this->api->post('invoices', [
            'requestId' => $data['request_id'],
            'type' => self::API_TYPES[$type],
            'partnerId' => (int) $data['partner_id'],
            'date' => $data['date'],
            'dueDate' => $data['due_date'],
            'withVat' => (bool) ($data['with_vat'] ?? false),
            'lines' => collect($data['lines'])->map(fn (array $line) => [
                'productId' => (int) $line['product_id'],
                'quantity' => (int) $line['quantity'],
                'unitPrice' => (float) $line['unit_price'],
            ])->values()->all(),
        ]);

        return redirect()->route('invoices.show', $invoice['id'])
            ->with('success', "Faktur {$invoice['number']} tersimpan dan jurnalnya sudah dibuat.");
    }

    public function show(int $id): View
    {
        $invoice = $this->api->get("invoices/$id");

        return view('invoices.show', [
            'invoice' => $invoice,
            'type' => array_search($invoice['type'], self::API_TYPES, true),
            'cashAccounts' => collect($this->api->get('accounts'))->where('isCash', true),
        ]);
    }

    public function pay(Request $request, int $id): RedirectResponse
    {
        $data = $request->validate([
            'request_id' => ['required', 'uuid'],
            'date' => ['required', 'date', 'before_or_equal:today'],
            'amount' => ['required', 'numeric', 'min:0.01'],
            'cash_account_id' => ['required', 'integer'],
        ]);

        $this->api->post("invoices/$id/payments", [
            'requestId' => $data['request_id'],
            'date' => $data['date'],
            'amount' => (float) $data['amount'],
            'cashAccountId' => (int) $data['cash_account_id'],
        ]);

        return redirect()->route('invoices.show', $id)->with('success', 'Pembayaran tersimpan.');
    }
}
