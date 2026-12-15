# Clase15 - Buenas prácticas en APIs REST (EF Core)

API de productos (VB.NET, ASP.NET Core net10.0, EF Core + SQL Server). Arquitectura Controller -> Service -> Repository.

## Qué se optimizó

- `AsNoTracking()`: consulta de solo lectura, EF no rastrea entidades.
- `Select()` a DTO: se traen solo las columnas necesarias (no la entidad completa).
- Filtro `precio > precioMinimo` y orden por precio ascendente (con desempate por `Id` para que la paginación sea estable).
- **Paginación** con `Skip/Take` (OFFSET/FETCH en SQL). El total se calcula con `CountAsync()` antes de paginar.
- Respuesta paginada: `Items`, `Pagina`, `TamanioPagina`, `TotalRegistros`, `TotalPaginas`.
- Manejo de errores centralizado: `NotFoundException` (404), `BadRequestException` (400) y `ManejoErroresMiddleware` que responde `{ "estado": 404, "mensaje": "..." }`. El controller queda fino.

## Cómo probar

1. Ejecutar `Scripts/ProductosLinqDB.sql` en SQL Server (ajustar `ConnectionStrings` en `appsettings.json` si hace falta).
2. Levantar la API (Swagger en `http://localhost:5090/swagger`).
3. Endpoint:

```
GET /api/producto/categoria/{categoriaId}?precioMinimo=100&pagina=1&tamanioPagina=5
```

| Parámetro | Default | Notas |
|---|---|---|
| `precioMinimo` | (sin filtro) | Opcional, trae precio mayor al valor |
| `pagina` | 1 | Debe ser >= 1 |
| `tamanioPagina` | 10 | Debe ser >= 1, máximo 50 (si es mayor se limita a 50) |

Casos de error: categoría inexistente -> 404; `pagina=0` o `tamanioPagina=0` -> 400.
