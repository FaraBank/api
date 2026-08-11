using No1.FaraBank.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Portables;

public record FilePatternProtectedParam(Guid? GlobalID, UploadedFileDownloadMode DownloadMode, [Length(2, 128)] string EntityType, [Length(2, 128)] string PropertyName, [Length(2, 256)] string Extensions, long MaxLength, [Required(AllowEmptyStrings = true)][Length(0, 1024)] string AuthorizationExpression);