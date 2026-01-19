namespace PoDNS.NET.errors;

public class PronounParseException(string message): Exception
{
    private new string Message = message;

    public override string ToString()
    {
        return Message;
    }
}