// Main application logic for TaskFlow

class TaskFlowApp {
    constructor() {
        this.taskManager = new window.TaskManager();
        this.currentView = 'dashboard';
        this.currentViewMode = 'list';
        this.deleteTaskId = null;
        this.editingTask = null;

        this.init();
    }

    init() {
        this.setupTheme();
        this.setupEventListeners();
        this.updateCurrentDate();
        this.render();
        this.taskManager.subscribe(() => this.render());
    }

    setupTheme() {
        const theme = window.TaskFlowStorage.loadTheme();
        document.documentElement.setAttribute('data-theme', theme);
    }

    toggleTheme() {
        const current = document.documentElement.getAttribute('data-theme');
        const newTheme = current === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', newTheme);
        window.TaskFlowStorage.saveTheme(newTheme);
    }

    updateCurrentDate() {
        const dateEl = document.getElementById('currentDate');
        const now = new Date();
        dateEl.textContent = now.toLocaleDateString('en-US', {
            weekday: 'long',
            year: 'numeric',
            month: 'long',
            day: 'numeric'
        });
    }

    setupEventListeners() {
        // Theme toggle
        document.getElementById('themeToggle').addEventListener('click', () => this.toggleTheme());

        // Navigation
        document.querySelectorAll('.nav-item').forEach(item => {
            item.addEventListener('click', () => {
                const view = item.dataset.view;
                this.switchView(view);
            });
        });

        // Add task button
        document.getElementById('addTaskBtn').addEventListener('click', () => this.openTaskModal());

        // Search
        document.getElementById('searchInput').addEventListener('input', window.TaskFlowUtils.debounce((e) => {
            this.render();
        }, 300));

        // Task modal
        document.getElementById('modalClose').addEventListener('click', () => this.closeTaskModal());
        document.getElementById('modalCancel').addEventListener('click', () => this.closeTaskModal());
        document.getElementById('taskForm').addEventListener('submit', (e) => this.handleTaskSubmit(e));

        // Confirm modal
        document.getElementById('confirmModalClose').addEventListener('click', () => this.closeConfirmModal());
        document.getElementById('confirmCancel').addEventListener('click', () => this.closeConfirmModal());
        document.getElementById('confirmDelete').addEventListener('click', () => this.confirmDelete());

        // View mode toggle
        document.querySelectorAll('.view-btn').forEach(btn => {
            btn.addEventListener('click', () => {
                const mode = btn.dataset.viewMode;
                this.switchViewMode(mode);
            });
        });

        // Filters
        document.getElementById('statusFilter').addEventListener('change', () => this.render());
        document.getElementById('priorityFilter').addEventListener('change', () => this.render());
        document.getElementById('categoryFilter').addEventListener('change', () => this.render());

        // Close modals on backdrop click
        document.querySelectorAll('.modal').forEach(modal => {
            modal.addEventListener('click', (e) => {
                if (e.target === modal) {
                    modal.classList.remove('active');
                }
            });
        });
    }

    switchView(view) {
        this.currentView = view;

        // Update nav
        document.querySelectorAll('.nav-item').forEach(item => {
            item.classList.toggle('active', item.dataset.view === view);
        });

        // Update views
        document.querySelectorAll('.view').forEach(v => {
            v.classList.remove('active');
        });
        document.getElementById(`${view}-view`).classList.add('active');

        // Update page title
        const titles = {
            'dashboard': 'Dashboard',
            'all-tasks': 'All Tasks',
            'my-day': 'My Day',
            'upcoming': 'Upcoming',
            'completed': 'Completed',
            'categories': 'Categories'
        };
        document.getElementById('pageTitle').textContent = titles[view] || 'Dashboard';

        this.render();
    }

    switchViewMode(mode) {
        this.currentViewMode = mode;
        document.querySelectorAll('.view-btn').forEach(btn => {
            btn.classList.toggle('active', btn.dataset.viewMode === mode);
        });
        this.render();
    }

    render() {
        this.renderStats();
        this.renderTasks();
        this.renderCategories();
        this.updateCategoryFilter();
    }

