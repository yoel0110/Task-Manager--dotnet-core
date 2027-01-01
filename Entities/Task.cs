namespace Task_Manager__dotnet_core.Entities;

public class TaskU
{
    public Guid TaskId { get; set; }
    public string Title { get; set; }
    public int Point { get; set; }

    private TaskU(){}

    public static TaskU Create(string title, int point)
    {
        var uuid = Guid.NewGuid();
        return new TaskU { Point = point, Title = title, TaskId = uuid };
    }
}

public class TaskDto
{
    public string Title { get; set; }
    public int Point { get; set; }
}

