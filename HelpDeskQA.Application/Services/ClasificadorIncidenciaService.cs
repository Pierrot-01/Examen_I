using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;

namespace HelpDeskQA.Application.Services;

public class ClasificadorIncidenciaService : IClasificadorIncidenciaService
{
    public CategoriaIncidencia ClasificarCategoria(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            return CategoriaIncidencia.Otro;

        string texto = descripcion.ToLower();

        if (Contiene(texto, "internet", "red", "wifi", "conexión", "conexion", "ip", "router", "switch"))
            return CategoriaIncidencia.Red;

        if (Contiene(texto, "computadora", "pc", "monitor", "teclado", "mouse", "disco", "no enciende"))
            return CategoriaIncidencia.Hardware;

        if (Contiene(texto, "servidor", "base de datos", "hosting"))
            return CategoriaIncidencia.Servidor;

        if (Contiene(texto, "impresora", "imprimir", "tinta", "papel"))
            return CategoriaIncidencia.Impresora;

        if (Contiene(texto, "sistema académico", "sistema academico", "matrícula", "matricula", "notas", "campus"))
            return CategoriaIncidencia.SistemaAcademico;

        if (Contiene(texto,
    "seguridad",
    "virus",
    "malware",
    "ataque",
    "contraseña",
    "clave",
    "credenciales",
    "phishing",
    "hackeo",
    "suplantación",
    "suplantacion",
    "acceso no autorizado",
    "cuenta bloqueada",
    "robo de cuenta"))
        {
            return CategoriaIncidencia.Seguridad;
        }

        if (Contiene(texto, "programa", "aplicación", "aplicacion", "software", "error", "instalar"))
            return CategoriaIncidencia.Software;

        return CategoriaIncidencia.Otro;
    }

    public PrioridadIncidencia CalcularPrioridad(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            return PrioridadIncidencia.Baja;

        string texto = descripcion.ToLower();

        if (Contiene(texto,
    "servidor caído",
    "servidor caido",
    "sistema caído",
    "sistema caido",
    "virus",
    "malware",
    "ataque",
    "phishing",
    "hackeo",
    "suplantación",
    "suplantacion",
    "acceso no autorizado",
    "robo de cuenta",
    "nadie puede ingresar"))
        {
            return PrioridadIncidencia.Critica;
        }

        if (Contiene(texto, "varios usuarios", "laboratorio completo", "todos", "no hay internet", "sin conexión", "sin conexion", "varios estudiantes"))
            return PrioridadIncidencia.Alta;

        if (Contiene(texto, "una computadora", "un equipo", "mi pc", "mi computadora", "no enciende", "teclado", "mouse"))
            return PrioridadIncidencia.Media;

        if (Contiene(texto, "consulta", "duda", "problema menor", "revisión", "revision"))
            return PrioridadIncidencia.Baja;

        return PrioridadIncidencia.Media;
    }

    public ResultadoClasificacion AnalizarIncidencia(string descripcion)
    {
        return new ResultadoClasificacion
        {
            Categoria = ClasificarCategoria(descripcion),
            Prioridad = CalcularPrioridad(descripcion)
        };
    }

    private bool Contiene(string texto, params string[] palabrasClave)
    {
        return palabrasClave.Any(palabra => texto.Contains(palabra));
    }
}

public class ResultadoClasificacion
{
    public CategoriaIncidencia Categoria { get; set; }

    public PrioridadIncidencia Prioridad { get; set; }
}