namespace MainProgram;

class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }

    public override string ToString()
    {
        return $"Id: {Id}, Title: {Title}, Done: {IsCompleted}, CreatedAt: {CreatedAt}";
    }
}
