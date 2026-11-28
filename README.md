# Calculadora RPN API — Examen Unidad II (ISC-103)

**Estudiante:** Francis Emmanuel Suares Miranda
**Número de Cuenta:** 20252130019
**Asignatura:** Programación Orientada a Objetos (ISC-103) — UNAH-CUROC

API REST desarrollada en .NET 10 con Entity Framework Core y SQLite para evaluar expresiones matemáticas en Notación Polaca Inversa (RPN), registrar el paso a paso de la pila y persistir el historial de evaluaciones.

## Requisitos y ejecución
- SDK de .NET 10 y herramienta dotnet-ef
- Dentro de CalculadoraRpn.API ejecutar: dotnet restore, dotnet ef database update y dotnet run
- Documentación interactiva Scalar: http://localhost:5150/scalar/v1

## Endpoints disponibles

| Método | Ruta | Descripción |
| :--- | :--- | :--- |
| POST | /api/calculadora/evaluar | Evalúa una expresión RPN, guarda los pasos en SQLite y devuelve el resultado. |
| GET | /api/calculadora/operaciones | Lista todas las operaciones evaluadas ordenadas de la más reciente a la más antigua. |
| GET | /api/calculadora/operaciones/{id} | Obtiene el detalle de una operación junto con los pasos de su pila. |
| DELETE | /api/calculadora/operaciones/{id} | Elimina una operación y sus pasos asociados por Id. |
| GET | /api/calculadora/operadores | Devuelve los operadores aritméticos registrados (+, -, *, /, ^). |
