// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

    // Clear All Button Functionality
    function clearFilters() {
        $('#filterForm')[0].reset(); // Reset form
        $('#resultsInfo').hide();    // Hide message
    }

    // Submit Filter Form
    $('#filterForm').on('submit', function (e) {
        e.preventDefault(); // Prevent actual submission

        // Optional: Validate numbers (if you want to block negatives)
        const minPackage = parseFloat($('input[name="MinPackage"]').val());
        const maxPackage = parseFloat($('input[name="MaxPackage"]').val());

        if (minPackage && maxPackage && minPackage > maxPackage) {
            alert("Minimum Package cannot be more than Maximum Package.");
            return;
        }

        // Simulate "filters applied"
        $('#resultsText').text("Filters applied successfully!");
        $('#resultsInfo').slideDown(300);
    });

    // Scroll to filters when accordion opens
    $('#collapseFilter').on('shown.bs.collapse', function () {
        $('html, body').animate({
            scrollTop: $('#collapseFilter').offset().top - 100
        }, 400);
    });

    // Optional: Hide result message when filter panel is collapsed
    $('#collapseFilter').on('hide.bs.collapse', function () {
        $('#resultsInfo').slideUp(300);
    });
