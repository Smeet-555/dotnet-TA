// Main application logic for CodeConvert

class CodeConvertApp {
    constructor() {
        this.converter = new window.HTMLConverter();
        this.init();
    }

    init() {
        this.setupTheme();
        this.setupEventListeners();
    }

    setupTheme() {
        const savedTheme = localStorage.getItem('codeconvert_theme') || 'light';
        document.documentElement.setAttribute('data-theme', savedTheme);
    }

    toggleTheme() {
        const current = document.documentElement.getAttribute('data-theme');
        const newTheme = current === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', newTheme);
        localStorage.setItem('codeconvert_theme', newTheme);
    }

    setupEventListeners() {
        // Theme toggle
        document.getElementById('themeToggle').addEventListener('click', () => this.toggleTheme());

        // Encode button
        document.getElementById('encodeBtn').addEventListener('click', () => {
            this.encode();
        });

        // Decode button
        document.getElementById('decodeBtn').addEventListener('click', () => {
            this.decode();
        });

        // Swap button
        document.getElementById('swapBtn').addEventListener('click', () => {
            this.swap();
        });

        // Clear input
        document.getElementById('clearInput').addEventListener('click', () => {
            document.getElementById('inputEditor').value = '';
            this.updateCharCount('inputCount', 0);
            this.showToast('Input cleared', 'info');
        });

        // Clear output
        document.getElementById('clearOutput').addEventListener('click', () => {
            document.getElementById('outputEditor').value = '';
            this.updateCharCount('outputCount', 0);
            this.showToast('Output cleared', 'info');
        });

        // Paste input
        document.getElementById('pasteInput').addEventListener('click', async () => {
            try {
                const text = await navigator.clipboard.readText();
                document.getElementById('inputEditor').value = text;
                this.updateCharCount('inputCount', text.length);
                this.showToast('Text pasted', 'success');
                
                // Trigger live conversion if enabled
                if (document.getElementById('liveConversion').checked) {
                    this.encode();
                }
            } catch (err) {
                this.showToast('Failed to paste', 'error');
            }
        });

        // Copy output
        document.getElementById('copyOutput').addEventListener('click', () => {
            const output = document.getElementById('outputEditor').value;
            if (!output) {
                this.showToast('Nothing to copy', 'warning');
                return;
            }
            navigator.clipboard.writeText(output).then(() => {
                this.showToast('Output copied to clipboard', 'success');
            }).catch(() => {
                this.showToast('Failed to copy', 'error');
            });
        });

        // Live conversion
        document.getElementById('liveConversion').addEventListener('change', (e) => {
            if (e.target.checked) {
                const input = document.getElementById('inputEditor').value;
                if (input) {
                    this.encode();
                }
            }
        });

        // Input change for live conversion
        document.getElementById('inputEditor').addEventListener('input', (e) => {
            this.updateCharCount('inputCount', e.target.value.length);
            if (document.getElementById('liveConversion').checked) {
                this.encode();
            }
        });

        // Example cards
        document.querySelectorAll('.example-card').forEach(card => {
            card.addEventListener('click', () => {
                const example = card.dataset.example;
                this.loadExample(example);
            });
        });
    }

    encode() {
        const input = document.getElementById('inputEditor').value;
        const preserveNewlines = document.getElementById('preserveFormatting').checked;
        
        const encoded = this.converter.encode(input, preserveNewlines);
        document.getElementById('outputEditor').value = encoded;
        this.updateCharCount('outputCount', encoded.length);
        
        this.showToast('Text encoded successfully', 'success');
    }

    decode() {
        const input = document.getElementById('inputEditor').value;
        const preserveNewlines = document.getElementById('preserveFormatting').checked;
        
        const decoded = this.converter.decode(input, preserveNewlines);
        document.getElementById('outputEditor').value = decoded;
        this.updateCharCount('outputCount', decoded.length);
        
        this.showToast('Text decoded successfully', 'success');
    }

    swap() {
        const inputEditor = document.getElementById('inputEditor');
        const outputEditor = document.getElementById('outputEditor');
        
        const temp = inputEditor.value;
        inputEditor.value = outputEditor.value;
        outputEditor.value = temp;
        
        this.updateCharCount('inputCount', inputEditor.value.length);
        this.updateCharCount('outputCount', outputEditor.value.length);
        
        this.showToast('Input and output swapped', 'info');
    }

    loadExample(type) {
        const examples = {
            basic: '<div>Hello</div>',
            symbols: '&copy; 2024 &trade;',
            quotes: '"Hello World"',
            math: 'E = mc²'
        };

        const text = examples[type];
        if (text) {
            document.getElementById('inputEditor').value = text;
            this.updateCharCount('inputCount', text.length);
            this.showToast('Example loaded', 'info');
            
            if (document.getElementById('liveConversion').checked) {
                this.encode();
            }
        }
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
    new CodeConvertApp();
});
