namespace SpellingBee.Api.Application.Repository;

public interface IFileRepository
{
    public bool DoesFileForTodayExist();
}

public class FileRepository : IFileRepository
{
    public bool DoesFileForTodayExist()
    {
        return File.Exists(Utils.GetLetterPathForToday());
    }
}