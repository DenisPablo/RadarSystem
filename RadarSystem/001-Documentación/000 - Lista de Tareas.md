- [ ] **Fase 1: Preparación del Entorno**
    
    - [ ] Crear la carpeta raíz del proyecto `RadarSystem` desde la terminal.
        
    - [ ] Inicializar el archivo de solución global `.sln`.
        
    - [ ] Crear la biblioteca de clases `RadarSystem.Core` apuntando a .NET 10.
        
    - [ ] Crear la aplicación de consola `RadarSystem.Simulator` apuntando a .NET 10.
        
    - [ ] Vincular ambos proyectos a la solución `.sln`.
        
    - [ ] Agregar la referencia de `Core` dentro del proyecto `Simulator`.
        
    - [ ] Compilar por primera vez (`dotnet build`) para verificar el entorno.
        
- [ ] **Fase 2: El Núcleo Matemático (Core)**
    
    - [ ] Crear el enum `Classification` (`Drone`, `Fighter`, `Missile`).
        
    - [ ] Crear la clase base abstracta `AirThreat` con constructores primarios de C# 13.
        
    - [ ] Definir vectores `Position`, `Velocity`, y `Acceleration` usando `Vector3`.
        
    - [ ] Implementar el método `UpdatePhysics(float deltaTime)`.
        
    - [ ] Declarar el método abstracto de comportamiento `ApplyTacticalBehavior(float time)`.
        
- [ ] **Fase 3: Comportamientos Tácticos**
    
    - [ ] Crear `DroneThreat` (Velocidad baja, perturbaciones aleatorias de viento).
        
    - [ ] Crear `MissileThreat` (Velocidad constante y puntería directa a coordenadas de impacto).
        
    - [ ] Crear `FighterThreat` (Lógica interna con temporizador para alterar aceleración lateral).
        
- [ ] **Fase 4: Sensor de Radar (Ruido Gaussiano)**
    
    - [ ] Crear la clase estática `RadarSensorSim`.
        
    - [ ] Implementar el algoritmo matemático de Box-Muller para distribución normal.
        
    - [ ] Desarrollar la función `GenerateNoisyDetection` (Posición ideal + Ruido).
        
- [ ] **Fase 5: Motor de Simulación y Exportación**
    
    - [ ] Configurar el bucle principal (`Simulation Loop`) en el `Program.cs`.
        
    - [ ] Desarrollar el generador masivo que corra en ráfagas de hilos para simular trayectorias completas.
        
    - [ ] Implementar la Humanización/Persistencia con `StreamWriter` para exportar el archivo `dataset_sintetico.csv`.
        
    - [ ] Validar la integridad del archivo CSV generado en disco.