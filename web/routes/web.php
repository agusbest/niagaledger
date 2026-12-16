<?php

use App\Http\Controllers\AuthController;
use App\Http\Controllers\DashboardController;
use App\Http\Controllers\InvoiceController;
use App\Http\Controllers\JournalController;
use App\Http\Controllers\MasterDataController;
use App\Http\Controllers\PeriodController;
use App\Http\Controllers\ReportController;
use Illuminate\Support\Facades\Route;

Route::get('/login', [AuthController::class, 'show'])->name('login');
Route::post('/login', [AuthController::class, 'login'])->middleware('throttle:10,1');

Route::middleware('login')->group(function () {
    Route::post('/logout', [AuthController::class, 'logout'])->name('logout');
    Route::get('/', DashboardController::class)->name('dashboard');

    Route::get('/faktur/{type}', [InvoiceController::class, 'index'])
        ->whereIn('type', ['penjualan', 'pembelian'])->name('invoices.index');
    Route::get('/faktur/{type}/baru', [InvoiceController::class, 'create'])
        ->whereIn('type', ['penjualan', 'pembelian'])->name('invoices.create');
    Route::post('/faktur/{type}', [InvoiceController::class, 'store'])
        ->whereIn('type', ['penjualan', 'pembelian'])->name('invoices.store');
    Route::get('/faktur/{id}', [InvoiceController::class, 'show'])
        ->whereNumber('id')->name('invoices.show');
    Route::post('/faktur/{id}/pembayaran', [InvoiceController::class, 'pay'])
        ->whereNumber('id')->name('invoices.pay');

    Route::get('/barang', [MasterDataController::class, 'products'])->name('products.index');
    Route::post('/barang', [MasterDataController::class, 'storeProduct'])->name('products.store');
    Route::get('/barang/{id}', [MasterDataController::class, 'stockCard'])
        ->whereNumber('id')->name('products.show');
    Route::get('/mitra', [MasterDataController::class, 'partners'])->name('partners.index');
    Route::post('/mitra', [MasterDataController::class, 'storePartner'])->name('partners.store');

    Route::middleware('accounting')->group(function () {
        Route::get('/jurnal', [JournalController::class, 'index'])->name('journals.index');
        Route::get('/jurnal/baru', [JournalController::class, 'create'])->name('journals.create');
        Route::post('/jurnal', [JournalController::class, 'store'])->name('journals.store');
        Route::get('/jurnal/{id}', [JournalController::class, 'show'])
            ->whereNumber('id')->name('journals.show');
        Route::post('/jurnal/{id}/balik', [JournalController::class, 'reverse'])
            ->whereNumber('id')->name('journals.reverse');

        Route::get('/akun', [MasterDataController::class, 'accounts'])->name('accounts.index');
        Route::post('/akun', [MasterDataController::class, 'storeAccount'])->name('accounts.store');

        Route::get('/laporan/buku-besar', [ReportController::class, 'generalLedger'])->name('reports.ledger');
        Route::get('/laporan/neraca-saldo', [ReportController::class, 'trialBalance'])->name('reports.trial');
        Route::get('/laporan/laba-rugi', [ReportController::class, 'profitLoss'])->name('reports.profit');
        Route::get('/laporan/neraca', [ReportController::class, 'balanceSheet'])->name('reports.balance');
        Route::get('/laporan/umur-piutang-utang', [ReportController::class, 'aging'])->name('reports.aging');

        Route::get('/periode', [PeriodController::class, 'index'])->name('periods.index');
        Route::post('/periode/{year}/{month}/{action}', [PeriodController::class, 'update'])
            ->whereNumber(['year', 'month'])->whereIn('action', ['close', 'reopen'])->name('periods.update');
    });
});
