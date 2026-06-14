---
project: RadarSystem
type: architecture-spec
status: in-progress
version: 1.0.0
target_framework: .NET 10
language_version: C# 13
created: 2026-06-07
tags:
  - architecture/clean
  - framework/dotnet10
  - language/csharp13
  - module/simulator
  - module/radar
  - workflow/sprint
---

# Especificación Técnica Completa: RadarSystem

## 1. Declaración de Misión y Alcance General
El sistema **RadarSystem** es una plataforma de software distribuida y de alto rendimiento diseñada para la supervisión defensiva del espacio aéreo en un escenario de conflicto táctico ficticio (inspirado en teatros de operaciones de alta intensidad como Ucrania). 

El sistema modela la degradación de señales electromagnéticas reales, resuelve el problema matemático del rastreo multiobjetivo en presencia de ruido, predice vectores de impacto mediante filtrado avanzado y clasifica las amenazas en tiempo real utilizando inteligencia artificial nativa en .NET.

---

## 2. Arquitectura de Alto Nivel (Flujo de Datos)
Este diagrama representa cómo interactúan los componentes, desde la generación física de vectores hasta la renderización en el cliente:

```mermaid
graph TD
    subgraph Módulo de Simulación Táctica
        A[Generador Off-line] -->|Simulación Acelerada| B[telemetry_train.csv]
        C[Motor Físico Tiempo Real] -->|Ticks + DeltaTime| D((Flujo de Señales Crudas))
    end

    subgraph Módulo de Radar y Tracking
        D --> E[Fusión de Datos e Ingesta]
        E --> F[Filtro de Kalman Extendido - EKF]
        B -->|Entrenamiento Nativo| G[Modelo ML.NET zip]
        G -->|Carga en memoria| H[Pipeline de Inferencia]
        F -->|Vectores Limpios| H
        H -->|Identidad Probabilística| I[Gestión de Incidentes y Alertas]
    end

    subgraph Capa de Presentación
        I -->|SignalR WebSockets| J[Dashboard Frontend]
    end

    style D fill:#f9f,stroke:#333,stroke-width:2px
    style B fill:#bbf,stroke:#333,stroke-width:1px
    style G fill:#bfb,stroke:#333,stroke-width:1px
```

## 3. Matriz Cinematográfica de Amenazas Aéreas

El motor físico inyectará tres perfiles vectoriales diferenciados basados en cinemática clásica tridimensional ($X, Y, Z$). Cada amenaza cuenta con un comportamiento dinámico y una sección transversal de radar (RCS) única:

|**Tipo de Amenaza**|**Rango de Velocidad**|**Altitud (Z)**|**Comportamiento Dinámico y Signatura (RCS)**|
|---|---|---|---|
|**Dron Autónomo** _(Shahed / Recon)_|100 – 150 km/h|Muy Baja (0.1 – 1 km)|Trayectoria rectilínea con micro-fluctuaciones simulando ráfagas de viento gaussiano. RCS medio-alto.|
|**Avión de Caza** _(Supersónico)_|900 – 1500 km/h|Media-Alta (5 – 12 km)|Maniobras evasivas no lineales de alta aceleración angular (fuerzas G). RCS variable según el ángulo de aspecto.|
|**Misil de Crucero** _(Balístico/Guiado)_|> 800 km/h|Ultra Baja (Nap-of-the-earth)|Trayectoria balística directa o hiper-recta siguiendo el relieve hacia un objetivo fijo de impacto. RCS mínimo (furtivo).|

## 4. Estrategia de Machine Learning y Dataset Sintético

Ante la falta de telemetría militar real accesible, el sistema generará sus propios datos utilizando el motor físico en modo ráfaga (_off-line_).

### A. Estructura del Dataset (`telemetry_train.csv`)

Para entrenar el modelo en el módulo de Tracking, el simulador calculará ventanas de tiempo acumuladas (ej. últimos 5 segundos) y exportará las siguientes características extraídas (_features_):

- `velocidad_media`: Magnitud escalar promedio del vector velocidad ($\text{m/s}$).
    
- `aceleracion_max`: Pico máximo de aceleración registrado en la ventana (delata giros bruscos de cazas).
    
- `delta_altitud`: Ritmo de ascenso o descenso neto en el eje $Z$.
    
- `variabilidad_giro`: Desviación estándar de los cambios de rumbo angular (magnitud del vector de cambio de dirección).
    
- `rcs_promedio`: Retorno electromagnético medio registrado por el sensor en base a la signatura base del objetivo.
    
- `tipo_amenaza`: Etiqueta objetivo (Clasificación numérica codificada: `0: Drone`, `1: Fighter`, `2: Missile`).
    

### B. El Pipeline de ML.NET Nativo

1. **Generación Masiva:** El simulador ejecuta miles de trayectorias en ciclos de CPU acelerados omitiendo esperas de tiempo real.
    
2. **Entrenamiento:** La biblioteca `Microsoft.ML` procesa el CSV mapeando las características e implementando un algoritmo de clasificación multiclase (LightGBM o FastTree).
    
3. **Compilación del Artefacto:** Se exporta un binario comprimido `model.zip` que se embebe directamente como recurso en la capa analítica.
    
4. **Inferencia en Flujo Continuo:** El pipeline de tracking inyecta los vectores limpios del Filtro de Kalman en el modelo cargado en memoria, obteniendo una predicción probabilística en microsegundos sin latencias de red.

## 5. Diseño Arquitectónico por Capas (Clean Architecture)

La solución de .NET 10 se estructura en **5 capas/proyectos independientes estrictamente desacoplados**, donde las dependencias apuntan siempre hacia el centro (Core):

