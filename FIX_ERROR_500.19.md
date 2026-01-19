# 🔧 GUÍA RÁPIDA - Reparar el Error HTTP 500.19 en IIS

## ❌ Error Actual
```
Error HTTP 500.19 - Internal Server Error
Archivo de configuración: C:\Publicaciones\GitHubTest2026\web.config
```

## ✅ Solución - 3 Pasos Simples

### **Paso 1: En IIS Manager - Detener el Sitio**
```
1. Abre IIS Manager (inetmgr)
2. Haz clic en "Sitios" → "GitHubTest2026"
3. Click en "Detener" (lado derecho)
4. Espera a que diga "Detenido"
```

### **Paso 2: Reemplazar web.config**
```powershell
# Ejecuta como administrador en PowerShell
Copy-Item "C:\Users\74106.HN\Documents\DesarrolloBP\GitHubCopilotTest\AplicacionTEST_Final\BackEnd\GitHubTest2026\web.config" -Destination "C:\Publicaciones\GitHubTest2026\web.config" -Force
```

**O manualmente:**
- Ve a: `C:\Publicaciones\GitHubTest2026\`
- Elimina el archivo `web.config` viejo
- Copia el archivo `web.config` nuevo desde: `C:\Users\74106.HN\Documents\DesarrolloBP\GitHubCopilotTest\AplicacionTEST_Final\BackEnd\GitHubTest2026\`

### **Paso 3: Reiniciar el Sitio en IIS**
```
1. En IIS Manager, haz clic en el sitio "GitHubTest2026"
2. Click en "Iniciar" (lado derecho)
3. Espera a que diga "Iniciado" (estado verde)
4. Abre el navegador: http://10.40.5.232/swagger/index.html
```

---

## 📋 Verificación

**Si ves Swagger correctamente:**
✅ El error está resuelto
✅ Puedes hacer login en `/swagger`
✅ Todos los endpoints funcionan

**Si sigue dando error:**
- Abre el **Event Viewer** de Windows
- Ve a: **Windows Logs → Application**
- Busca errores recientes relacionados con .NET
- Anota el error exacto

---

## 🆘 Si Sigue Fallando

### Opción A: Limpiar y reiniciar
```powershell
# Como administrador
iisreset /restart
```

### Opción B: Verificar permisos
```powershell
# Dar permisos totales al App Pool
icacls "C:\Publicaciones\GitHubTest2026" /grant "IIS AppPool\GitHubTest2026:(OI)(CI)F" /T
```

### Opción C: Crear el sitio desde cero
1. En IIS, elimina el sitio "GitHubTest2026"
2. Crea un nuevo sitio:
   - **Nombre**: GitHubTest2026
   - **App Pool**: GitHubTest2026 (con .NET CLR version = "No Managed Code")
   - **Ruta física**: `C:\Publicaciones\GitHubTest2026\`
   - **Binding**: `http`, puerto `80`
3. Reinicia IIS

---

## 📝 Contenido del web.config Correcto

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <aspNetCore processPath="dotnet" arguments=".\GitHubTest2026.dll" 
                  stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" 
                  hostingModel="inprocess" />
      <security>
        <requestFiltering>
          <fileExtensions>
            <add fileExtension=".json" allowed="true" />
          </fileExtensions>
        </requestFiltering>
      </security>
      <staticContent>
        <mimeMap fileExtension=".json" mimeType="application/json" />
        <mimeMap fileExtension=".js" mimeType="application/javascript" />
        <mimeMap fileExtension=".css" mimeType="text/css" />
      </staticContent>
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

## ✨ Después de Arreglarlo

Una vez que Swagger funcione, prueba los endpoints:

```bash
# 1. Health Check
curl http://10.40.5.232/api/status

# 2. Login
curl -X POST http://10.40.5.232/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"usuario":"test","contraseña":"Test123!"}'

# 3. Usuarios en Swagger
Abre: http://10.40.5.232/swagger/index.html
```

---

## 📞 ¡Listo!

Si después de estos pasos sigue fallando, dame el error exacto del **Event Viewer**.
