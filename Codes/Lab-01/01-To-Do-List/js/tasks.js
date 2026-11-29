// Task management logic for TaskFlow

window.TaskManager = class TaskManager {
    constructor() {
        this.tasks = window.TaskFlowStorage.loadTasks();
        this.listeners = [];
    }

    getTasks() {
        return this.tasks;
    }

    getTaskById(id) {
        return this.tasks.find(task => task.id === id);
    }

    addTask(taskData) {
        const task = {
            id: window.TaskFlowUtils.generateId(),
            title: taskData.title,
            description: taskData.description || '',
            priority: taskData.priority || 'medium',
            category: taskData.category || 'other',
            dueDate: taskData.dueDate || null,
            completed: false,
            createdAt: new Date().toISOString()
        };
        this.tasks.unshift(task);
        this.save();
        this.notifyListeners();
        return task;
    }

    updateTask(id, updates) {
        const index = this.tasks.findIndex(task => task.id === id);
        if (index !== -1) {
            this.tasks[index] = { ...this.tasks[index], ...updates };
            this.save();
            this.notifyListeners();
            return this.tasks[index];
        }
        return null;
    }

    deleteTask(id) {
        const index = this.tasks.findIndex(task => task.id === id);
        if (index !== -1) {
            this.tasks.splice(index, 1);
            this.save();
            this.notifyListeners();
            return true;
        }
        return false;
    }

    toggleComplete(id) {
        const task = this.getTaskById(id);
        if (task) {
            task.completed = !task.completed;
            task.completedAt = task.completed ? new Date().toISOString() : null;
            this.save();
            this.notifyListeners();
            return task;
        }
        return null;
    }

    getFilteredTasks(filters = {}) {
        let filtered = [...this.tasks];

        if (filters.search) {
            const search = filters.search.toLowerCase();
            filtered = filtered.filter(task =>
                task.title.toLowerCase().includes(search) ||
                task.description.toLowerCase().includes(search)
            );
        }

        if (filters.status && filters.status !== 'all') {
            filtered = filtered.filter(task =>
                filters.status === 'completed' ? task.completed : !task.completed
            );
        }

        if (filters.priority && filters.priority !== 'all') {
            filtered = filtered.filter(task => task.priority === filters.priority);
        }

        if (filters.category && filters.category !== 'all') {
            filtered = filtered.filter(task => task.category === filters.category);
        }

        if (filters.view === 'my-day') {
            filtered = filtered.filter(task => window.TaskFlowUtils.isToday(task.dueDate) && !task.completed);
        }

        if (filters.view === 'upcoming') {
            filtered = filtered.filter(task => window.TaskFlowUtils.isUpcoming(task.dueDate) && !task.completed);
        }

        if (filters.view === 'completed') {
            filtered = filtered.filter(task => task.completed);
        }

        // Sort
        if (filters.sortBy) {
            filtered.sort((a, b) => {
                switch (filters.sortBy) {
                    case 'dueDate':
                        if (!a.dueDate) return 1;
                        if (!b.dueDate) return -1;
                        return new Date(a.dueDate) - new Date(b.dueDate);
                    case 'priority':
                        const priorityOrder = { urgent: 0, high: 1, medium: 2, low: 3 };
                        return priorityOrder[a.priority] - priorityOrder[b.priority];
                    case 'createdAt':
                        return new Date(b.createdAt) - new Date(a.createdAt);
                    default:
                        return 0;
                }
            });
        }

        return filtered;
    }

    getStats() {
        const total = this.tasks.length;
        const completed = this.tasks.filter(t => t.completed).length;
        const pending = total - completed;
        const overdue = this.tasks.filter(t => !t.completed && window.TaskFlowUtils.isOverdue(t.dueDate)).length;
        const percentage = total > 0 ? Math.round((completed / total) * 100) : 0;

        return { total, completed, pending, overdue, percentage };
    }

    getCategories() {
        const categories = {};
        this.tasks.forEach(task => {
            if (!categories[task.category]) {
                categories[task.category] = { total: 0, completed: 0 };
            }
            categories[task.category].total++;
            if (task.completed) {
                categories[task.category].completed++;
            }
        });
        return categories;
    }

    save() {
        window.TaskFlowStorage.saveTasks(this.tasks);
    }

    subscribe(listener) {
        this.listeners.push(listener);
        return () => {
            this.listeners = this.listeners.filter(l => l !== listener);
        };
    }

    notifyListeners() {
        this.listeners.forEach(listener => listener(this.tasks));
    }

    importTasks(tasks) {
        this.tasks = tasks;
        this.save();
        this.notifyListeners();
    }
};

window.renderTaskCard = function(task, onDelete, onEdit, onToggle) {
    const card = document.createElement('div');
    card.className = `task-card ${task.completed ? 'completed' : ''}`;
    card.dataset.taskId = task.id;

    const overdueClass = !task.completed && window.TaskFlowUtils.isOverdue(task.dueDate) ? 'overdue' : '';

    card.innerHTML = `
        <div class="task-header">
            <button class="task-checkbox ${task.completed ? 'checked' : ''}" data-action="toggle">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3">
                    <polyline points="20 6 9 17 4 12"/>
                </svg>
            </button>
            <div class="task-content">
                <h3 class="task-title">${window.TaskFlowUtils.escapeHtml(task.title)}</h3>
                ${task.description ? `<p class="task-description">${window.TaskFlowUtils.escapeHtml(task.description)}</p>` : ''}
                <div class="task-meta">
                    <span class="task-priority ${task.priority}">${task.priority}</span>
                    <span class="task-category">${task.category}</span>
                    ${task.dueDate ? `
                        <span class="task-due-date ${overdueClass}">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                <rect x="3" y="4" width="18" height="18" rx="2" ry="2"/>
                                <line x1="16" y1="2" x2="16" y2="6"/>
                                <line x1="8" y1="2" x2="8" y2="6"/>
                                <line x1="3" y1="10" x2="21" y2="10"/>
                            </svg>
                            ${window.TaskFlowUtils.formatDate(task.dueDate)}
                        </span>
                    ` : ''}
                </div>
            </div>
            <div class="task-actions">
                <button class="task-action-btn" data-action="edit" title="Edit">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                        <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"/>
                        <path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"/>
                    </svg>
                </button>
                <button class="task-action-btn delete" data-action="delete" title="Delete">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                        <polyline points="3 6 5 6 21 6"/>
                        <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"/>
                    </svg>
                </button>
            </div>
        </div>
    `;

    card.addEventListener('click', (e) => {
        const action = e.target.closest('[data-action]')?.dataset.action;
        if (action === 'toggle') {
            onToggle(task.id);
        } else if (action === 'edit') {
            onEdit(task);
        } else if (action === 'delete') {
            onDelete(task.id);
        }
    });

    return card;
};

window.renderEmptyState = function(message, icon = 'tasks') {
    const emptyState = document.createElement('div');
    emptyState.className = 'empty-state';

    const icons = {
        tasks: `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
            <path d="M9 11l3 3L22 4"/>
            <path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11"/>
        </svg>`,
        calendar: `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
            <rect x="3" y="4" width="18" height="18" rx="2" ry="2"/>
            <line x1="16" y1="2" x2="16" y2="6"/>
            <line x1="8" y1="2" x2="8" y2="6"/>
            <line x1="3" y1="10" x2="21" y2="10"/>
        </svg>`,
        category: `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
            <path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"/>
            <path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"/>
        </svg>`
    };

    emptyState.innerHTML = `
        ${icons[icon] || icons.tasks}
        <h3>No tasks found</h3>
        <p>${message}</p>
    `;

    return emptyState;
};
