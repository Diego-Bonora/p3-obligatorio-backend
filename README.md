# StellarMinds 🔭

Sistema de gestión para el observatorio astronómico y club de aficionados **StellarMinds**.

---

## Descripción

Aplicación web que permite gestionar socios, equipos de observación astronómica y sesiones de observación/astrofotografía. Incluye integración con la API de **Gemini (Google AI)** para evaluar la adecuación del equipo según el objeto celeste a observar.

---

## Tecnologías

- .NET 10 / C#
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework 10
- LINQ (sintaxis de método)
- SQL Server
- Postman
- Google Gemini API
- Despliegue en SOMEE

---

## Arquitectura

El proyecto sigue los principios de **Clean Architecture** y **Domain Driven Design (DDD)**, aplicando los principios **SOLID**.

La solución está dividida en cuatro proyectos:

- `AppWeb` — Aplicación MVC Modelos / Vistas / Controles
- `LogicaNegocio` — Reglas de negocio: Entidades / Excepciones / VO
- `LogicaAplicacion` — Casos de uso: Casos de Usos / Dtos
- `Infraestructura` — Acceso a datos con Entity Framework / Repositorios

---

## Funcionalidades

| RF   | Descripción                             | Rol                 |
| ---- | --------------------------------------- | ------------------- |
| RF01 | Login / Logout                          | Todos               |
| RF02 | Alta de socios                          | Administrador       |
| RF03 | CRUD de equipos                         | Administrador       |
| RF04 | Alta de préstamo                        | Coordinador         |
| RF05 | Devolución de préstamo                  | Coordinador         |
| RF06 | Auditoría de préstamos                  | Sistema             |
| RF07 | Alta de observación + evaluación Gemini | Socio               |
| RF08 | Listado de préstamos entre fechas       | Socio               |
| RF09 | Socios que solicitaron un telescopio    | Admin / Coordinador |
| RF10 | Ranking de objetos celestes             | Todos               |
| RF11 | Información de auditoría                | Administrador       |

---

## Equipos gestionados

- **Telescopios** — apertura, distancia focal, relación focal, peso
- **Monturas** — tipo (Ecuatorial / AltAzimutal / Híbrida), carga útil, Computarizado
- **Cámaras** — sensor (CMOS/CCD), resolución, tamaño de píxel
- **Oculares** — diámetro, ángulo de visión

---

## Roles de usuario

- **Administrador**
- **Coordinador**
- **Socio**

---

## Integración con Gemini

Al registrar una observación, el sistema consulta la API de Gemini enviando los datos del equipo y el objeto celeste. La respuesta indica si la combinación es:

- ✅ `IDEAL`
- ⚠️ `ADECUADO`
- ❌ `NO RECOMENDABLE`

