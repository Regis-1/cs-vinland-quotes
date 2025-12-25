namespace VinlandQuote
{
    enum Selection
    {
	RandomQuote,
	CharacterQuote,
	QuitApp
    }

    enum AppStage
    {
	MainMenuStage,
	RandomQuoteStage,
	CharacterQuoteStage,
    }

    struct Stage
    {
	public string Hint;
	public Selection[] Mapping;
    }
    
    public class Program
    {
	const string Banner = @"
 __   ___      _              _ ___                  ___           _       
 \ \ / (_)_ _ | |__ _ _ _  __| / __| __ _ __ _ __ _ / _ \ _  _ ___| |_ ___ 
  \ V /| | ' \| / _` | ' \/ _` \__ \/ _` / _` / _` | (_) | || / _ \  _/ -_)
   \_/ |_|_||_|_\__,_|_||_\__,_|___/\__,_\__, \__,_|\__\_\\_,_\___/\__\___|
                                         |___/
";

	static AppStage CurrentStage { get; set; }
	static Selection CurrentSelection { get; set; }

	static Stage[] stages = new Stage[]
	{
	    new Stage
	    {
		Hint = @"[1] Get completely random quote.
[2] Get random quote filtered by one character.
[3] Quit.",
		Mapping = new Selection[2] { Selection.RandomQuote, Selection.CharacterQuote }
	    },
	    new Stage
	    {
		Hint = @"[1] Get another completely random quote.
[2] Get random quote filtered by one character.
[3] Quit.",
		Mapping = new Selection[2] { Selection.RandomQuote, Selection.CharacterQuote }
	    },   
	    new Stage
	    {
		Hint = @"[1] Get another quote by character.
[2] Get completely random quote.
[3] Quit.",
		Mapping = new Selection[2] { Selection.CharacterQuote, Selection.RandomQuote }
	    }
	};

	public static int Main(string[] args)
	{
	    Console.WriteLine(Banner);

	    CurrentStage = AppStage.MainMenuStage;

	    PrintSelectionHint();
	    Selection userSelection = GetUserSelection();

	    if (userSelection == Selection.QuitApp)
		return 0;

	    CurrentSelection = userSelection;

	    ChangeAppStage();

	    QuotePicker qp = new QuotePicker("quotes.txt");

	    if (!qp.AreQuotesLoaded)
	    {
		return 1;
	    }

	    string? characterFilter = null;

	    while (true)
	    {
		characterFilter = CurrentStage == AppStage.CharacterQuoteStage
		    ? GetCharacterFilter()
		    : null;

		// quoting
		qp.Quote(characterFilter);

		PrintSelectionHint();
		userSelection = GetUserSelection();

		if (userSelection == Selection.QuitApp) // exiting the application
		    break;
		else if (userSelection == CurrentSelection)
		    continue;
		else
		{
		    CurrentSelection = userSelection;
		    ChangeAppStage();
		}
	    }

	    return 0;
	}

	private static void PrintSelectionHint()
	{
	    int currentStageIndex = (int)CurrentStage;
	    Console.WriteLine(stages[currentStageIndex].Hint);
	}

	private static Selection GetUserSelection()
	{
	    Selection returnSelection = Selection.QuitApp;
	    
	    Console.Write("\n> ");

	    string? input = Console.ReadLine();

	    if (input is not null)
	    {
		int inputNum;
		if (int.TryParse(input, out inputNum))
		{
		    int currentStageIndex = (int)CurrentStage;
		    if (inputNum > 0 && inputNum <= stages[currentStageIndex].Mapping.Length)
		    {
			returnSelection = stages[currentStageIndex].Mapping[inputNum - 1];
		    }
		}
	    }

	    return returnSelection;
	}

	private static void ChangeAppStage()
	{
	    switch (CurrentSelection)
	    {
		case Selection.RandomQuote:
		    CurrentStage = AppStage.RandomQuoteStage;
		    break;
		    
		case Selection.CharacterQuote:
		    CurrentStage = AppStage.CharacterQuoteStage;
		    break;
		    
		default:
		    break;
	    }
	}

	private static string? GetCharacterFilter()
	{
	    Console.Write("\nPlease provide the name of the character whose quote you wish to see:\n> ");
	    string? input = Console.ReadLine();

	    if (String.IsNullOrWhiteSpace(input))
	    {
		return null;
	    }

	    return input;
	}
    }
}
