<?php

namespace App\Support;

class Format
{
    /** 1850000 -> "1.850.000", 12.5 -> "12,50", -300 -> "(300)" */
    public static function money(float|int $value): string
    {
        $text = number_format(abs($value), fmod($value, 1) == 0 ? 0 : 2, ',', '.');

        return $value < 0 ? "($text)" : $text;
    }
}
