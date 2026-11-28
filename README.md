# Calculadora RPN API — Examen Unidad II (ISC-103)

**Estudiante:** Francis Emmanuel Suares Miranda  
**Asignatura:** Programación Orientada a Objetos (ISC-103) — UNAH-CUROC  

API REST desarrollada en **.NET 10** con **Entity Framework Core** y **SQLite** para evaluar expresiones matemáticas en Notación Polaca Inversa (RPN), registrar el paso a paso de la pila y persistir el historial de evaluaciones.

## Requisitos
- SDK de .NET 10
- Herramienta `dotnet-ef` (`dotnet tool install --global dotnet-ef`)

## Cómo ejecutar el proyecto
```bash
cd CalculadoraRpn.API
dotnet restore
dotnet ef database update
dotnet run
```

La documentación interactiva de Scalar estará disponible en `http://localhost:5150/scalar/v1`.

## Endpoints disponibles

| Método | Ruta | Descripción |
| :--- | :--- | :--- |
| `POST` | `/api/calculadora/evaluar` | Evalúa una expresión RPN, guarda los pasos en SQLite y devuelve el resultado. |
| `GET` | `/api/calculadora/historial` | Lista todas las operaciones evaluadas ordenadas de la más reciente a la más antigua. |
| `GET` | `/api/calculadora/historial/{id}` | Obtiene el detalle de una operación junto con los pasos de su pila. |
| `DELETE` | `/api/calculadora/historial/{id}` | Elimina una operación y sus pasos asociados por `Id`. |
| `GET` | `/api/calculadora/operadores` | Devuelve los operadores aritméticos registrados (`+`, `-`, `*`, `/`, `^`). |
