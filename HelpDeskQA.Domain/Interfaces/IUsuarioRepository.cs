using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Domain.Interfaces;

public interface IUsuarioRepository
{
    Task<List<Usuario>> ObtenerTodosAsync();

    Task<Usuario?> ObtenerPorIdAsync(int id);

    Task<List<Usuario>> ObtenerPorRolAsync(RolUsuario rol);

    Task AgregarAsync(Usuario usuario);

    Task GuardarCambiosAsync();
}