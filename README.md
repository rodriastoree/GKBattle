# GKBattle

GKBattle es una aplicación web en desarrollo para organizar competiciones de batallas de arqueros. Busca reducir el trabajo manual de los organizadores y ofrecer a participantes y espectadores información deportiva actualizada. Será una plataforma independiente, reutilizable por distintos organizadores; CEFA será el organizador inicial.

## Tecnología aprobada

- Frontend: React, Vite y TypeScript.
- Backend: C#, .NET 10, ASP.NET Core Web API, Entity Framework Core 10, ASP.NET Core Identity, JWT y SignalR.
- Datos y archivos: PostgreSQL en Supabase mediante Npgsql y Supabase Storage.
- Arquitectura: monolito modular por capas, con reglas deportivas y permisos validados en el backend.

## Estado

El proyecto se encuentra en inicialización. El repositorio ya contiene documentación, [instrucciones persistentes](AGENTS.md), configuración general y bases de frontend y backend. Los módulos funcionales todavía no están implementados. Consultá el [estado actual](docs/CURRENT_STATUS.md) y el [roadmap](docs/ROADMAP.md) para conocer el avance y la próxima actividad.

## Ejecutar el frontend localmente

El frontend está en `frontend/`. Requiere npm y una versión de Node.js compatible con Vite (`^20.19.0 || >=22.12.0`). Los comandos siguientes se comprobaron con Node.js 24.19.0 y npm 11.17.0:

```sh
cd frontend
npm ci
npm run dev -- --host 127.0.0.1
```

El servidor muestra su dirección y puerto efectivos al iniciarse. Para compilar y ejecutar el análisis estático de la plantilla:

```sh
npm run build
npm run lint
```

La compilación genera `frontend/dist/`, excluido del control de versiones. El lint de la plantilla oficial utiliza Oxlint. El script `npm run preview` existe, pero aún no se verificó en esta actividad.

## Ejecutar el backend localmente

El backend está en `backend/` y requiere un SDK compatible con .NET 10; se comprobó con el SDK 10.0.400. Desde la raíz del repositorio, estos comandos fueron verificados:

La API necesita `ConnectionStrings:DefaultConnection` para iniciar, incluso si solo se consulta `/api/health`. En Development, configurala de forma privada mediante User Secrets como indica [infraestructura](docs/INFRASTRUCTURE.md#configuración-privada-de-dev); la contraseña y la ruta local del certificado no deben incorporarse al repositorio. En Production, el futuro alojamiento deberá proporcionar la clave mediante configuración segura, por ejemplo `ConnectionStrings__DefaultConnection`. Al iniciar se comprueba que la cadena exista y tenga un formato reconocido, sin abrir una conexión PostgreSQL. El endpoint de salud sigue comprobando solo la API.

```sh
cd backend
dotnet restore GKBattle.slnx --source https://api.nuget.org/v3/index.json
dotnet build GKBattle.slnx --no-restore -c Debug
dotnet test GKBattle.slnx --no-restore -c Debug
dotnet run --project GKBattle.API/GKBattle.API.csproj --no-restore --no-build --launch-profile http
```

El perfil `http` ejecuta la API en desarrollo en `http://127.0.0.1:5141`. Con el servidor iniciado, `GET /api/health` devuelve el estado básico de la API en `http://127.0.0.1:5141/api/health`. La descripción OpenAPI está disponible solo en desarrollo en `http://127.0.0.1:5141/openapi/v1.json`. El endpoint de salud no comprueba PostgreSQL ni otros servicios externos.

La compilación en Release también se verificó con `dotnet build GKBattle.slnx --no-restore -c Release`. `GKBattle.UnitTests` aún no contiene pruebas funcionales; la solución sí ejecuta una prueba de integración del endpoint de salud.

En R02-E3.3, la suite habitual Debug aprobó 11 pruebas de integración sin conexión a Supabase y omitió dos pruebas externas. Las pruebas optativas comprueban por separado Npgsql directo y el `GKBattleDbContext` registrado contra Supabase DEV desde esta PC; requieren configuración privada y acceso de red. Consultá el [procedimiento controlado de activación](docs/INFRASTRUCTURE.md#verificación-externa-de-ef-core-en-r02-e33). Su resultado no implica que existan entidades, migraciones o persistencia funcional.

## Comprobar la integración local

El frontend obtiene el origen de la API de `VITE_API_BASE_URL`. El ejemplo contiene solo la dirección local pública de desarrollo. En una instalación nueva, prepará el archivo local ignorado por Git y las dependencias del frontend:

```powershell
cd frontend
Copy-Item .env.example .env.local
npm ci
```

En una terminal, iniciá la API desde `backend/` tras restaurar y compilar la solución:

```powershell
cd backend
dotnet restore GKBattle.slnx --source https://api.nuget.org/v3/index.json
dotnet build GKBattle.slnx --no-restore -c Debug
dotnet run --project GKBattle.API/GKBattle.API.csproj --no-restore --no-build --launch-profile http
```

En otra terminal, iniciá el frontend desde `frontend/`:

```powershell
cd frontend
npm run dev
```

Abrí `http://127.0.0.1:5173/`. La pantalla consulta realmente `http://127.0.0.1:5141/api/health`: muestra **Conectado** solo ante una respuesta JSON válida, **No disponible** cuando falla y ofrece **Reintentar conexión**. La base de datos figura **Sin configurar**. Vite usa el puerto 5173 de forma estricta; si está ocupado, hay que resolver el conflicto o coordinar los puertos y CORS antes de iniciar la integración. Si falta `VITE_API_BASE_URL`, la pantalla informa el problema y no supone una dirección local para una compilación de producción. No coloques secretos en variables `VITE_`.

Para repetir las verificaciones de código, ejecutá `npm run build` y `npm run lint` en `frontend/`, y `dotnet build GKBattle.slnx --no-restore -c Release` y `dotnet test GKBattle.slnx --no-restore -c Debug` en `backend/`. Estas comprobaciones se ejecutaron en R02-D4. Desde Bruno 4.2.1, abrí la carpeta `bruno/` como colección, seleccioná el entorno `development` y enviá `Health/Get health`; se verificaron la respuesta HTTP 200 y sus tres pruebas. El CLI de Bruno no estuvo disponible en `PATH`.

## Documentación

- [Contexto del proyecto](docs/PROJECT_CONTEXT.md)
- [Requisitos funcionales](docs/FUNCTIONAL_REQUIREMENTS.md)
- [Reglas de competición](docs/COMPETITION_RULES.md)
- [Arquitectura](docs/ARCHITECTURE.md)
- [Infraestructura](docs/INFRASTRUCTURE.md)
- [Decisiones y pendientes](docs/DECISIONS.md)
- [Roadmap](docs/ROADMAP.md)
- [Estado actual](docs/CURRENT_STATUS.md)
