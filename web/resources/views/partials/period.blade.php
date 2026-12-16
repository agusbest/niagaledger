<form method="get" class="filters no-print">
    @yield('period-extra')
    <div>
        <label class="form-label" for="from">Dari</label>
        <input type="date" id="from" name="from" class="form-control" value="{{ $from }}" required>
    </div>
    <div>
        <label class="form-label" for="to">Sampai</label>
        <input type="date" id="to" name="to" class="form-control" value="{{ $to }}" required>
    </div>
    <button class="btn btn-primary">Tampilkan</button>
</form>
