// Main application logic for SecureKey

class SecureKeyApp {
    constructor() {
        this.passwordGenerator = new window.PasswordGenerator();
        this.currentPassword = '';
        this.history = [];
        this.isPasswordVisible = false;

        this.init();
    }

    init() {
        this.setupEventListeners();
        this.generatePassword();
    }

    setupEventListeners() {
        // Generate button
        document.getElementById('generateBtn').addEventListener('click', () => {
            this.generatePassword();
        });

        // Copy button
        document.getElementById('copyBtn').addEventListener('click', () => {
            this.copyPassword();
        });

        // Reveal button
        document.getElementById('revealBtn').addEventListener('click', () => {
            this.togglePasswordVisibility();
        });

        // Length slider
        const lengthSlider = document.getElementById('lengthSlider');
        lengthSlider.addEventListener('input', (e) => {
            document.getElementById('lengthValue').textContent = e.target.value;
        });

        // Generate multiple
        document.getElementById('generateMultipleBtn').addEventListener('click', () => {
            this.generateMultiple();
        });

        // Clear history
        document.getElementById('clearHistoryBtn').addEventListener('click', () => {
            this.clearHistory();
        });

        // Enter key to generate
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' && !e.target.matches('input[type="text"]')) {
                this.generatePassword();
            }
        });
    }

    generatePassword() {
        const options = {
            length: parseInt(document.getElementById('lengthSlider').value),
            uppercase: document.getElementById('uppercase').checked,
            lowercase: document.getElementById('lowercase').checked,
            numbers: document.getElementById('numbers').checked,
            symbols: document.getElementById('symbols').checked,
            excludeAmbiguous: document.getElementById('excludeAmbiguous').checked,
            excludeSimilar: document.getElementById('excludeSimilar').checked,
            customExclude: document.getElementById('customExclude').value
        };

        try {
            this.currentPassword = this.passwordGenerator.generate(options);
            this.displayPassword(this.currentPassword);
            this.updateStrength(this.currentPassword);
            this.addToHistory(this.currentPassword);
        } catch (error) {
            this.showToast(error.message, 'error');
        }
    }

    displayPassword(password) {
        const input = document.getElementById('passwordOutput');
        input.value = password;
        input.type = this.isPasswordVisible ? 'text' : 'password';
    }

    togglePasswordVisibility() {
        this.isPasswordVisible = !this.isPasswordVisible;
        const btn = document.getElementById('revealBtn');
        btn.classList.toggle('hidden', this.isPasswordVisible);
        this.displayPassword(this.currentPassword);
    }

    updateStrength(password) {
        const strength = this.passwordGenerator.calculateStrength(password);
        
        const strengthValue = document.getElementById('strengthValue');
        const strengthFill = document.getElementById('strengthFill');
        const strengthDescription = document.getElementById('strengthDescription');

        strengthValue.textContent = strength.strength.charAt(0).toUpperCase() + strength.strength.slice(1);
        strengthFill.style.width = `${strength.score}%`;
        strengthFill.className = 'strength-fill ' + strength.strength;
        strengthDescription.textContent = strength.description;
    }

    copyPassword() {
        if (!this.currentPassword) {
            this.showToast('No password to copy', 'warning');
            return;
        }

        navigator.clipboard.writeText(this.currentPassword).then(() => {
            this.showToast('Password copied to clipboard', 'success');
        }).catch(() => {
            this.showToast('Failed to copy password', 'error');
        });
    }

    generateMultiple() {
        const quantity = parseInt(document.getElementById('quantity').value) || 3;
        const options = {
            length: parseInt(document.getElementById('lengthSlider').value),
            uppercase: document.getElementById('uppercase').checked,
            lowercase: document.getElementById('lowercase').checked,
            numbers: document.getElementById('numbers').checked,
            symbols: document.getElementById('symbols').checked,
            excludeAmbiguous: document.getElementById('excludeAmbiguous').checked,
            excludeSimilar: document.getElementById('excludeSimilar').checked,
            customExclude: document.getElementById('customExclude').value
        };

        try {
            const passwords = [];
            for (let i = 0; i < quantity; i++) {
                passwords.push(this.passwordGenerator.generate(options));
            }

            const output = document.getElementById('multipleOutput');
            output.innerHTML = '';

            passwords.forEach(password => {
                const item = document.createElement('div');
                item.className = 'multiple-password';
                item.innerHTML = `
                    <span>${password}</span>
                    <button class="multiple-copy" data-password="${password}">Copy</button>
                `;
                output.appendChild(item);
            });

            output.querySelectorAll('.multiple-copy').forEach(btn => {
                btn.addEventListener('click', (e) => {
                    const password = e.target.dataset.password;
                    navigator.clipboard.writeText(password).then(() => {
                        this.showToast('Password copied', 'success');
                    });
                });
            });

            this.showToast(`Generated ${quantity} passwords`, 'success');
        } catch (error) {
            this.showToast(error.message, 'error');
        }
    }

    addToHistory(password) {
        // Don't add duplicates
        if (this.history.includes(password)) return;

        this.history.unshift(password);
        
        // Keep only last 10
        if (this.history.length > 10) {
            this.history = this.history.slice(0, 10);
        }

        this.renderHistory();
    }

    renderHistory() {
        const container = document.getElementById('historyList');

        if (this.history.length === 0) {
            container.innerHTML = `
                <div class="empty-state">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
                        <path d="M12 8v4l3 3m6-3a9 9 0 1 1-18 0 9 9 0 0 1 18 0z"/>
                    </svg>
                    <p>No passwords generated in this session</p>
                </div>
            `;
            return;
        }

        container.innerHTML = '';
        this.history.forEach(password => {
            const item = document.createElement('div');
            item.className = 'history-item';
            item.innerHTML = `
                <span class="history-password">${password}</span>
                <button class="history-copy" data-password="${password}">Copy</button>
            `;
            container.appendChild(item);
        });

        container.querySelectorAll('.history-copy').forEach(btn => {
            btn.addEventListener('click', (e) => {
                const password = e.target.dataset.password;
                navigator.clipboard.writeText(password).then(() => {
                    this.showToast('Password copied', 'success');
                });
            });
        });
    }

    clearHistory() {
        this.history = [];
        this.renderHistory();
        this.showToast('History cleared', 'info');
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
    new SecureKeyApp();
});
