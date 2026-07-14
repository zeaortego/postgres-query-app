# Postgres Query Tool

App full-stack para conectarte a cualquier PostgreSQL y ejecutar **solo queries SELECT** (solo lectura), con guardado de conexiones y de queries para revisarlas después.

- **Backend**: .NET 8 Web API (C#) + Npgsql (conexión a Postgres) + EF Core/SQLite (guarda conexiones y queries localmente).
- **Frontend**: React (Vite).

## Seguridad de solo-lectura (doble capa)

1. El backend valida el texto de la query: solo permite `SELECT`/`WITH`, rechaza `INSERT/UPDATE/DELETE/DROP/ALTER/...` y bloquea múltiples sentencias.
2. Aunque algo se colara, cada ejecución abre una transacción **`SET TRANSACTION READ ONLY`** contra Postgres y siempre hace `ROLLBACK` al final. Postgres mismo rechaza cualquier escritura.

Las contraseñas de conexión se guardan **cifradas** (AES-256) en el SQLite local del backend, nunca en texto plano.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)

## 1. Correr el backend

```bash
cd backend/PostgresQueryApi
export ENCRYPTION_KEY="cambia-esto-por-una-clave-larga-y-secreta-de-32+"
dotnet restore
dotnet run
```

La API queda en `http://localhost:5000` (Swagger en `/swagger`). La primera vez crea automáticamente `app.db` (SQLite) en esa carpeta.

## 2. Correr el frontend

```bash
cd frontend
npm install
npm run dev
```

Abre `http://localhost:5173`. Si tu backend corre en otra URL, creá `frontend/.env` con:

```
VITE_API_URL=http://localhost:5000
```

## 3. Uso

1. En el panel **Conexiones**, creá un perfil con host/puerto/base/usuario/contraseña de tu PostgreSQL.
2. Usá **Probar** para verificar que conecta.
3. Elegí la conexión en el **Editor de queries**, escribí un `SELECT` y **Ejecutar**.
4. **Guardá** la query con un nombre para volver a cargarla después desde el panel de la derecha.

## Subir a GitHub

Desde la raíz del proyecto (esta carpeta, que ya tiene ambos `backend/` y `frontend/`):

```bash
git init
git add .
git commit -m "Postgres query tool: backend .NET + frontend React"
git branch -M main
git remote add origin https://github.com/TU-USUARIO/TU-REPO.git
git push -u origin main
```

Si preferís **dos repos separados** (uno para backend, otro para frontend), corré `git init` dentro de cada carpeta (`backend/` y `frontend/`) por separado y agregá cada uno a su propio remoto.

## Variables de entorno importantes en producción

- `ENCRYPTION_KEY`: obligatoria, clave de cifrado de contraseñas (32+ caracteres, guardala en un secret manager).
- `ConnectionStrings:AppDb`: si querés mover el SQLite a otra ruta.
- `Cors:AllowedOrigins`: dominio real de tu frontend en producción.