    renderStats() {
        const stats = this.taskManager.getStats();

        // Animate stats
        this.animateNumber('totalTasks', stats.total);
        this.animateNumber('completedTasks', stats.completed);
        this.animateNumber('pendingTasks', stats.pending);
        this.animateNumber('overdueTasks', stats.overdue);

        // Progress
        document.getElementById('completionPercentage').textContent = `${stats.percentage}%`;
        document.getElementById('progressFill').style.width = `${stats.percentage}%`;
    }

    animateNumber(elementId, target) {
        const element = document.getElementById(elementId);
        const current = parseInt(element.textContent) || 0;
        const diff = target - current;
        const duration = 500;
        const steps = 20;
        const stepValue = diff / steps;
        let step = 0;

        const timer = setInterval(() => {
            step++;
            element.textContent = Math.round(current + stepValue * step);
            if (step >= steps) {
                element.textContent = target;
                clearInterval(timer);
            }
        }, duration / steps);
    }

    renderTasks() {
        const search = document.getElementById('searchInput').value;
        const status = document.getElementById('statusFilter').value;
        const priority = document.getElementById('priorityFilter').value;
        const category = document.getElementById('categoryFilter').value;

        const filters = {
            search,
            status,
            priority,
            category,
            view: this.currentView,
            sortBy: 'dueDate'
        };

        const tasks = this.taskManager.getFilteredTasks(filters);

        // Render based on current view
        if (this.currentView === 'dashboard') {
            this.renderTaskList('upcomingTasksList', tasks.slice(0, 5), 'upcoming');
        } else if (this.currentView === 'all-tasks') {
            if (this.currentViewMode === 'kanban') {
                this.renderKanban(tasks);
            } else {
                this.renderTaskList('allTasksList', tasks);
            }
        } else if (this.currentView === 'my-day') {
            this.renderTaskList('myDayTasksList', tasks);
        } else if (this.currentView === 'upcoming') {
            this.renderTaskList('upcomingViewList', tasks);
        } else if (this.currentView === 'completed') {
            this.renderTaskList('completedViewList', tasks);
        }
    }

    renderTaskList(containerId, tasks, emptyIcon = 'tasks') {
        const container = document.getElementById(containerId);
        container.innerHTML = '';

        if (tasks.length === 0) {
            const messages = {
                'dashboard': 'No upcoming tasks',
                'all-tasks': 'No tasks found',
                'my-day': 'No tasks for today',
                'upcoming': 'No upcoming tasks',
                'completed': 'No completed tasks'
            };
            container.appendChild(window.renderEmptyState(messages[this.currentView] || 'No tasks found', emptyIcon));
            return;
        }

        tasks.forEach(task => {
            const card = window.renderTaskCard(
                task,
                (id) => this.handleDelete(id),
                (task) => this.openTaskModal(task),
                (id) => this.handleToggle(id)
            );
            container.appendChild(card);
        });
    }

    renderKanban(tasks) {
        const container = document.getElementById('allTasksList');
        container.innerHTML = '';

        const columns = [
            { id: 'pending', title: 'Pending', tasks: tasks.filter(t => !t.completed) },
            { id: 'completed', title: 'Completed', tasks: tasks.filter(t => t.completed) }
        ];

        const board = document.createElement('div');
        board.className = 'kanban-board';

        columns.forEach(column => {
            const col = document.createElement('div');
            col.className = 'kanban-column';
            col.innerHTML = `
                <div class="kanban-header">
                    <h3>${column.title}</h3>
                    <span class="kanban-count">${column.tasks.length}</span>
                </div>
            `;

            if (column.tasks.length === 0) {
                col.innerHTML += `<div class="empty-state"><p>No tasks</p></div>`;
            } else {
                column.tasks.forEach(task => {
                    const card = window.renderTaskCard(
                        task,
                        (id) => this.handleDelete(id),
                        (task) => this.openTaskModal(task),
                        (id) => this.handleToggle(id)
                    );
                    col.appendChild(card);
                });
            }

            board.appendChild(col);
        });

        container.appendChild(board);
    }

