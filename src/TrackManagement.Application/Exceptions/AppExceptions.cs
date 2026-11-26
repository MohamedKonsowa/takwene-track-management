namespace TrackManagement.Application.Exceptions;

/// <summary>The requested resource does not exist. → 404</summary>
public class NotFoundException(string message) : Exception(message);

/// <summary>The request clashes with existing data, e.g. duplicate ISRC. → 409</summary>
public class ConflictException(string message) : Exception(message);

/// <summary>A business rule was broken, e.g. an invalid status change. → 400</summary>
public class BusinessRuleException(string message) : Exception(message);

/// <summary>Wrong login credentials. → 401</summary>
public class UnauthorizedException(string message) : Exception(message);
