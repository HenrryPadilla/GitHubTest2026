namespace GitHubTest2026.Services;

using System.Xml;
using System.Xml.Linq;

/// <summary>
/// Interfaz para el servicio de autenticación con BPAutenticacion
/// </summary>
public interface IBPAuthenticationService
{
    /// <summary>
    /// Autentica un usuario contra el servicio web SOAP de BPAutenticacion
    /// </summary>
    Task<(bool Valido, string? NombreUsuario, string? UsuarioAD, string? CodigoEmpleado, string? Mensaje)> AuthenticateAsync(
        string usuario,
        string contraseña,
        string grupo
    );
}

/// <summary>
/// Servicio para consumir el Web Service SOAP de BPAutenticacion
/// </summary>
public class BPAuthenticationService : IBPAuthenticationService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BPAuthenticationService> _logger;
    
    // URL correcta del servicio SOAP de BPAutenticacion (ambiente de pruebas)
    private const string BPAuthServiceUrl = "https://wsbpautenticacionpu.banpais.hn/wsBPAutenticacion.asmx";

    public BPAuthenticationService(HttpClient httpClient, ILogger<BPAuthenticationService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// Construye el envelope SOAP para la llamada a BPLogin
    /// </summary>
    private string BuildSoapRequest(string usuario, string contraseña, string grupo)
    {
        var soapRequest = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:wsb=""https://wsBPAutenticacion.banpais.hn/"">
   <soapenv:Header/>
   <soapenv:Body>
      <wsb:BPLogin>
         <wsb:usuario>{SecurityHelper.EscapeXml(usuario)}</wsb:usuario>
         <wsb:contraseña>{SecurityHelper.EscapeXml(contraseña)}</wsb:contraseña>
         <wsb:grupoAD>{SecurityHelper.EscapeXml(grupo)}</wsb:grupoAD>
         <wsb:Aplicacion></wsb:Aplicacion>
      </wsb:BPLogin>
   </soapenv:Body>
</soapenv:Envelope>";

        return soapRequest;
    }

    /// <summary>
    /// Extrae la respuesta del XML SOAP
    /// </summary>
    private (bool Valido, string? NombreUsuario, string? UsuarioAD, string? CodigoEmpleado, string? Mensaje) ParseSoapResponse(string responseBody)
    {
        try
        {
            _logger.LogDebug($"Parseando respuesta SOAP:\n{responseBody}");
            
            var doc = XDocument.Parse(responseBody);
            
            // Buscar el elemento Respuesta dentro del diffgram
            var respuestaElement = doc.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "Respuesta");

            if (respuestaElement == null)
            {
                _logger.LogWarning("No se encontró elemento Respuesta en la respuesta SOAP");
                return (false, null, null, null, "Respuesta inválida del servidor");
            }

            // Extraer valores sin namespace (funciona mejor con diffgram)
            var validoStr = respuestaElement.Element("Valido")?.Value ?? "false";
            var valido = validoStr.ToLower() == "true";
            
            var mensaje = respuestaElement.Element("Mensaje")?.Value;
            var nombreUsuario = respuestaElement.Element("NombreUsuario")?.Value;
            var usuarioAD = respuestaElement.Element("UsuarioAD")?.Value;
            var codigoEmpleado = respuestaElement.Element("CodigoEmpleado")?.Value;

            _logger.LogInformation($"Respuesta SOAP parseada: Valido={valido}, Usuario={nombreUsuario}");

            return (valido, nombreUsuario, usuarioAD, codigoEmpleado, mensaje);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al parsear respuesta SOAP: {ex.Message}\nStack: {ex.StackTrace}");
            return (false, null, null, null, $"Error al procesar respuesta: {ex.Message}");
        }
    }

    /// <summary>
    /// Autentica un usuario contra BPAutenticacion
    /// </summary>
    public async Task<(bool Valido, string? NombreUsuario, string? UsuarioAD, string? CodigoEmpleado, string? Mensaje)> AuthenticateAsync(
        string usuario,
        string contraseña,
        string grupo)
    {
        try
        {
            _logger.LogInformation($"Autenticando usuario {usuario} en grupo {grupo}");
            _logger.LogInformation($"URL de destino: {BPAuthServiceUrl}");

            // Construir request SOAP
            var soapRequest = BuildSoapRequest(usuario, contraseña, grupo);
            _logger.LogDebug($"SOAP Request:\n{soapRequest}");

            // Crear request
            var request = new HttpRequestMessage(HttpMethod.Post, BPAuthServiceUrl)
            {
                Content = new StringContent(soapRequest, System.Text.Encoding.UTF8, "text/xml")
            };

            // Agregar header SOAPAction
            request.Headers.Add("SOAPAction", "https://wsBPAutenticacion.banpais.hn/BPLogin");
            _logger.LogDebug($"Headers: SOAPAction=https://wsBPAutenticacion.banpais.hn/BPLogin");

            // Ejecutar request
            _logger.LogInformation($"Enviando SOAP request a {BPAuthServiceUrl}...");
            var response = await _httpClient.SendAsync(request);

            _logger.LogInformation($"Respuesta SOAP recibida: Status={response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Error al llamar BPLogin: Status={response.StatusCode}\nBody={responseBody}");
                return (false, null, null, null, $"Error del servidor: {response.StatusCode}");
            }

            // Leer respuesta
            var successResponseBody = await response.Content.ReadAsStringAsync();
            _logger.LogDebug($"SOAP Response:\n{successResponseBody}");

            // Parsear respuesta
            return ParseSoapResponse(successResponseBody);
        }
        catch (HttpRequestException hexe)
        {
            _logger.LogError($"Error de conexión con BPAuthentication: {hexe.Message}");
            return (false, null, null, null, $"Error de conexión: {hexe.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error en BPAuthenticationService: {ex.Message}\nStack: {ex.StackTrace}");
            return (false, null, null, null, ex.Message);
        }
    }
}

/// <summary>
/// Clase auxiliar para seguridad
/// </summary>
internal static class SecurityHelper
{
    /// <summary>
    /// Escapa caracteres especiales en XML
    /// </summary>
    public static string EscapeXml(string? input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Usar XmlConvert.EscapeDataString que solo escapa caracteres especiales necesarios
        return input
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
    }
}
