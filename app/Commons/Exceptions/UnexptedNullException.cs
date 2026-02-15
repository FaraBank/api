using System.Runtime.Serialization;

namespace No1.FaraBank.Api.Commons.Exceptions;

public class UnexptedNullException(string? message = null) : Exception(message);
