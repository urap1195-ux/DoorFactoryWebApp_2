using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Models.ViewModels
{
    // То, что приходит из формы сохранения результата одного кейса.
    public class TestResultInputViewModel
    {
        public int TestRunId { get; set; }
        public int TestCaseId { get; set; }
        public TestResultStatus Status { get; set; }
        public string? ActualResult { get; set; }
        public string? Notes { get; set; }
    }
}