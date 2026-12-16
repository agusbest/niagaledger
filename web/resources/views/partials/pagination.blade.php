@if ($result['totalPages'] > 1)
    <div class="d-flex justify-content-between align-items-center mt-3">
        <span class="text-secondary">Halaman {{ $result['page'] }} dari {{ $result['totalPages'] }} ({{ $result['total'] }} data)</span>
        <div class="d-flex gap-2">
            @if ($result['page'] > 1)
                <a class="btn btn-outline-secondary btn-sm" href="{{ request()->fullUrlWithQuery(['page' => $result['page'] - 1]) }}">Sebelumnya</a>
            @endif
            @if ($result['page'] < $result['totalPages'])
                <a class="btn btn-outline-secondary btn-sm" href="{{ request()->fullUrlWithQuery(['page' => $result['page'] + 1]) }}">Berikutnya</a>
            @endif
        </div>
    </div>
@endif
