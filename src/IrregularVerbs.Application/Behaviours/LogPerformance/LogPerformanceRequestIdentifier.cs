namespace IrregularVerbs.Application.Behaviours.LogPerformance
{
    public class LogPerformanceRequestIdentifier : ILogPerformanceRequestIdentifier
    {
        private readonly string _gUIDPeticion = string.Empty;

        public LogPerformanceRequestIdentifier()
        {
            _gUIDPeticion = Guid.NewGuid().ToString();
        }

        public string GetRequestIdentifier()
        {
            return _gUIDPeticion;
        }
    }
}
