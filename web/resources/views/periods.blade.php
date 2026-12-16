@extends('layout')
@section('title', 'Periode akuntansi')
@section('content')
    <p class="text-secondary">Periode yang ditutup tidak menerima transaksi baru, sehingga laporannya tidak berubah lagi.</p>
    <section class="panel p-0">
        <div class="table-responsive">
            <table class="table">
                <thead><tr><th>Bulan</th><th class="num">Jumlah jurnal</th><th>Status</th><th>Terakhir diubah</th><th></th></tr></thead>
                <tbody>
                @foreach ($periods as $period)
                    @php $month = \Illuminate\Support\Carbon::create($period['year'], $period['month'], 1); @endphp
                    <tr>
                        <td>{{ $month->translatedFormat('F Y') }}</td>
                        <td class="num">{{ $period['journalCount'] }}</td>
                        <td>{{ $period['isClosed'] ? 'Ditutup' : 'Terbuka' }}</td>
                        <td>{{ $period['changedBy'] ?? '-' }}</td>
                        <td class="text-end">
                            @if (session('user.role') === 'Manager' && $month->copy()->endOfMonth()->isPast())
                                <form method="post" action="{{ route('periods.update', [$period['year'], $period['month'], $period['isClosed'] ? 'reopen' : 'close']) }}">
                                    @csrf
                                    <button class="btn btn-sm btn-outline-secondary">{{ $period['isClosed'] ? 'Buka lagi' : 'Tutup periode' }}</button>
                                </form>
                            @endif
                        </td>
                    </tr>
                @endforeach
                </tbody>
            </table>
        </div>
    </section>
@endsection
