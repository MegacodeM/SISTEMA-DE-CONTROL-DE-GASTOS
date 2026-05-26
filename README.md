# 💰 Control de Gastos — Guía de Instalación

## Requisitos previos
- Visual Studio 2022 (v17.8+) con carga de trabajo **ASP.NET y desarrollo web**
- .NET 10 SDK → https://dotnet.microsoft.com/download/dotnet/10.0
- SQL Server LocalDB (incluido con Visual Studio) o SQL Server Express

---

## ▶️ PASOS PARA CORRER EN VISUAL STUDIO

### 1. Abrir la solución
```
Archivo → Abrir → Proyecto o Solución → selecciona ControlGastos.sln
```

### 2. Restaurar paquetes NuGet
```
Clic derecho en la solución → Restaurar paquetes NuGet
```
O en terminal:
```bash
dotnet restore
```

### 3. Configurar la cadena de conexión
En `ControlGastos.Web/appsettings.json` está preconfigurado para **LocalDB**:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ControlGastosDb;Trusted_Connection=True"
```
Si usas SQL Server Express, cambia a:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=ControlGastosDb;Trusted_Connection=True"
```

### 4. Crear la migración y la base de datos
En **Package Manager Console** (Herramientas → Administrador de paquetes NuGet → Consola):
```powershell
Add-Migration InitialCreate -Project ControlGastos.Infrastructure -StartupProject ControlGastos.Web
Update-Database -Project ControlGastos.Infrastructure -StartupProject ControlGastos.Web
```
O con CLI:
```bash
cd ControlGastos
dotnet ef migrations add InitialCreate --project ControlGastos.Infrastructure --startup-project ControlGastos.Web
dotnet ef database update --project ControlGastos.Infrastructure --startup-project ControlGastos.Web
```

### 5. Establecer proyecto de inicio
Clic derecho en `ControlGastos.Web` → **Establecer como proyecto de inicio**

### 6. Ejecutar la aplicación
Presiona **F5** o el botón ▶️ verde en Visual Studio

---

## 🔐 Usuario demo (creado automáticamente al iniciar)
| Campo | Valor |
|-------|-------|
| Email | demo@controlgastos.com |
| Password | Demo@123456 |

---

## 🧪 Ejecutar pruebas
```
Menú Test → Ejecutar todas las pruebas
```
O en terminal:
```bash
dotnet test
```

---

## 📁 Estructura del proyecto
```
ControlGastos/
├── ControlGastos.Domain/
│   ├── Entities/       → Categoria, Transaccion
│   ├── Enums/          → TipoCategoria
│   └── Interfaces/     → IGenericRepository, IUnitOfWork
├── ControlGastos.Infrastructure/
│   ├── Data/           → GastosDbContext, ApplicationUser
│   ├── Repositories/   → GenericRepository, UnitOfWork
│   ├── Migrations/     → (generadas por EF Core)
│   └── Seeders/        → DataSeeder
├── ControlGastos.Web/
│   ├── Controllers/    → Home, Categorias, Transacciones, Account
│   ├── DTOs/           → CategoriaDto, TransaccionDto
│   ├── Mappings/       → MappingProfile (AutoMapper)
│   ├── Views/          → Todas las vistas Razor
│   └── wwwroot/        → CSS, JS personalizados
└── ControlGastos.Tests/
    └── TransaccionTests.cs  → 7 pruebas unitarias (MSTest + Moq)
```

---

## ✨ Características implementadas
- ✅ Arquitectura Limpia (Domain / Infrastructure / Web)
- ✅ ASP.NET Core Identity + autenticación por cookies
- ✅ Multi-tenant básico (cada usuario ve solo sus datos)
- ✅ Repositorio genérico + Unit of Work con transacciones
- ✅ AutoMapper para DTOs
- ✅ Paginación con X.PagedList
- ✅ Dashboard con Chart.js (gráfico circular)
- ✅ Validaciones DataAnnotations en español
- ✅ jQuery Validation Unobtrusive (lado cliente)
- ✅ Notificaciones toast con animaciones
- ✅ Diseño dark glassmorphism con animaciones CSS
- ✅ Seeding automático de datos demo
- ✅ 7 pruebas unitarias (MSTest + Moq)
