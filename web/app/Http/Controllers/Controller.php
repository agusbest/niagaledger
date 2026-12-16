<?php

namespace App\Http\Controllers;

use App\Services\AccountingApi;

abstract class Controller
{
    public function __construct(protected AccountingApi $api) {}
}
