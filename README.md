# Sistema de Gestión de Pizzería - Arquitectura de Software

Proyecto académico de Arquitectura de Software (UPB) que implementa un sistema completo de gestión para una cadena de pizzerías aplicando patrones de diseño GoF, principios SOLID y Domain-Driven Design (DDD).

## 🏗️ Arquitectura

### Capas
```
Consola (UI)
↓
Servicios (Application Services)
↓
Domain (Entidades, Agregados, Value Objects)
↑
Repositorios (Persistencia abstraída)
↑
Patrones (State, Observer, Command, Memento)
```

### Tecnologías
- **.NET 9.0** (SDK 9.0.314)
- **C# 13**
- **Consola multiplataforma** (Windows, macOS, Linux)

## 📋 Requisitos Previos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) instalado
- Terminal o PowerShell
- Editor de código (VS Code recomendado, opcional)

### Verificar instalación de .NET
```bash
dotnet --version
```
Debe devolver `9.0.x`

## 🚀 Instalación y Ejecución

### 1. Clonar el repositorio
```bash
git clone https://github.com/daviddelacuesta123/Pizzeria.git
cd Pizzeria
```

### 2. Compilar el proyecto
```bash
dotnet build Pizzeria/Pizzeria.csproj
```

### 3. Ejecutar la aplicación
```bash
dotnet run --project Pizzeria/Pizzeria.csproj
```

O entrar a la carpeta del proyecto y ejecutar directamente:
```bash
cd Pizzeria
dotnet run
```

## 🎮 Uso del Sistema

### Menú Principal
Al ejecutar, aparecen dos opciones:
1. **Consola Administrador** - Panel de gerencia
2. **Consola Franquicia** - Operación de franquicia

### Flujo de Pedido (Consola Franquicia)
1. Seleccionar **"Nuevo pedido"**
2. Registrar cliente (nombre, teléfono, email, fecha de nacimiento) o buscar uno existente
3. Elegir tipo de pedido: **Local (mesa)** / Domicilio / Rappi
4. Para pedido local: seleccionar mesa disponible → queda abierta
5. Agregar productos desde **"Agregar a mesa abierta"**:
   - **Pizza**: Tipo (Normal/Estofada) + Tamaño + Extras opcionales (Decorator)
   - **Bebida**: Gaseosa, Agua, Cerveza
   - **Entrada**: Palitos de ajo, Alitas BBQ, Ensalada
   - **Postre**: Tiramisú, Brownie, Helado
6. Cuando la mesa quiera pagar: **"Cerrar mesa y pagar"**
   - Muestra resumen de productos
   - Aplica descuento de cumpleaños (10%) si aplica
   - Permite canjear puntos de fidelización
   - Genera e imprime factura electrónica DIAN

### Panel de Administrador
- Ver reportes de franquicia
- Ver reporte consolidado de empresa
- Alertas de stock bajo
- Listado de franquicias

## 🎨 Patrones de Diseño Implementados

### Creacionales
- **Builder** - Construcción paso a paso de pizzas (`PizzaNormalBuilder`, `PizzaEstofadaBuilder`)
- **Factory Method** - Creación polimórfica de pedidos (`IPedidoFactory`)

### Estructurales
- **Decorator** - Agregar ingredientes extra a pizzas (`QuesoExtra`, `Tocineta`, `Champinones`)

### Comportamiento
- **State** - Estados de pizza en cocina (6 estados: Recibida → Preparación → Horno → Lista → EnCamino)
- **Observer** - Notificaciones de eventos (`NotificadorCliente`, `NotificadorStockBajo`)
- **Command** - Comandos de cocina con Undo (`PrepararPizzaCommand`, `ReabastecerInsumoCommand`)
- **Memento** - Snapshots de pedidos para restaurar estados

## 🏛️ Principios SOLID

