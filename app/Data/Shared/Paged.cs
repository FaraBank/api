namespace No1.FaraBank.Api.Data.Shared;

public class Paged<T>
{
	public IEnumerable<T> Items { get; set; } = [];

	public int Index { get; set; }

	public int Size { get; set; }

	public int? Count { get; set; }

	public static Paged<T> Of(IEnumerable<T> items, int total) {
		return new Paged<T> { Items = items, Count = total, Index = 0, Size = 10 };
	}
}