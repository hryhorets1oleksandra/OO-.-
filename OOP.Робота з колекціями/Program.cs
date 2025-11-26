// See https://aka.ms/new-console-template for more information
using System;

class Task
{
    public int TaskId { get; set; }
    public string Description { get; set; }

    public Task(int id, string desc)
    {
        TaskId = id;
        Description = desc;
    }
}

class TaskManager
{
    private List<Task> tasks = new List<Task>();

    public void AddTask(Task t)
    {
        tasks.Add(t);
    }

    public void RemoveTask(int id)
    {
        for (int i = 0; i < tasks.Count; i++)
        {
            if (tasks[i].TaskId == id)
            {
                tasks.RemoveAt(i);
                break;
            }
        }
    }

    public void ShowTasks()
    {
        foreach (var t in tasks)
        {
            Console.WriteLine(t.TaskId + ": " + t.Description);
        }
    }
}

class User
{
    public int Id { get; set; }
    public string Name { get; set; }

    public User(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

class UserManager
{
    private List<User> users = new List<User>();

    public void AddUser(User u)
    {
        users.Add(u);
    }

    public void RemoveUser(int id)
    {
        for (int i = 0; i < users.Count; i++)
        {
            if (users[i].Id == id)
            {
                users.RemoveAt(i);
                break;
            }
        }
    }

    public User FindUser(int id)
    {
        foreach (var u in users)
        {
            if (u.Id == id) return u;
        }
        return null;
    }

    public void ShowUsers()
    {
        foreach (var u in users)
        {
            Console.WriteLine(u.Id + ": " + u.Name);
        }
    }
}

class Program
{
    static void Main()
    {
        TaskManager tm = new TaskManager();
        tm.AddTask(new Task(1, "Помити посуд"));
        tm.AddTask(new Task(2, "Підготуватися до пари"));
        tm.AddTask(new Task(3, "Купити хліб"));

        Console.WriteLine("Список завдань:");
        tm.ShowTasks();
        Console.WriteLine();

        tm.RemoveTask(2);

        Console.WriteLine("Після видалення:");
        tm.ShowTasks();
        Console.WriteLine();

        UserManager um = new UserManager();
        um.AddUser(new User(1, "Андрій"));
        um.AddUser(new User(2, "Софія"));
        um.AddUser(new User(3, "Ігор"));

        Console.WriteLine("Список користувачів:");
        um.ShowUsers();
        Console.WriteLine();

        var found = um.FindUser(2);
        if (found != null)
        {
            Console.WriteLine("Знайдено користувача: " + found.Name);
        }

        Console.WriteLine();
        um.RemoveUser(1);

        Console.WriteLine("Після видалення:");
        um.ShowUsers();
    }
}
