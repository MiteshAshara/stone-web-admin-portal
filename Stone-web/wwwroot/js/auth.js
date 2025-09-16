/**
 * Authentication utility functions for Stone-web admin panel
 * Handles JWT token management and API authentication
 */

const AUTH = {
    // API base URL
    baseUrl: '/admin/api',
    
    // Token storage key
    tokenKey: 'adminToken',
    
    /**
     * Login via API and store token
     * @param {Object} credentials - { username, password }
     * @returns {Promise} Login response
     */
    async login(credentials) {
        try {
            const response = await fetch(`${this.baseUrl}/login`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(credentials)
            });
            
            if (!response.ok) {
                const error = await response.json();
                throw new Error(error.message || 'Login failed');
            }
            
            const data = await response.json();
            
            // Store token in localStorage for API calls
            if (data.token) {
                localStorage.setItem(this.tokenKey, data.token);
                localStorage.setItem(this.tokenKey + '_expires', data.expires);
            }
            
            return data;
        } catch (error) {
            console.error('Login error:', error);
            throw error;
        }
    },
    
    /**
     * Logout and clear stored tokens
     */
    logout() {
        localStorage.removeItem(this.tokenKey);
        localStorage.removeItem(this.tokenKey + '_expires');
        
        // Redirect to logout endpoint to clear server-side cookie
        window.location.href = '/admin/logout';
    },
    
    /**
     * Get stored token
     * @returns {string|null} JWT token
     */
    getToken() {
        const token = localStorage.getItem(this.tokenKey);
        const expires = localStorage.getItem(this.tokenKey + '_expires');
        
        if (!token || !expires) {
            return null;
        }
        
        // Check if token is expired
        if (new Date() >= new Date(expires)) {
            this.logout();
            return null;
        }
        
        return token;
    },
    
    /**
     * Check if user is authenticated
     * @returns {boolean} Authentication status
     */
    isAuthenticated() {
        return this.getToken() !== null;
    },
    
    /**
     * Make authenticated API request
     * @param {string} url - API endpoint
     * @param {Object} options - Fetch options
     * @returns {Promise} API response
     */
    async apiCall(url, options = {}) {
        const token = this.getToken();
        
        if (!token) {
            throw new Error('No authentication token available');
        }
        
        const headers = {
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json',
            ...options.headers
        };
        
        const response = await fetch(url, {
            ...options,
            headers
        });
        
        if (response.status === 401) {
            // Token expired or invalid
            this.logout();
            throw new Error('Authentication expired. Please login again.');
        }
        
        return response;
    },
    
    /**
     * Initialize authentication on page load
     */
    init() {
        // Check authentication status on page load
        if (window.location.pathname.startsWith('/admin') && 
            window.location.pathname !== '/admin/login') {
            
            if (!this.isAuthenticated()) {
                console.log('No valid authentication found, redirecting to login');
                window.location.href = '/admin/login';
            }
        }
        
        // Auto-logout when token expires
        const expires = localStorage.getItem(this.tokenKey + '_expires');
        if (expires) {
            const expirationTime = new Date(expires).getTime() - Date.now();
            if (expirationTime > 0) {
                setTimeout(() => {
                    alert('Your session has expired. Please login again.');
                    this.logout();
                }, expirationTime);
            }
        }
    }
};

// Initialize on page load
document.addEventListener('DOMContentLoaded', function() {
    AUTH.init();
});

// Make AUTH available globally
window.AUTH = AUTH;
