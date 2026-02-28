namespace SpellingBee.Api.Application.Repository;

public interface IFileRepository
{
    public bool DoesLetterFileForTodayExist();
}

public class FileRepository : IFileRepository
{
    public bool DoesLetterFileForTodayExist()
    {
        return File.Exists(Utils.GetLetterPathForToday());
    }
    
}