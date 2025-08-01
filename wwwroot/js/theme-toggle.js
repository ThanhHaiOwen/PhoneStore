(function() {
    'use strict';
    
    // Get theme toggle button
    const themeToggle = document.getElementById('theme-toggle');
    
    // Get current theme from localStorage or default to 'light'
    const currentTheme = localStorage.getItem('theme') || 'light';
    
    // Set initial theme
    document.documentElement.setAttribute('data-theme', currentTheme);
    
    // Update button icon based on current theme
    updateThemeIcon(currentTheme);
    
    // Add click event listener
    if (themeToggle) {
        themeToggle.addEventListener('click', function() {
            // Get current theme
            const currentTheme = document.documentElement.getAttribute('data-theme');
            
            // Toggle theme
            const newTheme = currentTheme === 'light' ? 'dark' : 'light';
            
            // Set new theme
            document.documentElement.setAttribute('data-theme', newTheme);
            
            // Save to localStorage
            localStorage.setItem('theme', newTheme);
            
            // Update button icon
            updateThemeIcon(newTheme);
            
            // Set cookie for server-side rendering (optional)
            setThemeCookie(newTheme);
        });
    }
    
    // Function to update theme icon
    function updateThemeIcon(theme) {
        if (themeToggle) {
            if (theme === 'dark') {
                themeToggle.innerHTML = '☀️'; // Sun icon for dark mode
                themeToggle.setAttribute('aria-label', 'Switch to light mode');
            } else {
                themeToggle.innerHTML = '🌙'; // Moon icon for light mode
                themeToggle.setAttribute('aria-label', 'Switch to dark mode');
            }
        }
    }
    
    // Function to set theme cookie
    function setThemeCookie(theme) {
        const expires = new Date();
        expires.setFullYear(expires.getFullYear() + 1); // Cookie expires in 1 year
        
        document.cookie = `theme=${theme}; expires=${expires.toUTCString()}; path=/; SameSite=Lax`;
    }
    
    // Function to get theme from cookie
    function getThemeFromCookie() {
        const cookies = document.cookie.split(';');
        for (let cookie of cookies) {
            const [name, value] = cookie.trim().split('=');
            if (name === 'theme') {
                return value;
            }
        }
        return null;
    }
    
    // Initialize theme from cookie if localStorage is empty
    if (!localStorage.getItem('theme')) {
        const cookieTheme = getThemeFromCookie();
        if (cookieTheme) {
            document.documentElement.setAttribute('data-theme', cookieTheme);
            localStorage.setItem('theme', cookieTheme);
            updateThemeIcon(cookieTheme);
        }
    }
    
    // Add smooth transition class to body after page load
    window.addEventListener('load', function() {
        document.body.classList.add('theme-transition');
    });
    
    // Handle system preference (optional)
    function handleSystemThemeChange() {
        if (window.matchMedia) {
            const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
            
            mediaQuery.addEventListener('change', function(e) {
                // Only auto-switch if user hasn't manually set a preference
                if (!localStorage.getItem('theme')) {
                    const newTheme = e.matches ? 'dark' : 'light';
                    document.documentElement.setAttribute('data-theme', newTheme);
                    localStorage.setItem('theme', newTheme);
                    updateThemeIcon(newTheme);
                }
            });
        }
    }
    
    // Initialize system theme detection
    handleSystemThemeChange();
    
})(); 