
namespace OVIAXON.Infrastructure.Security.Secrets
{

    public sealed class CircuitBreakerOptions
    {
        [Range(1, 100)]
        public int FailureThreshold { get; set; } = 5;

        public TimeSpan OpenDuration { get; set; } = TimeSpan.FromSeconds(30);
    }

}
