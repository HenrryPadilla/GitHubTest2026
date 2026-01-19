# 🔍 Diagnóstico de Conectividad SOAP - BPAutenticacion

## Problema Identificado

**Error**: 404 NotFound  
**URL Intentada**: `https://wsBPAutenticacion.banpais.hn/BPLogin.asmx`  
**Conclusión**: El endpoint SOAP no existe en esa ruta

---

## 📋 URLs para Probar

Las siguientes son las URL más comunes para servicios SOAP. Por favor, prueba estas alternativas:

### Opción 1: URL base sin ruta
```
https://wsBPAutenticacion.banpais.hn/
```

### Opción 2: Endpoint sin extensión
```
https://wsBPAutenticacion.banpais.hn/BPLogin
```

### Opción 3: Con /service/
```
https://wsBPAutenticacion.banpais.hn/service/BPLogin
```

### Opción 4: Con /Services/
```
https://wsBPAutenticacion.banpais.hn/Services/BPLogin
```

### Opción 5: Con /soap/
```
https://wsBPAutenticacion.banpais.hn/soap/BPLogin
```

### Opción 6: Con /webservice/
```
https://wsBPAutenticacion.banpais.hn/webservice/BPLogin
```

### Opción 7: Checar el WSDL directamente
```
https://wsBPAutenticacion.banpais.hn/?wsdl
https://wsBPAutenticacion.banpais.hn/BPLogin?wsdl
https://wsBPAutenticacion.banpais.hn/BPLogin.asmx?wsdl
```

---

## 🧪 Cómo Probar Desde PowerShell

### Comando para descubrir el WSDL
```powershell
$url = "https://wsBPAutenticacion.banpais.hn/?wsdl"
try {
    $response = Invoke-WebRequest -Uri $url -UseBasicParsing
    Write-Host "Status: $($response.StatusCode)"
    Write-Host "Respuesta:`n$($response.Content)"
} catch {
    Write-Host "Error: $($_.Exception.Message)"
}
```

### Comando para probar SOAP directo
```powershell
$url = "https://wsBPAutenticacion.banpais.hn/BPLogin"
$soapBody = @"
<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
    <soap:Body>
        <BPLogin xmlns="https://wsBPAutenticacion.banpais.hn/">
            <usuario>74106</usuario>
            <password>Tecnologia2026.</password>
            <group>app_balcam</group>
        </BPLogin>
    </soap:Body>
</soap:Envelope>
"@

try {
    $response = Invoke-WebRequest -Uri $url -Method POST -ContentType "text/xml" -Body $soapBody -UseBasicParsing
    Write-Host "Status: $($response.StatusCode)"
    Write-Host "Respuesta:`n$($response.Content)"
} catch {
    Write-Host "Error: $($_.Exception.Message)"
    Write-Host "Status: $($_.Exception.Response.StatusCode)"
}
```

---

## 📞 Información a Solicitar a BANPAIS

1. **URL exacta del endpoint SOAP** (ej: https://...)
2. **Nombre del método SOAP** (¿es BPLogin?)
3. **Archivo WSDL** o documentación SOAP
4. **Estructura exacta de parámetros** esperados
5. **Header SOAPAction** correcto
6. **Namespace** del servicio

---

## 🔧 Solución Temporal

Mientras obtienes la URL correcta, puedes actualizar manualmente en el código:

**Archivo**: `Services/BPAuthenticationService.cs` (línea 31)

```csharp
private const string BPAuthServiceUrl = "https://wsBPAutenticacion.banpais.hn/"; // ← CAMBIAR ESTA URL
```

Reemplaza con la URL correcta que proporcione BANPAIS.

---

## ✅ Pasos para Resolver

1. **Obtener URL correcta** de BANPAIS
2. **Actualizar** en `BPAuthenticationService.cs` línea 31
3. **Recompilar** con `dotnet build`
4. **Ejecutar** con `dotnet run`
5. **Probar** nuevamente con curl

---

## 📝 Log Actual

```
Autenticando usuario 74106 en grupo app_balcam
URL de destino: https://wsBPAutenticacion.banpais.hn/
Start processing HTTP request POST https://wsbpautenticacion.banpais.hn/BPLogin.asmx
Sending HTTP request POST https://wsbpautenticacion.banpais.hn/BPLogin.asmx
Received HTTP response headers after 1256.9079ms - 404
End processing HTTP request after 1266.3241ms - 404
Error al llamar BPLogin: Status=NotFound
```

**Nota**: La URL está siendo convertida a minúsculas por el cliente HTTP (wsbpautenticacion en lugar de wsBPAutenticacion), pero eso no debería afectar.

---

**Próximo paso**: Proporciona la URL correcta del servicio SOAP de BPAutenticacion.
