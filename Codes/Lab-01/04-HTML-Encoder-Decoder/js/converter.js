// HTML encoding/decoding logic for CodeConvert

window.HTMLConverter = class HTMLConverter {
    constructor() {
        this.htmlEntities = {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#39;',
            '©': '&copy;',
            '®': '&reg;',
            '™': '&trade;',
            '€': '&euro;',
            '£': '&pound;',
            '¥': '&yen;',
            '¢': '&cent;',
            '§': '&sect;',
            '¶': '&para;',
            '•': '&bull;',
            '…': '&hellip;',
            '—': '&mdash;',
            '–': '&ndash;',
            ' ': '&nbsp;',
            '¡': '&iexcl;',
            '¿': '&iquest;',
            '«': '&laquo;',
            '»': '&raquo;',
            '°': '&deg;',
            '±': '&plusmn;',
            '×': '&times;',
            '÷': '&divide;',
            '²': '&sup2;',
            '³': '&sup3;',
            '¹': '&sup1;',
            '¼': '&frac14;',
            '½': '&frac12;',
            '¾': '&frac34;',
            '√': '&radic;',
            '∞': '&infin;',
            '≈': '&asymp;',
            '≠': '&ne;',
            '≤': '&le;',
            '≥': '&ge;',
            'α': '&alpha;',
            'β': '&beta;',
            'γ': '&gamma;',
            'δ': '&delta;',
            'π': '&pi;',
            'Σ': '&Sigma;',
            'Ω': '&Omega;'
        };
    }

    encode(text, preserveNewlines = true) {
        if (!text) return '';

        let encoded = text;

        // First, encode the basic HTML entities to prevent double encoding
        encoded = encoded.replace(/&/g, '&amp;');
        encoded = encoded.replace(/</g, '&lt;');
        encoded = encoded.replace(/>/g, '&gt;');
        encoded = encoded.replace(/"/g, '&quot;');
        encoded = encoded.replace(/'/g, '&#39;');

        // Preserve newlines if requested
        if (preserveNewlines) {
            encoded = encoded.replace(/\n/g, '&#10;');
        }

        return encoded;
    }

    decode(text, preserveNewlines = true) {
        if (!text) return '';

        let decoded = text;

        // Restore newlines if they were preserved
        if (preserveNewlines) {
            decoded = decoded.replace(/&#10;/g, '\n');
            decoded = decoded.replace(/&#x0A;/gi, '\n');
        }

        // Decode common HTML entities
        decoded = decoded.replace(/&lt;/g, '<');
        decoded = decoded.replace(/&gt;/g, '>');
        decoded = decoded.replace(/&quot;/g, '"');
        decoded = decoded.replace(/&#39;/g, "'");
        decoded = decoded.replace(/&apos;/g, "'");
        decoded = decoded.replace(/&amp;/g, '&');

        // Decode numeric entities (decimal)
        decoded = decoded.replace(/&#(\d+);/g, (match, dec) => {
            return String.fromCharCode(parseInt(dec, 10));
        });

        // Decode numeric entities (hexadecimal)
        decoded = decoded.replace(/&#x([0-9a-fA-F]+);/g, (match, hex) => {
            return String.fromCharCode(parseInt(hex, 16));
        });

        // Decode named entities
        for (const [char, entity] of Object.entries(this.htmlEntities)) {
            if (entity !== '&amp;' && entity !== '&lt;' && entity !== '&gt;' && 
                entity !== '&quot;' && entity !== '&#39;') {
                const regex = new RegExp(this.escapeRegex(entity), 'g');
                decoded = decoded.replace(regex, char);
            }
        }

        return decoded;
    }

    escapeRegex(string) {
        return string.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
    }

    isValidHTML(text) {
        // Basic validation - check if text looks like it has HTML entities
        return /&[a-zA-Z]+;|&#\d+;|&#x[0-9a-fA-F]+;/.test(text);
    }
}
