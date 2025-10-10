namespace CharacterSheets.Character;

public class Character
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string CallingName { get; set; }
    public string FullName { get; set; }

    public List<AddressDetails> Addresses { get; set; } = [];
    public ContactDetails Contact { get; set; }
    public SocialDetails Social { get; set; }
    public Miscellanous Misc { get; set; }
}

public class AddressDetails
{
    public string? Address { get; set; }
    public string? AddressUrl { get; set; }
    public string? City { get; set; }
    public string? ExtraInfo { get; set; }
}

public class ContactDetails
{
    public long Phone { get; set; }
    public long? WorkPhone { get; set; }
    public int Prefix { get; set; }
    public string? Email { get; set; }
}

public class SocialDetails
{
    public string? Instagram { get; set; }
    public string? Twitter { get; set; }
    public List<(string, string)>? Others { get; set; }
}

public class Miscellanous
{
    public List<string> Likes { get; set; }
    public List<string> Dislikes { get; set; }
    public List<string> Allergies { get; set; }
    public List<string> Fears { get; set; }
    public List<string> FamousQuotes { get; set; }
    public List<Gift> Gifts { get; set; }
}

public class Gift
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Url { get; set; }
    public bool Done { get; set; }
}