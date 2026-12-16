<?php

namespace App\Http\Middleware;

use Closure;
use Illuminate\Http\Request;
use Symfony\Component\HttpFoundation\Response;

/** Gives a clear page early. The API checks the role again and has the final say. */
class RequireAccounting
{
    public function handle(Request $request, Closure $next): Response
    {
        abort_unless(
            in_array($request->session()->get('user.role'), ['Accountant', 'Manager'], true),
            403,
        );

        return $next($request);
    }
}
