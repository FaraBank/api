namespace No1.FaraBank.Api.Data.Shared;

public record PagedOutput<T>(IEnumerable<T> Items, int? Count, PagedInput SortPagination);