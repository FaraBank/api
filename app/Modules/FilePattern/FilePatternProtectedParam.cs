using No1.FaraBank.Api.Data;
using No1.FaraBank.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Modules.FilePattern;

public record FilePatternProtectedParam(
	Guid? GlobalID,
	UploadedFileDownloadMode DownloadMode,
	[Length(2, FieldLengths.FilePatternEntityType)] string EntityType,
	[Length(2, FieldLengths.FilePatternPropertyName)] string PropertyName,
	[Length(2, FieldLengths.FilePatternExtensions)] string Extensions,
	long MaxLength,
	[Required(AllowEmptyStrings = true)]
	[Length(0, FieldLengths.FilePatternAuthorizationExpression)]
	string AuthorizationExpression);