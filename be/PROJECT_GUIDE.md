# SCADA.System — Hướng dẫn dự án

## Tổng quan

Template Monolith .NET 9 áp dụng **Clean Architecture** (4 layers) và **CQRS Pattern** cho hệ thống SCADA.

```
SCADA.System.Domain          → Core business, zero dependencies
SCADA.System.Application     → CQRS Commands/Queries, business logic
SCADA.System.Infrastructure  → EF Core, Dapper, Redis, Identity
SCADA.System.WebAPI          → Controllers, Middleware, Auth config
```

## Dependency Graph

```
Domain (không phụ thuộc gì)
  ↑
Application (tham chiếu Domain)
  ↑
Infrastructure (tham chiếu Application + Domain)
  ↑
WebAPI (tham chiếu Application + Infrastructure)
```

## Technology Stack

| Layer | Technology |
|---|---|
| ORM Write | EF Core 9 (SQL Server) |
| ORM Read | Dapper |
| CQRS | MediatR 12 |
| Validation | FluentValidation 11 |
| Mapping | AutoMapper 13 |
| Auth | ASP.NET Core Identity + JWT + Refresh Token |
| Cache | Redis (StackExchange.Redis) |
| Logging | Serilog |
| API Docs | Swagger/Swashbuckle |
| Health | SQL Server + Redis Health Checks |
| Tests | xUnit + Moq + FluentAssertions |

## Quy tắc Clean Architecture

1. **Domain** — Không có package reference nào. Chỉ chứa Entity, Enum, Interface, Exception, DomainEvent.
2. **Application** — Chỉ tham chiếu Domain. Không được tham chiếu Infrastructure hay WebAPI.
3. **Infrastructure** — Triển khai Interface từ Application (Repository, IdentityService, CacheService...).
4. **WebAPI** — Chỉ chứa Controller, Middleware, Configuration. Delegate mọi logic cho MediatR.

---

## Hướng dẫn tạo Entity mới

Ví dụ: tạo entity **Alarm** (báo thức).

### Bước 1: Domain Layer

#### 1.1 Tạo Enum

```csharp
// Domain/Enums/AlarmSeverity.cs
namespace SCADA.System.Domain.Enums;

public enum AlarmSeverity
{
    Info = 0,
    Warning = 1,
    Critical = 2
}
```

#### 1.2 Tạo Entity

```csharp
// Domain/Entities/Alarm.cs
using SCADA.System.Domain.Common;

namespace SCADA.System.Domain.Entities;

public class Alarm : BaseEntityAuditable
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid DeviceId { get; set; }
    public AlarmSeverity Severity { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? AcknowledgedAt { get; set; }
    public string? AcknowledgedBy { get; set; }
}
```

#### 1.3 Tạo Domain Event (nếu cần)

```csharp
// Domain/Events/AlarmCreatedEvent.cs
using SCADA.System.Domain.Common;
using SCADA.System.Domain.Entities;

namespace SCADA.System.Domain.Events;

public class AlarmCreatedEvent : DomainEvent
{
    public Alarm Alarm { get; }
    public AlarmCreatedEvent(Alarm alarm) { Alarm = alarm; }
}
```

---

### Bước 2: Application Layer

#### 2.1 Tạo DTO

```csharp
// Application/DTOs/AlarmDto.cs
using SCADA.System.Application.Common.Mappings;
using SCADA.System.Domain.Entities;

namespace SCADA.System.Application.DTOs;

public class AlarmDto : IMapFrom<Alarm>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid DeviceId { get; set; }
    public string Severity { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
}
```

#### 2.2 Tạo Command — CreateAlarm

**Command**

```csharp
// Application/Features/Alarms/Commands/CreateAlarm/CreateAlarmCommand.cs
using MediatR;
using SCADA.System.Application.Common.Models;

namespace SCADA.System.Application.Features.Alarms.Commands.CreateAlarm;

public class CreateAlarmCommand : IRequest<Result<Guid>>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid DeviceId { get; set; }
    public string Severity { get; set; } = "Info";
}
```

**Validator**

```csharp
// Application/Features/Alarms/Commands/CreateAlarm/CreateAlarmCommandValidator.cs
using FluentValidation;

namespace SCADA.System.Application.Features.Alarms.Commands.CreateAlarm;

public class CreateAlarmCommandValidator : AbstractValidator<CreateAlarmCommand>
{
    public CreateAlarmCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200);

        RuleFor(x => x.DeviceId)
            .NotEmpty().WithMessage("DeviceId is required.");
    }
}
```

