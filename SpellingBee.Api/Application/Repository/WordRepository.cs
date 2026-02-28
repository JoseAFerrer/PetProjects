using System.Text.Json.Serialization;
using Newtonsoft.Json;
using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.Repository;

public interface IWordRepository
{
    public Task SaveTodayWords(List<DailyWord> words);
}

public class WordRepository : IWordRepository
{
    public async Task SaveTodayWords(List<DailyWord> words)
    {
        var serializedWords = JsonConvert.SerializeObject(words);
        await File.WriteAllTextAsync(Utils.GetWordPathForToday(), serializedWords);
    }
}