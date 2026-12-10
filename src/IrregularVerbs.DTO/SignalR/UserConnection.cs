using System;
using System.Collections.Generic;
using System.Text;

namespace IrregularVerbs.DTO.SignalR
{
    /// <summary>
    /// Conexión de SignalR asociada a un usuario. Se mantiene para proyectos que requieran comunicación en tiempo real (SignalR); inicialmente no se usa.
    /// </summary>
    public class UserConnection
    {
        public UserConnection()
        {
            ConnectionId = "";
            UserName = "";
        }

        /// <param name="date">Hora local de la conexión: la informa quien la crea, con <c>TimeProvider</c>.</param>
        public UserConnection(string connection, string userName, DateTime date)
        {
            ConnectionId = connection;
            UserName = userName;

            Date = date;
        }

        public string ConnectionId { get; set; }
        public string UserName { get; set; }

        public DateTime Date { get; set; }

    }
}
