using IrregularVerbs.Domain.Common.Entities;

namespace IrregularVerbs.Application.Behaviours.LogPerformance
{
    public class LogPerformanceEntity : IAggregateRoot<long>
    {

        public LogPerformanceEntity()
        {
        }

        public LogPerformanceEntity(string accion,
                                    string requestID,
                                    
                                    string requestURL,
                                    string requestBody,
                                    string actionObject,
                                    DateTime date,
                                    float ms,
                                    string error,
                                    string user)
        {
            Accion = accion;
            RequestID = requestID;
           
            if(requestURL != null)
            {
                RequestURL = requestURL;
            }
            else
            {
                RequestURL = "";
            }
            RequestBody = requestBody;
            ActionObject = actionObject;
            Date = date;
            Miliseconds = ms;
            Error = error;
            User = user;
        }

        public long Id { get; private set; }
        public string RequestID { get; private set; }
        
        public string Accion { get; private set; }
        public string RequestURL { get; private set; }
        public string RequestBody { get; private set; }
        public string ActionObject { get; private set; }
        public DateTime Date { get; private set; }
        public double? Miliseconds { get; private set; }
        public string Error { get; private set; }
        public string User { get; private set; }

    }
}
