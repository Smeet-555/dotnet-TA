// Watermark logic for Watermark Studio

window.WatermarkProcessor = class WatermarkProcessor {
    constructor() {
        this.canvas = null;
        this.ctx = null;
        this.originalImage = null;
        this.logoImage = null;
        this.watermarkType = 'text';
        this.settings = {
            text: '© Watermark',
            fontFamily: 'Arial',
            fontSize: 48,
            textColor: '#ffffff',
            textOpacity: 0.8,
            textRotation: 0,
            textPosition: 'center',
            textShadow: false,
            textOutline: false,
            logoSize: 30,
            logoOpacity: 0.8,
            logoRotation: 0,
            logoPosition: 'center',
            logoRepeat: false
        };
    }

    init(canvas) {
        this.canvas = canvas;
        this.ctx = canvas.getContext('2d');
    }

    loadImage(file) {
        return new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.onload = (e) => {
                const img = new Image();
                img.onload = () => {
                    this.originalImage = img;
                    this.setupCanvas(img.width, img.height);
                    this.draw();
                    resolve(img);
                };
                img.onerror = reject;
                img.src = e.target.result;
            };
            reader.onerror = reject;
            reader.readAsDataURL(file);
        });
    }

    loadLogo(file) {
        return new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.onload = (e) => {
                const img = new Image();
                img.onload = () => {
                    this.logoImage = img;
                    this.watermarkType = 'image';
                    this.draw();
                    resolve(img);
                };
                img.onerror = reject;
                img.src = e.target.result;
            };
            reader.onerror = reject;
            reader.readAsDataURL(file);
        });
    }

    setupCanvas(width, height) {
        this.canvas.width = width;
        this.canvas.height = height;
    }

    updateSettings(newSettings) {
        this.settings = { ...this.settings, ...newSettings };
        this.draw();
    }

    setWatermarkType(type) {
        this.watermarkType = type;
        this.draw();
    }

    draw() {
        if (!this.originalImage || !this.ctx) return;

        // Clear canvas
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);

        // Draw original image
        this.ctx.drawImage(this.originalImage, 0, 0);

        // Apply watermark
        if (this.watermarkType === 'text') {
            this.drawTextWatermark();
        } else if (this.watermarkType === 'image' && this.logoImage) {
            this.drawImageWatermark();
        }
    }

    drawTextWatermark() {
        const { text, fontFamily, fontSize, textColor, textOpacity, textRotation, 
                textPosition, textShadow, textOutline } = this.settings;

        this.ctx.save();
        this.ctx.globalAlpha = textOpacity;
        this.ctx.font = `${fontSize}px ${fontFamily}`;
        this.ctx.fillStyle = textColor;
        this.ctx.textAlign = 'center';
        this.ctx.textBaseline = 'middle';

        const { x, y } = this.getPosition(textPosition, fontSize);

        this.ctx.translate(x, y);
        this.ctx.rotate((textRotation * Math.PI) / 180);

        if (textShadow) {
            this.ctx.shadowColor = 'rgba(0, 0, 0, 0.5)';
            this.ctx.shadowBlur = 4;
            this.ctx.shadowOffsetX = 2;
            this.ctx.shadowOffsetY = 2;
        }

        if (textOutline) {
            this.ctx.strokeStyle = 'rgba(0, 0, 0, 0.8)';
            this.ctx.lineWidth = 2;
            this.ctx.strokeText(text, 0, 0);
        }

        this.ctx.fillText(text, 0, 0);
        this.ctx.restore();
    }

    drawImageWatermark() {
        if (!this.logoImage) return;

        const { logoSize, logoOpacity, logoRotation, logoPosition, logoRepeat } = this.settings;

        const logoWidth = (this.canvas.width * logoSize) / 100;
        const logoHeight = (logoImage.height * logoWidth) / logoImage.width;

        this.ctx.save();
        this.ctx.globalAlpha = logoOpacity;

        if (logoRepeat) {
            this.drawTiledWatermark(logoWidth, logoHeight, logoRotation);
        } else {
            const { x, y } = this.getImagePosition(logoPosition, logoWidth, logoHeight);
            this.ctx.translate(x + logoWidth / 2, y + logoHeight / 2);
            this.ctx.rotate((logoRotation * Math.PI) / 180);
            this.ctx.drawImage(this.logoImage, -logoWidth / 2, -logoHeight / 2, logoWidth, logoHeight);
        }

        this.ctx.restore();
    }

    drawTiledWatermark(logoWidth, logoHeight, rotation) {
        const spacing = logoWidth * 2;
        const cols = Math.ceil(this.canvas.width / spacing) + 1;
        const rows = Math.ceil(this.canvas.height / spacing) + 1;

        for (let i = -1; i < cols; i++) {
            for (let j = -1; j < rows; j++) {
                const x = i * spacing;
                const y = j * spacing;

                this.ctx.save();
                this.ctx.translate(x + logoWidth / 2, y + logoHeight / 2);
                this.ctx.rotate((rotation * Math.PI) / 180);
                this.ctx.drawImage(this.logoImage, -logoWidth / 2, -logoHeight / 2, logoWidth, logoHeight);
                this.ctx.restore();
            }
        }
    }

    getPosition(position, fontSize) {
        const padding = 20;
        const width = this.canvas.width;
        const height = this.canvas.height;

        switch (position) {
            case 'top-left':
                return { x: padding + fontSize, y: padding + fontSize / 2 };
            case 'top-center':
                return { x: width / 2, y: padding + fontSize / 2 };
            case 'top-right':
                return { x: width - padding - fontSize, y: padding + fontSize / 2 };
            case 'center-left':
                return { x: padding + fontSize, y: height / 2 };
            case 'center':
                return { x: width / 2, y: height / 2 };
            case 'center-right':
                return { x: width - padding - fontSize, y: height / 2 };
            case 'bottom-left':
                return { x: padding + fontSize, y: height - padding - fontSize / 2 };
            case 'bottom-center':
                return { x: width / 2, y: height - padding - fontSize / 2 };
            case 'bottom-right':
                return { x: width - padding - fontSize, y: height - padding - fontSize / 2 };
            default:
                return { x: width / 2, y: height / 2 };
        }
    }

    getImagePosition(position, imgWidth, imgHeight) {
        const padding = 20;
        const width = this.canvas.width;
        const height = this.canvas.height;

        switch (position) {
            case 'top-left':
                return { x: padding, y: padding };
            case 'top-center':
                return { x: (width - imgWidth) / 2, y: padding };
            case 'top-right':
                return { x: width - padding - imgWidth, y: padding };
            case 'center-left':
                return { x: padding, y: (height - imgHeight) / 2 };
            case 'center':
                return { x: (width - imgWidth) / 2, y: (height - imgHeight) / 2 };
            case 'center-right':
                return { x: width - padding - imgWidth, y: (height - imgHeight) / 2 };
            case 'bottom-left':
                return { x: padding, y: height - padding - imgHeight };
            case 'bottom-center':
                return { x: (width - imgWidth) / 2, y: height - padding - imgHeight };
            case 'bottom-right':
                return { x: width - padding - imgWidth, y: height - padding - imgHeight };
            default:
                return { x: (width - imgWidth) / 2, y: (height - imgHeight) / 2 };
        }
    }

    download(format = 'png') {
        const mimeType = format === 'jpeg' ? 'image/jpeg' : 'image/png';
        const quality = format === 'jpeg' ? 0.9 : undefined;
        
        return this.canvas.toDataURL(mimeType, quality);
    }

    getImageInfo() {
        if (!this.originalImage) return null;
        return {
            width: this.originalImage.width,
            height: this.originalImage.height,
            size: Math.round((this.originalImage.src.length * 0.75) / 1024)
        };
    }

    reset() {
        this.logoImage = null;
        this.watermarkType = 'text';
        this.settings = {
            text: '© Watermark',
            fontFamily: 'Arial',
            fontSize: 48,
            textColor: '#ffffff',
            textOpacity: 0.8,
            textRotation: 0,
            textPosition: 'center',
            textShadow: false,
            textOutline: false,
            logoSize: 30,
            logoOpacity: 0.8,
            logoRotation: 0,
            logoPosition: 'center',
            logoRepeat: false
        };
        this.draw();
    }
}
