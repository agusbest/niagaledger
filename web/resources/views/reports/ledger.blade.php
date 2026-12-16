@extends('layout')
@section('title', 'Buku besar')
@section('actions')<button type="button" class="btn btn-outline-secondary" data-print>Cetak</button>@endsection
@section('period-extra')
    <div>
        <label class="form-label" for="account_id">Akun</label>
        <select id="account_id" name="account_id" class="form-select">
            @foreach ($accounts as $account)
                <option value="{{ $account['id'] }}" @selected($accountId === $account['id'])>{{ $account['code'] }} - {{ $account['name'] }}</option>
            @endforeach
        </select>
    </div>
@endsection
@section('content')
    @include('partials.period')
    <section class="panel">
        <h2>{{ $ledger['code'] }} - {{ $ledger['name'] }}</h2>
        <p class="text-secondary">@date($from) sampai @date($to). Saldo dalam kurung berarti saldo kredit.</p>
        <div class="table-responsive">
            <table class="table table-sm">
                <thead><tr><th>Tanggal</th><th>Jurnal</th><th>Keterangan</th><th class="num">Debit</th><th class="num">Kredit</th><th class="num">Saldo</th></tr></thead>
                <tbody>
                <tr><td colspan="5">Saldo awal</td><td class="num">@money($ledger['opening'])</td></tr>
                @foreach ($ledger['lines'] as $line)
                    <tr>
                        <td>@date($line['date'])</td>
                        <td class="text-nowrap"><a href="{{ route('journals.show', $line['journalId']) }}">{{ $line['journalNumber'] }}</a></td>
                        <td>{{ $line['description'] }}</td>
                        <td class="num">@if ($line['debit'] > 0) @money($line['debit']) @endif</td>
                        <td class="num">@if ($line['credit'] > 0) @money($line['credit']) @endif</td>
                        <td class="num">@money($line['balance'])</td>
                    </tr>
                @endforeach
                </tbody>
                <tfoot><tr class="fw-bold"><td colspan="5">Saldo akhir</td><td class="num">@money($ledger['closing'])</td></tr></tfoot>
            </table>
        </div>
    </section>
@endsection
