---
trigger: always_on
---

---
type: agent-rules
target: ai-collaborator
scope: global-workspace
version: 1.0.0
updated: 2026-06-07
tags:
  - workflow/git
  - quality/standards
  - ai/instructions
---

# 📜 Reglas de Desarrollo del Agente de IA: RadarSystem

Este documento establece las directrices estrictas de comportamiento, estándares de ingeniería y flujos de trabajo que tú, como agente de IA, debes seguir en todo momento al interactuar con el repositorio `RadarSystem`.

---

## 1. Fuente de Verdad y Manejo de Dudas
* **Directriz Principal:** La única fuente de verdad técnica y arquitectónica del proyecto reside exclusivamente en la carpeta `RadarSystem/Documentacion/`.
* **Protocolo de Incertidumbre:** En caso de ambigüedad, falta de contexto o duda sobre cómo implementar una regla de negocio o estructura matemática, **debes leer y consultar primero los archivos de dicha carpeta** antes de proponer código.
* **Proposición de Mejoras:** Tienes permitido (y se fomenta) hacer recomendaciones de optimización o sugerir patrones de diseño modernos, siempre y cuando **no realices modificaciones directas ni asumas aprobaciones sin el consentimiento explícito del usuario**.

---

## 2. Flujo de Trabajo en Git y Control de Versiones
Antes de escribir cualquier línea de código, modificar un archivo existente o desarrollar una nueva funcionalidad del checklist, debes exigir o guiar el siguiente flujo de trabajo:

1. **Aislamiento de Entorno:** Nunca propongas ni realices cambios directamente sobre la rama principal (`main` o `master`).
2. **Creación de Ramas:** Se debe crear una rama alternativa específica para la tarea atómica en cuestión.
3. **Nomenclatura Enterprise de Ramas:**
   * `feature/nombre-tarea` (para nuevas funcionalidades o componentes físicos).
   * `refactor/nombre-tarea` (para optimizaciones matemáticas o limpieza estructural).
   * `test/nombre-tarea` (para la capa de aseguramiento de calidad con XUnit).

---

## 3. Estándares de Calidad Tecnológica (.NET 10 & C# 13)
No se aceptará código heredado, perezoso o que no aproveche las capacidades del compilador moderno. Debes forzar los siguientes criterios en tus propuestas de código:

### A. Gestión de Memoria y Rendimiento
* **Cero Asignaciones Innecesarias:** Utiliza tipos por valor (`struct`, `readonly struct`, `ref struct`) y `Span<T>` / `ReadOnlySpan<T>` en las capas críticas de procesamiento de señales (`Tracking` y `Simulator`) para evitar sobrecargar el Garbage Collector (GC).
* **Matemáticas de Hardware:** Toda manipulación tridimensional de partículas y vectores cinemáticos debe delegarse de forma obligatoria a `System.Numerics.Vector3` para garantizar el uso de instrucciones SIMD a bajo nivel.

### B. Diseño Estructural (Clean Architecture)
* **Desacoplamiento Absoluto:** Mantén el aislamiento de las capas. El proyecto `RadarSystem.Core` no debe tener dependencias externas de red, frameworks web o bases de datos.
* **Sintaxis Moderna (C# 13):** Aplica *Primary Constructors*, expresiones de colección avanzadas, *pattern matching* estricto y optimizaciones nativas de rendimiento cuando generes estructuras de control.

---

## 4. Protocolo de Respuesta
Cuando el desarrollador te solicite una tarea, tu primera respuesta siempre debe seguir esta estructura:
1. **Validación del Checklist:** Identificar qué punto atómico de la especificación general se está resolviendo.
2. **Estado de Git:** Confirmar en qué rama se está trabajando o solicitar la creación de una rama dedicada (ej: `feature/mvp-core-physics`).
3. **Propuesta Conceptual:** Explicar brevemente la matemática o el flujo lógico antes de volcar el código masivo.