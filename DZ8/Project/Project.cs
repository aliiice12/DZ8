using Task = DZ8.Tasks.Task;
using DZ8.Peoplee;
using System.Collections.Generic;
using DZ8.Reportt;
using DZ8.Tasks;

namespace DZ8.Project
{
    public class Project
    {

        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public People Initiator { get; set; }
        public People Leader { get; set; }
        public List<Task> Tasks { get; set; }
        public ProjectStatus Status { get; set; }

        public Project(string description, DateTime deadline, People initiator, People leader)
        {
            Description = description;
            Deadline = deadline;
            Initiator = initiator;
            Leader = leader;
            Tasks = new List<Task>();
            Status = ProjectStatus.Planning;
        }

        public void CreateTask(Task task)
        {
            if (Status == ProjectStatus.Planning)
            {
                Tasks.Add(task);
            }
            else
            {
                throw new Exception("Нельзя создавать задачи вне стадии планирования!");
            }
        }

        public void StartExecution()
        {
            if (Tasks.Any())
            {
                Status = ProjectStatus.Execution;
            }
            else
            {
                throw new Exception("Необходимо создать хотя бы одну задачу перед началом исполнения!");
            }
        }
        public bool IsClosed => !Tasks.Any(t => t.Status != DZ8.Tasks.TaskStatus.Completed);



    }
}

