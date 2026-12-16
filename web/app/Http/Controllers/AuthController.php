<?php

namespace App\Http\Controllers;

use App\Exceptions\ApiException;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\View\View;

class AuthController extends Controller
{
    public function show(): View|RedirectResponse
    {
        return session()->has('api_token') ? redirect()->route('dashboard') : view('auth.login');
    }

    public function login(Request $request): RedirectResponse
    {
        $credentials = $request->validate([
            'username' => ['required', 'string', 'max:100'],
            'password' => ['required', 'string', 'max:100'],
        ]);

        try {
            $result = $this->api->post('auth/login', $credentials);
        } catch (ApiException $e) {
            return back()->withInput($request->only('username'))->withErrors(['api' => $e->getMessage()]);
        }

        $request->session()->regenerate();
        $request->session()->put([
            'api_token' => $result['token'],
            'user' => ['name' => $result['fullName'], 'role' => $result['role']],
            'show_demo_notice' => true,
        ]);

        return redirect()->route('dashboard');
    }

    public function logout(Request $request): RedirectResponse
    {
        $request->session()->invalidate();
        $request->session()->regenerateToken();

        return redirect()->route('login');
    }
}
