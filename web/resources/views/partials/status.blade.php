<span @class([
    'badge',
    'text-bg-success' => $status === 'Paid',
    'text-bg-warning' => $status === 'PartiallyPaid',
    'text-bg-light border' => $status === 'Unpaid',
])>{{ __('labels.status.'.$status) }}</span>
