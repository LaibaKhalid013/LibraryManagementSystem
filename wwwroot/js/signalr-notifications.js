// SignalR Connection
let connection = null;

// Initialize SignalR
function initSignalR() {
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/libraryHub")
        .withAutomaticReconnect()
        .build();

    // Listen for library-wide notifications
    connection.on("ReceiveLibraryNotification", (title, message, type) => {
        showNotification(title, message, type);
    });

    // Listen for user-specific notifications
    connection.on("ReceiveUserNotification", (title, message, type) => {
        showNotification(title, message, type);
    });

    // Start connection
    connection.start()
        .then(() => {
            console.log("SignalR connected to library hub.");
        })
        .catch(err => {
            console.error("SignalR connection error:", err);
            // Retry after 5 seconds
            setTimeout(initSignalR, 5000);
        });

    // Handle disconnection
    connection.onclose(() => {
        setTimeout(initSignalR, 5000);
    });
}

// Show notification using Bootstrap toast
function showNotification(title, message, type = 'info') {
    // Create toast container if it doesn't exist
    let container = document.getElementById('notification-container');
    if (!container) {
        container = document.createElement('div');
        container.id = 'notification-container';
        container.className = 'position-fixed top-0 end-0 p-3';
        container.style.zIndex = '1055';
        document.body.appendChild(container);
    }

    // Create toast element
    const toastId = 'toast-' + Date.now();
    const toast = document.createElement('div');
    toast.id = toastId;
    toast.className = 'toast align-items-center text-white bg-' + getBootstrapColor(type);
    toast.setAttribute('role', 'alert');
    toast.setAttribute('aria-live', 'assertive');
    toast.setAttribute('aria-atomic', 'true');
    
    toast.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">
                <div class="d-flex align-items-center">
                    <i class="${getIcon(type)} me-2"></i>
                    <div>
                        <strong>${title}</strong>
                        <div class="small">${message}</div>
                    </div>
                </div>
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" 
                    data-bs-dismiss="toast" aria-label="Close"></button>
        </div>
    `;

    container.appendChild(toast);

    // Initialize and show toast
    const bsToast = new bootstrap.Toast(toast, {
        autohide: true,
        delay: 5000
    });
    
    bsToast.show();

    // Remove from DOM after hiding
    toast.addEventListener('hidden.bs.toast', function () {
        this.remove();
    });
}

// Helper functions
function getBootstrapColor(type) {
    switch(type) {
        case 'success': return 'success';
        case 'warning': return 'warning';
        case 'error': return 'danger';
        case 'info':
        default: return 'info';
    }
}

function getIcon(type) {
    switch(type) {
        case 'success': return 'fa-solid fa-check-circle';
        case 'warning': return 'fa-solid fa-exclamation-triangle';
        case 'error': return 'fa-solid fa-times-circle';
        case 'info':
        default: return 'fa-solid fa-info-circle';
    }
}

// Initialize when page loads
document.addEventListener('DOMContentLoaded', function() {
    // Check if Bootstrap toast is available
    if (typeof bootstrap === 'undefined' || !bootstrap.Toast) {
        console.error('Bootstrap toast not available. Make sure Bootstrap JS is loaded.');
        return;
    }
    
    // Only initialize if user is authenticated
    const isAuthenticated = document.body.getAttribute('data-authenticated') === 'true';
    
    if (isAuthenticated) {
        initSignalR();
    }
});

