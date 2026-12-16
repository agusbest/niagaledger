@extends('layout')
@section('title', 'Umur piutang dan utang')
@section('actions')<button type="button" class="btn btn-outline-secondary" data-print>Cetak</button>@endsection
@section('content')
    @foreach ($sections as $title => $rows)
        <section class="panel mb-3">
            <h2>{{ $title }}</h2>
            <p class="text-secondary">Dikelompokkan menurut hari lewat jatuh tempo, per hari ini.</p>
            <div class="table-responsive">
                <table class="table">
                    <thead><tr><th>Nama</th><th class="num">Belum jatuh tempo</th><th class="num">1-30 hari</th><th class="num">31-60 hari</th><th class="num">Di atas 60 hari</th><th class="num">Total</th></tr></thead>
                    <tbody>
                    @forelse ($rows as $row)
                        <tr>
                            <td>{{ $row['partnerName'] }}</td>
                            @foreach (['notDue', 'days1To30', 'days31To60', 'over60', 'total'] as $column)
                                <td class="num">@money($row[$column])</td>
                            @endforeach
                        </tr>
                    @empty
                        <tr><td colspan="6">Semua sudah lunas.</td></tr>
                    @endforelse
                    </tbody>
                    @if ($rows)
                        <tfoot>
                        <tr class="fw-bold">
                            <td>Total</td>
                            @foreach (['notDue', 'days1To30', 'days31To60', 'over60', 'total'] as $column)
                                <td class="num">@money(array_sum(array_column($rows, $column)))</td>
                            @endforeach
                        </tr>
                        </tfoot>
                    @endif
                </table>
            </div>
        </section>
    @endforeach
@endsection
