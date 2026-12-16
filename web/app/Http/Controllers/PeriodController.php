<?php

namespace App\Http\Controllers;

use Illuminate\Http\RedirectResponse;
use Illuminate\View\View;

class PeriodController extends Controller
{
    public function index(): View
    {
        return view('periods', ['periods' => $this->api->get('periods')]);
    }

    public function update(int $year, int $month, string $action): RedirectResponse
    {
        $this->api->post("periods/$year/$month/$action");

        return back()->with('success', $action === 'close' ? 'Periode ditutup.' : 'Periode dibuka lagi.');
    }
}
