@extends('layout')
@section('title', 'Ringkasan')
@php
    $assets = collect($balance['assets'])->keyBy('code');
    $amount = fn (string $code) => $assets[$code]['amount'] ?? 0;
    $matched = collect($reconciliation)->every(fn ($row) => $row['difference'] == 0);
@endphp
@section('content')
    <div class="stats">
        <div class="panel"><span>Penjualan bulan ini</span><strong>Rp @money($profit['totalRevenue'])</strong></div>
        <div class="panel"><span>Laba bersih bulan ini</span><strong>Rp @money($profit['netProfit'])</strong></div>
        <div class="panel"><span>Kas dan bank</span><strong>Rp @money($amount('1101') + $amount('1102'))</strong></div>
        <div class="panel"><span>Piutang usaha</span><strong>Rp @money($amount('1201'))</strong></div>
    </div>

    <div class="row g-3">
        <div class="col-xl-6">
            <section class="panel h-100">
                <h2>Pencocokan buku besar</h2>
                <p class="text-secondary">
                    {{ $matched ? 'Semua saldo cocok dengan rinciannya.' : 'Ada selisih yang perlu diperiksa.' }}
                    {{ $balance['isBalanced'] ? 'Neraca seimbang.' : 'Neraca tidak seimbang.' }}
                </p>
                <div class="table-responsive">
                    <table class="table table-sm">
                        <thead><tr><th>Akun</th><th class="num">Buku besar</th><th class="num">Rincian</th><th class="num">Selisih</th></tr></thead>
                        <tbody>
                        @foreach ($reconciliation as $row)
                            <tr>
                                <td>{{ $row['name'] }}</td>
                                <td class="num">@money($row['ledgerBalance'])</td>
                                <td class="num">@money($row['detailBalance'])</td>
                                <td @class(['num', 'text-danger fw-bold' => $row['difference'] != 0])>@money($row['difference'])</td>
                            </tr>
                        @endforeach
                        </tbody>
                    </table>
                </div>
            </section>
        </div>
        <div class="col-xl-6">
            <section class="panel h-100">
                <h2>Piutang yang perlu ditagih</h2>
                <p class="text-secondary">Faktur penjualan yang melewati jatuh tempo.</p>
                <div class="table-responsive">
                    <table class="table table-sm">
                        <thead><tr><th>Pelanggan</th><th class="num">Lewat tempo</th><th class="num">Total piutang</th></tr></thead>
                        <tbody>
                        @forelse ($receivables as $row)
                            <tr>
                                <td>{{ $row['partnerName'] }}</td>
                                <td class="num">@money($row['total'] - $row['notDue'])</td>
                                <td class="num">@money($row['total'])</td>
                            </tr>
                        @empty
                            <tr><td colspan="3">Tidak ada piutang.</td></tr>
                        @endforelse
                        </tbody>
                    </table>
                </div>
                <a href="{{ route('reports.aging') }}">Lihat umur piutang dan utang</a>
            </section>
        </div>
    </div>
@endsection
