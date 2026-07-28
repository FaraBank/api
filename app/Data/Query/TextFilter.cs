namespace No1.FaraBank.Api.Data.Query;

public class TextFilter : IPropertyFilter
{
	public TextFilter() {
	}

	public TextFilter(string text, TextMatchModes mode = TextMatchModes.Contains) {
		this.Text = text;
		this.Mode = mode;
	}

	public string Text { get; set; } = string.Empty;

	public TextMatchModes Mode { get; set; }

	public IEnumerable<string> Any { get; } = [];

	public IEnumerable<string> None { get; } = [];

	ParameterizedValuedQuery? IPropertyFilter.BuildQuery(string propertyName) {
		throw new NotImplementedException();
	}
}