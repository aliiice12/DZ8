using DZ8.Peoplee;
using DZ8.Project;
using DZ8.Reportt;
using DZ8.Tasks;
using System;

public class Program
{
    static void Main()
    {
        //Создаем сотрудников
        var founder = new Initiator("Дмитрий Семенов");
        var leader = new Leader("Елена Иванова");

        //Создаем проект
        var project = new Project(
            description: "Разработка мобильного приложения",
            deadline: DateTime.Now.AddYears(1),
            initiator: founder,
            leader: leader
        );
        //Ставим задачи
        var task1 = new DZ8.Tasks.Task("Прототип интерфейса", DateTime.Now.AddMonths(1), founder);
        var task2 = new DZ8.Tasks.Task("Тестирование серверной части", DateTime.Now.AddMonths(3), founder);

        project.CreateTask(task1);
        project.CreateTask(task2);

        //Начало исполнения проекта
        try
        {
            project.StartExecution();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        //Отчеты и принятие задач
        task1.CompleteTask(new Report("Интерфейс разработан", DateTime.Now, task1.Assigner));
        task1.ApproveReport();
        task1.CompleteTask(new Report("Интерфейс разработан", DateTime.Now, task1.Executor));
        task2.ApproveReport();

        //Проверяю, закрылись ли все задачи
        Console.WriteLine($"Проект '{project.Description}' закрыт: {project.IsClosed}");
    }
}