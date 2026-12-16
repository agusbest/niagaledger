<?php

namespace App\Providers;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Blade;
use Illuminate\Support\ServiceProvider;

class AppServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        Blade::directive('money', fn ($value) => "<?php echo e(\App\Support\Format::money($value)); ?>");
        Blade::directive('date', fn ($value) => "<?php echo e(\Illuminate\Support\Carbon::parse($value)->format('d/m/Y')); ?>");

        Carbon::setLocale(config('app.locale'));
    }
}
