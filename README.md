# Gestor de Campanyes de Màrqueting

Aplicació web desenvolupada amb **.NET 8, Angular i SQLite** per gestionar campanyes, controlar pressupostos i administrar els seus estats.

## 🛠 Com executar el projecte

**Backend**

Des de la carpeta arrel:

```bash
dotnet restore
dotnet run --project Campaigns.Api
```

API disponible a `http://localhost:5080`.

Swagger: `http://localhost:5080/swagger`

**Frontend**

```bash
cd campaigns-frontend
npm install
npm start
```

Angular disponible a `http://localhost:4200`.

Cal tenir el backend i el frontend executant-se simultàniament.

## 🧪 Com executar els tests

Des de la carpeta arrel de la solució:

```bash
dotnet test
```

Els tests utilitzen xUnit i comproven les principals regles de negoci: creació, validacions, canvis d'estat i consum de pressupost.

## 🏛 Decisions d'arquitectura i disseny

He dividit el backend en cinc projectes per separar responsabilitats:

- **Domain:** entitats i regles de negoci.
- **Application:** casos d'ús.
- **Infrastructure:** persistència amb SQLite i Entity Framework Core.
- **Api:** endpoints REST i comunicació amb el frontend.
- **Tests:** proves automatitzades amb xUnit.

Al frontend he utilitzat Angular amb components, models i serveis per separar la interfície de la comunicació amb l'API.

He prioritzat una arquitectura modular, fàcil de mantenir i ampliar, aplicant injecció de dependències i separació de responsabilitats.

## 🚀 Millores futures

Si disposés de més temps, afegiria:

- Autenticació i autorització d'usuaris.
- Més proves unitàries i d'integració.
- Paginació i filtres avançats.
- Millores de validació i experiència d'usuari.
- Control de concurrència en el consum de pressupost.
- PostgreSQL o SQL Server per a entorns amb més volum de trànsit.
- Docker i desplegament automatitzat (CI/CD).

## Prompts que s'han utilitzat

He utilitzat ChatGPT com a suport durant el desenvolupament per resoldre dubtes i entendre millor algunes decisions tècniques.

Alguns exemples de preguntes que he plantejat:

- «Com estructuraries una solució .NET amb arquitectura en capes per a aquest projecte?»
- «Com puc controlar que una campanya no consumeixi més pressupost del disponible?»
- «Quines proves hauria de fer per comprovar que les regles de negoci funcionen correctament?»
- «Què milloraries d'aquesta arquitectura si el projecte hagués de passar a producció?»

La IA s'ha utilitzat com a eina de consulta i suport tècnic. Les propostes s'han revisat i adaptat durant el desenvolupament segons les necessitats del projecte.
