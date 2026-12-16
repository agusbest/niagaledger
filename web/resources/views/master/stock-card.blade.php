@extends('layout')
@section('title', 'Kartu stok: '.$card['product']['name'])
@section('actions')<a class="btn btn-outline-secondary" href="{{ route('products.index') }}">Daftar barang</a>@endsection
@section('content')
    <section class="panel">
        <div class="table-responsive">
            <table class="table table-sm">
                <thead><tr><th>Tanggal</th><th>Faktur</th><th class="num">Masuk/keluar</th><th class="num">Nilai</th><th class="num">Sisa stok</th><th class="num">Nilai stok</th></tr></thead>
                <tbody>
                @forelse ($card['lines'] as $line)
                    <tr>
                        <td>@date($line['date'])</td>
                        <td><a href="{{ route('invoices.show', $line['invoiceId']) }}">{{ $line['invoiceNumber'] }}</a></td>
                        <td class="num">{{ sprintf('%+d', $line['quantity']) }}</td>
                        <td class="num">@money($line['value'])</td>
                        <td class="num">{{ $line['balanceQuantity'] }}</td>
                        <td class="num">@money($line['balanceValue'])</td>
                    </tr>
                @empty
                    <tr><td colspan="6">Belum ada mutasi.</td></tr>
                @endforelse
                </tbody>
            </table>
        </div>
    </section>
@endsection
