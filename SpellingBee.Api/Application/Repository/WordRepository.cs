using System.Text.Json.Serialization;
using Newtonsoft.Json;
using SpellingBee.Api.Domain;
using SpellingBee.Api.Infrastructure;

namespace SpellingBee.Api.Application.Repository;

public interface IWordRepository
{
    public Task<string[]> GetFullDictionary();
    public Task<DailyWords> GetTodayWords();
    public Task SaveTodayWords(DailyWords words);
}

public class WordRepository : IWordRepository
{
    public async Task<string[]> GetFullDictionary()
    {
        var allWords = await File.ReadAllLinesAsync(Constants.Paths.Dictionary);
        return allWords;
    }

    public async Task<DailyWords> GetTodayWords()
    {
        var text = await File.ReadAllTextAsync(Utils.GetWordPathForToday());
        var todayWords = JsonConvert.DeserializeObject<DailyWords>(text);
        return todayWords ?? new DailyWords();
    }

    public async Task SaveTodayWords(DailyWords words)
    {
        var serializedWords = JsonConvert.SerializeObject(words);
        await File.WriteAllTextAsync(Utils.GetWordPathForToday(), serializedWords);
    }
}