// Main application logic for QueryCraft

class QueryCraftApp {
    constructor() {
        this.formatter = new window.SQLFormatter();
        this.init();
    }

    init() {
        this.setupTheme();
        this.setupEventListeners();
        this.updateLineNumbers('inputEditor', 'inputLineNumbers');
        this.updateLineNumbers('outputEditor', 'outputLineNumbers');
    }

    setupTheme() {
        const savedTheme = localStorage.getItem('querycraft_theme') || 'light';
        document.documentElement.setAttribute('data-theme', savedTheme);
    }

    toggleTheme() {
        const current = document.documentElement.getAttribute('data-theme');
        const newTheme = current === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', newTheme);
        localStorage.setItem('querycraft_theme', newTheme);
    }

    setupEventListeners() {
        // Theme toggle
        document.getElementById('themeToggle').addEventListener('click', () => this.toggleTheme());

        // Format button
        document.getElementById('formatBtn').addEventListener('click', () => {
            this.formatSQL();
        });

        // Paste input
        document.getElementById('pasteInput').addEventListener('click', async () => {
            try {
                const text = await navigator.clipboard.readText();
                document.getElementById('inputEditor').value = text;
                this.updateCharCount('inputCount', text.length);
                this.updateLineNumbers('inputEditor', 'inputLineNumbers');
                this.showToast('SQL pasted', 'success');
            } catch (err) {
                this.showToast('Failed to paste', 'error');
            }
        });

        // Clear input
        document.getElementById('clearInput').addEventListener('click', () => {
            document.getElementById('inputEditor').value = '';
            this.updateCharCount('inputCount', 0);
            this.updateLineNumbers('inputEditor', 'inputLineNumbers');
            this.showToast('Input cleared', 'info');
        });

        // Copy output
        document.getElementById('copyOutput').addEventListener('click', () => {
            this.copyToClipboard('outputEditor');
        });

        // Download output
        document.getElementById('downloadOutput').addEventListener('click', () => {
            this.downloadSQL();
        });

        // Input editor changes
        document.getElementById('inputEditor').addEventListener('input', (e) => {
            this.updateCharCount('inputCount', e.target.value.length);
            this.updateLineNumbers('inputEditor', 'inputLineNumbers');
        });

        // Sample buttons
        document.querySelectorAll('.sample-btn').forEach(btn => {
            btn.addEventListener('click', () => {
                const sample = btn.dataset.sample;
                this.loadSample(sample);
            });
        });

        // Sync scroll for line numbers
        document.getElementById('inputEditor').addEventListener('scroll', (e) => {
            document.getElementById('inputLineNumbers').scrollTop = e.target.scrollTop;
        });

        document.getElementById('outputEditor').addEventListener('scroll', (e) => {
            document.getElementById('outputLineNumbers').scrollTop = e.target.scrollTop;
        });
    }

    formatSQL() {
        const input = document.getElementById('inputEditor').value.trim();
        
        if (!input) {
            this.showToast('Please enter SQL to format', 'warning');
            return;
        }

        const options = {
            keywordCase: document.getElementById('keywordCase').value,
            indentation: parseInt(document.getElementById('indentation').value) || 4,
            lineWidth: parseInt(document.getElementById('lineWidth').value) || 80,
            compactMode: document.getElementById('compactMode').checked
        };

        try {
            const formatted = this.formatter.format(input, options);
            document.getElementById('outputEditor').value = formatted;
            this.updateCharCount('outputCount', formatted.length);
            this.updateLineNumbers('outputEditor', 'outputLineNumbers');
            this.showToast('SQL formatted successfully', 'success');
        } catch (error) {
            this.showToast('Error formatting SQL', 'error');
            console.error(error);
        }
    }

    loadSample(sampleType) {
        const samples = this.formatter.getSampleQueries();
        const sql = samples[sampleType];
        
        if (sql) {
            document.getElementById('inputEditor').value = sql;
            this.updateCharCount('inputCount', sql.length);
            this.updateLineNumbers('inputEditor', 'inputLineNumbers');
            this.showToast('Sample loaded', 'info');
        }
    }

    updateLineNumbers(editorId, lineNumbersId) {
        const editor = document.getElementById(editorId);
        const lineNumbers = document.getElementById(lineNumbersId);
        const lines = editor.value.split('\n').length;
        
        lineNumbers.innerHTML = Array.from({ length: lines }, (_, i) => i + 1).join('<br>');
    }

    updateCharCount(elementId, count) {
        document.getElementById(elementId).textContent = `${count} characters`;
    }

    copyToClipboard(elementId) {
        const text = document.getElementById(elementId).value;
        if (!text) {
            this.showToast('Nothing to copy', 'warning');
            return;
        }
        navigator.clipboard.writeText(text).then(() => {
            this.showToast('SQL copied to clipboard', 'success');
        }).catch(() => {
            this.showToast('Failed to copy', 'error');
        });
    }

    downloadSQL() {
        const text = document.getElementById('outputEditor').value;
        if (!text) {
            this.showToast('No SQL to download', 'warning');
            return;
        }
        const blob = new Blob([text], { type: 'text/plain' });
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `formatted-sql-${Date.now()}.sql`;
        link.click();
        URL.revokeObjectURL(url);
        this.showToast('SQL downloaded', 'success');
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
    new QueryCraftApp();
});
