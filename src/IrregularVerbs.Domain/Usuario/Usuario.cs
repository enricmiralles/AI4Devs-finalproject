using IrregularVerbs.Domain.Common.Entities;
using IrregularVerbs.Domain.Common.Events;
using Microsoft.AspNetCore.Identity;
using System.Linq;

namespace IrregularVerbs.Domain.Usuario
{
    public class Usuario : IdentityUser<int>, IAggregateRoot<int>, IHasDomainEvents
    {
        

        private readonly List<DomainEvent> eventsList = new ();

        

        ////Constructor vacio obligatorio para uso desde EntityFramework,
        public Usuario()
        {
            
        }

        public Usuario(string userName, string email, DateTime creationDate, string nombre, string? apellidos,
            string telefono) : base(userName)
        {
            base.Email = email;
            this.CreationDate = creationDate;
            this.Nombre = nombre;
            this.Apellidos = apellidos;

            this.PhoneNumber = telefono;
            
        }

        public DateTime CreationDate { get; private set; }

        public string Nombre { get; private set; }

        public string? Apellidos { get; private set; }

        public string NombreCompleto
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Apellidos))
                {
                    return Nombre;
                }
                return $"{Nombre} {Apellidos}";
            }
        }

        /// <summary>
        /// El Administrador ha pedido que la persona cambie su contraseña: en su próximo inicio de sesión con contraseña no
        /// entra hasta haber elegido una nueva.
        /// </summary>
        public bool DebeCambiarPassword { get; private set; }

        public void ExigirCambioPassword()
        {
            this.DebeCambiarPassword = true;
        }

        public void PasswordCambiada()
        {
            this.DebeCambiarPassword = false;
        }

        /// <summary>
        /// El Administrador modifica los datos personales de la cuenta. El email (que es también el nombre de usuario) no se
        /// cambia aquí: lo cambia la persona desde su cuenta, con la confirmación del correo nuevo.
        /// </summary>
        public void ActualizarDatos(string? nombre, string? apellidos)
        {
            this.Nombre = (nombre ?? string.Empty).Trim();
            this.Apellidos = string.IsNullOrWhiteSpace(apellidos) ? null : apellidos.Trim();
        }

        /// <summary>
        /// Se va a borrar la cuenta (la borra el Administrador o la propia persona). Otros agregados pueden rechazar el borrado
        /// al guardar atendiendo <see cref="Events.UsuarioEliminadoEvent"/>.
        /// </summary>
        public void PrepararBorrado()
        {
            this.AddDomainEvent(new Events.UsuarioEliminadoEvent(this.Id, this.UserName));
        }

        // public string? PhoneNumber { get; private set; }

        

       

        public IReadOnlyList<DomainEvent> Events => this.eventsList;

       

        public void ClearEvents()
        {
            this.eventsList.Clear();
        }

        public void AddDomainEvent(DomainEvent domainEvent)
        {
            this.eventsList.Add(domainEvent);
        }

        
    }
}
