<?php

namespace App\Http\Controllers;

use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\View\View;

class MasterDataController extends Controller
{
    public function products(): View
    {
        return view('master.products', ['products' => $this->api->get('products')]);
    }

    public function storeProduct(Request $request): RedirectResponse
    {
        $data = $request->validate([
            'code' => ['required', 'string', 'max:30'],
            'name' => ['required', 'string', 'max:150'],
            'selling_price' => ['required', 'numeric', 'min:0'],
        ]);

        $this->api->post('products', [
            'code' => $data['code'],
            'name' => $data['name'],
            'sellingPrice' => (float) $data['selling_price'],
        ]);

        return back()->with('success', 'Barang ditambahkan. Stoknya bertambah lewat faktur pembelian.');
    }

    public function stockCard(int $id): View
    {
        return view('master.stock-card', ['card' => $this->api->get("products/$id/stock-card")]);
    }

    public function partners(): View
    {
        return view('master.partners', ['partners' => $this->api->get('partners')]);
    }

    public function storePartner(Request $request): RedirectResponse
    {
        $data = $request->validate([
            'type' => ['required', 'in:Customer,Supplier'],
            'name' => ['required', 'string', 'max:150'],
            'phone' => ['nullable', 'string', 'max:30'],
        ]);

        $this->api->post('partners', $data);

        return back()->with('success', 'Mitra ditambahkan.');
    }

    public function accounts(): View
    {
        return view('master.accounts', ['accounts' => $this->api->get('accounts')]);
    }

    public function storeAccount(Request $request): RedirectResponse
    {
        $data = $request->validate([
            'code' => ['required', 'digits:4'],
            'name' => ['required', 'string', 'max:100'],
            'type' => ['required', 'in:Asset,Liability,Equity,Revenue,Expense'],
        ]);

        $this->api->post('accounts', $data);

        return back()->with('success', 'Akun ditambahkan.');
    }
}
