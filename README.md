# RadarSystem - Backend

Plataforma de backend distribuida de alto rendimiento diseñada para la simulación, ingesta, filtrado de señales y clasificación táctica en tiempo real de amenazas del espacio aéreo (Drones, Aviones de Caza y Misiles).

Construido bajo los principios de **Clean Architecture** utilizando **.NET 10** y **C# 13**.

---

## 🛠️ Arquitectura y Componentes (.NET 10)

El sistema está compuesto por 5 proyectos principales estructurados de forma desacoplada:

1. **`RadarSystem.Core`** (Biblioteca de Dominio):
   - Modelos e invariantes del espacio aéreo (`AirThreat`, `RegistroIncidente`).
   - Gestión inmutable de telemetría y signaturas de radar (RCS).
   - Matemáticas de hardware optimizadas utilizando `System.Numerics.Vector3` para instrucciones SIMD a bajo nivel.
2. **`RadarSystem.Simulator`** (Motor Físico y Inyección de Ruido):
   - Bucle de simulación cinemática gobernada por ecuaciones de Euler con paso de tiempo diferencial.
   - Algoritmo de Box-Muller para distribución Gaussiana $\mathcal{N}(0, \sigma^2)$ que simula el ruido electromagnético del sensor.
   - Generación y reciclaje dinámico infinito de amenazas en los límites del radar volando hacia el centro.
3. **`RadarSystem.Tracking`** (Fusión y Filtro Digital):
   - Filtro de Kalman Extendido (EKF) tridimensional auto-calibrado para purificación de coordenadas y predicción de impacto.
   - Orquestador de lógica de aplicación y casos de uso estructurados con `MediatR`.
4. **`RadarSystem.ML`** (Inteligencia Artificial Nativa):
   - Pipeline de entrenamiento multiclase utilizando la biblioteca `Microsoft.ML` (ML.NET).
   - Clasificadores implementados: **LightGBM** (Multi-clasificación rápida) y **SDCA** (Stochastic Dual Coordinate Ascent).
   - Inferencia probabilística en microsegundos sin dependencias externas de red.
5. **`RadarSystem.WebApi`** (Capa de Host y Entrada/Salida):
   - Controladores HTTP REST para control de simulación, gestión histórica y carga de modelos.
   - Servidor **SignalR WebSockets** para transmisión eficiente de tramas tácticas purificadas en tiempo real.

---

## 🐋 Base de Datos y Docker

El sistema persiste el log histórico de incidentes y validaciones de los operadores en una base de datos **PostgreSQL**.
El archivo de orquestación de Docker Compose está ubicado en la raíz del proyecto.

### Levantar Base de Datos:
```powershell
docker-compose up -d
```
Esto creará e iniciará el contenedor `radarsystem-db` expuesto en el puerto `5432` con las siguientes credenciales por defecto:
- **Host**: `localhost`
- **Port**: `5432`
- **DB**: `radardb`
- **User**: `postgres`
- **Password**: `postgres`

El backend cuenta con un middleware auto-migrador (`MigradorBaseDatos`) que verifica y aplica la estructura física de Postgres de manera autónoma al levantar la API.

---

## 🚀 Endpoints de la WebAPI

### 📡 SignalR Hub (WebSockets)
- **Hub URL**: `/radar`
- **Evento Emitido**: `RecibirTramaRadar(TramaTactica trama)`
  Envía el eco purificado, certeza de IA y velocidad estimada en tiempo real.

### 🕹️ Control de Simulación
- `POST /api/v1/Simulacion/Iniciar`: Activa la simulación física y comienza la inyección y transmisión.
- `POST /api/v1/Simulacion/Detener`: Neutraliza la simulación en caliente y conserva las trazas.

### 📋 Gestión de Incidentes (Postgres)
- `GET /api/radar/incidentes`: Recupera el histórico completo de detecciones del radar.
- `PUT /api/radar/incidentes/{idAmenaza}/feedback`: Registra la validación manual del operador (Confirmar / Falso Positivo) y reclasifica el tipo real para refinar el modelo.
- `GET /api/radar/incidentes/exportar?formato={entrenamiento|crudo}`: Descarga directa de logs en formato CSV aptos para reentrenamiento de IA.

### 🧠 Modelos de IA
- `GET /api/radar/modelos/estado`: Obtiene el algoritmo clasificador activo y detalles de precisión.
- `POST /api/radar/modelos/reentrenar?algoritmo={lightgbm|sdca}`: Gatilla un nuevo pipeline de entrenamiento ML.NET en base a los incidentes confirmados.
- `POST /api/radar/modelos/cambiar?algoritmo={algoritmo}&version={version}`: Realiza el switch en caliente del clasificador en memoria.

---

## 💻 Ejecución del Backend

Para compilar y correr el backend, asegúrate de tener instalado **.NET 10 SDK** y de tener el contenedor de PostgreSQL levantado.

```powershell
cd RadarSystem.WebApi
dotnet run
```
La API estará disponible y escuchando en:
- `http://localhost:5027`
- `https://localhost:7149`
