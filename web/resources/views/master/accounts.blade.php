@extends('layout')
@section('title', 'Daftar akun')
@section('content')
    <form method="post" action="{{ route('accounts.store') }}" class="panel filters">
        @csrf
        <div><label class="form-label" for="code">Kode (4 angka)</label><input id="code" name="code" class="form-control" pattern="\d{4}" value="{{ old('code') }}" required></div>
        <div><label class="form-label" for="name">Nama akun</label><input id="name" name="name" class="form-control" maxlength="100" value="{{ old('name') }}" required></div>
        <div>
            <label class="form-label" for="type">Jenis</label>
            <select id="type" name="type" class="form-select">
                @foreach (__('labels.account') as $value => $text)
                    <option value="{{ $value }}" @selected(old('type') === $value)>{{ $text }}</option>
                @endforeach
            </select>
        </div>
        <button class="btn btn-primary">Tambah akun</button>
    </form>
    <section class="panel p-0">
        <table class="table">
            <thead><tr><th>Kode</th><th>Nama</th><th>Jenis</th><th>Keterangan</th></tr></thead>
            <tbody>
            @foreach ($accounts as $account)
                <tr>
                    <td>{{ $account['code'] }}</td>
                    <td>{{ $account['name'] }}</td>
                    <td>{{ __('labels.account.'.$account['type']) }}</td>
                    <td class="text-secondary">{{ $account['isControl'] ? 'Hanya lewat faktur dan pembayaran' : ($account['isCash'] ? 'Kas/bank' : '') }}</td>
                </tr>
            @endforeach
            </tbody>
        </table>
    </section>
@endsection
