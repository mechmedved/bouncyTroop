namespace Code.Infrastructure.Services.AnalyticManager
{
    public interface IAnalyticService
    {
        void Warmup();
        void Log(string message);
    }
}