**Handler**

```csharp
// Application/Features/Alarms/Commands/CreateAlarm/CreateAlarmCommandHandler.cs
using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Enums;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.Application.Features.Alarms.Commands.CreateAlarm;

public class CreateAlarmCommandHandler
    : IRequestHandler<CreateAlarmCommand, Result<Guid>>
{
    private readonly IRepository<Alarm> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAlarmCommandHandler(
        IRepository<Alarm> repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateAlarmCommand request, CancellationToken ct)
    {
        var alarm = new Alarm
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            DeviceId = request.DeviceId,
            Severity = Enum.Parse<AlarmSeverity>(request.Severity),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(alarm, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<Guid>.Success(alarm.Id);
    }
}
```

#### 2.3 Tạo Query — GetAlarms

```csharp
// Application/Features/Alarms/Queries/GetAlarms/GetAlarmsQuery.cs
using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;

namespace SCADA.System.Application.Features.Alarms.Queries.GetAlarms;

public class GetAlarmsQuery : IRequest<Result<List<AlarmDto>>>
{
    public Guid? DeviceId { get; set; }
    public bool? IsActive { get; set; }
}
```

```csharp
// Application/Features/Alarms/Queries/GetAlarms/GetAlarmsQueryHandler.cs
using AutoMapper;
using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.Application.Features.Alarms.Queries.GetAlarms;

public class GetAlarmsQueryHandler
    : IRequestHandler<GetAlarmsQuery, Result<List<AlarmDto>>>
{
    private readonly IRepository<Alarm> _repository;
    private readonly IMapper _mapper;

    public GetAlarmsQueryHandler(
        IRepository<Alarm> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<List<AlarmDto>>> Handle(
        GetAlarmsQuery request, CancellationToken ct)
    {
        var alarms = await _repository.GetAllAsync(ct);

        if (request.DeviceId.HasValue)
            alarms = alarms
                .Where(a => a.DeviceId == request.DeviceId.Value)
                .ToList();

        if (request.IsActive.HasValue)
            alarms = alarms
                .Where(a => a.IsActive == request.IsActive.Value)
                .ToList();

        return Result<List<AlarmDto>>
            .Success(_mapper.Map<List<AlarmDto>>(alarms));
    }
}
```

#### 2.4 Tạo Query — GetAlarmById

```csharp
// Application/Features/Alarms/Queries/GetAlarmById/GetAlarmByIdQuery.cs
using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;

namespace SCADA.System.Application.Features.Alarms.Queries.GetAlarmById;

public class GetAlarmByIdQuery : IRequest<Result<AlarmDto>>
{
    public Guid Id { get; set; }
}
```

```csharp
// Application/Features/Alarms/Queries/GetAlarmById/GetAlarmByIdQueryHandler.cs
using AutoMapper;
using MediatR;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;
using SCADA.System.Domain.Entities;
using SCADA.System.Domain.Exceptions;
using SCADA.System.Domain.Interfaces;

namespace SCADA.System.Application.Features.Alarms.Queries.GetAlarmById;

public class GetAlarmByIdQueryHandler
    : IRequestHandler<GetAlarmByIdQuery, Result<AlarmDto>>
{
    private readonly IRepository<Alarm> _repository;
    private readonly IMapper _mapper;

    public GetAlarmByIdQueryHandler(
        IRepository<Alarm> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<AlarmDto>> Handle(
        GetAlarmByIdQuery request, CancellationToken ct)
    {
        var alarm = await _repository.GetByIdAsync(request.Id, ct);
        if (alarm == null)
            throw new NotFoundException(nameof(Alarm), request.Id);

        return Result<AlarmDto>
            .Success(_mapper.Map<AlarmDto>(alarm));
    }
}
```

---

### Bước 3: Infrastructure Layer

#### 3.1 Tạo Entity Configuration

```csharp
// Infrastructure/Persistence/Configurations/AlarmConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SCADA.System.Domain.Entities;

namespace SCADA.System.Infrastructure
    .Persistence.Configurations;

public class AlarmConfiguration
    : IEntityTypeConfiguration<Alarm>
{
    public void Configure(EntityTypeBuilder<Alarm> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Description)
            .HasMaxLength(500);

        builder.HasIndex(a => a.DeviceId);
        builder.HasIndex(a => a.IsActive);
    }
}
```

#### 3.2 Đăng ký DbSet trong SCADAContext

