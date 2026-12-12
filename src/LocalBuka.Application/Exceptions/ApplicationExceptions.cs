namespace LocalBuka.Application.Exceptions;

public class ConflictException(string message) : Exception(message);
public class NotFoundException(string message) : Exception(message);
public class AuthFailedException(string message) : Exception(message);
