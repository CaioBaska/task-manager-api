namespace TaskManager.Domain.ValueObjects
{
    public class Sla
    {
        public int Hours { get; }

        public Sla(int hours)
        {
            if (hours <= 0)
                throw new ArgumentException("SLA deve ser maior que zero");

            Hours = hours;
        }
    }
}
