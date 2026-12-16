<tr data-line>
    <td>
        <select name="lines[{{ $i }}][account_id]" class="form-select" aria-label="Akun" required>
            <option value="">Pilih akun</option>
            @foreach ($accounts as $account)
                <option value="{{ $account['id'] }}" @selected(($line['account_id'] ?? null) == $account['id'])>{{ $account['code'] }} - {{ $account['name'] }}</option>
            @endforeach
        </select>
    </td>
    <td><input type="number" name="lines[{{ $i }}][debit]" class="form-control num" aria-label="Debit" min="0" step="0.01" value="{{ $line['debit'] ?? '' }}" data-debit></td>
    <td><input type="number" name="lines[{{ $i }}][credit]" class="form-control num" aria-label="Kredit" min="0" step="0.01" value="{{ $line['credit'] ?? '' }}" data-credit></td>
    <td class="text-end"><button type="button" class="btn btn-sm btn-outline-danger" data-remove-line>Hapus</button></td>
</tr>
