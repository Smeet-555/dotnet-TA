// Main application logic for CleanText

class CleanTextApp {
    constructor() {
        this.cleaner = new window.TextCleaner();
        this.init();
    }

    init() {
        this.setupTheme();
        this.setupTabs();
        this.setupEventListeners();
    }

    setupTheme() {
        const savedTheme = localStorage.getItem('cleantext_theme') || 'light';
        document.documentElement.setAttribute('data-theme', savedTheme);
    }

    toggleTheme() {
        const current = document.documentElement.getAttribute('data-theme');
        const newTheme = current === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', newTheme);
        localStorage.setItem('cleantext_theme', newTheme);
    }

    setupTabs() {
        const tabs = document.querySelectorAll('.tab');
        const tabContents = document.querySelectorAll('.tab-content');

        tabs.forEach(tab => {
            tab.addEventListener('click', () => {
                const targetTab = tab.dataset.tab;

                tabs.forEach(t => t.classList.remove('active'));
                tabContents.forEach(c => c.classList.remove('active'));

                tab.classList.add('active');
                document.getElementById(`${targetTab}-tab`).classList.add('active');
            });
        });
    }

    setupEventListeners() {
        // Theme toggle
        document.getElementById('themeToggle').addEventListener('click', () => this.toggleTheme());

        // Word removal
        document.getElementById('removeDuplicateWords').addEventListener('click', () => {
            this.removeDuplicateWords();
        });

        document.getElementById('pasteInputWords').addEventListener('click', async () => {
            try {
                const text = await navigator.clipboard.readText();
                document.getElementById('inputWords').value = text;
                this.updateCharCount('inputWordsCount', text.length);
                this.showToast('Text pasted', 'success');
            } catch (err) {
                this.showToast('Failed to paste', 'error');
            }
        });

        document.getElementById('clearInputWords').addEventListener('click', () => {
            document.getElementById('inputWords').value = '';
            this.updateCharCount('inputWordsCount', 0);
            this.showToast('Input cleared', 'info');
        });

        document.getElementById('copyOutputWords').addEventListener('click', () => {
            this.copyToClipboard('outputWords');
        });

        document.getElementById('downloadOutputWords').addEventListener('click', () => {
            this.downloadText('outputWords', 'cleaned-text.txt');
        });

        document.getElementById('inputWords').addEventListener('input', (e) => {
            this.updateCharCount('inputWordsCount', e.target.value.length);
        });

        // Line removal
        document.getElementById('removeDuplicateLines').addEventListener('click', () => {
            this.removeDuplicateLines();
        });

        document.getElementById('pasteInputLines').addEventListener('click', async () => {
            try {
                const text = await navigator.clipboard.readText();
                document.getElementById('inputLines').value = text;
                this.updateCharCount('inputLinesCount', text.split('\n').length);
                this.showToast('Text pasted', 'success');
            } catch (err) {
                this.showToast('Failed to paste', 'error');
            }
        });

        document.getElementById('clearInputLines').addEventListener('click', () => {
            document.getElementById('inputLines').value = '';
            this.updateCharCount('inputLinesCount', 0);
            this.showToast('Input cleared', 'info');
        });

        document.getElementById('copyOutputLines').addEventListener('click', () => {
            this.copyToClipboard('outputLines');
        });

        document.getElementById('downloadOutputLines').addEventListener('click', () => {
            this.downloadText('outputLines', 'cleaned-lines.txt');
        });

        document.getElementById('inputLines').addEventListener('input', (e) => {
            this.updateCharCount('inputLinesCount', e.target.value.split('\n').length);
        });

        // Tools
        document.querySelectorAll('.tool-card').forEach(card => {
            card.addEventListener('click', () => {
                const tool = card.dataset.tool;
                this.applyTool(tool);
            });
        });

        document.getElementById('clearToolsEditor').addEventListener('click', () => {
            document.getElementById('toolsEditor').value = '';
            this.showToast('Editor cleared', 'info');
        });

        document.getElementById('copyToolsEditor').addEventListener('click', () => {
            this.copyToClipboard('toolsEditor');
        });
    }

