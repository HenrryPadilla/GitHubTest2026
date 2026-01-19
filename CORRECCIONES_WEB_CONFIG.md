# ✅ CORRECCIONES APLICADAS AL web.config

## 🔧 PROBLEMAS IDENTIFICADOS Y SOLUCIONADOS

### ❌ PROBLEMA 1: Regla de URL Rewrite innecesaria
**Causa**: URL Rewrite a localhost:5000 era para reverse proxy
**Solución**: ✅ REMOVIDA - No necesitamos proxy porque usamos InProcess

### ❌ PROBLEMA 2: system.webServer duplicado
**Causa**: Etiqueta anidada dentro de sí misma
**Solución**: ✅ SIMPLIFICADO - Una sola sección system.webServer

### ❌ PROBLEMA 3: Configuración inconsistente de AspNetCore
**Antes**: 
```xml
processPath="dotnet" arguments=".\GitHubTest2026.dll" hostingModel="inprocess"
```
**Problema**: Mezcla OutOfProcess (dotnet.exe) con InProcess
**Después**: 
```xml
processPath="%LAUNCHER_PATH%" arguments="%LAUNCHER_ARGS%" hostingModel="inprocess"
```
**Solución**: ✅ CORREGIDO - Usa las variables de IIS automáticamente

### ❌ PROBLEMA 4: Etiquetas heredadas de ASP clásico
**Causa**: `<asp sessionTimeout="20" />` no aplica a .NET Core
**Solución**: ✅ REMOVIDA

---

## 📝 WEB.CONFIG NUEVO (LIMPIO Y CORRECTO)

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <!-- Módulo ASP.NET Core V2 para hosting InProcess -->
      <aspNetCore processPath="%LAUNCHER_PATH%" arguments="%LAUNCHER_ARGS%" 
                  stdoutLogEnabled="true" stdoutLogFile=".\logs\stdout" 
                  hostingModel="inprocess" />
      
      <!-- Permitir extensiones necesarias -->
      <security>
        <requestFiltering>
          <fileExtensions>
            <add fileExtension=".json" allowed="true" />
          </fileExtensions>
        </requestFiltering>
      </security>
      
      <!-- Tipos MIME para archivos estáticos de Swagger -->
      <staticContent>
        <mimeMap fileExtension=".json" mimeType="application/json" />
        <mimeMap fileExtension=".js" mimeType="application/javascript" />
        <mimeMap fileExtension=".css" mimeType="text/css" />
      </staticContent>
      
      <!-- Headers de seguridad -->
      <httpProtocol>
        <customHeaders>
          <add name="X-Content-Type-Options" value="nosniff" />
        </customHeaders>
      </httpProtocol>
    </system.webServer>
  </location>
</configuration>
```

---

## 🎯 CARACTERÍSTICAS DEL web.config CORREGIDO

✅ **Hosting InProcess**: El módulo AspNetCoreModuleV2 gestiona todo automáticamente
✅ **Sin reverse proxy**: No necesitamos reescritura de URLs
✅ **Sin duplicados**: Una sola sección system.webServer
✅ **XML válido**: Estructura correcta, sin errores de esquema
✅ **Logs habilitados**: stdoutLogEnabled="true" para diagnóstico
✅ **MIME types correctos**: JSON, JS, CSS para Swagger funcionan
✅ **Sin legacy code**: Removidas etiquetas de ASP clásico

---

## 🚀 PASOS PARA APLICAR EN IIS

### **Paso 1: Detener el Sitio**
```powershell
# En IIS Manager
1. Haz clic en el sitio "GitHubTest2026"
2. Haz clic en "Detener" (panel derecho)
```

### **Paso 2: Reemplazar web.config**
```powershell
# Como administrador
$source = "C:\Users\74106.HN\Documents\DesarrolloBP\GitHubCopilotTest\AplicacionTEST_Final\BackEnd\GitHubTest2026\web.config"
$dest = "C:\Publicaciones\GitHubTest2026\web.config"

Copy-Item $source -Destination $dest -Force
Write-Host "web.config reemplazado correctamente"
```

### **Paso 3: Reiniciar IIS**
```powershell
iisreset /restart
```

### **Paso 4: Verificar en el Navegador**
```
http://10.40.5.232/swagger/index.html
```

---

## ✨ RESULTADO ESPERADO

✅ Swagger UI aparece correctamente
✅ Puedes hacer login en `/api/auth/login`
✅ Puedes acceder a `/api/auth/bp-login` con JWT
✅ Sin errores HTTP 500.19
✅ Los logs se guardan en `C:\Publicaciones\GitHubTest2026\logs\`

---

## 🆘 SI SIGUE DANDO ERROR

1. **Revisa los logs**:
   ```powershell
   Get-Content "C:\Publicaciones\GitHubTest2026\logs\stdout_*.log" -Tail 50
   ```

2. **Revisa Event Viewer**:
   - Windows Logs → Application
   - Busca errores de .NET

3. **Verifica permisos**:
   ```powershell
   icacls "C:\Publicaciones\GitHubTest2026" /grant "IIS AppPool\GitHubTest2026:(OI)(CI)F" /T
   ```

4. **Reinicia el App Pool**:
   ```powershell
   iisreset /apppool:GitHubTest2026 /restart
   ```

---

## 📋 CHECKLIST FINAL

- [ ] web.config reemplazado en `C:\Publicaciones\GitHubTest2026\`
- [ ] IIS reiniciado (`iisreset /restart`)
- [ ] Sitio iniciado en IIS Manager
- [ ] Abierto: http://10.40.5.232/swagger/index.html
- [ ] Swagger UI visible
- [ ] Probado login en `/api/auth/login`
- [ ] Probado BPLogin en `/api/auth/bp-login`

¡Listo! 🎉
