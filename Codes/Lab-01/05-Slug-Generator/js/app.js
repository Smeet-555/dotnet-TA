// Main application logic for SlugCraft

class SlugCraftApp {
    constructor() {
        this.slugGenerator = new window.SlugGenerator();
        this.init();
    }

    init() {
        this.setupTheme();
        this.setupEventListeners();
    }

    setupTheme() {
        const savedTheme = localStorage.getItem('slugcraft_theme') || 'light';
        document.documentElement.setAttribute('data-theme', savedTheme);
    }

    toggleTheme() {
        const current = document.documentElement.getAttribute('data-theme');
        const newTheme = current === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', newTheme);
        localStorage.setItem('slugcraft_theme', newTheme);
    }

    setupEventListeners() {
        // Theme toggle
        document.getElementById('themeToggle').addEventListener('click', () => this.toggleTheme());

        // Generate button
        document.getElementById('generateBtn').addEventListener('click', () => {
            this.generateSlug();
        });

        // Clear input
        document.getElementById('clearInput').addEventListener('click', () => {
            document.getElementById('inputText').value = '';
            this.updateCharCount('inputCount', 0);
            this.showToast('Input cleared', 'info');
        });

        // Copy slug
        document.getElementById('copySlug').addEventListener('click', () => {
            const slug = document.getElementById('slugOutput').textContent;
            if (slug && !slug.includes('Your slug will appear here')) {
                navigator.clipboard.writeText(slug).then(() => {
                    this.showToast('Slug copied to clipboard', 'success');
                }).catch(() => {
                    this.showToast('Failed to copy', 'error');
                });
            } else {
                this.showToast('No slug to copy', 'warning');
            }
        });

        // Reset slug
        document.getElementById('resetSlug').addEventListener('click', () => {
            const slugDisplay = document.getElementById('slugOutput');
            slugDisplay.innerHTML = '<span class="placeholder">Your slug will appear here</span>';
            slugDisplay.classList.remove('has-content');
            document.getElementById('urlSlug').textContent = 'your-slug-here';
            this.updateCharCount('outputCount', 0);
            this.showToast('Slug reset', 'info');
        });

        // Input change
        document.getElementById('inputText').addEventListener('input', (e) => {
            this.updateCharCount('inputCount', e.target.value.length);
        });

        // Sample buttons
        document.querySelectorAll('.sample-btn').forEach(btn => {
            btn.addEventListener('click', () => {
                const title = btn.dataset.title;
                document.getElementById('inputText').value = title;
                this.updateCharCount('inputCount', title.length);
                this.generateSlug();
            });
        });

        // Live generation on Enter key
        document.getElementById('inputText').addEventListener('keydown', (e) => {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                this.generateSlug();
            }
        });
    }

    generateSlug() {
        const input = document.getElementById('inputText').value.trim();
        
        if (!input) {
            this.showToast('Please enter some text', 'warning');
            return;
        }

        const options = {
            separator: document.getElementById('separator').value,
            maxLength: parseInt(document.getElementById('maxLength').value) || 100,
            lowercase: document.getElementById('lowercase').checked,
            removeStopWords: document.getElementById('removeStopWords').checked,
            trimNumbers: document.getElementById('trimNumbers').checked,
            preserveCase: document.getElementById('preserveCase').checked
        };

        const slug = this.slugGenerator.generate(input, options);
        
        const slugDisplay = document.getElementById('slugOutput');
        slugDisplay.textContent = slug;
        slugDisplay.classList.add('has-content');
        
        document.getElementById('urlSlug').textContent = slug;
        this.updateCharCount('outputCount', slug.length);
        
        this.showToast('Slug generated successfully', 'success');
    }

    updateCharCount(elementId, count) {
        document.getElementById(elementId).textContent = `${count} characters`;
    }

    showToast(message, type = 'info') {
        const container = document.getElementById('toastContainer');
        const toast = document.createElement('div');
        toast.className = `toast ${type}`;

        const icons = {
            success: `<svg class="toast-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/>
                <polyline points="22 4 12 14.01 9 11.01"/>
            </svg>`,
            error: `<svg class="toast-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <circle cx="12" cy="12" r="10"/>
                <line x1="15" y1="9" x2="9" y2="15"/>
                <line x1="9" y1="9" x2="15" y2="15"/>
            </svg>`,
            warning: `<svg class="toast-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/>
                <line x1="12" y1="9" x2="12" y2="13"/>
                <line x1="12" y1="17" x2="12.01" y2="17"/>
            </svg>`,
            info: `<svg class="toast-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <circle cx="12" cy="12" r="10"/>
                <line x1="12" y1="16" x2="12" y2="12"/>
                <line x1="12" y1="8" x2="12.01" y2="8"/>
            </svg>`
        };

        toast.innerHTML = `
            ${icons[type] || icons.info}
            <span class="toast-message">${message}</span>
            <button class="toast-close">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                    <line x1="18" y1="6" x2="6" y2="18"/>
                    <line x1="6" y1="6" x2="18" y2="18"/>
                </svg>
            </button>
        `;

        toast.querySelector('.toast-close').addEventListener('click', () => {
            toast.remove();
        });

        container.appendChild(toast);

        setTimeout(() => {
            toast.style.opacity = '0';
            toast.style.transform = 'translateX(100px)';
            setTimeout(() => toast.remove(), 300);
        }, 3000);
    }
}

// Initialize app
document.addEventListener('DOMContentLoaded', () => {
    new SlugCraftApp();
});
