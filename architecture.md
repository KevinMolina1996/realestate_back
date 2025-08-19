```mermaid
graph TD;
    subgraph "Presentation (Presentación)";
        API[RealEstate.Api];
    end;

    subgraph "Application (Aplicación)";
        Application[RealEstate.Application];
    end;

    subgraph "Domain (Dominio)";
        Domain[RealEstate.Domain];
    end;

    subgraph "Infrastructure (Infraestructura)";
        Infrastructure[RealEstate.Infrastructure];
    end;

    API --\> Application;
    Application --\> Domain;
    Infrastructure --\> Application;
    Infrastructure --\> Domain;

    style API fill:#f9f,stroke:#333,stroke-width:2px;
    style Application fill:#ccf,stroke:#333,stroke-width:2px;
    style Domain fill:#cfc,stroke:#333,stroke-width:2px;
    style Infrastructure fill:#fcf,stroke:#333,stroke-width:2px;
```
