namespace App.Exceptions;

public class BusinessRuleException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}