namespace Compartilhaai.Api.Exceptions;

public class BusinessException(string message) : Exception(message);

public class ResourceNotFoundException(string message) : Exception(message);