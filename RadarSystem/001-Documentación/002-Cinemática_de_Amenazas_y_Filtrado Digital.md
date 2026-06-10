# **Documentación Técnica: Cinemática de Amenazas y Filtrado Digital (RadarSystem)**

Line Spacing: 1.15

## **1\. Cinemática y Espacio Tridimensional (3D)**

El sistema de simulación aérea modela un espacio tridimensional basado en coordenadas cartesianas, tomando como origen (0,0,0) la ubicación física de la antena del radar en tierra.

### **Componentes del Espacio Aéreo:**

* **Eje X (Longitud):** Desplazamiento horizontal en el eje Este (+) / Oeste (-).  
* **Eje Y (Latitud):** Desplazamiento horizontal en el eje Norte (+) / Sur (-).  
* **Eje Z (Altitud):** Altura de la aeronave respecto al nivel del radar. Crítico en aviación táctica (ej. drones volando a baja altitud para evadir detección).

### **Representación Vectorial (Vector3):**

Un vector tridimensional almacena tres componentes numéricos (X, Y, Z). Arquitectónicamente, se utiliza bajo dos semánticas distintas:

1. **Posición (P):** Un punto estático y exacto en el espacio tridimensional.  
2. **Velocidad (V):** Una magnitud dinámica que define la tasa y dirección de desplazamiento por unidad de tiempo (metros por segundo).

### **Optimización por Hardware (SIMD):**

En .NET, la estructura System.Numerics.Vector3 utiliza instrucciones **SIMD (Single Instruction, Multiple Data)** a nivel de CPU. Esto permite al procesador operar los tres componentes de los vectores de forma paralela en un solo ciclo de reloj, optimizando la ecuación cinemática:

Pfinal \= P0 \+ V × Δt

### **Magnitud Real (Cálculo del Tablero de Aviación):**

Para obtener la velocidad escalar combinada (rapidez lineal) que percibe un piloto en su tablero a partir de sus componentes vectoriales, se aplica el Teorema de Pitágoras en 3D:

||V|| \= √(Vx2 \+ Vy2 \+ Vz2)

## **2\. Física del Radar y Generación de Ruido Atmosférico**

Una antena de radar real no lee vectores directos, sino que obtiene **Coordenadas Esféricas** analógicas que luego transforma a coordenadas cartesianas:

* **Distancia (Range):** Derivada del tiempo de ida y vuelta del pulso electromagnético a la velocidad de la luz.  
* **Azimut (θ):** Ángulo de rotación horizontal respecto al Norte.  
* **Elevación (φ):** Ángulo de inclinación vertical hacia el cielo.

### **Simulación del Caos Atmosférico (Algoritmo de Box-Muller)**

Las interferencias térmicas, la humedad y las perturbaciones ambientales deforman la onda electromagnética, generando lecturas imprecisas. Para emular este fenómeno físico sin sesgar el sistema, se utiliza la **Transformación de Box-Muller**.  
Este algoritmo toma dos variables independientes con distribución uniforme entre 0 y 1 (u1, u2) y las transforma en variables con **Distribución Gaussiana (Normal)** pura (media \= 0, desviación estándar \= 1):

Z0 \= √(-2 ln(u1)) × cos(2π u2)

* **ln(u1) (Logaritmo Natural):** Al aproximarse u1 a cero, dispara el valor al infinito negativo, lo que genera matemáticamente la pendiente y los extremos de la **Campana de Gauss**. Es obligatorio asegurar que u1 \!= 0 en el código para evitar indeterminaciones.  
* **cos(2π u2):** Distribuye de manera radial el ruido en una dirección angular completa (0° a 360° en radianes).

### **Calibración del Sensor (RadarErrorStandardDeviation \- σ)**

Al multiplicar el número Gaussiano puro Z0 por la Desviación Estándar de nuestro radar (ej. σ \= 15m), el software se acopla a las propiedades estadísticas de la naturaleza:

* **68.2%** de las detecciones tendrán un error menor a ±1σ (±15 metros).  
* **95.4%** de las detecciones tendrán un error menor a ±2σ (±30 metros).  
* Errores mayores a 3σ (±45 metros) ocurren en menos del **0.3%** de los casos.

## **3\. Procesamiento de Señales en Backend: Filtro de Kalman**

Para limpiar el ruido introducido por el simulador sin generar retrasos (lag) de procesamiento (lo cual inutilizaría un sistema defensivo), el backend implementa el **Filtro de Kalman**. Es un algoritmo predictivo iterativo que fusiona continuamente la teoría matemática del movimiento con las lecturas ruidosas del hardware.

### **El Ciclo Iterativo del Filtro:**

1. **Predicción:** El filtro calcula matemáticamente dónde *debería* estar el avión en el tick actual aplicando las leyes físicas de Newton sobre el estado previo conocido.  
2. **Actualización:** El filtro recibe la medición ruidosa generada por el sensor del radar.  
3. **Fusión Dinámica:** Calcula la **Ganancia de Kalman (K)**, un peso probabilístico entre 0 y 1 que determina a qué origen de datos otorgarle mayor peso para establecer la posición final filtrada.

### **Parámetros Críticos de Calibración Matrices (Q, R, P):**

* **Matriz Q (Varianza del Proceso):** Mide la incertidumbre del modelo físico. Si el objeto es altamente maniobrable (como el patrón de zigzag sinusoidal de nuestro FighterThreat), Q debe ser alto para que el filtro sea sensible a los cambios bruscos de dirección. Si es lineal (como un MissileThreat), Q debe ser bajo.  
* **Matriz R (Varianza de la Medición):** Define la magnitud del ruido esperado del hardware del radar. Se vincula directamente a la desviación estándar al cuadrado de nuestro sensor (σ2).  
* **Matriz P (Covarianza del Error):** Mide el grado de certeza del propio filtro. Inicia con un valor alto de incertidumbre en el primer escaneo y decrece de forma asintótica hacia cero a medida que el filtro acumula lecturas y "aprende" la trayectoria real del avión.

*Nota de Arquitectura: Cada amenaza detectada en el espacio aéreo debe poseer y aislar su propia instancia de KalmanFilter3D en la capa de Tracking para evitar contaminación cruzada de vectores de estado.*