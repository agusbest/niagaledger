<?php

use App\Exceptions\ApiException;
use App\Http\Middleware\RequireAccounting;
use App\Http\Middleware\RequireLogin;
use Illuminate\Foundation\Application;
use Illuminate\Foundation\Configuration\Exceptions;
use Illuminate\Foundation\Configuration\Middleware;
use Illuminate\Http\Request;

return Application::configure(basePath: dirname(__DIR__))
    ->withRouting(
        web: __DIR__.'/../routes/web.php',
        health: '/up',
    )
    ->withMiddleware(function (Middleware $middleware): void {
        // Behind the Render load balancer: trust X-Forwarded-* so URLs and cookies use https.
        // Set TRUSTED_PROXIES to a comma-separated list to narrow this on your own infrastructure.
        $middleware->trustProxies(at: env('TRUSTED_PROXIES', '*'));

        $middleware->alias([
            'login' => RequireLogin::class,
            'accounting' => RequireAccounting::class,
        ]);
    })
    ->withExceptions(function (Exceptions $exceptions): void {
        // Business errors from the API are expected, so they are shown and not logged
        $exceptions->dontReport(ApiException::class);

        $exceptions->render(function (ApiException $e, Request $request) {
            if ($e->status === 401) {
                $request->session()->invalidate();

                return redirect()->route('login')->withErrors(['api' => 'Sesi berakhir. Silakan masuk lagi.']);
            }

            if ($request->isMethod('GET')) {
                return response()->view('errors.api', ['message' => $e->getMessage()], $e->status);
            }

            return back()->withInput()->withErrors(['api' => $e->getMessage()]);
        });
    })->create();
