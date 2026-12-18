namespace CelebrityExceptions;

public class FoundByIdException(string message) : Exception($"Found by Id: {message}");

public class DeleteByIdException(string message) : Exception($"Delete by Id:DELETE {message}");

public class UpdateByIdException(string message) : Exception($"Update by Id:PUT {message}");

public class SaveException(string message) : Exception($"SaveChanges error: {message}");

public class AddCelebrityException(string message)
    : Exception($"AddCelebrityException error: {message}");

public class InvalidCelebrityException(string message) : Exception($"Value:{message}");
