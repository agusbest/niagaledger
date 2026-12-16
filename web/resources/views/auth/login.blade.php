<!doctype html>
<html lang="id">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Masuk | NiagaLedger</title>
    <link rel="icon" href="{{ asset('favicon.svg') }}" type="image/svg+xml">
    <link rel="stylesheet" href="{{ asset('css/bootstrap.min.css') }}">
    <link rel="stylesheet" href="{{ asset('css/app.css') }}">
</head>
<body class="login">
<main>
    <form class="panel" method="post" action="{{ route('login') }}">
        @csrf
        <h1>NiagaLedger</h1>
        <p class="text-secondary">Penjualan, persediaan, dan akuntansi</p>
        @include('partials.messages')
        <label class="form-label" for="username">Username</label>
        <input id="username" name="username" class="form-control mb-3" value="{{ old('username') }}" autocomplete="username" required autofocus>
        <label class="form-label" for="password">Password</label>
        <input id="password" name="password" type="password" class="form-control mb-4" autocomplete="current-password" required>
        <button class="btn btn-primary w-100">Masuk</button>
        @if (config('demo.enabled'))
            <div class="demo-accounts">
                <p class="small mb-2">Akun demo: klik salah satu peran{{ config('demo.password') ? '.' : ', lalu ketik password demo.' }}</p>
                <div class="d-flex flex-wrap gap-2">
                    @foreach (config('demo.accounts') as $account)
                        <button type="button" class="btn btn-sm btn-outline-secondary demo-fill"
                                data-username="{{ $account['username'] }}"
                                data-password="{{ config('demo.password') }}">{{ $account['label'] }}</button>
                    @endforeach
                </div>
            </div>
            <script>
                document.querySelectorAll('.demo-fill').forEach(function (b) {
                    b.addEventListener('click', function () {
                        document.getElementById('username').value = b.dataset.username;
                        document.getElementById('password').value = b.dataset.password;
                    });
                });
            </script>
        @endif
    </form>
</main>
</body>
</html>
