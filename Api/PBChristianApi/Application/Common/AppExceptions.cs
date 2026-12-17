namespace Application.Common;

// Thrown by handlers, translated to HTTP status codes in one place (WebAPI/Middleware/ExceptionMapping).
public class NotFoundException(string message) : Exception(message);

public class ConflictException(string message) : Exception(message);

public class ValidationException(string message) : Exception(message);
