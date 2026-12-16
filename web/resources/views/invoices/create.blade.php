@extends('layout')
@php $isSale = $type === 'penjualan'; @endphp
@section('title', $isSale ? 'Faktur penjualan baru' : 'Faktur pembelian baru')
@section('content')
    <form method="post" action="{{ route('invoices.store', $type) }}" class="panel" data-lines-form data-submit-once>
        @csrf
        <input type="hidden" name="request_id" value="{{ old('request_id', Str::uuid()) }}">
        <div class="row g-3 mb-4">
            <div class="col-md-6">
                <label class="form-label" for="partner_id">{{ $isSale ? 'Pelanggan' : 'Pemasok' }}</label>
                <select id="partner_id" name="partner_id" class="form-select" required>
                    <option value="">Pilih</option>
                    @foreach ($partners as $partner)
                        <option value="{{ $partner['id'] }}" @selected(old('partner_id') == $partner['id'])>{{ $partner['name'] }}</option>
                    @endforeach
                </select>
            </div>
            <div class="col-6 col-md-3">
                <label class="form-label" for="date">Tanggal</label>
                <input type="date" id="date" name="date" class="form-control" max="{{ today()->toDateString() }}" value="{{ old('date', today()->toDateString()) }}" required>
            </div>
            <div class="col-6 col-md-3">
                <label class="form-label" for="due_date">Jatuh tempo</label>
                <input type="date" id="due_date" name="due_date" class="form-control" value="{{ old('due_date', today()->addDays($isSale ? 14 : 30)->toDateString()) }}" required>
            </div>
        </div>

        <div class="table-responsive">
            <table class="table line-table">
                <thead><tr><th>Barang</th><th class="num">Jumlah</th><th class="num">Harga satuan</th><th class="num">Subtotal</th><th></th></tr></thead>
                <tbody data-lines>
                @foreach (old('lines', [[]]) as $i => $line)
                    @include('invoices.line', ['i' => $i, 'line' => $line])
                @endforeach
                </tbody>
                <tfoot>
                <tr>
                    <td colspan="3"><button type="button" class="btn btn-sm btn-outline-secondary" data-add-line>Tambah baris</button></td>
                    <td class="num fw-bold" data-total="amount">0</td>
                    <td></td>
                </tr>
                </tfoot>
            </table>
        </div>
        <template data-line-template>@include('invoices.line', ['i' => '__i__', 'line' => []])</template>

        <div class="form-check mb-4">
            <input type="hidden" name="with_vat" value="0">
            <input class="form-check-input" type="checkbox" id="with_vat" name="with_vat" value="1" @checked(old('with_vat', '1') == '1')>
            <label class="form-check-label" for="with_vat">Kena PPN (dihitung saat disimpan)</label>
        </div>
        <button class="btn btn-primary">Simpan dan buat jurnal</button>
    </form>
@endsection