Thêm dòng sau vào file `SCADAContext.cs`:

```csharp
public DbSet<Alarm> Alarms => Set<Alarm>();
```

---

### Bước 4: WebAPI Layer

#### 4.1 Tạo Controller

```csharp
// WebAPI/Controllers/AlarmsController.cs
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.DTOs;
using SCADA.System.Application.Features.Alarms
    .Commands.CreateAlarm;
using SCADA.System.Application.Features.Alarms
    .Queries.GetAlarmById;
using SCADA.System.Application.Features.Alarms
    .Queries.GetAlarms;

namespace SCADA.System.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AlarmsController : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(Result<List<AlarmDto>>), 200)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetAlarmsQuery query,
        CancellationToken ct)
    {
        return Ok(await Mediator.Send(query, ct));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<AlarmDto>), 200)]
    public async Task<IActionResult> GetById(
        Guid id, CancellationToken ct)
    {
        return Ok(await Mediator.Send(
            new GetAlarmByIdQuery { Id = id }, ct));
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(Result<Guid>), 201)]
    public async Task<IActionResult> Create(
        [FromBody] CreateAlarmCommand command,
        CancellationToken ct)
    {
        var result = await Mediator.Send(command, ct);
        if (!result.IsSuccess)
            return BadRequest(result);
        return CreatedAtAction(
            nameof(GetById), new { id = result.Value }, result);
    }
}
```

---

### Bước 5: Xác thực build

```bash
dotnet build SCADA.System.sln
dotnet test SCADA.System.sln
```

---

## Checklist khi tạo Entity mới

- [ ] `Domain/Enums/` — Tạo Enum (nếu có)
- [ ] `Domain/Entities/` — Tạo Entity, kế thừa `BaseEntityAuditable`
- [ ] `Domain/Events/` — Tạo DomainEvent (nếu cần)
- [ ] `Application/DTOs/` — Tạo DTO implements `IMapFrom<Entity>`
- [ ] `Application/Features/{Entity}/Commands/Create/` — Command + Validator + Handler
- [ ] `Application/Features/{Entity}/Commands/Update/` — Command + Validator + Handler
- [ ] `Application/Features/{Entity}/Commands/Delete/` — Command + Handler
- [ ] `Application/Features/{Entity}/Queries/GetAll/` — Query + Handler
- [ ] `Application/Features/{Entity}/Queries/GetById/` — Query + Handler
- [ ] `Infrastructure/Persistence/Configurations/` — Entity Configuration
- [ ] `Infrastructure/Persistence/SCADAContext.cs` — Thêm `DbSet`
- [ ] `WebAPI/Controllers/` — Tạo Controller
- [ ] Build & Test

## Cấu trúc folder khi hoàn thành

```
src/
├── SCADA.System.Domain/
│   ├── Entities/
│   │   ├── Device.cs
│   │   ├── Alarm.cs          ← Mới
│   │   └── RefreshToken.cs
│   └── Enums/
│       ├── DeviceStatus.cs
│       └── AlarmSeverity.cs  ← Mới
│
├── SCADA.System.Application/
│   ├── DTOs/
│   │   ├── DeviceDto.cs
│   │   └── AlarmDto.cs       ← Mới
│   └── Features/
│       └── Alarms/            ← Mới
│           ├── Commands/CreateAlarm/
│           ├── Queries/GetAlarms/
│           └── Queries/GetAlarmById/
│
├── SCADA.System.Infrastructure/
│   └── Persistence/
│       ├── SCADAContext.cs     (+ DbSet<Alarm>)
│       └── Configurations/
│           └── AlarmConfiguration.cs  ← Mới
│
└── SCADA.System.WebAPI/
    └── Controllers/
        └── AlarmsController.cs  ← Mới
```

## Auth Endpoints

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| POST | `/api/auth/register` | Đăng ký tài khoản | No |
| POST | `/api/auth/login` | Đăng nhập | No |
| POST | `/api/auth/refresh-token` | Làm mới access token | No |
| POST | `/api/auth/logout` | Đăng xuất | Yes |
| POST | `/api/auth/change-password` | Đổi mật khẩu | Yes |
| POST | `/api/auth/new-access-token` | Lấy access token mới | No |

## Default Admin

- **Email:** admin@scada.com
- **Password:** Admin@123
- **Role:** Admin

## Cách chạy

```bash
dotnet run --project src/SCADA.System.WebAPI
# Swagger: http://localhost:5000/swagger
# Health:  http://localhost:5000/health
```
