namespace DAL_Celebrity;

public sealed class Celebrity
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string? ReqPhotoPath { get; set; }
}

public sealed class Lifeevent
{
    public int Id { get; set; }
    public int CelebrityId { get; set; }
    public DateTime? Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ReqPhotoPath { get; set; }
}
