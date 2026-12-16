@extends('layout')
@section('title', 'Jurnal')
@section('actions')
    <a class="btn btn-primary" href="{{ route('journals.create') }}">Jurnal manual</a>
@endsection
@section('content')
    <form method="get" class="filters">
        <div>
            <label class="form-label" for="source">Sumber</label>
            <select id="source" name="source" class="form-select">
                <option value="">Semua</option>
                @foreach (__('labels.source') as $value => $text)
                    <option value="{{ $value }}" @selected(($filter['source'] ?? '') === $value)>{{ $text }}</option>
                @endforeach
            </select>
        </div>
        <div>
            <label class="form-label" for="from">Dari</label>
            <input type="date" id="from" name="from" class="form-control" value="{{ $filter['from'] ?? '' }}">
        </div>
        <div>
            <label class="form-label" for="to">Sampai</label>
            <input type="date" id="to" name="to" class="form-control" value="{{ $filter['to'] ?? '' }}">
        </div>
        <button class="btn btn-primary">Tampilkan</button>
    </form>
    <section class="panel p-0">
        <div class="table-responsive">
            <table class="table table-hover">
                <thead><tr><th>Nomor</th><th>Tanggal</th><th>Keterangan</th><th>Sumber</th><th class="num">Nominal</th></tr></thead>
                <tbody>
                @forelse ($journals['data'] as $journal)
                    <tr>
                        <td><a href="{{ route('journals.show', $journal['id']) }}">{{ $journal['number'] }}</a></td>
                        <td>@date($journal['date'])</td>
                        <td>{{ $journal['description'] }}</td>
                        <td>{{ __('labels.source.'.$journal['source']) }}</td>
                        <td class="num">@money($journal['amount'])</td>
                    </tr>
                @empty
                    <tr><td colspan="5" class="text-center text-secondary py-4">Tidak ada jurnal.</td></tr>
                @endforelse
                </tbody>
            </table>
        </div>
    </section>
    @include('partials.pagination', ['result' => $journals])
@endsection
