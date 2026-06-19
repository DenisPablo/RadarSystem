# **Investigación y Comparativa de Modelos de IA \- RadarSystem**

**Autor:** Ingeniería de Desarrollo \- RadarSystem  
**Fecha:** Junio 2026  
**Estado:** Oficial / Técnico

## **1\. Introducción y Espacio de Características (Features)**

El sistema de clasificación de amenazas tácticas de **RadarSystem** ha evolucionado de un esquema tradicional de reglas rígidas basadas en condicionales (*if/else*) hacia un motor probabilístico avanzado de Machine Learning utilizando **ML.NET**. La programación imperativa clásica resulta ineficiente y poco profesional para resolver la naturaleza multidimensional del espacio aéreo dinámico, donde las variables físicas se superponen constantemente.  
Para alimentar los modelos de inteligencia artificial, el sistema extrae de forma consistente cinco características cinemáticas clave (*features*) a partir de las trazas purificadas por el Filtro de Kalman:

* **VelocidadMedia:** Velocidad promedio del objeto en el tiempo.  
* **AceleracionMax:** Pico máximo de aceleración (fuerzas G) registrado en las maniobras.  
* **DeltaAltitud:** Variación neta de la altitud para discriminar perfiles de vuelo (vuelo rasante vs. balístico).  
* **VariabilidadGiro:** Desviación estándar de los cambios de rumbo, identificando patrones erráticos o trayectorias rectilíneas.  
* **RcsPromedio:** Sección Transversal de Radar (Radar Cross Section), que define la firma o tamaño electromagnético del objeto.

## **2\. Análisis de los Algoritmos Implementados**

Con el objetivo de diseñar un sistema flexible y resiliente, se evaluaron y desarrollaron dos arquitecturas algorítmicas con enfoques matemáticos completamente distintos bajo el patrón *Strategy*:

### **A. SDCA (Stochastic Dual Coordinate Ascent)**

Es un clasificador lineal multiclase basado en la Máxima Entropía. Su funcionamiento consiste en trazar hiperplanos (fronteras rectas) en el espacio multidimensional para separar las categorías buscando la solución más justa y equilibrada posible sin sesgarse.

* **Pros:** El archivo binario resultante (.zip) es sumamente liviano (pocos Kilobytes), consume una fracción mínima de memoria RAM y el loop de predicción es inmediato (ideal para sistemas embebidos de radar).  
* **Contras:** Al ser un modelo estrictamente lineal, su precisión se degrada si los datos se cruzan de forma compleja o adaptativa en el escenario real.

### **B. LightGBM (Gradient Boosting Machine)**

Es un clasificador no lineal basado en un ensamble secuencial de árboles de decisión altamente optimizados mediante el uso de histogramas (discretización de variables continuas en contenedores fijos).

* **Pros:** Posee una capacidad superior para modelar relaciones curvas y complejas entre variables. Su entrenamiento está nativamente preparado para aprovechar la arquitectura multihilo de los procesadores modernos.  
* **Contras:** El binario resultante es más pesado en disco y requiere más ciclos de reloj durante la evaluación de ramas en tiempo real.

## **3\. Métricas Empíricas de Rendimiento**

A continuación, se detallan los resultados obtenidos en el laboratorio de pruebas utilizando el dataset balanceado de 10.000 registros cinemáticos históricos (particionado en 80% para entrenamiento y 20% para testeo estricto de control):

| Métrica / Parámetro | SDCA (Lineal) | LightGBM (Árboles)   |
| :---- | :---- | :---- |
| **Tiempo de Cómputo (ms)** | 1434 ms | 488 ms (Mejor) |
| **Precisión Global (MicroAccuracy)** | 95,96% | 100,00% (Mejor) |
| **Precisión Promedio (MacroAccuracy)** | 96,08% | 100,00% (Mejor) |
| **Pérdida Logarítmica (LogLoss)** | 0,2397 | 0,0001 (Mejor) |

*Nota sobre el rendimiento:* Aunque la teoría clásica indica que los modelos lineales se entrenan más rápido, LightGBM superó a SDCA en tiempo gracias a su algoritmo de histogramas y su paralelización salvaje en el hardware moderno, reduciendo drásticamente las iteraciones necesarias sobre el conjunto de datos.

## **4\. Justificación Arquitectónica de la Coexistencia de Modelos**

El diseño final de **RadarSystem** mantiene disponibles ambas arquitecturas en lugar de seleccionar únicamente una, basándose en principios estrictos de Arquitectura Limpia y contingencia táctica:

1. **Estrategia de Degradación Elegante (Fallback):** En escenarios productivos reales de alta criticidad, si el servidor central sufre un estrés severo de hardware o restricciones extremas de memoria, el sistema posee la flexibilidad operativa de conmutar en caliente hacia el modelo SDCA, garantizando la continuidad del tracking con un consumo mínimo.  
2. **Fase de Benchmarking Activo y Regresión:** Disponer de ambos binarios permite realizar auditorías continuas de los modelos si en el futuro se inyectan nuevas variables climáticas o interferencias electrónicas (ruido) que alteren las firmas de las amenazas sintéticas.  
3. **Principio Open/Closed:** La infraestructura de la fábrica de IA queda desacoplada de la lógica de negocio, demostrando que el sistema está preparado para escalar hacia nuevas arquitecturas sin modificar el núcleo de la aplicación.