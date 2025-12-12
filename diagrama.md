```mermaid
flowchart TD
    A[Inicio] --> B[Inicializar vectores y matriz]
    B --> C[Registrar docentes]
    C --> D[Mostrar menú]
    D --> E{Opción seleccionada}
    E -->|1| F[Asignar docente a grupo]
    E -->|2| G[Mostrar horario]
    E -->|3| H[Mostrar estadísticas]
    E -->|4| I[Reiniciar sistema]
    E -->|5| J[Salir]
    F --> D
    G --> D
    H --> D
    I --> D
```
