namespace VinlandQuote
{
    public struct Quote
    {
	public string Character { get; init; }
	public string Phrase { get; init; }
    }
    
    public class QuotePicker
    {
	Quote[] _quotes = Array.Empty<Quote>();
	Random _rnd = new Random();

	public bool AreQuotesLoaded {
	    get
	    {
		return _quotes.Length > 0;
	    }
	}

	public QuotePicker(string quotesFilePath)
	{
	    loadQuotesFromFile(quotesFilePath);
	}

	private void loadQuotesFromFile(string filePath)
	{
	    try
	    {
		string[] fileContent = File.ReadAllLines(filePath);

		loadQuotes(fileContent);
	    }
	    catch (Exception ex)
	    {
		Console.WriteLine($"\n{ex.Message}\n");
	    }
	}

	public void Quote(string? characterFilter = null)
	{
	    Console.WriteLine("------------------------------------------------------------");
	    
	    try
	    {
		Quote quote = GetQuote(characterFilter);
		Console.WriteLine($"\n{quote.Phrase}");
		Console.WriteLine($"\t~ {quote.Character}\n");
	    }
	    catch (Exception ex)
	    {
		Console.WriteLine($"\n{ex.Message}\n");
	    }
	}

	public Quote GetQuote(string? characterFilter)
	{
	    if (characterFilter is not null)
	    {
		return getCharacterQuote(characterFilter!);
	    }
	    else 
	    {
		return getRandomQuote();
	    }
	}

	private Quote getCharacterQuote(string characterFilter)
	{
	    Quote[] quotesSubset = _quotes
		.Where(item => item.Character.ToLower() == characterFilter.ToLower())
		.ToArray();

	    if (quotesSubset.Length == 0)
	    {
		throw new Exception("No quotes with that character.");
	    }

	    return quotesSubset[_rnd.Next(quotesSubset.Length)];
	}

	private Quote getRandomQuote()
	{
	    return _quotes[_rnd.Next(_quotes.Length)];
	}

	private void loadQuotes(string[] content)
	{
	    Array.Resize(ref _quotes, content.Length);

	    int validCount = 0;
	    for (int index = 0; index < content.Length; index++)
	    {
		string[] splitted = content[index].Split('|');
		try
		{
		    _quotes[validCount] = new Quote()
		    {
			Character = splitted[1],
			Phrase = splitted[0]
		    };
		    validCount++;
		}
		catch (Exception ex)
		{
		    Console.WriteLine($"\nCouldn't extract quote properly. Line skipped.");
		    Console.WriteLine($"Message: {ex.Message}");
		    Console.WriteLine($"Line: {content[index]}\n");
		}
	    }

	    if (validCount != content.Length - 1)
	    {
		Array.Resize(ref _quotes, validCount);
	    }
	}
    }
}
