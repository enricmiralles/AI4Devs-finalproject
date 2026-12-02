namespace Tests.IrregularVerbs.IntegrationTests.Support
{
    /// <summary>
    /// <see cref="TimeProvider"/> simulado de la app en los tests de integración. A diferencia de <c>FakeTimeProvider</c>, se puede
    /// fijar a cualquier instante, también anterior al actual: el reloj es único para toda la colección y cada test de fechas
    /// lo coloca donde lo necesita al empezar. Solo simula la hora (<see cref="GetUtcNow"/>); los temporizadores y los
    /// cronómetros siguen siendo los reales.
    /// </summary>
    public sealed class RelojDePrueba : TimeProvider
    {
        private long ticksUtc = DateTimeOffset.UtcNow.UtcTicks;

        public override DateTimeOffset GetUtcNow() => new(Interlocked.Read(ref this.ticksUtc), TimeSpan.Zero);

        public void SetUtcNow(DateTimeOffset instante) => Interlocked.Exchange(ref this.ticksUtc, instante.UtcTicks);
    }
}
