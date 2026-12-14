# Fitmino frontend

React + TypeScript + Vite frontend for the Fitmino ASP.NET Core API.

## Requirements

- Node.js 20+
- The Fitmino ASP.NET Core API running and reachable
- A database configured by the API

## Run locally

Install dependencies and start Vite:

```bash
npm ci
npm run dev
```

The development environment uses `VITE_API_BASE_URL=https://localhost:7001`.
Update `ui/.env.development` if your API listens on another origin.

For production, set `VITE_API_BASE_URL` to the public API origin in `.env.production` before building:

```bash
npm run build
npm run preview
```

The frontend uses HttpOnly access/refresh cookies. It does not store JWTs in localStorage.
All unsafe requests obtain an antiforgery token from `GET /api/user/csrf` and send it in
`X-CSRF-TOKEN`. Axios requests use `withCredentials: true`.

## API contract

The frontend targets these routes from the Fitmino API:

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/user/register` | Register a user |
| POST | `/api/user/login` | Sign in; API sets HttpOnly cookies |
| GET | `/api/user/me` | Current user |
| POST | `/api/user/refresh` | Rotate refresh/access cookies |
| DELETE | `/api/user/logout` | Revoke refresh token and clear cookies |
| GET | `/api/user/csrf` | Obtain antiforgery request token |
| GET | `/api/profile` | Get profile |
| PUT | `/api/profile` | Update profile |
| GET | `/api/profile/calculations` | Get derived profile calculations |
| GET | `/api/logs` | List daily logs |
| POST | `/api/logs` | Add a daily log |
| PUT | `/api/logs/{id}` | Update a daily log |
| DELETE | `/api/logs/{id}` | Delete a daily log |
| POST | `/api/logs/demo` | Add sample daily logs |
| GET | `/api/dashboard/summary` | Get dashboard summary |
| POST | `/api/workout-plans/generate` | Generate a plan (not saved) |
| POST | `/api/workout-plans` | Save a generated plan |
| GET | `/api/workout-plans` | List saved plans |
| GET | `/api/workout-plans/{id}` | Get a saved plan |
| DELETE | `/api/workout-plans/{id}` | Delete a saved plan |
| POST | `/api/coach/chat` | Send one new message to the persistent coach conversation |
| GET | `/api/coach/messages` | Load persisted coach messages |

### Coach conversation

The coach conversation is persistent and belongs to the signed-in user. The frontend loads
messages from `GET /api/coach/messages` and sends only the new text:

```json
{ "message": "How should I adjust my training this week?" }
```

The response is a `ChatResponse` containing `userMessage` and `reply`. Each message has
`id`, `role` (`User` or `Assistant`), `content`, and `createdAtUtc`. The frontend maps
`content` to its display field `text`. There is no client-side conversation reset because
the API intentionally exposes no conversation deletion/archive operation.

## Deployment

The API must allow the exact frontend origin in its CORS `AllowedOrigins` configuration.
Origins must not include a trailing slash. Because authentication uses cross-origin cookies,
the API must use HTTPS, set cookies with `Secure` and `SameSite=None`, and allow credentials.
The frontend's `VITE_API_BASE_URL` must be the API origin, not the frontend origin.

Keep AI provider credentials and database connection strings on the backend. Do not put
secrets in Vite environment variables.
