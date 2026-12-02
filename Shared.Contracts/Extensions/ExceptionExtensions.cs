using System;
using System.Text.Json;
using Shared.Contracts.Exceptions;

namespace Shared.Contracts.Extensions;

public static class ExceptionExtensions
{
    public static string GetDetailedMessage(this Exception exception)
    {
        if (exception is ValidationException { Errors: { Count: > 0 } } validationException)
            return $"{exception.Message}: {JsonSerializer.Serialize(validationException.Errors)}";

        return exception.Message;
    }
}
