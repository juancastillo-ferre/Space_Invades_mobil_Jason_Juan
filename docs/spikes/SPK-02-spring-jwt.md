flowchart TD
    A[Peticion HTTP] --> B{Hay Bearer JWT?}
    B -- No --> C[Sin autenticacion en contexto]
    B -- Si --> D{Token valido con jjwt?}
    D -- No --> C
    D -- Si --> E[Poner Authentication en SecurityContext]
    C --> F{Ruta publica?}
    E --> G{Tiene rol/permiso?}
    F -- Si --> H[Controlador -> 200 OK]
    F -- No --> I[401 Unauthorized]
    G -- No --> J[403 Forbidden]
    G -- Si --> H