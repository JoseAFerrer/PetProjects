using System.Text.Json.Serialization;
using Newtonsoft.Json;
using SpellingBee.Api.Domain;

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
        var path = Utils.GetWordPathForToday();
        var text = await File.ReadAllTextAsync(path);
        var todayWords = JsonConvert.DeserializeObject<DailyWords>(text);
        return todayWords;
    }

    public async Task SaveTodayWords(DailyWords words)
    {
        var serializedWords = JsonConvert.SerializeObject(words);
        await File.WriteAllTextAsync(Utils.GetWordPathForToday(), serializedWords);
    }
}