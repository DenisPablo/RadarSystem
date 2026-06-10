- [ X ] **Fase 1: Preparación del Entorno**
    
    - [ X ] Crear la carpeta raíz del proyecto `RadarSystem` desde la terminal.
        
    - [ X ] Inicializar el archivo de solución global `.sln`.
        
    - [ X ] Crear la biblioteca de clases `RadarSystem.Core` apuntando a .NET 10.
        
    - [ X ] Crear la aplicación de consola `RadarSystem.Simulator` apuntando a .NET 10.
        
    - [ X ] Vincular ambos proyectos a la solución `.sln`.
        
    - [ X ] Agregar la referencia de `Core` dentro del proyecto `Simulator`.
        
    - [ X ] Compilar por primera vez (`dotnet build`) para verificar el entorno.
        
- [ X ] **Fase 2: El Núcleo Matemático (Core)**
  - [ X ] Crear el enum `Classification` (`Drone`, `Fighter`, `Missile`).
  - [ X ] Crear la clase base abstracta `AirThreat` con constructores primarios de C# 13.
  - [ X ] Definir vectores `Position`, `Velocity`, y `Acceleration` usando `Vector3`.
  - [ X ] Implementar el método `UpdatePhysics(float deltaTime)`.
  - [ X ] Declarar el método abstracto de comportamiento `ApplyTacticalBehavior(float time)`
  - [ X ] Crear la estructura/record inmutable `IncidentRecord` para el registro histórico (ID de amenaza, tipo, hora de detección, hora de finalización y coordenadas de origen).
        
- [ X ] **Fase 3: Comportamientos Tácticos**
    
    - [ X ] Crear `DroneThreat` (Velocidad baja, perturbaciones aleatorias de viento).
        
    - [ X ] Crear `MissileThreat` (Velocidad constante y puntería directa a coordenadas de impacto).
        
    - [ X ] Crear `FighterThreat` (Lógica interna con temporizador para alterar aceleración lateral).
        
- [ X ] **Fase 4: Sensor de Radar (Ruido Gaussiano)**
    
    - [ X ] Crear la clase estática `RadarSensorSim`.
        
    - [ X ] Implementar el algoritmo matemático de Box-Muller para distribución normal.
        
    - [ X ] Desarrollar la función `GenerateNoisyDetection` (Posición ideal + Ruido).
        
- [ X ] **Fase 5: Motor de Simulación y Exportación**
  - [ X ] Configurar el bucle principal (`Simulation Loop`) en el `Program.cs`.
  - [ X ] Desarrollar el generador masivo que corra en ráfagas de hilos para simular trayectorias completas.
  - [ X]  Implementar la Humanización/Persistencia con `StreamWriter` para exportar el archivo `dataset_sintetico.csv`.
  - [ X ] Implementar un exportador paralelo para el historial de incidentes (`incidentes_log.csv`) que simule la caja negra del radar.
  - [ X ] Validar la integridad de ambos archivos CSV generados en disco.