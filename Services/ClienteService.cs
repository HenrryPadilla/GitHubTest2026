using Microsoft.EntityFrameworkCore;
using GitHubTest2026.Data;
using GitHubTest2026.Models;
using GitHubTest2026.DTOs;

namespace GitHubTest2026.Services;

/// <summary>
/// Interfaz para el servicio de Cliente
/// </summary>
public interface IClienteService
{
    Task<ClienteDto?> GetClienteByIdAsync(int clienteId);
    Task<ClienteDto?> GetClienteByUsuarioAsync(string usuario);
    Task<IEnumerable<ClienteDto>> GetAllClientesAsync();
    Task<ClienteDto> CreateClienteAsync(CreateClienteDto dto);
    Task<ClienteDto> UpdateClienteAsync(int clienteId, UpdateClienteDto dto);
    Task DeleteClienteAsync(int clienteId);
    Task ChangePasswordAsync(int clienteId, ChangePasswordDto dto);
    Task<Cliente?> ValidateClienteCredentialsAsync(string usuario, string contraseña);
}

/// <summary>
/// Servicio para gestionar Clientes
/// </summary>
public class ClienteService : IClienteService
{
    private readonly ApplicationDbContext _context;
    private readonly ISecurityService _securityService;

    public ClienteService(ApplicationDbContext context, ISecurityService securityService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _securityService = securityService ?? throw new ArgumentNullException(nameof(securityService));
    }

    /// <summary>
    /// Obtiene un cliente por ID
    /// </summary>
    public async Task<ClienteDto?> GetClienteByIdAsync(int clienteId)
    {
        if (clienteId <= 0)
            throw new ArgumentException("El ID del cliente debe ser mayor a 0", nameof(clienteId));

        var cliente = await _context.Clientes.FindAsync(clienteId);

        return cliente == null ? null : MapToDto(cliente);
    }

    /// <summary>
    /// Obtiene un cliente por nombre de usuario
    /// </summary>
    public async Task<ClienteDto?> GetClienteByUsuarioAsync(string usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario))
            throw new ArgumentException("El usuario no puede estar vacío", nameof(usuario));

        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.Usuario == usuario);

        return cliente == null ? null : MapToDto(cliente);
    }

    /// <summary>
    /// Obtiene todos los clientes
    /// </summary>
    public async Task<IEnumerable<ClienteDto>> GetAllClientesAsync()
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.ClienteId)
            .ToListAsync();

        return clientes.Select(MapToDto);
    }

    /// <summary>
    /// Crea un nuevo cliente
    /// </summary>
    public async Task<ClienteDto> CreateClienteAsync(CreateClienteDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        // Validar que el usuario no exista
        var usuarioExistente = await _context.Clientes
            .AnyAsync(c => c.Usuario == dto.Usuario);

        if (usuarioExistente)
            throw new InvalidOperationException($"El usuario '{dto.Usuario}' ya existe");

        // Validar que el email no exista
        var emailExistente = await _context.Clientes
            .AnyAsync(c => c.Email == dto.Email);

        if (emailExistente)
            throw new InvalidOperationException($"El email '{dto.Email}' ya existe");

        var cliente = new Cliente
        {
            Usuario = dto.Usuario,
            ContraseñaHash = _securityService.HashPassword(dto.Contraseña),
            Nombre = dto.Nombre,
            Email = dto.Email,
            Descripcion = dto.Descripcion,
            Estado = "Activo",
            FechaCreacion = DateTime.UtcNow
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return MapToDto(cliente);
    }

    /// <summary>
    /// Actualiza un cliente existente
    /// </summary>
    public async Task<ClienteDto> UpdateClienteAsync(int clienteId, UpdateClienteDto dto)
    {
        if (clienteId <= 0)
            throw new ArgumentException("El ID del cliente debe ser mayor a 0", nameof(clienteId));

        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        var cliente = await _context.Clientes.FindAsync(clienteId);

        if (cliente == null)
            throw new InvalidOperationException($"El cliente con ID {clienteId} no existe");

        // Validar que el nuevo email no esté en uso por otro cliente
        if (cliente.Email != dto.Email)
        {
            var emailExistente = await _context.Clientes
                .AnyAsync(c => c.Email == dto.Email && c.ClienteId != clienteId);

            if (emailExistente)
                throw new InvalidOperationException($"El email '{dto.Email}' ya está en uso");
        }

        cliente.Nombre = dto.Nombre;
        cliente.Email = dto.Email;
        cliente.Estado = dto.Estado ?? cliente.Estado;
        cliente.Descripcion = dto.Descripcion;
        cliente.FechaModificacion = DateTime.UtcNow;

        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();

        return MapToDto(cliente);
    }

    /// <summary>
    /// Elimina un cliente
    /// </summary>
    public async Task DeleteClienteAsync(int clienteId)
    {
        if (clienteId <= 0)
            throw new ArgumentException("El ID del cliente debe ser mayor a 0", nameof(clienteId));

        var cliente = await _context.Clientes.FindAsync(clienteId);

        if (cliente == null)
            throw new InvalidOperationException($"El cliente con ID {clienteId} no existe");

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Cambia la contraseña de un cliente
    /// </summary>
    public async Task ChangePasswordAsync(int clienteId, ChangePasswordDto dto)
    {
        if (clienteId <= 0)
            throw new ArgumentException("El ID del cliente debe ser mayor a 0", nameof(clienteId));

        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        var cliente = await _context.Clientes.FindAsync(clienteId);

        if (cliente == null)
            throw new InvalidOperationException($"El cliente con ID {clienteId} no existe");

        // Verificar la contraseña actual
        if (!_securityService.VerifyPassword(dto.ContraseñaActual, cliente.ContraseñaHash))
            throw new InvalidOperationException("La contraseña actual es incorrecta");

        cliente.ContraseñaHash = _securityService.HashPassword(dto.ContraseñaNueva);
        cliente.FechaModificacion = DateTime.UtcNow;

        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Valida las credenciales de un cliente
    /// </summary>
    public async Task<Cliente?> ValidateClienteCredentialsAsync(string usuario, string contraseña)
    {
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contraseña))
            return null;

        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.Usuario == usuario && c.Estado == "Activo");

        if (cliente == null)
            return null;

        if (!_securityService.VerifyPassword(contraseña, cliente.ContraseñaHash))
            return null;

        return cliente;
    }

    /// <summary>
    /// Mapea un Cliente a ClienteDto
    /// </summary>
    private static ClienteDto MapToDto(Cliente cliente)
    {
        return new ClienteDto
        {
            ClienteId = cliente.ClienteId,
            Usuario = cliente.Usuario,
            Nombre = cliente.Nombre,
            Email = cliente.Email,
            Estado = cliente.Estado,
            FechaCreacion = cliente.FechaCreacion,
            FechaModificacion = cliente.FechaModificacion,
            Descripcion = cliente.Descripcion
        };
    }
}
