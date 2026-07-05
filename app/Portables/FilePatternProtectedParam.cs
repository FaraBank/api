using No1.FaraBank.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Portables;

public record FilePatternProtectedParam(Guid? GlobalID, StorageLocation StorageLocation, [Length(2, 128)] string EntityType, [Length(2, 128)] string PropertName, [Length(2, 256)] string Extensions, [Length(0, 1024)] string AuthorizationExpression);