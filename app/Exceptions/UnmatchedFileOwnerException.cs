using No1.FaraBank.Api.Exceptions.Core;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class UnmatchedFileOwnerException(Guid currentFileGlobalId, Guid? fileOwnerGlobalId, Guid providedOwnerGlobalId) : HttpExceptionBase(
	HttpStatusCode.Forbidden,
	$"Current File's owner does not match provided owner",
	$"Current File({currentFileGlobalId})'s ownerId `{fileOwnerGlobalId}` is not equal to provided owner id `{providedOwnerGlobalId}`")
{
}