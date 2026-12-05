const API_URL = '/api'; // Наш сервер
let currentUser = null; // Здесь будем хранить данные вошедшего пользователя

// --- АВТОРИЗАЦИЯ ---

async function register() {
    const name = document.getElementById('reg-name').value;
    const email = document.getElementById('reg-email').value;
    const passwordHash = document.getElementById('reg-password').value;

    const response = await fetch(`${API_URL}/Users/register`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ name, email, passwordHash })
    });

    if (response.ok) {
        alert('Регистрация успешна! Теперь войдите.');
    } else {
        alert('Ошибка: ' + await response.text());
    }
}

async function login() {
    const email = document.getElementById('login-email').value;
    const passwordHash = document.getElementById('login-password').value;

    const response = await fetch(`${API_URL}/Users/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, passwordHash })
    });

    if (response.ok) {
        currentUser = await response.json();
        document.getElementById('auth-screen').classList.add('hidden');
        document.getElementById('app-screen').classList.remove('hidden');
        document.getElementById('user-name-display').innerText = 'Привет, ' + currentUser.name;
        loadTasks();
    } else {
        alert('Неверный email или пароль');
    }
}

function logout() {
    currentUser = null;
    document.getElementById('auth-screen').classList.remove('hidden');
    document.getElementById('app-screen').classList.add('hidden');
}

// --- ЗАДАЧИ ---

async function createTask() {
    const title = document.getElementById('task-title').value;
    const description = document.getElementById('task-desc').value;
    const priority = document.getElementById('task-priority').value;

    // Пока мы не сделали полноценную авторизацию с токенами, 
    // сервер будет привязывать задачи к UserId = 1. 
    // Для теста залогиньтесь под первым созданным пользователем.

    const response = await fetch(`${API_URL}/Tasks`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ title, description, priority, status: 'new' })
    });

    if (response.ok) {
        document.getElementById('task-title').value = '';
        document.getElementById('task-desc').value = '';
        loadTasks();
    } else {
        alert('Ошибка при создании задачи');
    }
}

async function loadTasks() {
    const response = await fetch(`${API_URL}/Tasks`);
    const tasks = await response.json();

    const container = document.getElementById('tasks-container');
    container.innerHTML = '';

    tasks.forEach(task => {
        const div = document.createElement('div');
        div.className = `task-item ${task.priority}`;
        div.innerHTML = `
            <div class="task-info">
                <h3>${task.title}</h3>
                <p>${task.description || 'Без описания'} | Статус: ${task.status}</p>
            </div>
            <button class="timer-btn" onclick="toggleTimer(${task.taskId}, this)">
                ▶ Старт
            </button>
        `;
        container.appendChild(div);
    });
}

// --- ТАЙМЕР ---

let activeSessions = {}; // Храним ID активных сессий

async function toggleTimer(taskId, button) {
    if (!activeSessions[taskId]) {
        // Запускаем таймер
        const response = await fetch(`${API_URL}/TimeSessions/start/${taskId}`, { method: 'POST' });
        if (response.ok) {
            const data = await response.json();
            activeSessions[taskId] = data.sessionId;
            button.innerText = '⏹ Стоп';
            button.classList.add('running');
        }
    } else {
        // Останавливаем таймер
        const sessionId = activeSessions[taskId];
        const response = await fetch(`${API_URL}/TimeSessions/stop/${sessionId}`, { method: 'POST' });
        if (response.ok) {
            delete activeSessions[taskId];
            button.innerText = '▶ Старт';
            button.classList.remove('running');
            alert('Таймер остановлен! Время записано в базу.');
            loadTasks(); // Перезагружаем, чтобы увидеть изменения
        }
    }
}