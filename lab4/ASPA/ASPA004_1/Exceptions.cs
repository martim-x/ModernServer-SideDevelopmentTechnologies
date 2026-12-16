public class FoundByIdException(string message) : Exception($"Found by Id: {message}");

public class SaveException(string message) : Exception($"SaveChanges error: {message}");

public class AddCelebrityException(string message)
    : Exception($"AddCelebrityException error: {message}");
