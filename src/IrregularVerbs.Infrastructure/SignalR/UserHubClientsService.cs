using IrregularVerbs.Application.SignalR;
using IrregularVerbs.DTO.SignalR;

namespace IrregularVerbs.Infrastructure.SignalR
{
    /// <summary>
    /// Registro en memoria de las conexiones de SignalR por usuario. Se mantiene para proyectos que requieran comunicación en tiempo real (SignalR); inicialmente no se usa.
    /// </summary>
    public class UserHubClientsService
    {
        private readonly List<UserConnection> connections = new();
        private readonly object _lock = new();

        public IReadOnlyList<UserConnection> Connections
        {
            get { lock (this._lock)
                {
                    return this.connections.ToList();
                }
            }
        }

        public void AddUser(UserConnection connection)
        {
            lock (this._lock)
            {
                if (this.connections.Any(c => c.ConnectionId == connection.ConnectionId))
                {
                    return;
                }

                this.connections.Add(connection);
            }
        }

        public void RemoveByConnectionId(string connectionId)
        {
            lock (this._lock)
            {
                this.connections.RemoveAll(c => c.ConnectionId == connectionId);
            }
        }

        public IReadOnlyList<string> GetConnectionIdsByUser(string username)
        {
            lock (this._lock)
            {
                return this.connections
                    .Where(c => c.UserName == username)
                    .Select(c => c.ConnectionId)
                    .Distinct()
                    .ToList();
            }
        }
        public IReadOnlyList<string> GetConnectionIdsAll()
        {
            lock (this._lock)
            {
                return this.connections
                 
                    .Select(c => c.ConnectionId)
                    .Distinct()
                    .ToList();
            }
        }

        public bool IsUserConnected(string username)
        {
            lock (this._lock)
            {
                return this.connections.Any(c => c.UserName == username);
            }
        }
    }
}
