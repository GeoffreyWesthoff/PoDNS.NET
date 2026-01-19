namespace PoDNS.NET.models;

public interface IRecord
{
   
}
public class PronounRecord(PronounSet pronounSet, string comment, string raw): IRecord
{
   public PronounSet PronounSet = pronounSet;
   public string Comment = comment;
   public string Raw = raw;

   public override string ToString()
   {
      var output = PronounSet.ToString();
      if (!string.IsNullOrEmpty(Comment))
      {
         output += $"# {Comment}";
      }

      return output;

   }
}

public class WildcardRecord(): IRecord
{
   public PronounSet PronounSet = new PronounSet("they", "them", []);

   public override string ToString()
   {
      return "they/them; plural";
   }
}

public class NoneRecord() : IRecord
{
   public override string ToString()
   {
      return "!";
   }
}

public class CommentRecord(string comment): IRecord
{
   public string Comment = comment;

   public override string ToString()
   {
      return $"# {Comment}";
   }
}