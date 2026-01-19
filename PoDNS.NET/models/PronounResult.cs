namespace PoDNS.NET.models;

public class PronounResult (PronounSet? preferredSet, List<PronounSet>? allSets, bool? acceptsAny, bool? prefersName)
{
    public PronounSet? PreferredSet = preferredSet;
    public List<PronounSet>? AllSets = allSets;

    private bool? AcceptsAny = acceptsAny;
    public bool? PrefersName = prefersName;
    
   public static PronounResult FromRecords(List<IRecord> records)
   {
       if (records.Count == 0)
       {
           return null;
       }

       var effectiveRecords = records.Where((r) => r.GetType() != typeof(CommentRecord)).ToList();

       if (!effectiveRecords.Any())
       {
           return null;
       }

       if (effectiveRecords.Count() == 1 && effectiveRecords[0].GetType() == typeof(NoneRecord))
       {
           return None();
       }

       var hasWildcard = false;
       List<PronounSet> pronounSets = [];
       foreach(var record in effectiveRecords)
       {
           if (record.GetType() == typeof(WildcardRecord))
           {
               hasWildcard = true;
           } else if (record.GetType() == typeof(PronounRecord))
           {
               var r = (PronounRecord)record;
               pronounSets.Add(r.PronounSet);
           } 
       }

       if (hasWildcard && pronounSets.Count == 0)
       {
           var defaultSet = new PronounSet("they", "them", []);
           return Wildcard(defaultSet, [defaultSet]);
       }

       PronounSet preferred = SelectPreferred(pronounSets);

       if (hasWildcard)
       {
           return Wildcard(preferred, pronounSets);
       }
       else
       {
           return Standard(preferred, pronounSets);
       }
   }


   private static PronounSet SelectPreferred(List<PronounSet> pronounSets)
   {
       switch (pronounSets.Count)
       {
           case 0:
               return null;
           case 1:
               return pronounSets[0];
           default:
           {
               var preferredSets = pronounSets.Where(set => set.Tags.Contains(PronounTag.Preferred)).ToList();
               return preferredSets.Count == 0 ? pronounSets[0] : preferredSets[0];
           }
       }
   }

   public static PronounResult None()
   {
       return new PronounResult(null, null, null, true);
   }

   public static PronounResult Wildcard(PronounSet preferred, List<PronounSet> pronounSets)
   {
       return new PronounResult(preferred, pronounSets, true, false);
   }

   public static PronounResult Standard(PronounSet preferred, List<PronounSet> allSets)
   {
       return new PronounResult(preferred, allSets, false, false);
   }

   public override string ToString()
   {
       if (PrefersName == true)
       {
           return "PronounResult{PrefersName=true}";
       }

       var output = "PronounResult{";

       if (PreferredSet != null)
       {
           output += $"preferred={PreferredSet}";
       }

       if (AcceptsAny == true)
       {
           output += ", acceptsAny=true";
       }

       if (AllSets is { Count: > 0 })
       {
           output += $", allSets={string.Join(" | ", AllSets)}";
       }

       output += "}";
       return output;
   }
}