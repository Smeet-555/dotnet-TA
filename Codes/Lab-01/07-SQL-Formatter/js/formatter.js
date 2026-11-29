// SQL formatting logic for QueryCraft

window.SQLFormatter = class SQLFormatter {
    constructor() {
        this.keywords = new Set([
            'SELECT', 'FROM', 'WHERE', 'JOIN', 'LEFT', 'RIGHT', 'INNER', 'OUTER', 'FULL',
            'ON', 'AND', 'OR', 'NOT', 'IN', 'LIKE', 'BETWEEN', 'IS', 'NULL',
            'ORDER', 'BY', 'GROUP', 'HAVING', 'LIMIT', 'OFFSET', 'ASC', 'DESC',
            'INSERT', 'INTO', 'VALUES', 'UPDATE', 'SET', 'DELETE',
            'CREATE', 'TABLE', 'DROP', 'ALTER', 'ADD', 'COLUMN',
            'UNION', 'ALL', 'DISTINCT', 'AS', 'WITH', 'CASE', 'WHEN', 'THEN', 'ELSE', 'END',
            'EXISTS', 'NOT EXISTS', 'ANY', 'ALL', 'SOME'
        ]);
    }

    format(sql, options = {}) {
        const {
            keywordCase = 'uppercase',
            indentation = 4,
            lineWidth = 80,
            compactMode = false
        } = options;

        if (!sql || !sql.trim()) return '';

        // Normalize whitespace
        let formatted = sql.trim().replace(/\s+/g, ' ');

        // Add newlines before major keywords
        formatted = this.addNewlines(formatted);

        // Handle parentheses
        formatted = this.formatParentheses(formatted);

        // Apply indentation
        if (!compactMode) {
            formatted = this.applyIndentation(formatted, indentation);
        }

        // Format keywords
        formatted = this.formatKeywords(formatted, keywordCase);

        // Clean up multiple newlines
        formatted = formatted.replace(/\n{3,}/g, '\n\n');

        return formatted.trim();
    }

    addNewlines(sql) {
        // Add newlines before major keywords
        const majorKeywords = ['SELECT', 'FROM', 'WHERE', 'JOIN', 'LEFT', 'RIGHT', 'INNER', 'OUTER', 'FULL',
                              'ON', 'AND', 'OR', 'GROUP', 'ORDER', 'HAVING', 'LIMIT', 'UNION',
                              'INSERT', 'INTO', 'VALUES', 'UPDATE', 'SET', 'DELETE', 'CREATE', 'TABLE',
                              'DROP', 'ALTER', 'WITH', 'CASE', 'WHEN', 'THEN', 'ELSE', 'END'];
        
        let result = sql;
        majorKeywords.forEach(keyword => {
            const regex = new RegExp(`\\s${keyword}\\s`, 'gi');
            result = result.replace(regex, `\n${keyword} `);
        });

        return result;
    }

    formatParentheses(sql) {
        let result = sql;
        let depth = 0;
        let formatted = '';

        for (let i = 0; i < result.length; i++) {
            const char = result[i];
            
            if (char === '(') {
                depth++;
                formatted += '(\n';
            } else if (char === ')') {
                depth--;
                formatted += '\n)';
            } else {
                formatted += char;
            }
        }

        return formatted;
    }

    applyIndentation(sql, spaces) {
        const lines = sql.split('\n');
        const indent = ' '.repeat(spaces);
        let depth = 0;
        const formatted = lines.map(line => {
            const trimmed = line.trim();
            if (!trimmed) return '';

            // Adjust depth based on keywords
            if (trimmed.match(/^(SELECT|FROM|WHERE|JOIN|LEFT|RIGHT|INNER|OUTER|FULL|GROUP|ORDER|HAVING|LIMIT|UNION|INSERT|INTO|VALUES|UPDATE|SET|DELETE|CREATE|TABLE|DROP|ALTER|WITH|CASE)$/i)) {
                return indent.repeat(depth) + trimmed;
            }

            if (trimmed === ')') {
                depth = Math.max(0, depth - 1);
                return indent.repeat(depth) + trimmed;
            }

            if (trimmed === '(') {
                const result = indent.repeat(depth) + trimmed;
                depth++;
                return result;
            }

            if (trimmed.match(/^(AND|OR)$/i)) {
                return indent.repeat(depth) + trimmed;
            }

            return indent.repeat(depth + 1) + trimmed;
        });

        return formatted.join('\n');
    }

    formatKeywords(sql, keywordCase) {
        let result = sql;
        
        this.keywords.forEach(keyword => {
            const regex = new RegExp(`\\b${keyword}\\b`, 'gi');
            result = result.replace(regex, (match) => {
                switch (keywordCase) {
                    case 'uppercase':
                        return match.toUpperCase();
                    case 'lowercase':
                        return match.toLowerCase();
                    case 'capitalize':
                        return match.charAt(0).toUpperCase() + match.slice(1).toLowerCase();
                    default:
                        return match;
                }
            });
        });

        return result;
    }

    getSampleQueries() {
        return {
            select: `SELECT id, name, email FROM users WHERE status = 'active' ORDER BY created_at DESC LIMIT 10`,
            join: `SELECT u.name, o.order_id, o.total FROM users u LEFT JOIN orders o ON u.id = o.user_id WHERE o.status = 'completed'`,
            aggregate: `SELECT department, COUNT(*) as employee_count, AVG(salary) as avg_salary FROM employees GROUP BY department HAVING COUNT(*) > 5 ORDER BY avg_salary DESC`,
            subquery: `SELECT name, salary FROM employees WHERE salary > (SELECT AVG(salary) FROM employees) AND department IN (SELECT department FROM departments WHERE budget > 100000)`
        };
    }
}
