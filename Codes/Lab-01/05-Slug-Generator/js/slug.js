// Slug generation logic for SlugCraft

window.SlugGenerator = class SlugGenerator {
    constructor() {
        this.stopWords = new Set([
            'a', 'an', 'the', 'and', 'or', 'but', 'in', 'on', 'at', 'to', 'for',
            'of', 'with', 'by', 'from', 'up', 'about', 'into', 'through', 'during',
            'before', 'after', 'above', 'below', 'between', 'under', 'again',
            'further', 'then', 'once', 'here', 'there', 'when', 'where', 'why',
            'how', 'all', 'any', 'both', 'each', 'few', 'more', 'most', 'other',
            'some', 'such', 'no', 'nor', 'not', 'only', 'own', 'same', 'so',
            'than', 'too', 'very', 'can', 'will', 'just', 'should', 'now'
        ]);

        this.accentedMap = {
            'à': 'a', 'á': 'a', 'â': 'a', 'ã': 'a', 'ä': 'a', 'å': 'a',
            'è': 'e', 'é': 'e', 'ê': 'e', 'ë': 'e',
            'ì': 'i', 'í': 'i', 'î': 'i', 'ï': 'i',
            'ò': 'o', 'ó': 'o', 'ô': 'o', 'õ': 'o', 'ö': 'o',
            'ù': 'u', 'ú': 'u', 'û': 'u', 'ü': 'u',
            'ñ': 'n', 'ç': 'c',
            'ß': 'ss',
            'æ': 'ae', 'œ': 'oe'
        };
    }

    generate(text, options = {}) {
        const {
            separator = '-',
            maxLength = 100,
            lowercase = true,
            removeStopWords = false,
            trimNumbers = false,
            preserveCase = false
        } = options;

        if (!text) return '';

        let slug = text;

        // Convert accented characters
        slug = this.removeAccents(slug);

        // Remove numbers if requested
        if (trimNumbers) {
            slug = slug.replace(/\d+/g, '');
        }

        // Replace special characters with spaces
        slug = slug.replace(/[^a-zA-Z0-9\s-]/g, ' ');

        // Convert to lowercase unless preserving case
        if (lowercase && !preserveCase) {
            slug = slug.toLowerCase();
        }

        // Split into words
        let words = slug.split(/\s+/).filter(word => word.length > 0);

        // Remove stop words if requested
        if (removeStopWords) {
            words = words.filter(word => !this.stopWords.has(word.toLowerCase()));
        }

        // Join with separator
        slug = words.join(separator);

        // Remove duplicate separators
        if (separator) {
            const separatorRegex = new RegExp(`\\${separator}+`, 'g');
            slug = slug.replace(separatorRegex, separator);
        }

        // Trim leading/trailing separators
        if (separator) {
            slug = slug.replace(new RegExp(`^\\${separator}+|\\${separator}+$`, 'g'), '');
        }

        // Trim to max length
        if (maxLength && slug.length > maxLength) {
            slug = slug.substring(0, maxLength);
            // Trim at separator to avoid partial words
            if (separator) {
                const lastSeparator = slug.lastIndexOf(separator);
                if (lastSeparator > 0) {
                    slug = slug.substring(0, lastSeparator);
                }
            }
        }

        return slug;
    }

    removeAccents(text) {
        return text.replace(/[àáâãäåèéêëìíîïòóôõöùúûüñçßæœ]/g, char => 
            this.accentedMap[char] || char
        );
    }

    validateSlug(slug) {
        // Check if slug is empty
        if (!slug) {
            return { valid: false, message: 'Slug cannot be empty' };
        }

        // Check for invalid characters
        if (/[^a-zA-Z0-9-_]/.test(slug)) {
            return { valid: false, message: 'Slug contains invalid characters' };
        }

        // Check if starts or ends with separator
        if (/^[-_]|[-_]$/.test(slug)) {
            return { valid: false, message: 'Slug should not start or end with separator' };
        }

        // Check for consecutive separators
        if (/[-_]{2,}/.test(slug)) {
            return { valid: false, message: 'Slug contains consecutive separators' };
        }

        return { valid: true, message: 'Slug is valid' };
    }
}
