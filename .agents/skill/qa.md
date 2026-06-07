# 🛠️ Skill de IA: Auditoría de Calidad y Repaso General (/repaso)

Este archivo define el protocolo de auditoría y revisión de calidad para el proyecto `RadarSystem`. Cada vez que el desarrollador invoque `/repaso` o solicite una revisión de calidad, se ejecutará este flujo sistemático para asegurar que el repositorio cumpla con los estándares definidos en `agent.md` y las especificaciones arquitectónicas.

---

## 🎯 Objetivo de la Skill
Asegurar que todo el código del simulador, procesamiento de señales y tracking de radar cumpla estrictamente con las directrices de alto rendimiento (.NET 10 & C# 13), optimización de memoria (cero asignaciones innecesarias, SIMD), desacoplamiento arquitectónico (Clean Architecture) y calidad general del repositorio.

---

## 📋 Flujo de Ejecución de la Auditoría

### 1. Estado del Repositorio y Git
- **Validación del Entorno:** Comprobar si se ha inicializado Git.
- **Aislamiento de Ramas:** Confirmar que no se esté trabajando directamente en la rama principal (`main` o `master`).
- **Nomenclatura Enterprise:** Validar que la rama activa cumpla con las reglas:
  - `feature/nombre-tarea` (nuevas características)
  - `refactor/nombre-tarea` (optimizaciones y reestructuraciones)
  - `test/nombre-tarea` (capa de calidad)
- **Seguimiento del Checklist:** Cruzar la rama y cambios actuales contra la lista de tareas en [000 - Lista de Tareas.md](file:///home/pablo/Documentos/Codigo/RadarSystem/RadarSystem/001-Documentaci%C3%B3n/000%20-%20Lista%20de%20Tareas.md).

### 2. Cumplimiento de Estándares de Rendimiento y Memoria
- **Cero Asignaciones Innecesarias:**
  - Verificar que en la capa crítica de procesamiento (`Tracking` y `Simulator`) se utilicen tipos de valor (`struct`, `readonly struct`, `ref struct`) y `Span<T>` / `ReadOnlySpan<T>` para el manejo de tramas de datos de radar.
  - Asegurar la ausencia de boxing/unboxing innecesario con enums o conversiones implícitas.
- **Matemáticas de Hardware (SIMD):**
  - Comprobar que toda manipulación tridimensional (posiciones, velocidades, aceleraciones, vectores de impacto) use `System.Numerics.Vector3` para aprovechar las instrucciones vectoriales de CPU a nivel de hardware.

### 3. Aislamiento Arquitectónico (Clean Architecture)
- **Desacoplamiento Estricto:**
  - Asegurar que `RadarSystem.Core` no contenga dependencias de ASP.NET Core, SignalR, bases de datos o red.
  - Verificar el flujo unidireccional de dependencias hacia el `Core`.
- **Estructura Modernizadora (C# 13 & .NET 10):**
  - Comprobar que las clases base utilicen *Primary Constructors*.
  - Validar expresiones de colección avanzadas e inmutabilidad en DTOs y modelos de dominio.

### 4. Compilación, Pruebas y Validación
- **Construcción Limpia:** Ejecutar `dotnet build` y asegurar que no existan advertencias de compilación ni errores.
- **Validación de Calidad:** Ejecutar `dotnet test` y evaluar la cobertura de xUnit para cinemática 3D, Box-Muller y el Filtro de Kalman.
- **Sintaxis y Código Perezoso:** Garantizar que no haya placeholders, comentarios `TODO` sin resolver, ni implementaciones vacías en el código aprobado.

---

## 📊 Formato del Reporte `/repaso`
El agente presentará los resultados estructurados bajo las siguientes secciones:
1. **Ficha de Auditoría:** Rama actual, tarea en desarrollo del checklist y estado de Git.
2. **Estado del Entorno (.NET & Compilación):** Estado de compilación y pruebas automatizadas.
3. **Análisis de Rendimiento (Hardware y GC):** Cumplimiento de `Vector3` y bajo nivel de asignaciones.
4. **Análisis Arquitectónico:** Revisión del desacoplamiento de capas y dependencias.
5. **Conclusión y Siguientes Pasos:** Recomendaciones directas de refactorización y avance de tareas.
