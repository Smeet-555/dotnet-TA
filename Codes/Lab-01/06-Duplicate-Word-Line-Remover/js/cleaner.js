// Text cleaning logic for CleanText

window.TextCleaner = class TextCleaner {
    constructor() {
        this.punctuation = /[.,!?;:'"(){}\[\]<>]/g;
    }

    removeDuplicateWords(text, options = {}) {
        const {
            caseSensitive = false,
            preserveFirst = true,
            preserveOrder = true,
            ignorePunctuation = false
        } = options;

        if (!text) return { result: '', stats: this.getEmptyStats() };

        let words = text.split(/\s+/);
        const originalCount = words.length;

        if (ignorePunctuation) {
            words = words.map(word => word.replace(this.punctuation, ''));
        }

        const seen = new Set();
        const result = [];

        for (const word of words) {
            const key = caseSensitive ? word : word.toLowerCase();
            
            if (preserveFirst) {
                if (!seen.has(key)) {
                    seen.add(key);
                    result.push(word);
                }
            } else {
                if (!seen.has(key)) {
                    seen.add(key);
                }
                result.push(word);
            }
        }

        const finalText = result.join(' ');
        const finalCount = result.length;
        const duplicatesRemoved = originalCount - finalCount;
        const reduction = originalCount > 0 ? ((duplicatesRemoved / originalCount) * 100).toFixed(1) : 0;

        return {
            result: finalText,
            stats: {
                originalCount,
                finalCount,
                duplicatesRemoved,
                reduction
            }
        };
    }

    removeDuplicateLines(text, options = {}) {
        const {
            caseSensitive = false,
            trimWhitespace = true,
            preserveFirst = true,
            ignoreEmpty = true
        } = options;

        if (!text) return { result: '', stats: this.getEmptyStats() };

        let lines = text.split('\n');
        const originalCount = lines.length;

        if (trimWhitespace) {
            lines = lines.map(line => line.trim());
        }

        if (ignoreEmpty) {
            lines = lines.filter(line => line.length > 0);
        }

        const seen = new Set();
        const result = [];

        for (const line of lines) {
            const key = caseSensitive ? line : line.toLowerCase();
            
            if (preserveFirst) {
                if (!seen.has(key)) {
                    seen.add(key);
                    result.push(line);
                }
            } else {
                if (!seen.has(key)) {
                    seen.add(key);
                }
                result.push(line);
            }
        }

        const finalText = result.join('\n');
        const finalCount = result.length;
        const duplicatesRemoved = originalCount - finalCount;
        const reduction = originalCount > 0 ? ((duplicatesRemoved / originalCount) * 100).toFixed(1) : 0;

        return {
            result: finalText,
            stats: {
                originalCount,
                finalCount,
                duplicatesRemoved,
                reduction
            }
        };
    }

    removeExtraSpaces(text) {
        if (!text) return '';
        return text.replace(/\s+/g, ' ').trim();
    }

    removeBlankLines(text) {
        if (!text) return '';
        return text.split('\n')
            .filter(line => line.trim().length > 0)
            .join('\n');
    }

    trimLines(text) {
        if (!text) return '';
        return text.split('\n')
            .map(line => line.trim())
            .join('\n');
    }

    sortLines(text) {
        if (!text) return '';
        return text.split('\n')
            .sort((a, b) => a.localeCompare(b))
            .join('\n');
    }

    reverseLines(text) {
        if (!text) return '';
        return text.split('\n')
            .reverse()
            .join('\n');
    }

    toUppercase(text) {
        if (!text) return '';
        return text.toUpperCase();
    }

    toLowercase(text) {
        if (!text) return '';
        return text.toLowerCase();
    }

    toTitleCase(text) {
        if (!text) return '';
        return text
            .toLowerCase()
            .split(' ')
            .map(word => word.charAt(0).toUpperCase() + word.slice(1))
            .join(' ');
    }

    getEmptyStats() {
        return {
            originalCount: 0,
            finalCount: 0,
            duplicatesRemoved: 0,
            reduction: 0
        };
    }
}
