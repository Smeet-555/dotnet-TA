// Password generation logic for SecureKey

window.PasswordGenerator = class PasswordGenerator {
    constructor() {
        this.charSets = {
            uppercase: 'ABCDEFGHIJKLMNOPQRSTUVWXYZ',
            lowercase: 'abcdefghijklmnopqrstuvwxyz',
            numbers: '0123456789',
            symbols: '!@#$%^&*()_+-=[]{}|;:,.<>?'
        };

        this.ambiguousChars = '0O1lI';
        this.similarChars = '{}[]()/\\\'"`~,;:.<>';
    }

    generate(options) {
        const {
            length = 16,
            uppercase = true,
            lowercase = true,
            numbers = true,
            symbols = true,
            excludeAmbiguous = false,
            excludeSimilar = false,
            customExclude = ''
        } = options;

        let charset = '';
        if (uppercase) charset += this.charSets.uppercase;
        if (lowercase) charset += this.charSets.lowercase;
        if (numbers) charset += this.charSets.numbers;
        if (symbols) charset += this.charSets.symbols;

        if (excludeAmbiguous) {
            charset = charset.split('').filter(c => !this.ambiguousChars.includes(c)).join('');
        }

        if (excludeSimilar) {
            charset = charset.split('').filter(c => !this.similarChars.includes(c)).join('');
        }

        if (customExclude) {
            charset = charset.split('').filter(c => !customExclude.includes(c)).join('');
        }

        if (charset.length === 0) {
            throw new Error('No characters available for password generation');
        }

        const password = this.generateSecureRandom(length, charset);
        return password;
    }

    generateSecureRandom(length, charset) {
        const array = new Uint32Array(length);
        window.crypto.getRandomValues(array);
        
        let password = '';
        for (let i = 0; i < length; i++) {
            password += charset[array[i] % charset.length];
        }
        
        return password;
    }

    calculateStrength(password) {
        let score = 0;
        let feedback = [];

        // Length
        if (password.length >= 8) score += 10;
        if (password.length >= 12) score += 15;
        if (password.length >= 16) score += 20;
        if (password.length >= 20) score += 10;

        // Character variety
        const hasUpper = /[A-Z]/.test(password);
        const hasLower = /[a-z]/.test(password);
        const hasNumber = /[0-9]/.test(password);
        const hasSymbol = /[^A-Za-z0-9]/.test(password);

        if (hasUpper) {
            score += 10;
        } else {
            feedback.push('Add uppercase letters');
        }

        if (hasLower) {
            score += 10;
        } else {
            feedback.push('Add lowercase letters');
        }

        if (hasNumber) {
            score += 10;
        } else {
            feedback.push('Add numbers');
        }

        if (hasSymbol) {
            score += 15;
        } else {
            feedback.push('Add special characters');
        }

        // Complexity
        const uniqueChars = new Set(password).size;
        if (uniqueChars / password.length > 0.7) score += 10;

        // Cap score
        score = Math.min(score, 100);

        let strength, description;
        if (score < 30) {
            strength = 'weak';
            description = 'This password is weak. Consider making it longer and adding more character types.';
        } else if (score < 50) {
            strength = 'fair';
            description = 'This password is fair. Adding more character types would improve it.';
        } else if (score < 70) {
            strength = 'good';
            description = 'This is a good password. It has a good mix of characters.';
        } else {
            strength = 'strong';
            description = 'This is a strong password. It has excellent length and character variety.';
        }

        return {
            score,
            strength,
            description,
            feedback
        };
    }
}
