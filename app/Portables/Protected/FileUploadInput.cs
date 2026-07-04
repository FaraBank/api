using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Portables.Protected;

public record FileUploadInput(Guid? GlobalID, IFormFile? File, [Required] bool Delete);