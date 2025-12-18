# OmniVMS

Sistema de gestión de video (VMS) desarrollado en C# con WinForms para .NET 7.

## Características

- ?? Visualización de streams de cámaras IP (Hikvision)
- ?? Control PTZ completo (Pan, Tilt, Zoom, Focus, Wiper, Presets)
- ??? Gestión de múltiples pantallas
- ?? Integración Modbus para automatización de alimentación
- ?? Telemetría MQTT en tiempo real
- ?? Monitoreo de hardware del servidor (CPU, GPU, RAM, Red)
- ??? Gestión de NVRs y cámaras
- ?? Sistema de usuarios y permisos
- ?? Integración con sistemas de alimentación acuícola

## Requisitos Previos

- Windows 10/11
- .NET 7 SDK
- Visual Studio 2022
- **SDK Hikvision** (no incluido - ver instrucciones abajo)

## Instalación

### 1. Clonar el repositorio

```bash
git clone https://github.com/Oguri-Dev/OmniVms.git
cd OmniVms
```

### 2. Instalar SDK Hikvision

> ?? **IMPORTANTE**: Las librerías del SDK de Hikvision NO están incluidas en este repositorio por restricciones de licencia.

1. Registrarse en [Hikvision Open Platform](https://open.hikvision.com/)
2. Descargar "Device Network SDK" para Windows
3. Copiar las DLLs requeridas a la carpeta de salida del proyecto (`bin/Debug/net7.0-windows/`)

**DLLs requeridas:**
- `HCNetSDK.dll`
- `HCCore.dll`
- `HCPreview.dll`
- `PlayCtrl.dll`
- `HCNetSDKCom/` (carpeta completa)

### 3. Configurar Base de Datos

El sistema requiere una base de datos MySQL/MariaDB. La configuración se realiza desde la interfaz de la aplicación o mediante la tabla `configuracion` en la base de datos.

### 4. Compilar y Ejecutar

```bash
dotnet restore
dotnet build
dotnet run
```

O abrir `PTZManagement.sln` en Visual Studio 2022.

## Estructura del Proyecto

```
PTZManagement/
??? Clases/              # Modelos de datos (Camara, Nvr, Grilla, etc.)
??? Componentes/         # Controles personalizados (Reproductor, PanelCanalesNVR)
??? Conexiones/          # Gestión de conexiones (DB, MQTT, Modbus)
??? ControladoresDB/     # Acceso a base de datos
??? CustomUserControls/  # UserControls personalizados
??? Interfaces/          # Contratos de interfaces
??? images/              # Recursos gráficos
??? Main.cs              # Formulario principal
??? Secondary.cs         # Pantallas secundarias
??? Login.cs             # Autenticación
??? CHCNetSDK.cs         # Wrapper P/Invoke para SDK Hikvision
```

## Funcionalidades Principales

### Visualización de Cámaras
- Soporte para grillas configurables
- Múltiples pantallas simultáneas
- Maximización de celdas y pantalla completa
- Drag & Drop de cámaras desde árbol de categorías

### Control PTZ
- Movimiento en 8 direcciones
- Zoom In/Out
- Focus In/Out
- Presets (guardar y llamar)
- Wiper y luces

### Sistema de Alimentación
- Integración con selectoras y dosificadores
- Modo Modbus Slave
- Modo conexión a base de datos externa
- Movimiento automático de cámaras PTZ según alimentación

### Telemetría
- Conexión a brokers MQTT
- Visualización de datos en tiempo real sobre video
- Configuración de posición y estilo

## Seguridad

- **NO** commitear credenciales en el código
- Las contraseñas de NVR/cámaras se almacenan en la base de datos
- Usar variables de entorno para configuración sensible en producción

## Tecnologías Utilizadas

- .NET 7 (WinForms)
- Guna.UI2.WinForms (UI moderna)
- LibreHardwareMonitor (monitoreo de hardware)
- NModbus (comunicación Modbus)
- MQTTnet (telemetría MQTT)
- MySQL Connector (base de datos)

## Autor

Desarrollado por [Oguri-Dev](https://github.com/Oguri-Dev)

## Licencia

Uso privado. Consultar con el autor para distribución.
