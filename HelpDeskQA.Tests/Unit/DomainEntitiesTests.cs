using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelpDeskQA.Tests.Unit;

[TestClass]
public class DomainEntitiesTests
{
    [TestMethod]
    public void Usuario_CuandoSeCrea_TieneValoresAsignadosCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = 1,
            Nombre = "Estudiante Solicitante",
            Correo = "estudiante@unsch.edu.pe",
            PasswordHash = "hash-password",
            Rol = RolUsuario.Solicitante,
            Activo = true
        };

        Assert.AreEqual(1, usuario.Id);
        Assert.AreEqual("Estudiante Solicitante", usuario.Nombre);
        Assert.AreEqual("estudiante@unsch.edu.pe", usuario.Correo);
        Assert.AreEqual("hash-password", usuario.PasswordHash);
        Assert.AreEqual(RolUsuario.Solicitante, usuario.Rol);
        Assert.IsTrue(usuario.Activo);
    }

    [TestMethod]
    public void Usuario_ColeccionesInicializadas_NoSonNull()
    {
        var usuario = new Usuario();

        Assert.IsNotNull(usuario.IncidenciasSolicitadas);
        Assert.IsNotNull(usuario.IncidenciasAsignadas);
        Assert.IsNotNull(usuario.HistorialesRegistrados);
    }

    [TestMethod]
    public void Incidencia_CuandoSeCrea_TieneValoresAsignadosCorrectamente()
    {
        var fechaCreacion = DateTime.Now;

        var incidencia = new Incidencia
        {
            Id = 1,
            Titulo = "Internet / Red",
            Descripcion = "No hay internet en el laboratorio 2.",
            Ambiente = "Laboratorio 2",
            Categoria = CategoriaIncidencia.Red,
            Prioridad = PrioridadIncidencia.Alta,
            Estado = EstadoIncidencia.Pendiente,
            UsuarioSolicitanteId = 1,
            TecnicoAsignadoId = 2,
            SolucionAplicada = "Solución pendiente",
            FechaCreacion = fechaCreacion,
            FechaCierre = null
        };

        Assert.AreEqual(1, incidencia.Id);
        Assert.AreEqual("Internet / Red", incidencia.Titulo);
        Assert.AreEqual("No hay internet en el laboratorio 2.", incidencia.Descripcion);
        Assert.AreEqual("Laboratorio 2", incidencia.Ambiente);
        Assert.AreEqual(CategoriaIncidencia.Red, incidencia.Categoria);
        Assert.AreEqual(PrioridadIncidencia.Alta, incidencia.Prioridad);
        Assert.AreEqual(EstadoIncidencia.Pendiente, incidencia.Estado);
        Assert.AreEqual(1, incidencia.UsuarioSolicitanteId);
        Assert.AreEqual(2, incidencia.TecnicoAsignadoId);
        Assert.AreEqual("Solución pendiente", incidencia.SolucionAplicada);
        Assert.AreEqual(fechaCreacion, incidencia.FechaCreacion);
        Assert.IsNull(incidencia.FechaCierre);
    }

    [TestMethod]
    public void Incidencia_ColeccionHistorialInicializada_NoEsNull()
    {
        var incidencia = new Incidencia();

        Assert.IsNotNull(incidencia.Historial);
    }

    [TestMethod]
    public void Incidencia_RelacionesPuedenAsignarseCorrectamente()
    {
        var solicitante = new Usuario
        {
            Id = 1,
            Nombre = "Estudiante",
            Correo = "estudiante@unsch.edu.pe",
            Rol = RolUsuario.Solicitante
        };

        var tecnico = new Usuario
        {
            Id = 2,
            Nombre = "Administrador",
            Correo = "admin@unsch.edu.pe",
            Rol = RolUsuario.Administrador
        };

        var incidencia = new Incidencia
        {
            Id = 10,
            UsuarioSolicitante = solicitante,
            TecnicoAsignado = tecnico
        };

        Assert.AreEqual(solicitante, incidencia.UsuarioSolicitante);
        Assert.AreEqual(tecnico, incidencia.TecnicoAsignado);
    }

    [TestMethod]
    public void HistorialIncidencia_CuandoSeCrea_TieneValoresAsignadosCorrectamente()
    {
        var fecha = DateTime.Now;

        var historial = new HistorialIncidencia
        {
            Id = 1,
            IncidenciaId = 5,
            EstadoAnterior = EstadoIncidencia.Pendiente,
            EstadoNuevo = EstadoIncidencia.EnProceso,
            Comentario = "Se inició la revisión.",
            UsuarioResponsableId = 2,
            FechaCambio = fecha
        };

        Assert.AreEqual(1, historial.Id);
        Assert.AreEqual(5, historial.IncidenciaId);
        Assert.AreEqual(EstadoIncidencia.Pendiente, historial.EstadoAnterior);
        Assert.AreEqual(EstadoIncidencia.EnProceso, historial.EstadoNuevo);
        Assert.AreEqual("Se inició la revisión.", historial.Comentario);
        Assert.AreEqual(2, historial.UsuarioResponsableId);
        Assert.AreEqual(fecha, historial.FechaCambio);
    }

    [TestMethod]
    public void HistorialIncidencia_RelacionesPuedenAsignarseCorrectamente()
    {
        var incidencia = new Incidencia
        {
            Id = 1,
            Titulo = "Software"
        };

        var usuario = new Usuario
        {
            Id = 2,
            Nombre = "Administrador"
        };

        var historial = new HistorialIncidencia
        {
            Incidencia = incidencia,
            UsuarioResponsable = usuario
        };

        Assert.AreEqual(incidencia, historial.Incidencia);
        Assert.AreEqual(usuario, historial.UsuarioResponsable);
    }
}