# Деплой проєкту на домашній сервер через GitHub Actions (Self-Hosted Runner)

Проєкт складається з двох репозиторіїв, які працюють в єдиній Docker Compose мережі (`gold-eshop`):
- **Backend + PostgreSQL**: `rizzer18/Gold_e-Shop` (`.github/workflows/deploy.yml`)
- **Frontend (Next.js)**: `rizzer18/zlaty-e-shop-project` (`.github/workflows/deploy.yml`)

---

## 1. Підготовка домашнього сервера (Ubuntu / Debian)

1. Встановіть Docker та Docker Compose plugin:
   ```bash
   curl -fsSL https://get.docker.com | sh
   sudo usermod -aG docker $USER
   newgrp docker
   ```
2. Перевірте роботу:
   ```bash
   docker --version
   docker compose version
   ```

---

## 2. Налаштування Self-Hosted Runners (2 репозиторії = 2 окремі папки)

Оскільки бекенд і фронтенд знаходяться в окремих GitHub-репозиторіях, потрібно зареєструвати по одному раннеру в кожному репозиторії (обидва працюють на одному сервері в різних папках):

### Runner для Backend (`Gold_e-Shop`):
1. Відкрийте `GitHub -> rizzer18/Gold_e-Shop -> Settings -> Actions -> Runners -> New self-hosted runner -> Linux`.
2. Створіть папку `~/actions-runner-backend` і виконайте команди інсталяції з GitHub.
3. Запустіть як фоновий сервіс:
   ```bash
   sudo ./svc.sh install
   sudo ./svc.sh start
   ```

### Runner для Frontend (`zlaty-e-shop-project`):
1. Відкрийте `GitHub -> rizzer18/zlaty-e-shop-project -> Settings -> Actions -> Runners -> New self-hosted runner -> Linux`.
2. Створіть папку `~/actions-runner-frontend` і виконайте команди інсталяції з GitHub.
3. Запустіть як фоновий сервіс:
   ```bash
   sudo ./svc.sh install
   sudo ./svc.sh start
   ```

---

## 3. Налаштування `.env` та домену на домашньому сервері

Створіть директорію `~/gold-eshop` та файл `~/gold-eshop/.env` (або запустіть деплой бекенду вперше — він створить `.env` автоматично з `.env.example`):

```bash
mkdir -p ~/gold-eshop/uploads
```

Приклад `~/gold-eshop/.env` для домену `https://zlatyeshop.smarthomeroshkajr.cc`:

```env
POSTGRES_USER=postgres
POSTGRES_PASSWORD=НАДІЙНИЙ_ПАРОЛЬ_БД
POSTGRES_DB=gold_eshop
DB_BIND=127.0.0.1:5433

API_BIND=0.0.0.0
API_PORT=5000
FRONTEND_BIND=0.0.0.0
FRONTEND_PORT=3000

CORS_ALLOWED_ORIGINS=https://zlatyeshop.smarthomeroshkajr.cc,http://localhost:3000
PUBLIC_BASE_URL=https://zlatyeshop.smarthomeroshkajr.cc
NEXT_PUBLIC_API_URL=https://zlatyeshop.smarthomeroshkajr.cc
NEXT_PUBLIC_EMAIL_API_URL=/api/send-email

ASPNETCORE_ENVIRONMENT=Production
JWT_SECRET=ДОВГИЙ_ВИПАДКОВИЙ_СЕКРЕТ_МІНІМУМ_64_СИМВОЛИ
JWT_ISSUER=Gold_eShop
JWT_AUDIENCE=Gold_eShop
JWT_EXPIRES_HOURS=24

GMAIL_USER=zlatyehsop@gmail.com
GMAIL_APP_PASSWORD=ВАШ_APP_PASSWORD
```

> **Примітка:** Оскільки `NEXT_PUBLIC_API_URL` вбудовується у фронтенд під час збірки (`next build`), він за замовчуванням уже вказує на `https://zlatyeshop.smarthomeroshkajr.cc`. За потреби ви можете змінити його в `~/gold-eshop/.env` або в **GitHub Actions Variables** (`Settings -> Secrets and variables -> Actions -> Variables -> NEXT_PUBLIC_API_URL`).

---

## 4. Налаштування Reverse Proxy / Cloudflare Tunnel

Фронтенд (Next.js) автоматично проксує `/api/*` (крім `/api/send-email`) та `/uploads/*` на бекенд усередині Docker-мережі, тому **достатньо лише ОДНОГО правила** для домену:

- `zlatyeshop.smarthomeroshkajr.cc` -> `http://127.0.0.1:3000` (Frontend)

> **Cloudflare Tunnel (рекомендовано, не потрібно відкривати порти на роутері):**  
> Додайте в налаштуваннях тунелю один Public Hostname:
> - `zlatyeshop.smarthomeroshkajr.cc` -> `HTTP` -> `localhost:3000`

---

## 5. Порядок першого деплою

1. Зробіть `git push` у репозиторій **Backend (`Gold_e-Shop`)** (або натисніть **Run workflow** у вкладці Actions) — підніметься `db` (PostgreSQL) і `api`, застосуються міграції БД.
2. За потреби відредагуйте `~/gold-eshop/.env` і перезапустіть бекенд (`docker compose -p gold-eshop -f ~/gold-eshop/docker-compose.yml --env-file ~/gold-eshop/.env up -d`).
3. Зробіть `git push` у репозиторій **Frontend (`zlaty-eshop-project`)** (або натисніть **Run workflow**) — збереться Next.js образ із вашим `NEXT_PUBLIC_API_URL` і запуститься контейнер `gold-eshop-frontend`.

Надалі будь-який `git push` у `main` буде автоматично збирати й оновлювати відповідний сервіс на домашньому сервері без простоїв.
