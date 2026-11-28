# Kiến trúc solution QTKD (tuần 05)

## Sơ đồ thành phần

```mermaid
flowchart LR
    Client["Swagger UI / Postman / .http"] -->|HTTP JSON| Api

    subgraph Api["QTKD.Api"]
        C1[CustomersController]
        C2[ContractsController]
        C3[PriceListsController]
    end

    subgraph App["QTKD.Application"]
        I1[ICustomerQueryService]
        I2[IContractQueryService]
        I3[IPriceListQueryService]
        DTO[DTOs]
    end

    subgraph Infra["QTKD.Infrastructure"]
        Q[Query services]
        Ctx[QtkdDbContext]
        Cfg[EF configurations + SeedData]
        Mig[Migrations]
    end

    subgraph Dom["QTKD.Domain"]
        E[Customer · Contract · PriceList · PriceItem]
        En[CustomerStatus · ContractStatus]
    end

    C1 & C2 & C3 --> I1 & I2 & I3
    Q -. implements .-> I1 & I2 & I3
    Q --> Ctx --> Cfg
    Ctx --> DB[(PostgreSQL qtkd_dev)]
    Mig --> DB
    App --> Dom
    Infra --> Dom
```

Phụ thuộc giữa project: `Api → Application, Infrastructure`; `Infrastructure → Application, Domain`; `Application → Domain`. Domain không phụ thuộc EF Core.

| Project | Trách nhiệm |
|---|---|
| QTKD.Api | Nhận HTTP request, trả JSON / ProblemDetails, cấu hình DI, Swagger |
| QTKD.Application | Hợp đồng (interface) và DTO của nghiệp vụ; tuần 06 đặt các service kiểm tra CTR-01..03 tại đây |
| QTKD.Domain | Entity và enum trạng thái |
| QTKD.Infrastructure | EF Core + Npgsql: DbContext, mapping, migration, dữ liệu mẫu, cài đặt query service |

## Mô hình dữ liệu

```mermaid
erDiagram
    customers ||--o{ contracts : "customer_id (RESTRICT)"
    price_lists ||--o{ price_items : "price_list_id (CASCADE)"
    price_lists |o--o{ contracts : "price_list_id (RESTRICT)"

    customers {
        int id PK
        varchar code UK
        varchar name
        varchar tax_code
        varchar address
        varchar email
        varchar phone
        varchar status "Active|Inactive"
        timestamptz created_at
    }
    contracts {
        int id PK
        varchar contract_no UK
        varchar title
        int customer_id FK
        int price_list_id FK "nullable"
        date start_date
        date end_date "CHECK end_date >= start_date"
        numeric total_value
        varchar status "Draft|PendingApproval|..."
        varchar note
        timestamptz created_at
        timestamptz updated_at
        timestamptz submitted_at
    }
    price_lists {
        int id PK
        varchar name
        date effective_date
        date expiry_date
        bool is_active
    }
    price_items {
        int id PK
        int price_list_id FK
        varchar service_code "UNIQUE(price_list_id, service_code)"
        varchar service_name
        varchar unit
        numeric unit_price "CHECK >= 0"
    }
```

## Trạng thái hợp đồng (để dùng ở tuần 06)

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> PendingApproval : submit (CTR-02 hợp lệ)
    PendingApproval --> Approved
    PendingApproval --> RevisionRequested
    PendingApproval --> Rejected
    RevisionRequested --> PendingApproval : submit lại
    Draft --> Approved : ✗ cấm (CTR-03)
```
