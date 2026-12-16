<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>@yield('title') | NiagaLedger</title>
    <link rel="icon" href="{{ asset('favicon.svg') }}" type="image/svg+xml">
    <link rel="stylesheet" href="{{ asset('css/bootstrap.min.css') }}">
    <link rel="stylesheet" href="{{ asset('css/app.css') }}">
</head>
<body>
@php
    $isAccounting = session('user.role') !== 'Staff';
    $menu = array_filter([
        'Transaksi' => [
            'Penjualan' => route('invoices.index', 'penjualan'),
            'Pembelian' => route('invoices.index', 'pembelian'),
            'Barang dan stok' => route('products.index'),
            'Mitra' => route('partners.index'),
        ],
        'Akuntansi' => $isAccounting ? [
            'Jurnal' => route('journals.index'),
            'Daftar akun' => route('accounts.index'),
            'Periode' => route('periods.index'),
        ] : [],
        'Laporan' => $isAccounting ? [
            'Buku besar' => route('reports.ledger'),
            'Neraca saldo' => route('reports.trial'),
            'Laba rugi' => route('reports.profit'),
            'Neraca' => route('reports.balance'),
            'Umur piutang dan utang' => route('reports.aging'),
        ] : [],
    ]);
@endphp
<div class="shell">
    <aside class="sidebar">
        <details class="menu" open>
            <summary class="brand">NiagaLedger</summary>
            <nav aria-label="Menu utama">
                @if ($isAccounting)
                    <a href="{{ route('dashboard') }}" @class(['active' => request()->routeIs('dashboard')])>Ringkasan</a>
                @endif
                @foreach ($menu as $group => $links)
                    <div class="menu-group">{{ $group }}</div>
                    @foreach ($links as $text => $url)
                        <a href="{{ $url }}" @class(['active' => url()->current() === $url])>{{ $text }}</a>
                    @endforeach
                @endforeach
            </nav>
            <form method="post" action="{{ route('logout') }}" class="account">
                @csrf
                <div>{{ session('user.name') }}<br><small>{{ __('labels.role.'.session('user.role')) }}</small></div>
                <button class="btn btn-sm btn-outline-light">Keluar</button>
            </form>
        </details>
    </aside>
    <main>
        <div class="page-head">
            <h1>@yield('title')</h1>
            <div class="d-flex gap-2 no-print">@yield('actions')</div>
        </div>
        @include('partials.messages')
        @yield('content')
    </main>
</div>
@if (session()->pull('show_demo_notice'))
    <dialog class="demo-notice" id="demo-notice" aria-labelledby="demo-notice-title">
        <h2 id="demo-notice-title" class="h5">Demo: bukan data sebenarnya</h2>
        <p>
            NiagaLedger adalah proyek portofolio. Semua barang, mitra, faktur, jurnal, saldo, dan pengguna
            di aplikasi ini adalah <strong>data contoh hasil simulasi</strong>. Data ini tidak menggambarkan
            perusahaan atau transaksi yang sebenarnya.
        </p>
        <p class="text-secondary small">Silakan mencoba membuat faktur dan jurnal. Tidak ada data nyata yang terpengaruh.</p>
        <form method="dialog" class="text-end">
            <button class="btn btn-primary">Saya mengerti</button>
        </form>
    </dialog>
    <script>
        (function () {
            var d = document.getElementById('demo-notice');
            if (d && d.showModal) { d.showModal(); }
        })();
    </script>
@endif
<script src="{{ asset('js/app.js') }}" defer></script>
</body>
</html>
