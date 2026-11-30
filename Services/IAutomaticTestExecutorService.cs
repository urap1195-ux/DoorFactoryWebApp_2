using System.Threading.Tasks;

namespace DoorFactoryWebApp.Services
{
    // Выполняет автоматические тесты и сохраняет результаты в TestResult.
    public interface IAutomaticTestExecutorService
    {
        // Прогнать все активные автотесты категории, у которых ещё нет результата в этом прогоне.
        // Идемпотентно: если результат уже есть — не перезаписывается.
        Task<int> RunAutomaticTestsForRunAsync(int testRunId);

        // Перезапустить автотесты: удалить существующие auto-результаты этого прогона,
        // сбросить AutoCompletedAt и выполнить все автотесты заново.
        // Ручные результаты НЕ затрагиваются.
        Task<int> RestartAutomaticTestsForRunAsync(int testRunId);
    }
}