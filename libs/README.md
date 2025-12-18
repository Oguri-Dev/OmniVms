# Librerías Externas

## SDK Hikvision (HCNetSDK)

Este proyecto requiere el SDK de Hikvision para la conexión con cámaras y NVRs.

### Instalación

1. Registrarse en https://open.hikvision.com/
2. Descargar "Device Network SDK" para Windows
3. Extraer el contenido del SDK
4. Copiar las siguientes DLLs a la carpeta de salida del proyecto:

### Archivos Requeridos

```
bin/Debug/net7.0-windows/
??? HCNetSDK.dll
??? HCCore.dll
??? HCPreview.dll
??? PlayCtrl.dll
??? SuperRender.dll
??? AudioRender.dll
??? HCAlarm.dll
??? HCGeneralCfgMgr.dll
??? HCPlayBack.dll
??? HCNetSDKCom/
    ??? AnalyzeData.dll
    ??? AudioIntercom.dll
    ??? HCDisplay.dll
    ??? HCIndustry.dll
    ??? HCVoiceTalk.dll
    ??? ... (otras DLLs del SDK)
```

### Versión Recomendada

- SDK Version: 6.1.x o superior
- Probado con: v6.1.9.4

### Notas Importantes

- Las DLLs son específicas para Windows x64
- Requieren Visual C++ Redistributable 2015-2022
- No redistribuir las DLLs sin autorización de Hikvision
