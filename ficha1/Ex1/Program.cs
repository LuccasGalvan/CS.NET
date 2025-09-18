using System;
using System.Linq;
using Ex1;
using Task = Ex1.Task;

internal class Program
{
    private static void Main()
    {
        var user = new User("Luccas");

        var t1 = new Task("Pagar contas", Prio.Medium, Category.Personal, State.ToDo, DateTime.Now.AddDays(-2), DateTime.Now.AddDays(-1));
        var t2 = new Task("Implementar feature", Prio.High, Category.Work, State.Doing, DateTime.Now.AddDays(-1), DateTime.Now.AddDays(2));
        var t3 = new Task("Academia", Prio.Low, Category.Personal, State.ToDo, DateTime.Now, DateTime.Now.AddDays(1));
        var t4 = new Task("Code Review", Prio.Medium, Category.Work, State.Done, DateTime.Now.AddDays(-3), DateTime.Now.AddDays(-2));


        user.AddTask(t1);
        user.AddTask(t2);
        user.AddTask(t3);
        user.AddTask(t4);

        Console.WriteLine("=== Tarefas atrasadas ===");
        foreach (var t in user.getLateTasks())
            Console.WriteLine($"- {t.Name} (vence em: {t.DueDate:g})");

        Console.WriteLine("\n=== Tarefas por prioridade (Medium) ===");
        foreach (var t in user.sortTasksByPriority(Prio.Medium))
            Console.WriteLine($"- {t.Name}");

        Console.WriteLine("\n=== Tarefas por categoria (Work) ===");
        foreach (var t in user.sortTasksByCategory(Category.Work))
            Console.WriteLine($"- {t.Name}");

        Console.WriteLine("\n=== Tarefas por estado (Done) ===");
        foreach (var t in user.sortTasksByState(State.Done))
            Console.WriteLine($"- {t.Name}");

        Console.WriteLine($"\nTotal antes de remover concluídas: {user.Tasks.Count}");
        user.RemoveFinishedTasks();
        Console.WriteLine($"Total após remover concluídas: {user.Tasks.Count}");

        user.RemovePersonalTasks();
        Console.WriteLine($"Total após remover pessoais: {user.Tasks.Count}");

        user.RemoveLowPrioTasks();
        Console.WriteLine($"Total final após remover prioridade baixa: {user.Tasks.Count}");
    }
}