using Newtonsoft.Json;
using SpellingBee.Api.Domain;
using SpellingBee.Api.Infrastructure;

namespace SpellingBee.Api.Application.Repository;

public interface IUserScoreRepository
{
    public Task<UserScore> GetUserScoreForToday();
    public Task SaveUserScoreForToday(UserScore score);
}

public class UserScoreRepository : IUserScoreRepository
{
    public async Task<UserScore> GetUserScoreForToday()
    {
        if (!File.Exists(Utils.GetUserPathForToday())) return new UserScore();
        
        var text = await File.ReadAllTextAsync(Utils.GetUserPathForToday());
        var score = JsonConvert.DeserializeObject<UserScore>(text);
        return score ?? new UserScore();
    }

    public async Task SaveUserScoreForToday(UserScore score)
    {
        var serializedScore = JsonConvert.SerializeObject(score);
        await File.WriteAllTextAsync(Utils.GetUserPathForToday(), serializedScore);
    }
}