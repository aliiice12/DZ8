using DZ8.Peoplee;
using DZ8.Reportt;
using DZ8.Tasks;
namespace DZ8.Tasks
{
    public class Task
    {
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public People Assigner { get; set; }
        public People Executor { get; set; }
        public TaskStatus Status { get; set; }
        public Report Report { get; set; }

        public Task(string description, DateTime dueDate, People assigner)
        {
            Description = description;
            DueDate = dueDate;
            Assigner = assigner;
            Status = TaskStatus.Assigned;
        }

        public void TakeInWork(People executor)
        {
            if (Executor == null || Executor == executor)
            {
                Executor = executor;
                Status = TaskStatus.InProgress;
            }
            else
            {
                throw new Exception("Эта задача уже назначена другому сотруднику!");
            }
        }

        public void DelegateTask(People newExecutor)
        {
            Executor = newExecutor;
            Status = TaskStatus.Assigned;
        }

        public void CompleteTask(Report report)
        {
            if (Status == TaskStatus.InProgress)
            {
                Report = report;
                Status = TaskStatus.UnderReview;
            }
            else
            {
                throw new Exception("Задача должна находиться в процессе выполнения для завершения!");
            }
        }

        public void ApproveReport()
        {
            if (Status == TaskStatus.UnderReview)
            {
                Status = TaskStatus.Completed;
            }
            else
            {
                throw new Exception("Отчет должен быть отправлен на проверку перед утверждением!");
            }
        }

        public void RejectReport()
        {
            if (Status == TaskStatus.UnderReview)
            {
                Status = TaskStatus.InProgress;
            }
            else
            {
                throw new Exception("Отчет должен быть отправлен на проверку перед повторным назначением!");
            }
        }
    }
}
