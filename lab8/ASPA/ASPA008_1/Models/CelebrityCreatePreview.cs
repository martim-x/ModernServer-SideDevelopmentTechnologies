namespace Models;

public sealed record CelebrityCreatePreview(
    string Token,
    string FullName,
    string Nationality,
    byte[] Photo
);
