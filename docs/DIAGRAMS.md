```mermaid
flowchart LR
  user[Mobile/Web Client] --> API
  API -->|CQRS Commands| EventStore[(PostgreSQL Events)]
  API -->|Queries| ReadModels[(PostgreSQL Read Models)]
  API -->|Images| ObjectStorage[(MinIO/S3)]
  API --> Otel[OpenTelemetry Collector]
  Otel --> Grafana
  Otel --> Jaeger
```
```mermaid
sequenceDiagram
  participant C as Client
  participant A as API
  participant E as EventStore
  participant R as ReadModels
  participant M as Moderation
  participant I as ImageProc
  C->>A: Start Upload (length)
  A-->>C: 202 uploadId
  C->>A: PATCH chunk(s)
  A-->>C: 200 offset
  C->>A: Complete (uploadId, caption)
  A->>M: Check image
  A->>E: Append PostCreated
  A->>I: Convert to JPEG 600x600
  I-->>A: path,w,h
  A->>E: Append ImageProcessed
  A->>R: Project to PostReadModel
  A-->>C: 201 postId
```
