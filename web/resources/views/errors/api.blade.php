@extends('layout')
@section('title', 'Halaman tidak dapat dibuka')
@section('content')
    <div class="panel">
        <p>{{ $message }}</p>
        <a class="btn btn-primary" href="{{ url()->previous() === url()->current() ? url('/') : url()->previous() }}">Kembali</a>
    </div>
@endsection
