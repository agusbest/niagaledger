@extends('layout')
@section('title', 'Laba rugi')
@section('actions')<button type="button" class="btn btn-outline-secondary" data-print>Cetak</button>@endsection
@section('content')
    @include('partials.period')
    <section class="panel statement">
        <p class="text-secondary">@date($from) sampai @date($to), dalam rupiah</p>
        <table class="table">
            <tbody>
            <tr class="section"><td colspan="2">Pendapatan</td></tr>
            @foreach ($report['revenue'] as $row)
                <tr><td class="ps-4">{{ $row['name'] }}</td><td class="num">@money($row['amount'])</td></tr>
            @endforeach
            <tr><td>Harga pokok penjualan</td><td class="num">@money(-$report['costOfGoodsSold'])</td></tr>
            <tr class="subtotal"><td>Laba kotor</td><td class="num">@money($report['grossProfit'])</td></tr>
            <tr class="section"><td colspan="2">Beban operasional</td></tr>
            @foreach ($report['expenses'] as $row)
                <tr><td class="ps-4">{{ $row['name'] }}</td><td class="num">@money(-$row['amount'])</td></tr>
            @endforeach
            <tr class="subtotal"><td>Total beban</td><td class="num">@money(-$report['totalExpenses'])</td></tr>
            <tr class="grand"><td>{{ $report['netProfit'] < 0 ? 'Rugi bersih' : 'Laba bersih' }}</td><td class="num">@money($report['netProfit'])</td></tr>
            </tbody>
        </table>
    </section>
@endsection
