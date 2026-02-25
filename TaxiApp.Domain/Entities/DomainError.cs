using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static TaxiApp.Domain.Entities.DomainError;

namespace TaxiApp.Domain.Entities
{

    public abstract record BaseDomainError(int StatusCode, string Message)
    {
        public static string EnsureMessage(string message, string defaultMessage) =>
            message.Length > 0 ? message : defaultMessage;


    }

    public record DomainError(int StatusCode, string Message) : BaseDomainError(StatusCode, Message)
    {
        public static DomainError NotFound(string message = "The requested resource was not found.") =>
            new DomainError(404, EnsureMessage(message, "The requested resource was not found."));
        public static DomainError BadRequest(string message = "he request could not be understood or was missing required parameters.") =>
            new DomainError(400, EnsureMessage(message, "The request was invalid or cannot be processed."));
        public static DomainError InternalServerError(string message = "An unexpected error occurred on the server.") =>
            new DomainError(500, EnsureMessage(message, "An unexpected error occurred on the server."));
        public static DomainError Unauthorized(string message = "Authentication is required and has failed or has not yet been provided.") =>
            new DomainError(401, EnsureMessage(message, "Authentication is required to access this resource."));
        public static DomainError Forbidden(string message = "The request was valid, but the server is refusing action.") =>
            new DomainError(403, EnsureMessage(message, "You do not have permission to access this resource."));
    }
    public record DomainSuccess(int StatusCode,string Message):BaseDomainError(StatusCode, Message)
    {
        public static DomainSuccess Ok(string message = "The request was successful.") =>
            new DomainSuccess(200, EnsureMessage(message, "The request was successful."));
        public static DomainSuccess Created(string message = "The resource was successfully created.") =>
            new DomainSuccess(201, EnsureMessage(message, "The resource was successfully created."));
        public static DomainSuccess NoContent(string message = "The request was successful but there is no content to return.") =>
            new DomainSuccess(204, EnsureMessage(message, "The request was successful but there is no content to return."));
        public static DomainSuccess Accepted(string message = "The request has been accepted for processing, but the processing has not been completed.") =>
            new DomainSuccess(202, EnsureMessage(message, "The request has been accepted for processing, but the processing has not been completed."));
    }
    public record DomainSuccess<T>(int StatusCode,T ResponseValue,string Message) : BaseDomainError(StatusCode, Message)
    {
        public static DomainSuccess<T> Ok(T responseValue, string message = "The request was successful.") =>
            new DomainSuccess<T>(200, responseValue, EnsureMessage(message, "The request was successful."));
        public static DomainSuccess<T> Created(T responseValue, string message = "The resource was successfully created.") =>
            new DomainSuccess<T>(201, responseValue, EnsureMessage(message, "The resource was successfully created."));
        public static DomainSuccess<T> NoContent(string message = "The request was successful but there is no content to return.") =>
            new DomainSuccess<T>(204, default(T), EnsureMessage(message, "The request was successful but there is no content to return."));
        public static DomainSuccess<T> Accepted(T responseValue, string message = "The request has been accepted for processing, but the processing has not been completed.") =>
            new DomainSuccess<T>(202, responseValue, EnsureMessage(message, "The request has been accepted for processing, but the processing has not been completed."));
    }
}
