using PoDNS.NET;
using PoDNS.NET.models;

PronounResolver pronounRecordGetter = new();

var pronouns = await pronounRecordGetter.GetPronounsFromRecord("auxim.gay");

