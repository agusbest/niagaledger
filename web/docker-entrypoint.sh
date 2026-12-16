#!/bin/sh
set -e

: "${APP_KEY:?APP_KEY belum diisi. Buat dengan: php artisan key:generate --show}"
: "${ACCOUNTING_API_URL:?ACCOUNTING_API_URL belum diisi (alamat NiagaLedger API)}"

PORT="${PORT:-10000}"
sed -ri "s/^Listen [0-9]+/Listen ${PORT}/" /etc/apache2/ports.conf
sed -ri "s/<VirtualHost \*:[0-9]+>/<VirtualHost *:${PORT}>/" /etc/apache2/sites-available/000-default.conf

# Cache konfigurasi memakai env yang berlaku saat container start
php artisan config:cache
php artisan route:cache
php artisan view:cache
chown -R www-data:www-data storage bootstrap/cache

exec apache2-foreground
