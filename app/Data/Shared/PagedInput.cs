using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Data.Shared;

public record class PagedInput([Range(0, 10_000)] int Index, [Range(1, 1000)] int Size = 25, [MinLength(0)][MaxLength(10)] params string[]? SortOrders)
{
	public int StartRowIndex() {
		return Math.Max(Index - 1, 0) * Size;
	}
}