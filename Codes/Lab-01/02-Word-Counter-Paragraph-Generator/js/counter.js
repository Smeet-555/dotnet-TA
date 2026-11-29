// Word counter functionality for TextLab

window.WordCounter = class WordCounter {
    constructor() {
        this.text = '';
        this.stats = {};
    }

    analyze(text) {
        this.text = text;
        this.stats = {
            words: this.countWords(text),
            characters: text.length,
            noSpaces: this.countNoSpaces(text),
            sentences: this.countSentences(text),
            paragraphs: this.countParagraphs(text),
            lines: this.countLines(text),
            readingTime: this.calculateReadingTime(text),
            speakingTime: this.calculateSpeakingTime(text),
            avgWordLength: this.calculateAvgWordLength(text),
            keywords: this.extractKeywords(text)
        };
        return this.stats;
    }

    countWords(text) {
        if (!text.trim()) return 0;
        const words = text.trim().split(/\s+/).filter(word => word.length > 0);
        return words.length;
    }

    countNoSpaces(text) {
        return text.replace(/\s/g, '').length;
    }

    countSentences(text) {
        if (!text.trim()) return 0;
        const sentences = text.split(/[.!?]+/).filter(s => s.trim().length > 0);
        return sentences.length;
    }

    countParagraphs(text) {
        if (!text.trim()) return 0;
        const paragraphs = text.split(/\n\n+/).filter(p => p.trim().length > 0);
        return paragraphs.length;
    }

    countLines(text) {
        if (!text) return 0;
        return text.split('\n').length;
    }

    calculateReadingTime(text) {
        const wordsPerMinute = 200;
        const words = this.countWords(text);
        const minutes = Math.ceil(words / wordsPerMinute);
        return minutes;
    }

    calculateSpeakingTime(text) {
        const wordsPerMinute = 150;
        const words = this.countWords(text);
        const minutes = Math.ceil(words / wordsPerMinute);
        return minutes;
    }

    calculateAvgWordLength(text) {
        const words = text.trim().split(/\s+/).filter(word => word.length > 0);
        if (words.length === 0) return 0;
        const totalLength = words.reduce((sum, word) => sum + word.length, 0);
        return (totalLength / words.length).toFixed(1);
    }

    extractKeywords(text) {
        const words = text.toLowerCase()
            .replace(/[^\w\s]/g, '')
            .split(/\s+/)
            .filter(word => word.length > 3);

        const frequency = {};
        words.forEach(word => {
            frequency[word] = (frequency[word] || 0) + 1;
        });

        const sorted = Object.entries(frequency)
            .sort((a, b) => b[1] - a[1])
            .slice(0, 10);

        const maxCount = sorted.length > 0 ? sorted[0][1] : 1;

        return sorted.map(([word, count]) => ({
            word,
            count,
            percentage: (count / maxCount) * 100
        }));
    }
}