    renderCategories() {
        const container = document.getElementById('categoriesGrid');
        if (!container) return;

        container.innerHTML = '';

        const categories = this.taskManager.getCategories();
        const categoryIcons = {
            work: '💼',
            personal: '👤',
            shopping: '🛒',
            health: '❤️',
            other: '📌'
        };

        const categoryColors = {
            work: '#6366f1',
            personal: '#8b5cf6',
            shopping: '#f59e0b',
            health: '#10b981',
            other: '#64748b'
        };

        Object.entries(categories).forEach(([name, stats]) => {
            const card = document.createElement('div');
            card.className = 'category-card';
            card.innerHTML = `
                <div class="category-header">
                    <div class="category-icon" style="background: ${categoryColors[name]}20; color: ${categoryColors[name]}">
                        ${categoryIcons[name] || '📌'}
                    </div>
                    <span class="category-name">${name.charAt(0).toUpperCase() + name.slice(1)}</span>
                </div>
                <div class="category-stats">
                    <span>${stats.total} tasks</span>
                    <span>${stats.completed} completed</span>
                </div>
            `;
            card.addEventListener('click', () => {
                document.getElementById('categoryFilter').value = name;
                this.switchView('all-tasks');
            });
            container.appendChild(card);
        });

        if (Object.keys(categories).length === 0) {
            container.appendChild(window.renderEmptyState('No categories yet', 'category'));
        }
    }

    updateCategoryFilter() {
        const select = document.getElementById('categoryFilter');
        const categories = this.taskManager.getCategories();
        const currentValue = select.value;

        select.innerHTML = '<option value="all">All Categories</option>';
        Object.keys(categories).forEach(name => {
            const option = document.createElement('option');
            option.value = name;
            option.textContent = name.charAt(0).toUpperCase() + name.slice(1);
            select.appendChild(option);
        });

        if (categories[currentValue]) {
            select.value = currentValue;
        }
    }

    openTaskModal(task = null) {
        this.editingTask = task;
        const modal = document.getElementById('taskModal');
        const form = document.getElementById('taskForm');
        const title = document.getElementById('modalTitle');

        if (task) {
            title.textContent = 'Edit Task';
            document.getElementById('taskId').value = task.id;
            document.getElementById('taskTitle').value = task.title;
            document.getElementById('taskDescription').value = task.description || '';
            document.getElementById('taskPriority').value = task.priority;
            document.getElementById('taskCategory').value = task.category;
            document.getElementById('taskDueDate').value = task.dueDate || '';
        } else {
            title.textContent = 'Add New Task';
            form.reset();
            document.getElementById('taskId').value = '';
        }

        modal.classList.add('active');
        document.getElementById('taskTitle').focus();
    }

    closeTaskModal() {
        document.getElementById('taskModal').classList.remove('active');
        this.editingTask = null;
    }

    handleTaskSubmit(e) {
        e.preventDefault();

        const taskData = {
            title: document.getElementById('taskTitle').value.trim(),
            description: document.getElementById('taskDescription').value.trim(),
            priority: document.getElementById('taskPriority').value,
            category: document.getElementById('taskCategory').value,
            dueDate: document.getElementById('taskDueDate').value || null
        };

        if (this.editingTask) {
            this.taskManager.updateTask(this.editingTask.id, taskData);
            this.showToast('Task updated successfully', 'success');
        } else {
            this.taskManager.addTask(taskData);
            this.showToast('Task added successfully', 'success');
        }

        this.closeTaskModal();
    }

    handleDelete(id) {
        this.deleteTaskId = id;
        document.getElementById('confirmModal').classList.add('active');
    }

    closeConfirmModal() {
        document.getElementById('confirmModal').classList.remove('active');
        this.deleteTaskId = null;
    }

    confirmDelete() {
        if (this.deleteTaskId) {
            this.taskManager.deleteTask(this.deleteTaskId);
            this.showToast('Task deleted successfully', 'success');
        }
        this.closeConfirmModal();
    }

    handleToggle(id) {
        this.taskManager.toggleComplete(id);
        const task = this.taskManager.getTaskById(id);
        if (task?.completed) {
            this.showToast('Task completed!', 'success');
        }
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
    new TaskFlowApp();
});
