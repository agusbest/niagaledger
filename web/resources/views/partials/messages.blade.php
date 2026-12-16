@if (session('success'))
    <div class="alert alert-success py-2" role="status">{{ session('success') }}</div>
@endif
@if ($errors->any())
    <div class="alert alert-danger py-2" role="alert">
        @foreach (array_unique($errors->all()) as $error)
            <div>{{ $error }}</div>
        @endforeach
    </div>
@endif
