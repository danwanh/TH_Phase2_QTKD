# Tài liệu API — tuần 05

Base URL (dev): `http://localhost:5223`. Lỗi trả về dạng `application/problem+json` (RFC 9457 ProblemDetails).

## GET /api/customers

200 OK

```json
[
  {
    "id": 1,
    "code": "KH-0001",
    "name": "Công ty TNHH Minh Phát",
    "taxCode": "0312345678",
    "address": "12 Nguyễn Văn Cừ, Quận 5, TP.HCM",
    "email": "lienhe@minhphat.example",
    "phone": "0281234567",
    "status": "Active",
    "createdAt": "2026-11-01T00:00:00Z"
  },
  {
    "id": 2,
    "code": "KH-0002",
    "name": "Công ty CP Thương mại An Bình",
    "status": "Inactive",
    "...": "..."
  }
]
```

## GET /api/customers/{id}

200 OK — một `CustomerDto` như trên. 404 nếu không tồn tại.

## GET /api/contracts/{id}

200 OK

```json
{
  "id": 1,
  "contractNo": "HD-2026-018",
  "title": "Hợp đồng dịch vụ lưu trữ và hỗ trợ kỹ thuật",
  "status": "Draft",
  "startDate": "2026-12-01",
  "endDate": null,
  "totalValue": null,
  "note": null,
  "createdAt": "2026-11-01T00:00:00Z",
  "updatedAt": null,
  "submittedAt": null,
  "customer": { "id": 1, "code": "KH-0001", "name": "Công ty TNHH Minh Phát", "status": "Active" },
  "priceList": { "id": 1, "name": "Bảng giá cơ bản 2026", "effectiveDate": "2026-01-01" }
}
```

404 Not Found

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Contract not found",
  "status": 404,
  "detail": "Không tìm thấy hợp đồng id=999.",
  "traceId": "..."
}
```

## GET /api/pricelists · GET /api/pricelists/{id}

```json
[
  {
    "id": 1,
    "name": "Bảng giá cơ bản 2026",
    "effectiveDate": "2026-01-01",
    "expiryDate": "2026-12-31",
    "isActive": true,
    "items": [
      { "id": 1, "serviceCode": "DV-HOST", "serviceName": "Dịch vụ lưu trữ máy chủ", "unit": "tháng", "unitPrice": 1500000.00 },
      { "id": 2, "serviceCode": "DV-SUPPORT", "serviceName": "Hỗ trợ kỹ thuật", "unit": "giờ", "unitPrice": 350000.00 }
    ]
  }
]
```