    removeDuplicateWords() {
        const input = document.getElementById('inputWords').value;
        
        if (!input.trim()) {
            this.showToast('Please enter some text', 'warning');
            return;
        }

        const options = {
            caseSensitive: document.getElementById('wordCaseSensitive').checked,
            preserveFirst: document.getElementById('wordPreserveFirst').checked,
            preserveOrder: document.getElementById('wordPreserveOrder').checked,
            ignorePunctuation: document.getElementById('wordIgnorePunctuation').checked
        };

        const { result, stats } = this.cleaner.removeDuplicateWords(input, options);
        
        document.getElementById('outputWords').value = result;
        this.updateCharCount('outputWordsCount', result.length);
        this.updateWordStats(stats);
        
        this.showToast('Duplicate words removed', 'success');
    }

    removeDuplicateLines() {
        const input = document.getElementById('inputLines').value;
        
        if (!input.trim()) {
            this.showToast('Please enter some lines', 'warning');
            return;
        }

        const options = {
            caseSensitive: document.getElementById('lineCaseSensitive').checked,
            trimWhitespace: document.getElementById('lineTrimWhitespace').checked,
            preserveFirst: document.getElementById('linePreserveFirst').checked,
            ignoreEmpty: document.getElementById('lineIgnoreEmpty').checked
        };

        const { result, stats } = this.cleaner.removeDuplicateLines(input, options);
        
        document.getElementById('outputLines').value = result;
        this.updateCharCount('outputLinesCount', result.split('\n').length);
        this.updateLineStats(stats);
        
        this.showToast('Duplicate lines removed', 'success');
    }

    applyTool(tool) {
        const editor = document.getElementById('toolsEditor');
        const text = editor.value;

        if (!text.trim()) {
            this.showToast('Please enter some text', 'warning');
            return;
        }

        let result;
        switch (tool) {
            case 'removeSpaces':
                result = this.cleaner.removeExtraSpaces(text);
                break;
            case 'removeBlankLines':
                result = this.cleaner.removeBlankLines(text);
                break;
            case 'trimLines':
                result = this.cleaner.trimLines(text);
                break;
            case 'sortLines':
                result = this.cleaner.sortLines(text);
                break;
            case 'reverseLines':
                result = this.cleaner.reverseLines(text);
                break;
            case 'uppercase':
                result = this.cleaner.toUppercase(text);
                break;
            case 'lowercase':
                result = this.cleaner.toLowercase(text);
                break;
            case 'titlecase':
                result = this.cleaner.toTitleCase(text);
                break;
            default:
                return;
        }

        editor.value = result;
        this.showToast('Tool applied successfully', 'success');
    }

    updateWordStats(stats) {
        document.getElementById('originalWordCount').textContent = stats.originalCount;
        document.getElementById('finalWordCount').textContent = stats.finalCount;
        document.getElementById('duplicatesRemoved').textContent = stats.duplicatesRemoved;
        document.getElementById('reductionPercentage').textContent = `${stats.reduction}%`;
    }

    updateLineStats(stats) {
        document.getElementById('originalLineCount').textContent = stats.originalCount;
        document.getElementById('finalLineCount').textContent = stats.finalCount;
        document.getElementById('lineDuplicatesRemoved').textContent = stats.duplicatesRemoved;
        document.getElementById('lineReductionPercentage').textContent = `${stats.reduction}%`;
    }

    updateCharCount(elementId, count) {
        document.getElementById(elementId).textContent = `${count} ${elementId.includes('Lines') || elementId.includes('lines') ? 'lines' : 'characters'}`;
    }

    copyToClipboard(elementId) {
        const text = document.getElementById(elementId).value;
        if (!text) {
            this.showToast('Nothing to copy', 'warning');
            return;
        }
        navigator.clipboard.writeText(text).then(() => {
            this.showToast('Copied to clipboard', 'success');
        }).catch(() => {
            this.showToast('Failed to copy', 'error');
        });
    }

    downloadText(elementId, filename) {
        const text = document.getElementById(elementId).value;
        if (!text) {
            this.showToast('Nothing to download', 'warning');
            return;
        }
        const blob = new Blob([text], { type: 'text/plain' });
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = filename;
        link.click();
        URL.revokeObjectURL(url);
        this.showToast('File downloaded', 'success');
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
    new CleanTextApp();
});
