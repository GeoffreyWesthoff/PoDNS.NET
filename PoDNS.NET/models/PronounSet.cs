namespace PoDNS.NET.models;

public class PronounSet(
    string subject,
    string @object,
    string? possessiveDeterminer,
    string? possessivePronoun,
    string? reflexive,
    List<PronounTag?> tags)
{
    public readonly string Subject = subject;
    public readonly string Object = @object;
    public readonly string? PossessiveDeterminer = possessiveDeterminer;
    public readonly string? PossessivePronoun = possessivePronoun;
    public readonly string? Reflexive = reflexive;
    public List<PronounTag?> Tags = tags;

    public PronounSet(string subject, string @object, List<PronounTag?> tags) : this(
        subject, @object, null, null, null, tags
    ) {}


    public override string ToString()
    {
        var output = $"{Subject}/{Object}";
        if (!string.IsNullOrEmpty(PossessiveDeterminer))
        {
            output += $"/{PossessiveDeterminer}";
        }

        if (!string.IsNullOrEmpty(PossessivePronoun))
        {
            output += $"/{PossessivePronoun}";
        }

        if (!string.IsNullOrEmpty(Reflexive))
        {
            output += $"/{Reflexive}";
        }

        foreach (var tag in Tags)
        {
            switch (tag)
            {
                case PronounTag.Plural:
                {
                    output += "; plural";
                    break;
                }
                case PronounTag.Preferred:
                {
                    output += "; preferred";
                    break;
                }
                case null:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        return output;
    }
}
        