```mermaid
graph TD
    C4[Capa 5: RadarSystem Test] -.-> C1[Capa 1: RadarSystem Core]
    C4 -.-> C2[Capa 2: RadarSystem Simulator]
    C4 -.-> C3[Capa 3: RadarSystem Tracking]
    
    C0[Capa 4: RadarSystem API] ==> C2
    C0 ==> C3
    C2 ==> C1
    C3 ==> C1
    
    style C1 fill:#85C1E9,stroke:#333,stroke-width:2px
    style C2 fill:#F7DC6F,stroke:#333,stroke-width:1px
    style C3 fill:#82E0AA,stroke:#333,stroke-width:1px
    style C0 fill:#F5B7B1,stroke:#333,stroke-width:1px
```

- `[[1. RadarSystem.Core]]`: **Capa de Dominio (Núcleo)**
    
    - Modelos puros e inmutables del dominio (`AirThreat`, `RadarDetection`, `Incident`).
        
    - Enums globales (`Classification`) y estructuras vectoriales tridimensionales de hardware optimizado (`System.Numerics.Vector3`).
        
    - Definición estricta de contratos globales (Interfaces de repositorios, tracking y servicios).
        
- `[[2. RadarSystem.Simulator]]`: **Capa de Infraestructura de Simulación**
    
    - Bucle físico principal gobernado por ecuaciones cinemáticas clásicas utilizando un paso de tiempo diferencial ($\Delta t$):
        
        - $V_{\text{nuevo}} = V_{\text{actual}} + (\text{Aceleración} \times \Delta t)$
            
        - $P_{\text{nuevo}} = P_{\text{actual}} + (V_{\text{nuevo}} \times \Delta t)$
            
    - Componente de inyección de ruido de sensor utilizando la **Transformación de Box-Muller** para modelar ruido gaussiano ideal $\mathcal{N}(0, \sigma^2)$ sobre las coordenadas ideales de las amenazas.
        
    - Lógica de exportación multihilo para volcar las trazas calculadas en el archivo físico de entrenamiento.
        
- `[[3. RadarSystem.Tracking]]`: **Capa de Lógica Analítica y Procesamiento**
    
    - Implementación del **Algoritmo Húngaro** para resolver el problema de la asociación de datos multiobjetivo (vincular detecciones sueltas con objetos conocidos).
        
    - **Filtro de Kalman Extendido (EKF)** encargado de procesar las matrices de covarianza para limpiar las coordenadas ruidosas y estimar la proyección futura del vector.
        
    - Motor de inferencia en ejecución encargado de evaluar las características mediante el artefacto ML.NET.
        
- `[[4. RadarSystem.API]]`: **Capa de Aplicación y Entrada/Salida (Entorno Web)**
    
    - Controladores REST de ASP.NET Core para orquestar la simulación global (`POST /api/radar/spawn`).
        
    - Servicios continuos en segundo plano (`BackgroundService` / Workers) encargados de gestionar el ciclo de vida infinito del radar tras levantar la API.
        
    - Configuración y middleware del servidor de **SignalR** para despachar tramas JSON serializadas eficientemente mediante WebSockets hacia el dashboard.
        
- `[[5. RadarSystem.Test]]`: **Capa de Calidad y Aseguramiento**
    
    - Cobertura de pruebas unitarias con XUnit sobre las ecuaciones físicas de cinemática.
        
    - Pruebas de estrés y límites sobre el algoritmo de Box-Muller para validar que la dispersión cumpla con la desviación estándar configurada.
        
    - Pruebas de integración del pipeline completo para asegurar cero pérdidas de tramas concurrentes.

---

## 6. Lazo de Retroalimentación de Operadores de Radar (Dataset Real y Postgres)

Para refinar de manera continua el modelo de clasificación de IA con telemetría del mundo real, el sistema implementará un lazo de retroalimentación (Feedback Loop) gobernado por las validaciones de los operadores humanos de radar:

1. **Rastreo de Detecciones**: Cada amenaza aérea detectada e inferida por la IA se registrará en una base de datos centralizada **PostgreSQL**.
2. **Validación del Operador**: El operador de radar tendrá la capacidad de interactuar con el registro táctico a través del panel visual para realizar dos verificaciones:
   - **Confirmación de Objeto**: Indicar si el eco del radar corresponde efectivamente a un objeto físico real detectado (`Confirmado` o `Falso Positivo`).
   - **Coincidencia de Predicción**: En caso de ser confirmado, el operador deberá contrastar y registrar si la clasificación predicha por el modelo de ML.NET coincidió con la naturaleza física del objeto confirmado (por ejemplo, mediante reconocimiento visual de largo alcance o signatura térmica).
3. **Panel de Administración**: Se dispondrá de una interfaz administrativa dedicada donde el operador/administrador podrá gestionar el ciclo de vida del sistema de IA y sus datos históricos:
   - **Carga de Modelos**: Subir nuevos modelos binarios (`modelo.zip`) reentrenados y actualizados.
   - **Gestión Histórica**: Consultar, filtrar y administrar el histórico de detecciones guardado en PostgreSQL, permitiendo marcar registros como confirmados o sin confirmar.
   - **Exportación de Datos**: Un botón de exportación para descargar un archivo CSV que contenga únicamente los registros confirmados por el operador, estructurado con el formato exacto del pipeline de entrenamiento (`velocidad_media`, `aceleracion_max`, `delta_altitud`, `variabilidad_giro`, `rcs_promedio`, `tipo_amenaza`).
4. **Optimización del Dataset**: Las validaciones positivas se integrarán como datos de entrenamiento etiquetados de alta calidad para depurar y actualizar el modelo periódicamente con datos históricos "reales", logrando una precisión progresiva del sistema en escenarios reales.