@extends('layout')
@section('title', 'Akses ditolak')
@section('content')
    <div class="panel">
        <p>Menu ini hanya untuk akuntan dan manajer.</p>
        <a class="btn btn-primary" href="{{ url('/') }}">Kembali</a>
    </div>
@endsection
