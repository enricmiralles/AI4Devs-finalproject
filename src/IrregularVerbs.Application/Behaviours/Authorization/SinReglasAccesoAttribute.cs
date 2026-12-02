namespace IrregularVerbs.Application.Behaviours.Authorization
{
    /// <summary>
    /// El request no comprueba nada (flujos de cuenta anteriores a la sesión, operaciones internas o de procesos en
    /// segundo plano). El motivo es obligatorio. No se combina con <see cref="AuthorizeActionsAttribute"/>,
    /// <see cref="RequiereSesionAttribute"/> ni <see cref="RequiereUsuarioAttribute"/>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class SinReglasAccesoAttribute : Attribute
    {
        public SinReglasAccesoAttribute(string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
            {
                throw new ArgumentException("El motivo es obligatorio.", nameof(motivo));
            }

            this.Motivo = motivo;
        }

        public string Motivo { get; }
    }
}
