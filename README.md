# NiagaLedger

Aplikasi penjualan, pembelian, persediaan, dan akuntansi. Setiap faktur dan pembayaran otomatis menjadi jurnal, lalu masuk ke buku besar, laba rugi, dan neraca.

API akuntansinya dibuat dengan **C# .NET**, tampilannya dengan **PHP Laravel** yang memakai API tersebut.

Ini project portfolio. Nama toko, pemasok, dan semua angkanya adalah data simulasi.

![Faktur menjadi jurnal](docs/images/jurnal-otomatis.png)

## Fitur

- **Penjualan dan pembelian:** faktur, PPN, jatuh tempo, pembayaran sebagian atau lunas
- **Persediaan:** kartu stok dan harga pokok rata-rata bergerak (*moving average*)
- **Jurnal:** otomatis dari transaksi, manual, dan jurnal pembalik
- **Laporan:** buku besar, neraca saldo, laba rugi, neraca, umur piutang dan utang
- **Kontrol:** tutup periode, hak akses per peran, pencocokan buku besar dengan rincian

| Peran | Akses |
|---|---|
| Staf | Faktur, pembayaran, barang, mitra |
| Akuntan | Semua akses staf, ditambah jurnal, akun, dan laporan |
| Manajer | Semua akses akuntan, ditambah tutup dan buka periode |

## Jurnal otomatis

| Transaksi | Debit | Kredit |
|---|---|---|
| Penjualan | Piutang usaha | Penjualan, PPN keluaran |
| | Harga pokok penjualan | Persediaan |
| Pembelian | Persediaan, PPN masukan | Utang usaha |
| Terima pembayaran | Kas/bank | Piutang usaha |
| Bayar pemasok | Utang usaha | Kas/bank |

## Aturan yang dijaga

- Debit harus sama dengan kredit.
- Jurnal tidak bisa diubah atau dihapus, hanya dibalik.
- Periode yang sudah ditutup tidak menerima transaksi.
- Akun piutang, utang, dan persediaan hanya berubah lewat faktur dan pembayaran.
- Stok tidak bisa minus, dan pembayaran tidak bisa melebihi tagihan, termasuk saat beberapa permintaan datang bersamaan.
- Formulir yang terkirim dua kali hanya dicatat sekali.

## Teknologi

- **API:** C#, ASP.NET Core 10, Entity Framework Core 10, PostgreSQL, JWT, Swagger, xUnit
- **Web:** PHP 8.2+, Laravel 12, Blade, Bootstrap, PHPUnit

```
Browser → Laravel (web) → ASP.NET Core (api) → PostgreSQL
```

Token API disimpan di session server Laravel, jadi tidak pernah sampai ke browser.

## Menjalankan

Perlu .NET SDK 10, PHP 8.2 ke atas, Composer, dan PostgreSQL.

**1. API**

```bash
cd api/src/NiagaLedger.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=niagaledger;Username=postgres;Password=PASSWORD_ANDA"
dotnet user-secrets set "Jwt:Key" "TEKS_ACAK_MINIMAL_32_KARAKTER"
dotnet user-secrets set "Seed:DemoPassword" "PASSWORD_AKUN_DEMO"
dotnet run
```

Database, tabel, dan transaksi simulasi 75 hari dibuat saat pertama dijalankan. Swagger: http://localhost:5090/swagger

Atau dengan Docker: salin `.env.example` menjadi `.env`, ganti nilainya, lalu `docker compose up --build`.

**2. Web**

```bash
cd web
composer install
cp .env.example .env
php artisan key:generate
php artisan serve
```

Buka http://localhost:8000. Masuk sebagai `staff`, `akuntan`, atau `manajer` dengan password dari `Seed:DemoPassword`.

## Deploy ke Render

Ada dua layanan Docker, keduanya dari repo yang sama, dengan database PostgreSQL di Neon.

| Layanan | Dockerfile Path | Docker Build Context Directory |
|---|---|---|
| API (.NET) | `./api/src/NiagaLedger.Api/Dockerfile` | `./api` |
| Web (Laravel) | `./web/Dockerfile` | `./web` |

Environment variable API: `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Seed__DemoPassword`,
`Database__AutoMigrate=true`, `Seed__Enabled=true` (hanya untuk start pertama), `PORT=8080`.

Environment variable web: `APP_KEY` (buat dengan `php artisan key:generate --show`),
`ACCOUNTING_API_URL` (alamat publik API di Render), dan opsional `DEMO_LOGIN=true` dengan `DEMO_PASSWORD`.
Health check web: `/up`. Instance gratis Render tidur setelah 15 menit tanpa trafik, jadi permintaan pertama lambat.

## Tes

```bash
cd api && dotnet test
cd web && php artisan test
```

## Struktur

```
api/src/NiagaLedger.Api/
  Domain/        aturan jurnal dan nilai stok, tanpa database
  Services/      transaksi, jurnal, laporan
  Controllers/   HTTP dan hak akses
web/
  app/Services/AccountingApi.php   satu-satunya penghubung ke API
  app/Http/Controllers/            halaman dan validasi formulir
  resources/views/                 tampilan Blade
```

## Batasan

- Tarif PPN 11% hanya contoh dan diatur di `appsettings.json`. Sesuaikan dengan aturan pajak yang berlaku.
- Retur, diskon, uang muka, dan penyesuaian stok belum ada.
- Transaksi stok harus berurutan tanggal per barang, karena tanggal mundur akan mengubah harga pokok yang sudah tercatat.
- Penyimpanan transaksi diproses satu per satu. Ini cukup untuk satu usaha, tetapi perlu diubah kalau transaksinya sangat padat.
- Satu mata uang dan satu perusahaan.
