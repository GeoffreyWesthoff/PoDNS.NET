using System.Collections;
using PoDNS.NET.errors;
using PoDNS.NET.models;

namespace PoDNS.NET;

public class PronounRecordParser
{
   public IRecord Parse(string data)
   {
      if (data == null)
      {
         throw new Exception();
      }
      var comment = "";
      var baseRecord = data;
      var commentIndex = data.IndexOf("#", StringComparison.Ordinal);

      if (commentIndex != -1)
      {
         comment = baseRecord[(commentIndex + 1)..].Trim();
         baseRecord = baseRecord[..commentIndex];
      }

      switch (baseRecord)
      {
         case null:
         case "":
            return !string.IsNullOrEmpty(comment) ? new CommentRecord(comment) : throw 
               new PronounParseException("Record can't be empty"); 
         case "*":
            return new WildcardRecord();
         case "!":
            return new NoneRecord();
      }
      
      // TODO: Conversions

      var pronounSet = ParsePronouns(baseRecord);
      return new PronounRecord(pronounSet, comment, data);
   }

   public PronounSet ParsePronouns(string record)
   {
      var parts = record.Split(";");
      var pronounsPart = parts[0].Trim();

      if (string.IsNullOrEmpty(pronounsPart))
      {
         throw new Exception(); // TODO: Pronouns can't be empty
      }

      List<PronounTag?> tags = [];
      tags.AddRange((from part in parts[1..] select part.Trim() into tagString where !string.IsNullOrEmpty(tagString) select ParseTag(tagString)).OfType<PronounTag?>());
      

      var pronouns = pronounsPart.Split("/");

      if (pronouns.Length < 2)
      {
         throw new PronounParseException("Must have at least subject and object"); 
      }

      if (pronouns.Select(pronoun => pronoun.Trim().ToLower()).Any(pnoun => string.IsNullOrEmpty(pnoun)))
      {
         throw new PronounParseException("Pronoun can't be empty"); 
      }

      var subject = pronouns[0];
      var @object = pronouns[1];
      if (subject == "they")
      {
         tags.Add(PronounTag.Plural);
      }
      var possessiveDeterminer = pronouns.Length > 2 ? pronouns[2]: null;
      var possessivePronoun = pronouns.Length > 3 ? pronouns[3] : null;
      var reflexive = pronouns.Length > 4 ? pronouns[4] : null;
      return new PronounSet(subject, @object, possessiveDeterminer, possessivePronoun, reflexive, tags);
   }

   public PronounTag? ParseTag(string tagString)
   {
      return tagString switch
      {
         "preferred" => PronounTag.Preferred,
         "plural" => PronounTag.Plural,
         "" => null,
         _ => throw new PronounParseException("This tag is invalid!") 
      };
   }
}
