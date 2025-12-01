using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Github_trending_cli.Github.Models;

HttpClient httpClient = new()
{
    BaseAddress = new Uri("https://api.github.com/")
};
httpClient.DefaultRequestHeaders.Add("User-Agent", "GithubEvents-CLI");
httpClient.DefaultRequestHeaders.Add("Accept", "application/vnd.github+json");

const int DEFAULT_LIMIT = 10;
const string DEFAULT_DURATION = "week";

int resultLimit = DEFAULT_LIMIT;
string duration = DEFAULT_DURATION;

try
{
    #region Process Args
    for (int i = 0; i < args.Length; i++)
    {
        if ((args[i] == "--limit" || args[i] == "-l"))
        {
            if ((i + 1) < args.Length && int.TryParse(args[i + 1], out resultLimit))
            { 
                i++;
            }
            else
            {
                throw new ArgumentOutOfRangeException("Limit", "Error: The --limit flag requires a not-null integer value.");
            }
        }

        if((args[i] == "--duration" || args[i] == "-d"))
        {
            if ((i + 1) < args.Length && !string.IsNullOrEmpty(args[i + 1]))
            {
                duration = args[i + 1];
                i++;
            }
            else
            {
                throw new ArgumentOutOfRangeException("Duration", "Error: The --duration flag requires a not-null value.");
            }
        }
    }

    if(!tryGetStartDate(duration, out string startDate))
    {
        throw new ArgumentOutOfRangeException("duration", "Error: the --duration flag requires one of the following values: day, week, month, year.");
    }
    #endregion

    #region API Request
    HttpResponseMessage response = await httpClient.GetAsync($"search/repositories?q=created:>{startDate}&per_page={resultLimit}&sort=stars&order=desc");
    if (response.StatusCode != HttpStatusCode.OK)
        throw new HttpRequestException($"Something went wrong processing your request. {response.StatusCode}");

    SearchResults? searchResults = await response.Content.ReadFromJsonAsync<SearchResults>();
    if(searchResults is null || searchResults.Items is null || searchResults.Items.Count == 0)
    {
        throw new HttpRequestException("Error: No results found.");
    }
    #endregion

    #region Output
    foreach (SearchItem searchItem in searchResults.Items)
    {
        Console.WriteLine($@"
-- {searchItem.FullName} - Stars: {searchItem.Stars} --
{searchItem.Language}
{searchItem.Description}
");
    }
    #endregion
}
catch (Exception ex)
{
    Console.WriteLine("An error has occurred...");
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.ToString());
}

static bool tryGetStartDate(string durationTime, out string startDate)
{
    startDate = null;

    DateOnly now = DateOnly.FromDateTime(DateTime.Now);

    switch(durationTime)
    {
        case "day":
            now = now.AddDays(-1);
            break;
        case "week":
            now = now.AddDays(-7);
            break;
        case "month":
            now = now.AddMonths(-1);
            break;
        case "year":
            now = now.AddYears(-1);
            break;
        default:
            return false;
    }

    startDate = now.ToString("yyyy-MM-dd");
    return true;
}