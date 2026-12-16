@extends('layout')
@section('title', 'Barang dan stok')
@section('content')
    <form method="post" action="{{ route('products.store') }}" class="panel filters">
        @csrf
        <div><label class="form-label" for="code">Kode</label><input id="code" name="code" class="form-control" maxlength="30" value="{{ old('code') }}" required></div>
        <div><label class="form-label" for="name">Nama barang</label><input id="name" name="name" class="form-control" maxlength="150" value="{{ old('name') }}" required></div>
        <div><label class="form-label" for="selling_price">Harga jual</label><input type="number" id="selling_price" name="selling_price" class="form-control" min="0" step="0.01" value="{{ old('selling_price') }}" required></div>
        <button class="btn btn-primary">Tambah barang</button>
    </form>
    <section class="panel p-0">
        <div class="table-responsive">
            <table class="table table-hover">
                <thead><tr><th>Kode</th><th>Nama</th><th class="num">Harga jual</th><th class="num">Stok</th><th class="num">Harga pokok rata-rata</th><th class="num">Nilai stok</th><th></th></tr></thead>
                <tbody>
                @foreach ($products as $product)
                    <tr>
                        <td>{{ $product['code'] }}</td>
                        <td>{{ $product['name'] }}</td>
                        <td class="num">@money($product['sellingPrice'])</td>
                        <td class="num">{{ $product['stockQuantity'] }}</td>
                        <td class="num">@money($product['averageCost'])</td>
                        <td class="num">@money($product['stockValue'])</td>
                        <td class="text-end text-nowrap"><a href="{{ route('products.show', $product['id']) }}">Kartu stok</a></td>
                    </tr>
                @endforeach
                </tbody>
            </table>
        </div>
    </section>
@endsection
