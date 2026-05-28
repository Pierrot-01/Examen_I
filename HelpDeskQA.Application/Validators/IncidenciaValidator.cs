using HelpDeskQA.Application.DTOs;

namespace HelpDeskQA.Application.Validators;

public class IncidenciaValidator
{
    public void ValidarCreacion(CrearIncidenciaDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.Titulo))
            throw new ArgumentException("El título de la incidencia es obligatorio.");

        if (dto.Titulo.Length > 150)
            throw new ArgumentException("El título no debe superar los 150 caracteres.");

        if (TextoNoCoherente(dto.Titulo))
            throw new ArgumentException("El título debe describir un problema real. Evite textos como 'asdasd' o letras repetidas.");

        if (string.IsNullOrWhiteSpace(dto.Descripcion))
            throw new ArgumentException("La descripción de la incidencia es obligatoria.");

        if (dto.Descripcion.Length < 20)
            throw new ArgumentException("La descripción debe tener al menos 20 caracteres y explicar el problema.");

        if (dto.Descripcion.Length > 1000)
            throw new ArgumentException("La descripción no debe superar los 1000 caracteres.");

        if (TextoNoCoherente(dto.Descripcion))
            throw new ArgumentException("La descripción debe ser coherente y explicar el problema técnico.");

        if (string.IsNullOrWhiteSpace(dto.Ambiente))
            throw new ArgumentException("Debe seleccionar el laboratorio afectado.");

        var laboratoriosPermitidos = new[]
        {
            "Laboratorio 1",
            "Laboratorio 2",
            "Laboratorio 3",
            "Laboratorio 4",
            "Laboratorio 5"
        };

        if (!laboratoriosPermitidos.Contains(dto.Ambiente))
            throw new ArgumentException("Debe seleccionar un laboratorio válido del 1 al 5.");

        if (dto.UsuarioSolicitanteId <= 0)
            throw new ArgumentException("Debe indicar un usuario solicitante válido.");
    }

    public void ValidarSolucion(RegistrarSolucionDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (dto.IncidenciaId <= 0)
            throw new ArgumentException("El Id de la incidencia no es válido.");

        if (string.IsNullOrWhiteSpace(dto.SolucionAplicada))
            throw new ArgumentException("La solución aplicada es obligatoria.");

        if (dto.SolucionAplicada.Length < 10)
            throw new ArgumentException("La solución aplicada debe describir brevemente qué acción se realizó.");

        if (dto.SolucionAplicada.Length > 1000)
            throw new ArgumentException("La solución aplicada no debe superar los 1000 caracteres.");

        if (TextoNoCoherente(dto.SolucionAplicada))
            throw new ArgumentException("La solución aplicada debe ser coherente.");
    }

    public void ValidarCambioEstado(ActualizarEstadoIncidenciaDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (dto.IncidenciaId <= 0)
            throw new ArgumentException("El Id de la incidencia no es válido.");

        if (!string.IsNullOrWhiteSpace(dto.Comentario) && dto.Comentario.Length > 500)
            throw new ArgumentException("El comentario no debe superar los 500 caracteres.");

        if (!string.IsNullOrWhiteSpace(dto.Comentario) && TextoNoCoherente(dto.Comentario))
            throw new ArgumentException("El comentario debe ser coherente.");
    }

    private bool TextoNoCoherente(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return true;

        var textoLimpio = texto.Trim().ToLower();

        var textosInvalidos = new[]
        {
            "asdasd",
            "asd",
            "qwerty",
            "aaaa",
            "bbbb",
            "cccc",
            "xxxxx",
            "zzzzz",
            "12345",
            "prueba",
            "test"
        };

        if (textosInvalidos.Any(t => textoLimpio.Contains(t)))
            return true;

        int letras = textoLimpio.Count(char.IsLetter);
        int vocales = textoLimpio.Count(c => "aeiouáéíóú".Contains(c));

        if (letras >= 8 && vocales == 0)
            return true;

        int caracteresDistintos = textoLimpio
            .Where(char.IsLetterOrDigit)
            .Distinct()
            .Count();

        if (textoLimpio.Length >= 8 && caracteresDistintos <= 3)
            return true;

        return false;
    }
}