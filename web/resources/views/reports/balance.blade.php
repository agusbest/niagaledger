@extends('layout')
@section('title', 'Neraca')
@section('actions')<button type="button" class="btn btn-outline-secondary" data-print>Cetak</button>@endsection
@section('content')
    <form method="get" class="filters no-print">
        <div>
            <label class="form-label" for="as_of">Per tanggal</label>
            <input type="date" id="as_of" name="as_of" class="form-control" value="{{ $asOf }}" required>
        </div>
        <button class="btn btn-primary">Tampilkan</button>
    </form>
    @unless ($report['isBalanced'])
        <div class="alert alert-danger">Neraca tidak seimbang. Periksa data jurnal.</div>
    @endunless
    <p class="text-secondary">Per @date($asOf), dalam rupiah</p>
    <div class="row g-3">
        <div class="col-xl-6">
            <section class="panel h-100">
                <table class="table">
                    <tbody>
                    <tr class="section"><td colspan="2">Aset</td></tr>
                    @foreach ($report['assets'] as $row)
                        <tr><td class="ps-4">{{ $row['name'] }}</td><td class="num">@money($row['amount'])</td></tr>
                    @endforeach
                    <tr class="grand"><td>Total aset</td><td class="num">@money($report['totalAssets'])</td></tr>
                    </tbody>
                </table>
            </section>
        </div>
        <div class="col-xl-6">
            <section class="panel h-100">
                <table class="table">
                    <tbody>
                    <tr class="section"><td colspan="2">Liabilitas</td></tr>
                    @foreach ($report['liabilities'] as $row)
                        <tr><td class="ps-4">{{ $row['name'] }}</td><td class="num">@money($row['amount'])</td></tr>
                    @endforeach
                    <tr class="subtotal"><td>Total liabilitas</td><td class="num">@money($report['totalLiabilities'])</td></tr>
                    <tr class="section"><td colspan="2">Ekuitas</td></tr>
                    @foreach ($report['equity'] as $row)
                        <tr><td class="ps-4">{{ $row['name'] }}</td><td class="num">@money($row['amount'])</td></tr>
                    @endforeach
                    <tr><td class="ps-4">Laba tahun-tahun sebelumnya</td><td class="num">@money($report['priorYearsProfit'])</td></tr>
                    <tr><td class="ps-4">Laba tahun berjalan</td><td class="num">@money($report['currentYearProfit'])</td></tr>
                    <tr class="subtotal"><td>Total ekuitas</td><td class="num">@money($report['totalEquity'])</td></tr>
                    <tr class="grand"><td>Total liabilitas dan ekuitas</td><td class="num">@money($report['totalLiabilities'] + $report['totalEquity'])</td></tr>
                    </tbody>
                </table>
            </section>
        </div>
    </div>
@endsection
