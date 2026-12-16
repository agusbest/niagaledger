@extends('layout')
@section('title', 'Mitra')
@section('content')
    <form method="post" action="{{ route('partners.store') }}" class="panel filters">
        @csrf
        <div>
            <label class="form-label" for="type">Jenis</label>
            <select id="type" name="type" class="form-select">
                <option value="Customer">Pelanggan</option>
                <option value="Supplier" @selected(old('type') === 'Supplier')>Pemasok</option>
            </select>
        </div>
        <div><label class="form-label" for="name">Nama</label><input id="name" name="name" class="form-control" maxlength="150" value="{{ old('name') }}" required></div>
        <div><label class="form-label" for="phone">Telepon</label><input id="phone" name="phone" class="form-control" maxlength="30" value="{{ old('phone') }}"></div>
        <button class="btn btn-primary">Tambah mitra</button>
    </form>
    <section class="panel p-0">
        <table class="table">
            <thead><tr><th>Nama</th><th>Jenis</th><th>Telepon</th></tr></thead>
            <tbody>
            @foreach ($partners as $partner)
                <tr><td>{{ $partner['name'] }}</td><td>{{ $partner['type'] === 'Customer' ? 'Pelanggan' : 'Pemasok' }}</td><td>{{ $partner['phone'] ?? '-' }}</td></tr>
            @endforeach
            </tbody>
        </table>
    </section>
@endsection
