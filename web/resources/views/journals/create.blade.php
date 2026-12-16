@extends('layout')
@section('title', 'Jurnal manual baru')
@section('content')
    <form method="post" action="{{ route('journals.store') }}" class="panel" data-lines-form data-submit-once>
        @csrf
        <input type="hidden" name="request_id" value="{{ old('request_id', Str::uuid()) }}">
        <div class="row g-3 mb-4">
            <div class="col-md-3">
                <label class="form-label" for="date">Tanggal</label>
                <input type="date" id="date" name="date" class="form-control" max="{{ today()->toDateString() }}" value="{{ old('date', today()->toDateString()) }}" required>
            </div>
            <div class="col-md-9">
                <label class="form-label" for="description">Keterangan</label>
                <input id="description" name="description" class="form-control" minlength="3" maxlength="200" value="{{ old('description') }}" required>
            </div>
        </div>
        <div class="table-responsive">
            <table class="table line-table">
                <thead><tr><th>Akun</th><th class="num">Debit</th><th class="num">Kredit</th><th></th></tr></thead>
                <tbody data-lines>
                @foreach (old('lines', [[], []]) as $i => $line)
                    @include('journals.line', ['i' => $i, 'line' => $line])
                @endforeach
                </tbody>
                <tfoot>
                <tr class="fw-bold">
                    <td><button type="button" class="btn btn-sm btn-outline-secondary" data-add-line>Tambah baris</button></td>
                    <td class="num" data-total="debit">0</td>
                    <td class="num" data-total="credit">0</td>
                    <td></td>
                </tr>
                </tfoot>
            </table>
        </div>
        <template data-line-template>@include('journals.line', ['i' => '__i__', 'line' => []])</template>
        <p data-balance class="text-secondary">Debit dan kredit harus sama.</p>
        <button class="btn btn-primary">Simpan jurnal</button>
    </form>
@endsection
