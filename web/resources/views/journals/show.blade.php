@extends('layout')
@section('title', $journal['number'])
@section('actions')
    <a class="btn btn-outline-secondary" href="{{ route('journals.index') }}">Daftar jurnal</a>
@endsection
@section('content')
    <section class="panel mb-3">
        <dl class="facts">
            <div><dt>Tanggal</dt><dd>@date($journal['date'])</dd></div>
            <div><dt>Sumber</dt><dd>{{ __('labels.source.'.$journal['source']) }}</dd></div>
            <div><dt>Dibuat oleh</dt><dd>{{ $journal['createdBy'] }}</dd></div>
        </dl>
        <p>{{ $journal['description'] }}</p>
        @if ($journal['reversedBy'])
            <div class="alert alert-warning py-2">Sudah dibalik oleh {{ $journal['reversedBy'] }}.</div>
        @endif
        <div class="table-responsive">
            <table class="table">
                <thead><tr><th>Akun</th><th class="num">Debit</th><th class="num">Kredit</th></tr></thead>
                <tbody>
                @foreach ($journal['lines'] as $line)
                    <tr>
                        <td @class(['ps-5' => $line['credit'] > 0])>{{ $line['accountCode'] }} - {{ $line['accountName'] }}</td>
                        <td class="num">@if ($line['debit'] > 0) @money($line['debit']) @endif</td>
                        <td class="num">@if ($line['credit'] > 0) @money($line['credit']) @endif</td>
                    </tr>
                @endforeach
                </tbody>
                <tfoot>
                <tr class="fw-bold">
                    <td>Total</td>
                    <td class="num">@money(array_sum(array_column($journal['lines'], 'debit')))</td>
                    <td class="num">@money(array_sum(array_column($journal['lines'], 'credit')))</td>
                </tr>
                </tfoot>
            </table>
        </div>
    </section>
    @if ($journal['source'] === 'Manual' && ! $journal['reversedBy'])
        <form method="post" action="{{ route('journals.reverse', $journal['id']) }}" class="panel filters no-print" data-submit-once>
            @csrf
            <input type="hidden" name="request_id" value="{{ old('request_id', Str::uuid()) }}">
            <div>
                <label class="form-label" for="date">Salah catat? Balik jurnal ini per tanggal</label>
                <input type="date" id="date" name="date" class="form-control" min="{{ $journal['date'] }}" max="{{ today()->toDateString() }}" value="{{ old('date', today()->toDateString()) }}" required>
            </div>
            <button class="btn btn-outline-danger">Balik jurnal</button>
        </form>
    @endif
@endsection
