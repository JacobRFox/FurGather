public class HistoryBase
{
    public int Id { get; set; } = -1;
    public int ForeignKeyId { get; set; } = -1;
    public char Action { get; set; } = ' ';
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string CreatedBy { get; set; } = "";
    public string Attribute { get; set; } = "";
    public string OldValue { get; set; } = "";
    public string NewValue { get; set; } = "";
}

public class HistoryBase<T> : HistoryBase
{
    public T ForeignKey { get; set; }
}
