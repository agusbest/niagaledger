@extends('layout')
@section('title', $invoice['number'])
@section('actions')
    <a class="btn btn-outline-secondary" href="{{ route('invoices.index', $type) }}">Daftar {{ $type }}</a>
@endsection
@section('content')
    <div class="row g-3">
        <div class="col-xl-8">
            <section class="panel mb-3">
                <dl class="facts">
                    <div><dt>{{ $type === 'penjualan' ? 'Pelanggan' : 'Pemasok' }}</dt><dd>{{ $invoice['partnerName'] }}</dd></div>
                    <div><dt>Tanggal</dt><dd>@date($invoice['date'])</dd></div>
                    <div><dt>Jatuh tempo</dt><dd>@date($invoice['dueDate'])</dd></div>
                    <div><dt>Status</dt><dd>@include('partials.status', ['status' => $invoice['status']])</dd></div>
                    <div>
                        <dt>Jurnal</dt>
                        <dd>
                            @if (session('user.role') !== 'Staff')
                                <a href="{{ route('journals.show', $invoice['journalId']) }}">{{ $invoice['journalNumber'] }}</a>
                            @else
                                {{ $invoice['journalNumber'] }}
                            @endif
                        </dd>
                    </div>
                </dl>
                <div class="table-responsive">
                    <table class="table">
                        <thead><tr><th>Barang</th><th class="num">Jumlah</th><th class="num">Harga</th><th class="num">Subtotal</th></tr></thead>
                        <tbody>
                        @foreach ($invoice['lines'] as $line)
                            <tr>
                                <td>{{ $line['productCode'] }} - {{ $line['productName'] }}</td>
                                <td class="num">{{ $line['quantity'] }}</td>
                                <td class="num">@money($line['unitPrice'])</td>
                                <td class="num">@money($line['amount'])</td>
                            </tr>
                        @endforeach
                        </tbody>
                        <tfoot>
                        <tr><td colspan="3" class="num">Subtotal</td><td class="num">@money($invoice['subtotal'])</td></tr>
                        @if ($invoice['vatAmount'] > 0)
                            <tr><td colspan="3" class="num">PPN @money($invoice['vatRatePercent'])%</td><td class="num">@money($invoice['vatAmount'])</td></tr>
                        @endif
                        <tr class="fw-bold"><td colspan="3" class="num">Total</td><td class="num">@money($invoice['total'])</td></tr>
                        </tfoot>
                    </table>
                </div>
            </section>
        </div>
        <div class="col-xl-4">
            <section class="panel">
                <h2>Pembayaran</h2>
                @foreach ($invoice['payments'] as $payment)
                    <div class="d-flex justify-content-between border-bottom py-2">
                        <span>@date($payment['date']), {{ $payment['cashAccount'] }}</span>
                        <span>@money($payment['amount'])</span>
                    </div>
                @endforeach
                <div class="d-flex justify-content-between py-2 fw-bold">
                    <span>Sisa tagihan</span><span>@money($invoice['outstanding'])</span>
                </div>
                @if ($invoice['outstanding'] > 0)
                    <form method="post" action="{{ route('invoices.pay', $invoice['id']) }}" class="mt-3" data-submit-once>
                        @csrf
                        <input type="hidden" name="request_id" value="{{ old('request_id', Str::uuid()) }}">
                        <label class="form-label" for="pay_date">Tanggal bayar</label>
                        <input type="date" id="pay_date" name="date" class="form-control mb-2" max="{{ today()->toDateString() }}" value="{{ old('date', today()->toDateString()) }}" required>
                        <label class="form-label" for="amount">Jumlah</label>
                        <input type="number" id="amount" name="amount" class="form-control mb-2" min="0.01" step="0.01" value="{{ old('amount', $invoice['outstanding']) }}" required>
                        <label class="form-label" for="cash_account_id">Akun kas/bank</label>
                        <select id="cash_account_id" name="cash_account_id" class="form-select mb-3" required>
                            @foreach ($cashAccounts as $account)
                                <option value="{{ $account['id'] }}" @selected(old('cash_account_id') == $account['id'])>{{ $account['name'] }}</option>
                            @endforeach
                        </select>
                        <button class="btn btn-primary w-100">Catat pembayaran</button>
                    </form>
                @endif
            </section>
        </div>
    </div>
@endsection
