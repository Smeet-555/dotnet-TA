// Main application logic for Watermark Studio

class WatermarkStudioApp {
    constructor() {
        this.processor = new window.WatermarkProcessor();
        this.init();
    }

    init() {
        this.setupTheme();
        this.setupCanvas();
        this.setupEventListeners();
    }

    setupTheme() {
        const savedTheme = localStorage.getItem('watermark_theme') || 'light';
        document.documentElement.setAttribute('data-theme', savedTheme);
    }

    toggleTheme() {
        const current = document.documentElement.getAttribute('data-theme');
        const newTheme = current === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', newTheme);
        localStorage.setItem('watermark_theme', newTheme);
    }

    setupCanvas() {
        const canvas = document.getElementById('mainCanvas');
        this.processor.init(canvas);
    }

    setupEventListeners() {
        // Theme toggle
        document.getElementById('themeToggle').addEventListener('click', () => this.toggleTheme());

        // File upload
        const uploadArea = document.getElementById('uploadArea');
        const fileInput = document.getElementById('fileInput');

        uploadArea.addEventListener('click', () => fileInput.click());
        uploadArea.addEventListener('dragover', (e) => {
            e.preventDefault();
            uploadArea.classList.add('dragover');
        });
        uploadArea.addEventListener('dragleave', () => {
            uploadArea.classList.remove('dragover');
        });
        uploadArea.addEventListener('drop', (e) => {
            e.preventDefault();
            uploadArea.classList.remove('dragover');
            const file = e.dataTransfer.files[0];
            if (file) this.handleImageUpload(file);
        });

        fileInput.addEventListener('change', (e) => {
            const file = e.target.files[0];
            if (file) this.handleImageUpload(file);
        });

        // Replace image
        document.getElementById('replaceImage').addEventListener('click', () => {
            fileInput.click();
        });

        // Reset settings
        document.getElementById('resetSettings').addEventListener('click', () => {
            this.processor.reset();
            this.resetUI();
            this.showToast('Settings reset', 'info');
        });

        // Panel tabs
        document.querySelectorAll('.panel-tab').forEach(tab => {
            tab.addEventListener('click', () => {
                const targetTab = tab.dataset.tab;
                document.querySelectorAll('.panel-tab').forEach(t => t.classList.remove('active'));
                document.querySelectorAll('.tab-content').forEach(c => c.classList.remove('active'));
                tab.classList.add('active');
                document.getElementById(`${targetTab}-tab`).classList.add('active');
                this.processor.setWatermarkType(targetTab);
            });
        });

        // Text watermark controls
        document.getElementById('watermarkText').addEventListener('input', (e) => {
            this.processor.updateSettings({ text: e.target.value });
        });

        document.getElementById('fontFamily').addEventListener('change', (e) => {
            this.processor.updateSettings({ fontFamily: e.target.value });
        });

        document.getElementById('fontSize').addEventListener('input', (e) => {
            document.getElementById('fontSizeValue').textContent = `${e.target.value}px`;
            this.processor.updateSettings({ fontSize: parseInt(e.target.value) });
        });

        document.getElementById('textColor').addEventListener('input', (e) => {
            this.processor.updateSettings({ textColor: e.target.value });
        });

        document.getElementById('textOpacity').addEventListener('input', (e) => {
            document.getElementById('textOpacityValue').textContent = `${e.target.value}%`;
            this.processor.updateSettings({ textOpacity: parseInt(e.target.value) / 100 });
        });

        document.getElementById('textRotation').addEventListener('input', (e) => {
            document.getElementById('textRotationValue').textContent = `${e.target.value}°`;
            this.processor.updateSettings({ textRotation: parseInt(e.target.value) });
        });

        document.getElementById('textShadow').addEventListener('change', (e) => {
            this.processor.updateSettings({ textShadow: e.target.checked });
        });

        document.getElementById('textOutline').addEventListener('change', (e) => {
            this.processor.updateSettings({ textOutline: e.target.checked });
        });

        // Position buttons (text)
        document.querySelectorAll('#text-tab .position-btn').forEach(btn => {
            btn.addEventListener('click', () => {
                document.querySelectorAll('#text-tab .position-btn').forEach(b => b.classList.remove('active'));
                btn.classList.add('active');
                this.processor.updateSettings({ textPosition: btn.dataset.position });
            });
        });

        // Logo upload
        const logoUpload = document.getElementById('logoUpload');
        const logoInput = document.getElementById('logoInput');

        logoUpload.addEventListener('click', () => logoInput.click());
        logoInput.addEventListener('change', (e) => {
            const file = e.target.files[0];
            if (file) this.handleLogoUpload(file);
        });

        // Image watermark controls
        document.getElementById('logoSize').addEventListener('input', (e) => {
            document.getElementById('logoSizeValue').textContent = `${e.target.value}%`;
            this.processor.updateSettings({ logoSize: parseInt(e.target.value) });
        });

        document.getElementById('logoOpacity').addEventListener('input', (e) => {
            document.getElementById('logoOpacityValue').textContent = `${e.target.value}%`;
            this.processor.updateSettings({ logoOpacity: parseInt(e.target.value) / 100 });
        });

        document.getElementById('logoRotation').addEventListener('input', (e) => {
            document.getElementById('logoRotationValue').textContent = `${e.target.value}°`;
            this.processor.updateSettings({ logoRotation: parseInt(e.target.value) });
        });

        document.getElementById('logoRepeat').addEventListener('change', (e) => {
            this.processor.updateSettings({ logoRepeat: e.target.checked });
        });

        // Position buttons (image)
        document.querySelectorAll('#image-tab .position-btn').forEach(btn => {
            btn.addEventListener('click', () => {
                document.querySelectorAll('#image-tab .position-btn').forEach(b => b.classList.remove('active'));
                btn.classList.add('active');
                this.processor.updateSettings({ logoPosition: btn.dataset.position });
            });
        });

        // Download
        document.getElementById('downloadBtn').addEventListener('click', () => {
            this.downloadImage();
        });
    }

