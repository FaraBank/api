using No1.FaraBank.Api.Exceptions.Core;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Modules.FilePattern;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class FileAlreadyUploadedException(FilePatternEntity pattern, Guid entityId, Guid currentFileId) : HttpExceptionBase(HttpStatusCode.BadRequest, $"Currently there is a file for pattern {pattern.Key} for entity {entityId} with file id {currentFileId}")
{
}