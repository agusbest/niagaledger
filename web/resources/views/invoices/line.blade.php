<tr data-line>
    <td>
        <select name="lines[{{ $i }}][product_id]" class="form-select" aria-label="Barang" data-product required>
            <option value="">Pilih barang</option>
            @foreach ($products as $product)
                <option value="{{ $product['id'] }}"
                        data-price="{{ $type === 'penjualan' ? $product['sellingPrice'] : $product['averageCost'] }}"
                        @selected(($line['product_id'] ?? null) == $product['id'])>
                    {{ $product['code'] }} - {{ $product['name'] }} (stok {{ $product['stockQuantity'] }})
                </option>
            @endforeach
        </select>
    </td>
    <td><input type="number" name="lines[{{ $i }}][quantity]" class="form-control num" aria-label="Jumlah" min="1" step="1" value="{{ $line['quantity'] ?? 1 }}" data-quantity required></td>
    <td><input type="number" name="lines[{{ $i }}][unit_price]" class="form-control num" aria-label="Harga satuan" min="0.01" step="0.01" value="{{ $line['unit_price'] ?? '' }}" data-price-input required></td>
    <td class="num align-middle" data-amount>0</td>
    <td class="text-end"><button type="button" class="btn btn-sm btn-outline-danger" data-remove-line>Hapus</button></td>
</tr>
