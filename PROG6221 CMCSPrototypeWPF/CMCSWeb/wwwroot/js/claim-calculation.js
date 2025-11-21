// Auto-calculation script for claim submission form
$(document).ready(function () {
    let itemIndex = $('.claim-item-row').length;

    // Calculate amount for a single item
    function calculateItemAmount(row) {
        const hours = parseFloat($(row).find('input[name*=".Hours"]').val()) || 0;
        const rate = parseFloat($(row).find('input[name*=".HourlyRate"]').val()) || 0;
        const amount = hours * rate;
        $(row).find('.item-amount').val(amount.toFixed(2));
        return amount;
    }

    // Calculate totals
    function calculateTotals() {
        let totalHours = 0;
        let totalAmount = 0;

        $('.claim-item-row').each(function () {
            const hours = parseFloat($(this).find('input[name*=".Hours"]').val()) || 0;
            const rate = parseFloat($(this).find('input[name*=".HourlyRate"]').val()) || 0;
            const amount = hours * rate;

            totalHours += hours;
            totalAmount += amount;
            calculateItemAmount(this);
        });

        $('#totalHours').text(totalHours.toFixed(2));
        $('#totalAmount').text(totalAmount.toFixed(2));
    }

    // Recalculate when hours or rate changes
    $(document).on('input', '.calculate', function () {
        const row = $(this).closest('.claim-item-row');
        calculateItemAmount(row);
        calculateTotals();
    });

    // Add new item
    $('#addItem').click(function () {
        const newItemHtml = `
            <div class="claim-item-row border p-3 mb-3" data-index="${itemIndex}">
                <div class="row">
                    <div class="col-md-4">
                        <label class="form-label">Module/Course</label>
                        <input name="Items[${itemIndex}].Module" class="form-control" required />
                    </div>
                    <div class="col-md-3">
                        <label class="form-label">Work Date</label>
                        <input name="Items[${itemIndex}].WorkDate" type="date" class="form-control" required />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label">Hours</label>
                        <input name="Items[${itemIndex}].Hours" type="number" step="0.01" min="0.01" class="form-control calculate" required />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label">Hourly Rate</label>
                        <input name="Items[${itemIndex}].HourlyRate" type="number" step="0.01" min="0.01" class="form-control calculate" required />
                    </div>
                    <div class="col-md-1">
                        <label class="form-label">Amount</label>
                        <input type="text" class="form-control item-amount" readonly value="0.00" />
                    </div>
                </div>
                <div class="row mt-2">
                    <div class="col-md-11">
                        <label class="form-label">Notes/Description</label>
                        <textarea name="Items[${itemIndex}].Notes" class="form-control" rows="2"></textarea>
                    </div>
                    <div class="col-md-1">
                        <button type="button" class="btn btn-danger btn-sm mt-4 remove-item">Remove</button>
                    </div>
                </div>
            </div>
        `;
        $('#claimItems').append(newItemHtml);
        itemIndex++;
        
        // Set default date to today
        const today = new Date().toISOString().split('T')[0];
        $(`input[name="Items[${itemIndex - 1}].WorkDate"]`).val(today);
    });

    // Remove item
    $(document).on('click', '.remove-item', function () {
        $(this).closest('.claim-item-row').remove();
        calculateTotals();
    });

    // Initial calculation
    calculateTotals();

    // Client-side validation
    $('#claimForm').on('submit', function (e) {
        let isValid = true;
        let errorMessage = '';

        $('.claim-item-row').each(function (index) {
            const hours = parseFloat($(this).find('input[name*=".Hours"]').val());
            const rate = parseFloat($(this).find('input[name*=".HourlyRate"]').val());
            const module = $(this).find('input[name*=".Module"]').val();

            if (!module || module.trim() === '') {
                isValid = false;
                errorMessage = 'Module/Course is required for all items.';
                return false;
            }

            if (!hours || hours <= 0) {
                isValid = false;
                errorMessage = 'Hours must be greater than 0 for all items.';
                return false;
            }

            if (!rate || rate <= 0) {
                isValid = false;
                errorMessage = 'Hourly rate must be greater than 0 for all items.';
                return false;
            }
        });

        if (!isValid) {
            e.preventDefault();
            alert(errorMessage);
            return false;
        }

        // Check total hours
        const totalHours = parseFloat($('#totalHours').text());
        if (totalHours <= 0) {
            e.preventDefault();
            alert('Total hours must be greater than 0.');
            return false;
        }
    });
});



