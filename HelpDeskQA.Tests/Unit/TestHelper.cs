using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelpDeskQA.Tests.Unit;

public static class TestHelper
{
    public static void DebeLanzar<TException>(Action accion)
        where TException : Exception
    {
        try
        {
            accion();
        }
        catch (TException)
        {
            return;
        }

        Assert.Fail($"Se esperaba una excepción de tipo {typeof(TException).Name}, pero no se lanzó.");
    }
}