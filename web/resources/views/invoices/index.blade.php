@extends('layout')
@section('title', ucfirst($type))
@section('actions')
    <a class="btn btn-primary" href="{{ route('invoices.create', $type) }}">Buat faktur</a>
@endsection
@section('content')
    <div class="tabs">
        <a href="{{ route('invoices.index', $type) }}" @class(['active' => ! $openOnly])>Semua</a>
        <a href="{{ route('invoices.index', [$type, 'belum_lunas' => 1]) }}" @class(['active' => $openOnly])>Belum lunas</a>
    </div>
    <section class="panel p-0">
        <div class="table-responsive">
            <table class="table table-hover">
                <thead>
                <tr>
                    <th>Nomor</th><th>Tanggal</th><th>{{ $type === 'penjualan' ? 'Pelanggan' : 'Pemasok' }}</th><th>Jatuh tempo</th>
                    <th class="num">Total</th><th class="num">Sisa</th><th>Status</th>
                </tr>
                </thead>
                <tbody>
                @forelse ($invoices['data'] as $invoice)
                    <tr>
                        <td><a href="{{ route('invoices.show', $invoice['id']) }}">{{ $invoice['number'] }}</a></td>
                        <td>@date($invoice['date'])</td>
                        <td>{{ $invoice['partnerName'] }}</td>
                        <td>@date($invoice['dueDate'])</td>
                        <td class="num">@money($invoice['total'])</td>
                        <td class="num">@money($invoice['outstanding'])</td>
                        <td>@include('partials.status', ['status' => $invoice['status']])</td>
                    </tr>
                @empty
                    <tr><td colspan="7" class="text-center text-secondary py-4">Belum ada faktur.</td></tr>
                @endforelse
                </tbody>
            </table>
        </div>
    </section>
    @include('partials.pagination', ['result' => $invoices])
@endsection
