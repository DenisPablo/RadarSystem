# **Memoria Arquitectónica de Decisiones \- RadarSystem**

**Autor:** Pablo Jose Denis  
**Fecha:** Junio 2026  
**Propósito:** Documento de consulta futura para recordar el "por qué" detrás de cada decisión estructural y evitar la pérdida de contexto sobre el diseño del sistema.

## **1\. Adopción de Arquitectura Limpia (Clean Architecture)**

**¿Qué decisión se tomó?** Se estructuró el backend del sistema dividiéndolo en capas concéntricas estrictamente desacopladas: *Core* (Dominio), *Tracking* (Aplicación), *Infrastructure* (Infraestructura) y *WebApi* (Presentación).  
**¿Por qué se tomó esta decisión?** Para proteger la lógica más valiosa del negocio (el cálculo de trayectorias, la física de los objetos y las predicciones de IA) de los detalles tecnológicos propensos al cambio (el protocolo HTTP de la web, la base de datos PostgreSQL o los frameworks externos). En este esquema, las capas internas no conocen absolutamente nada de las capas externas, lo que permite cambiar cualquier pieza de infraestructura en el futuro sin romper el núcleo del sistema.

## **2\. El Patrón Mediador con MediatR (Desacoplamiento de Casos de Uso)**

**¿Qué decisión se tomó?** Se eliminó la inyección directa de servicios robustos en la capa de presentación y se implementó el patrón **CQRS** mediante la librería **MediatR**, utilizando parejas de *Comandos* (intenciones inmutables) y *Manejadores* (Handlers de casos de uso individuales).  
**¿Por qué se tomó esta decisión?** Para evitar el acoplamiento fuerte entre la WebAPI y la lógica de aplicación. La WebAPI actúa únicamente como un "paciente" que llena un formulario impreso (el comando) y se lo entrega a un recepcionista (MediatR). La API no sabe quién va a resolver la orden, ni dónde vive ese componente. Esto previene la creación de clases de servicio "monolíticas" gigantescas que acumulan docenas de métodos independientes, facilitando el mantenimiento y garantizando que cada caso de uso (como IniciarSimulacionComando) tenga una única y exclusiva responsabilidad.

## **3\. Inversión de Dependencias (El Enchufe y el Motor)**

**¿Qué decisión se tomó?** La capa de *Tracking* (Aplicación) define interfaces abstractas (como IServicioSimulacion), pero su implementación física real (ServicioSimulacion.cs) se construye por fuera, en la capa de *Infraestructura / Simulador*.  
**¿Por qué se tomó esta decisión?** Esta es la clave que resuelve el misterio de cómo se ejecuta el código si un módulo no conoce al otro. La interfaz actúa como un formato estándar de enchufe de pared. El caso de uso en Aplicación solo sabe usar las funciones del enchufe, sin importarle qué hay conectado detrás. El puente físico se realiza en el arranque del servidor (en el Program.cs de la WebAPI) mediante el contenedor de inversión de control (IoC) de .NET. Esto nos permite simular el comportamiento con hilos en memoria hoy, y mañana cambiar todo el motor por un simulador militar real de hardware sin modificar una sola línea de código de las reglas de negocio.

## **4\. Orquestación Asíncrona en Segundo Plano (Background Tasking)**

**¿Qué decisión se tomó?** El motor físico de la simulación corre de manera independiente en un hilo separado del ThreadPool utilizando tareas asíncronas de largo ciclo (Task.Run / while loops) gobernadas por un CancellationTokenSource.  
**¿Por qué se tomó esta decisión?** Un radar táctico requiere cómputo en ráfaga segundo a segundo. Si ejecutáramos ese bucle de manera síncrona dentro del hilo de la petición web, el endpoint HTTP jamás terminaría de responder y la API (y por ende el Frontend) se congelaría por completo. Al disparar el proceso en background, el endpoint de la API puede responder un 200 OK \- Simulación Iniciada de manera inmediata en microsegundos, liberando la red, mientras el motor de la simulación sigue latiendo de manera autónoma en el servidor.

## **5\. El Enfoque Tecnológico para el Flujo de Datos**

Para cuando el sistema se complete en su totalidad, se han dejado asentadas las bases de las siguientes elecciones técnicas por eficiencia de diseño:

* **SignalR (WebSockets) para Tiempo Real:** En lugar de sobrecargar la red con peticiones HTTP continuas (polling masivo), se abrirá un túnel bidireccional persistente para transmitir las coordenadas del radar al frontend en tiempo real de forma ultra liviana.  
* **PostgreSQL para Persistencia Histórica:** Se seleccionó una base de datos relacional robusta con Entity Framework Core. El guardado de trayectorias se realiza de forma asíncrona desvinculada del loop principal del radar, asegurando que la escritura en disco no ralentice la precisión del Filtro de Kalman ni de la IA.