<?php

// Tombol akun demo di halaman login. Aktifkan lewat .env: DEMO_LOGIN=true
// DEMO_PASSWORD opsional; bila diisi, password ikut terisi otomatis (hanya untuk demo publik).
return [
    'enabled' => (bool) env('DEMO_LOGIN', false),
    'password' => env('DEMO_PASSWORD', ''),
    'accounts' => [
        ['username' => 'staff', 'label' => 'Staff'],
        ['username' => 'akuntan', 'label' => 'Akuntan'],
        ['username' => 'manajer', 'label' => 'Manajer'],
    ],
];
