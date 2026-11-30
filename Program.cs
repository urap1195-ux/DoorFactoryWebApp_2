using System.Text;
using System.Text.Json.Serialization;
using DoorFactoryWebApp.Configuration;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Middleware;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;
using DoorFactoryWebApp.Utils;
using DoorFactoryWebApp.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// ═══════════════════════════════════════════════════════════════════
// ЭТАП 3: MVC + JSON-опции для API (enum-ы строками)
// ═══════════════════════════════════════════════════════════════════
builder.Services
    .AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        // Enum'ы сериализуются строками: "Receipt" вместо 0.
        // На Android-клиенте читаемее и безопаснее к изменениям порядка.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// ═══════════════════════════════════════════════════════════════════
// ЭТАП 3: Swagger для тестирования API из браузера
// ═══════════════════════════════════════════════════════════════════
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DoorFactory API",
        Version = "v1",
        Description = "API для Android-приложения кладовщика"
    });

    // Кнопка Authorize в Swagger UI для вставки JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Вставь JWT без префикса 'Bearer '. Пример: eyJhbGciOi..."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            System.Array.Empty<string>()
        }
    });
});

// Настройка антифоржери для HTTPS
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = ".AspNetCore.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// Настройка политики кук
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.CheckConsentNeeded = context => false;
    options.MinimumSameSitePolicy = SameSiteMode.Strict;
    options.Secure = CookieSecurePolicy.Always;
});

// Регистрация контекста БД
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрация сервисов
builder.Services.AddScoped<IClientService, ClientService>();

builder.Services.AddScoped<IValidator<ClientCreateEditViewModel>, ClientCreateEditViewModelValidator>();

builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddScoped<IValidator<EmployeeCreateEditViewModel>, EmployeeCreateEditViewModelValidator>();

builder.Services.AddScoped<IMaterialCategoryService, MaterialCategoryService>();

builder.Services.AddScoped<IUnitService, UnitService>();

builder.Services.AddScoped<IWarehouseSectionService, WarehouseSectionService>();

builder.Services.AddScoped<IMaterialTypeService, MaterialTypeService>();

builder.Services.AddScoped<IMaterialVariantService, MaterialVariantService>();

builder.Services.AddScoped<ISupplierService, SupplierService>();

builder.Services.AddScoped<IMaterialMovementService, MaterialMovementService>();

// Остальные сервисы регистрируются подобным образом

builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddScoped<IAccountService, AccountService>();

builder.Services.AddScoped<IRoleService, RoleService>();

builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddScoped<IManufacturerService, ManufacturerService>();

builder.Services.AddScoped<IProductCategoryService, ProductCategoryService>();

builder.Services.AddScoped<IProductTypeService, ProductTypeService>();

builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<IActionLogService, ActionLogService>();

builder.Services.AddScoped<ITestingService, TestingService>();

builder.Services.AddScoped<IAutomaticTestExecutorService, AutomaticTestExecutorService>();

builder.Services.AddSingleton<ILoggerService, FileLoggerService>();

builder.Services.AddScoped<ICsvExportService, CsvExportService>();

builder.Services.AddScoped<IInventoryService, InventoryService>();

// ═══════════════════════════════════════════════════════════════════
// ЭТАП 2: JWT — настройки и сервис выдачи токенов
// ═══════════════════════════════════════════════════════════════════
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtSettings = jwtSection.Get<JwtSettings>()
    ?? throw new InvalidOperationException("Секция 'Jwt' в appsettings.json не найдена.");

builder.Services.AddAuthentication(options =>
{
    // По умолчанию — JWT Bearer. MVC работает через сессию и кастомный
    // [AuthorizeRoleName] (это IAuthorizationFilter, а не [Authorize]),
    // поэтому на MVC это никак не влияет.
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.Secret)),
        ClockSkew = TimeSpan.Zero   // убираем 5-минутный дефолтный допуск
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse();

            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsync("{\"message\": \"Сессия истекла. Пожалуйста, войдите заново.\"}");
        }
    };
});

// Настройка сессий
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ═══════════════════════════════════════════════════════════════════
// ЭТАП 3: Swagger UI — только в Development
// ═══════════════════════════════════════════════════════════════════
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "DoorFactory API v1");
        options.RoutePrefix = "swagger";  // UI доступен по /swagger
    });
}

// Добавляем middleware для обработки исключений
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

// Настройка раздачи APK файлов
var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
provider.Mappings[".apk"] = "application/vnd.android.package-archive";

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider
});

app.UseRouting();

app.UseSession();

// ═══════════════════════════════════════════════════════════════════
// ЭТАП 2: UseAuthentication — строго ДО UseAuthorization
// ═══════════════════════════════════════════════════════════════════
app.UseAuthentication();

app.UseMiddleware<ActionLoggingMiddleware>();

// Глобальный перехватчик для MVC (возвращает HTML)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Перехватчик для API (возвращает JSON)
app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), appBuilder =>
{
    appBuilder.Use(async (context, next) =>
    {
        try
        {
            await next();
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var response = new
            {
                message = "Внутренняя ошибка сервера",
                detail = app.Environment.IsDevelopment() ? ex.Message : null
            };

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    });
});

app.UseCookiePolicy();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ═══════════════════════════════════════════════════════════════════
// ЭТАП 3: MapControllers — для [ApiController] с атрибутными роутами
// (/api/v1/*). Не заменяет MapControllerRoute — дополняет.
// ═══════════════════════════════════════════════════════════════════
app.MapControllers();

// SEED: СОЗДАНИЕ АДМИНИСТРАТОРА (ВЫПОЛНЯЕТСЯ 1 РАЗ)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // 1. Создаём начальные роли, если их нет
    var adminRole = context.Roles.FirstOrDefault(r => r.Name == "Admin");
    if (adminRole == null)
    {
        adminRole = new Role { Name = "Admin", Description = "Полный доступ к системе" };
        context.Roles.Add(adminRole);
    }

    context.SaveChanges(); // Сохраняем, чтобы получить Id

    // 2. Проверяем, существует ли уже аккаунт администратора
    if (!context.Accounts.Any(a => a.Username == "admin"))
    {
        // 3. Создаём сотрудника-администратора, если его нет
        var adminEmployee = context.Employees.FirstOrDefault(e => e.FullName == "Администратор");
        if (adminEmployee == null)
        {
            adminEmployee = new Employee
            {
                FullName = "Администратор",
                Position = "Администратор системы",
                Phone = "+7 999 123 45 67",
                Email = "admin@doorfactory.ru",
                HireDate = DateTime.UtcNow,
                IsActive = true
            };
            context.Employees.Add(adminEmployee);
            context.SaveChanges();
        }

        // 4. Создаём учётную запись администратора
        var adminAccount = new Account
        {
            Username = "admin",
            PasswordHash = PasswordHasher.HashPassword("admin123"),
            RoleId = adminRole.RoleId, // используем Id из БД
            EmployeeId = adminEmployee.EmployeeId
        };
        context.Accounts.Add(adminAccount);
        context.SaveChanges();

        Console.WriteLine("✅ Администратор создан: логин admin, пароль admin123");
    }
    else
    {
        Console.WriteLine("ℹ️ Администратор уже существует");
    }

    TestDataSeeder.Seed(context);
    Console.WriteLine("✅ Разделы тестирования и тест-кейсы засеяны");
}

app.Run();