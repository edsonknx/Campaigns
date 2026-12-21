# campaigns-frontend

Frontend Angular standalone para el gestor de campañas.

## Instalación
Desde esta carpeta, abre una terminal y ejecuta:
```powershell
npm install
npm start
```
Abre http://localhost:4200.

## API
El servicio usa por defecto `http://localhost:5080/campaigns`.
Si tu API utiliza otro puerto, modifica `src/app/services/campaign.service.ts`.

Se esperan estos endpoints:
- GET /campaigns (opcionalmente `?status=ACTIVA`)
- POST /campaigns con `nom`, `pressupostTotal`, `dataInici`, `dataFi`
- PATCH /campaigns/{id}/status con `{ "status": "ACTIVA" | "PAUSADA" }`
- POST /campaigns/{id}/consume con `{ "amount": 100 }`

Los nombres de propiedades y el formato de las respuestas deben coincidir con los DTO reales del backend. Si el backend devuelve otros nombres o estados, habrá que adaptar el servicio/modelo.

## Nota
Esta carpeta está preparada como proyecto Angular 19. No reemplaces los proyectos .NET de la solución.