    async handleImageUpload(file) {
        if (!file.type.startsWith('image/')) {
            this.showToast('Please upload an image file', 'error');
            return;
        }

        try {
            await this.processor.loadImage(file);
            const info = this.processor.getImageInfo();
            document.getElementById('imageDimensions').textContent = `${info.width} x ${info.height}`;
            document.getElementById('imageSize').textContent = `${info.size} KB`;
            
            document.getElementById('uploadSection').classList.add('hidden');
            document.getElementById('editorSection').classList.remove('hidden');
            
            this.showToast('Image loaded successfully', 'success');
        } catch (error) {
            this.showToast('Failed to load image', 'error');
            console.error(error);
        }
    }

    async handleLogoUpload(file) {
        if (!file.type.startsWith('image/')) {
            this.showToast('Please upload an image file', 'error');
            return;
        }

        try {
            await this.processor.loadLogo(file);
            this.showToast('Logo loaded successfully', 'success');
        } catch (error) {
            this.showToast('Failed to load logo', 'error');
            console.error(error);
        }
    }

    resetUI() {
        document.getElementById('watermarkText').value = '© Watermark';
        document.getElementById('fontSize').value = 48;
        document.getElementById('fontSizeValue').textContent = '48px';
        document.getElementById('textOpacity').value = 80;
        document.getElementById('textOpacityValue').textContent = '80%';
        document.getElementById('textRotation').value = 0;
        document.getElementById('textRotationValue').textContent = '0°';
        document.getElementById('textShadow').checked = false;
        document.getElementById('textOutline').checked = false;
        document.getElementById('logoSize').value = 30;
        document.getElementById('logoSizeValue').textContent = '30%';
        document.getElementById('logoOpacity').value = 80;
        document.getElementById('logoOpacityValue').textContent = '80%';
        document.getElementById('logoRotation').value = 0;
        document.getElementById('logoRotationValue').textContent = '0°';
        document.getElementById('logoRepeat').checked = false;

        document.querySelectorAll('.position-btn').forEach(btn => btn.classList.remove('active'));
        document.querySelectorAll('.position-btn[data-position="center"]').forEach(btn => btn.classList.add('active'));
    }

    downloadImage() {
        const format = document.getElementById('exportFormat').value;
        const dataUrl = this.processor.download(format);
        
        const link = document.createElement('a');
        link.href = dataUrl;
        link.download = `watermarked-image-${Date.now()}.${format}`;
        link.click();
        
        this.showToast('Image downloaded', 'success');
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
    new WatermarkStudioApp();
});
