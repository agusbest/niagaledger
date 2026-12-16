@extends('layout')
@section('title', 'Neraca saldo')
@section('actions')<button type="button" class="btn btn-outline-secondary" data-print>Cetak</button>@endsection
@section('content')
    @include('partials.period')
    <section class="panel">
        <p class="text-secondary">@date($from) sampai @date($to). Saldo dalam kurung berarti saldo kredit.</p>
        <div class="table-responsive">
            <table class="table table-sm">
                <thead><tr><th>Akun</th><th class="num">Saldo awal</th><th class="num">Debit</th><th class="num">Kredit</th><th class="num">Saldo akhir</th></tr></thead>
                <tbody>
                @foreach ($report['rows'] as $row)
                    <tr>
                        <td><a href="{{ route('reports.ledger', ['account_id' => $row['accountId'], 'from' => $from, 'to' => $to]) }}">{{ $row['code'] }} - {{ $row['name'] }}</a></td>
                        <td class="num">@money($row['opening'])</td>
                        <td class="num">@money($row['debit'])</td>
                        <td class="num">@money($row['credit'])</td>
                        <td class="num">@money($row['closing'])</td>
                    </tr>
                @endforeach
                </tbody>
                <tfoot>
                <tr class="fw-bold">
                    <td colspan="2">Total mutasi</td>
                    <td class="num">@money($report['totalDebit'])</td>
                    <td class="num">@money($report['totalCredit'])</td>
                    <td></td>
                </tr>
                </tfoot>
            </table>
        </div>
    </section>
@endsection
