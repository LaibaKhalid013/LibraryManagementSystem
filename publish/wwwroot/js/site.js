$(document).ready(function () {

    // ----------------------------
    // Initialize Bootstrap tooltips
    // ----------------------------
    function initTooltips() {
        var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (el) { return new bootstrap.Tooltip(el); });
    }
    initTooltips();

    // ----------------------------
    // Toast notification function
    // ----------------------------
    function showToast(type, message) {
        // Remove existing toasts
        $('.toast-container .toast').remove();
        
        var toastHtml = `
            <div class="toast align-items-center text-white bg-${type} border-0" role="alert" aria-live="assertive" aria-atomic="true">
                <div class="d-flex">
                    <div class="toast-body">
                        <i class="fa-solid ${type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle'} me-2"></i>
                        ${message}
                    </div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
            </div>
        `;
        
        $('.toast-container').append(toastHtml);
        var toast = new bootstrap.Toast($('.toast-container .toast')[0]);
        toast.show();
    }

    // ----------------------------
    // Book Search
    // ----------------------------
    function searchBooks() {
        var title = $("#searchInput").val();
        var author = $("#authorSearchInput").val();
        var category = $("#categorySearchInput").val();

        $.ajax({
            url: '/Book/Search',
            type: 'GET',
            data: { title: title, author: author, category: category },
            success: function (data) {
                $("#bookList").html(data);
                initTooltips(); // Re-init tooltips
            },
            error: function () {
                alert("Failed to search books. Try again.");
            }
        });
    }

    $("#searchInput, #authorSearchInput").on('keyup', searchBooks);
    $("#categorySearchInput").on('change', searchBooks);

    // ----------------------------
    // Member Search
    // ----------------------------
    function searchMembers() {
        var name = $("#searchNameInput").val();

        $.ajax({
            url: '/Member/Search',
            type: 'GET',
            data: { name: name },
            success: function (data) {
                $("#memberList").html(data);
                bindMemberToggleButtons(); // Rebind after replacing HTML
                initTooltips();
            },
            error: function () {
                alert("Failed to search members. Try again.");
            }
        });
    }

    $("#searchNameInput").on('keyup', searchMembers);

    // ----------------------------
    // Toggle Member Status with Toast
    // ----------------------------
    function bindMemberToggleButtons() {
        $(".toggle-status-btn").off('click').on("click", function (e) {
            e.preventDefault();
            
            var button = $(this);
            var memberId = button.data("id");
            var currentStatus = button.data("current") === "true";
            var newStatus = !currentStatus;
            var memberCard = $('#member-card-' + memberId);
            var statusBadge = $('#status-badge-' + memberId);
            
            if (confirm('Are you sure you want to ' + (newStatus ? 'activate' : 'deactivate') + ' this member?')) {
                // Show loading
                button.prop('disabled', true)
                     .html('<i class="fa-solid fa-spinner fa-spin"></i>');
                
                $.ajax({
                    url: '/Member/ToggleStatus',
                    type: 'POST',
                    data: { 
                        id: memberId,
                        __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
                    },
                    success: function (data) {
                        if (data.success) {
                            // Update button appearance
                            if (newStatus) {
                                button.removeClass('btn-secondary').addClass('btn-success')
                                      .data('current', 'true')
                                      .attr('title', 'Deactivate Member')
                                      .html('<i class="fa-solid fa-user-check"></i>');
                            } else {
                                button.removeClass('btn-success').addClass('btn-secondary')
                                      .data('current', 'false')
                                      .attr('title', 'Activate Member')
                                      .html('<i class="fa-solid fa-user-slash"></i>');
                            }
                            
                            // Update card border
                            if (newStatus) {
                                memberCard.removeClass('border-danger').addClass('border-success')
                                         .data('active', 'true');
                            } else {
                                memberCard.removeClass('border-success').addClass('border-danger')
                                         .data('active', 'false');
                            }
                            
                            // Update status badge
                            if (newStatus) {
                                statusBadge.removeClass('bg-danger').addClass('bg-success')
                                          .html('<i class="fa-solid fa-user-check me-1"></i> Active');
                            } else {
                                statusBadge.removeClass('bg-success').addClass('bg-danger')
                                          .html('<i class="fa-solid fa-user-slash me-1"></i> Inactive');
                            }
                            
                            // Update tooltip
                            button.attr('title', newStatus ? 'Deactivate Member' : 'Activate Member');
                            initTooltips(); // Re-init tooltips
                            
                            // Show success toast
                            showToast('success', 'Member status updated successfully!');
                        } else {
                            showToast('error', data.message || 'Failed to update member status.');
                        }
                    },
                    error: function (xhr, status, error) {
                        showToast('error', 'An error occurred: ' + error);
                    },
                    complete: function () {
                        button.prop('disabled', false);
                    }
                });
            }
        });
    }

    bindMemberToggleButtons(); // Initial bind

    // ----------------------------
    // Delete Member Confirmation
    // ----------------------------
    $(document).on("click", ".delete-member-btn", function (e) {
        e.preventDefault();
        var memberId = $(this).data("member-id");
        var memberName = $(this).data("member-name");
        var deleteUrl = $(this).attr("href");
        
        if (confirm('Are you sure you want to delete member "' + memberName + '"?\n\nThis action cannot be undone.')) {
            window.location.href = deleteUrl;
        }
    });

    // ----------------------------
    // Disabled Delete Warning
    // ----------------------------
    $(document).on("click", ".btn-danger.disabled", function (e) {
        e.preventDefault();
        alert("Cannot delete this member: they have issued books.");
    });

});