using System.Text.Json.Serialization;
using Newtonsoft.Json;
using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.Repository;

public interface IWordRepository
{
    public Task SaveTodayWords(DailyWords words);
}

public class WordRepository : IWordRepository
{
    public async Task SaveTodayWords(DailyWords words)
    {
        var serializedWords = JsonConvert.SerializeObject(words);
        await File.WriteAllTextAsync(Utils.GetWordPathForToday(), serializedWords);
    }
}