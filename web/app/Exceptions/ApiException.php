<?php

namespace App\Exceptions;

use RuntimeException;

/** The API refused a request, or could not be reached. The message is safe to show. */
class ApiException extends RuntimeException
{
    public function __construct(string $message, public readonly int $status)
    {
        parent::__construct($message);
    }
}
