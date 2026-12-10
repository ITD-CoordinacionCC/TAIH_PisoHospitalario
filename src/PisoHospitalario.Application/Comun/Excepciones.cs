namespace PisoHospitalario.Application.Comun;

/// <summary>Error de negocio que se convierte al formato de errores del contrato (sección 3).</summary>
public class ExcepcionNegocio : Exception
{
    public string Codigo { get; }
    public int Status { get; }
    public string Titulo { get; }

    public ExcepcionNegocio(int status, string titulo, string codigo, string detalle) : base(detalle)
    {
        Status = status;
        Titulo = titulo;
        Codigo = codigo;
    }
}

public sealed class NoEncontradoException(string codigo, string detalle)
    : ExcepcionNegocio(404, "Not Found", codigo, detalle);

public sealed class ConflictoException(string codigo, string detalle)
    : ExcepcionNegocio(409, "Conflict", codigo, detalle);

public sealed class DatosInvalidosException(string codigo, string detalle)
    : ExcepcionNegocio(400, "Bad Request", codigo, detalle);