- **S** (Single Responsibility) - Servicios especializados por dominio
- **O** (Open/Closed) - Factories permiten agregar tipos sin modificar código existente
- **L** (Liskov Substitution) - Subclases sustituibles por clases base sin romper contratos
- **I** (Interface Segregation) - Interfaces pequeñas y enfocadas
- **D** (Dependency Inversion) - Servicios dependen de abstracciones vía inyección de dependencias

## 🎯 Domain-Driven Design (DDD)

### Aggregate Roots
Marcados con `IAggregateRoot`:
- `Empresa`
- `Franquicia`
- `Pedido`
- `OrdenCompra`
- `Factura`

### Value Objects
Tipos inmutables con validación (`sealed record`):
- `Dinero` - Monto + Moneda con operaciones protegidas
- `Nit` - NIT validado (8-11 dígitos)
- `Telefono` - Teléfono validado (7-15 dígitos)
- `Direccion` - Calle + Ciudad + Referencia opcional

### Repositorios
Abstracción de persistencia:
- `IPedidoRepository`
- `IFranquiciaRepository`
- `IOrdenCompraRepository`
- `IFacturaRepository`

Implementaciones en memoria (`*RepositoryEnMemoria`) intercambiables por SQL/EF sin tocar lógica de negocio.

## 📊 Estructura del Proyecto

```
Pizzeria/                         ← raíz del repositorio
├── README.md
├── .gitignore
├── Arq de software.slnx          ← archivo de solución
└── Pizzeria/                     ← proyecto C#
    ├── Pizzeria.csproj
    ├── Program.cs
    ├── Domain/
    │   ├── Clientes/             # Cliente
    │   ├── Facturacion/          # Factura, ResolucionDIAN, Reportes
    │   ├── Inventario/           # Mesa, Insumo, StockInsumo, OrdenCompra
    │   ├── Organizacion/         # Empresa, Franquicia, Empleados
    │   ├── Pagos/                # IMedioPago, Efectivo, Tarjeta, etc.
    │   ├── Pedidos/              # IPedido, Pedido, Local, Domicilio, Rappi
    │   │   ├── Factories/        # IPedidoFactory + 3 implementaciones
    │   │   └── Mementos/         # PedidoMemento, HistorialPedidos
    │   ├── Productos/            # Producto, Pizza, Bebida, Entrada, Postre
    │   │   ├── Builders/         # IPizzaBuilder, DirectorPizza
    │   │   └── Decorators/       # PizzaDecorator, QuesoExtra, etc.
    │   ├── Shared/               # IAggregateRoot (marker interface)
    │   └── ValueObjects/         # Dinero, Nit, Telefono, Direccion
    ├── Eventos/                  # Domain Events (5 eventos)
    ├── Patrones/
    │   ├── Command/              # ICommand, Cocina, Commands
    │   ├── Observer/             # ISujeto<T>, IObservador<T>, Notificadores
    │   └── States/               # IEstadoPizza + 6 estados concretos
    ├── Repositorios/
    │   ├── Interfaces/           # IRepository<T> + 4 específicos
    │   └── EnMemoria/            # 4 implementaciones en memoria
    ├── Servicios/                # Application Services
    │   └── Interfaces/           # Interfaces de servicios
    └── Consola/                  # ConsolaAdministrador, ConsolaFranquicia
```

## 📐 Diagrama de Arquitectura

El diagrama Mermaid completo está en `PizzeriaArchitecturaV3.mermaid`. Para visualizarlo:

1. Abre [Mermaid Live Editor](https://mermaid.live)
2. Copia el contenido del archivo `.mermaid`
3. Exporta como PNG/SVG

O visualiza directamente en GitHub (soporta Mermaid nativo).

## 👥 Autores

**Proyecto académico UPB - Arquitectura de Software**
- Edgar F. Martínez Torres
- Nicolás Castrillón
- David de la Cuesta

## 📝 Licencia

Proyecto académico - Universidad Pontificia Bolivariana (UPB)

---

**Fecha de entrega:** Mayo 2026  
**Asignatura:** Tópicos Avanzados de Base de Datos (NRC 25612/26025)
