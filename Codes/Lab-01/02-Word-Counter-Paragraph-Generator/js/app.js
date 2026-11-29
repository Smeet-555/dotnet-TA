// Main application logic for TextLab

class TextLabApp {
    constructor() {
        this.wordCounter = new window.WordCounter();
        this.paragraphGenerator = new window.ParagraphGenerator();
        this.generatedText = '';

        this.init();
    }

    init() {
        this.setupTheme();
        this.setupEventListeners();
        this.setupTabs();
    }

    setupTheme() {
        const savedTheme = localStorage.getItem('textlab_theme') || 'light';
        document.documentElement.setAttribute('data-theme', savedTheme);
    }

    toggleTheme() {
        const current = document.documentElement.getAttribute('data-theme');
        const newTheme = current === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', newTheme);
        localStorage.setItem('textlab_theme', newTheme);
    }

    setupEventListeners() {
        // Theme toggle
        document.getElementById('themeToggle').addEventListener('click', () => this.toggleTheme());

        // Text editor
        const textEditor = document.getElementById('textEditor');
        textEditor.addEventListener('input', () => this.handleTextChange());

        // Clear text
        document.getElementById('clearText').addEventListener('click', () => {
            textEditor.value = '';
            this.handleTextChange();
            this.showToast('Text cleared', 'info');
        });

        // Copy text
        document.getElementById('copyText').addEventListener('click', () => {
            this.copyToClipboard(textEditor.value);
        });

        // Generate button
        document.getElementById('generateBtn').addEventListener('click', () => {
            this.generateParagraphs();
        });

        // Copy generated
        document.getElementById('copyGenerated').addEventListener('click', () => {
            this.copyToClipboard(this.generatedText);
        });

        // Download generated
        document.getElementById('downloadGenerated').addEventListener('click', () => {
            this.downloadText();
        });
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

    handleTextChange() {
        const text = document.getElementById('textEditor').value;
        const stats = this.wordCounter.analyze(text);
        this.updateStats(stats);
        this.updateCharCount(text.length);
    }

    updateStats(stats) {
        this.animateValue('wordCount', stats.words);
        this.animateValue('characterCount', stats.characters);
        this.animateValue('noSpaceCount', stats.noSpaces);
        this.animateValue('sentenceCount', stats.sentences);
        this.animateValue('paragraphCount', stats.paragraphs);
        this.animateValue('lineCount', stats.lines);
        
        document.getElementById('readingTime').textContent = `${stats.readingTime} min`;
        document.getElementById('speakingTime').textContent = `${stats.speakingTime} min`;
        document.getElementById('avgWordLength').textContent = stats.avgWordLength;

        this.updateKeywords(stats.keywords);
    }

    updateCharCount(count) {
        document.getElementById('charCount').textContent = `${count} characters`;
    }

    updateKeywords(keywords) {
        const container = document.getElementById('keywordList');
        container.innerHTML = '';

        if (keywords.length === 0) {
            container.innerHTML = '<p style="color: var(--text-muted); font-size: 0.875rem;">No keywords found</p>';
            return;
        }

        keywords.forEach(({ word, count, percentage }) => {
            const item = document.createElement('div');
            item.className = 'keyword-item';
            item.innerHTML = `
                <div>
                    <span class="keyword-word">${word}</span>
                    <div class="keyword-bar">
                        <div class="keyword-bar-fill" style="width: ${percentage}%"></div>
                    </div>
                </div>
                <span class="keyword-count">${count}</span>
            `;
            container.appendChild(item);
        });
    }

    generateParagraphs() {
        const paragraphCount = parseInt(document.getElementById('paragraphCount').value) || 3;
        const sentenceCount = parseInt(document.getElementById('sentenceCount').value) || 5;
        const style = document.getElementById('writingStyle').value;

        this.generatedText = this.paragraphGenerator.generate(paragraphCount, sentenceCount, style);
        
        const output = document.getElementById('generatedOutput');
        output.innerHTML = this.generatedText.split('\n\n').map(p => `<p>${p}</p>`).join('');
        
        this.showToast('Text generated successfully', 'success');
    }

    copyToClipboard(text) {
        if (!text.trim()) {
            this.showToast('Nothing to copy', 'warning');
            return;
        }

        navigator.clipboard.writeText(text).then(() => {
            this.showToast('Copied to clipboard', 'success');
        }).catch(() => {
            this.showToast('Failed to copy', 'error');
        });
    }

    downloadText() {
        if (!this.generatedText.trim()) {
            this.showToast('No text to download', 'warning');
            return;
        }

        const blob = new Blob([this.generatedText], { type: 'text/plain' });
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `generated-text-${Date.now()}.txt`;
        link.click();
        URL.revokeObjectURL(url);

        this.showToast('Text downloaded', 'success');
    }

    animateValue(elementId, target) {
        const element = document.getElementById(elementId);
        const current = parseInt(element.textContent) || 0;
        const diff = target - current;
        const duration = 300;
        const steps = 15;
        const stepValue = diff / steps;
        let step = 0;

        const timer = setInterval(() => {
            step++;
            element.textContent = Math.round(current + stepValue * step);
            if (step >= steps) {
                element.textContent = target;
                clearInterval(timer);
            }
        }, duration / steps);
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
    new TextLabApp();
});
