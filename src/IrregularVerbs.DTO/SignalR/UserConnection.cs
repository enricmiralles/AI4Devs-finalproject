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

        public UserConnection(string connection, string userName)
        {
            ConnectionId = connection;
            UserName = userName;

            Date = DateTime.Now;
        }

        public string ConnectionId { get; set; }
        public string UserName { get; set; }

        public DateTime Date { get; set; }

    }
}
