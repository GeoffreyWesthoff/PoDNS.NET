using System.Collections;
using DnsClient;
using DnsClient.Protocol;
using PoDNS.NET.models;

namespace PoDNS.NET;

public class PronounResolver
{
    private readonly LookupClient _lookupClient = new();
    public async Task<PronounResult?> GetPronounsFromRecord(string domain)
    {
        ArrayList responses = [];
        List<IRecord> records = [];
        var result = await _lookupClient.QueryAsync($"pronouns.{domain}", QueryType.TXT);
        foreach (var dnsResourceRecord in result.AllRecords)
        {
            switch (dnsResourceRecord)
            {
                case TxtRecord txtRecord:
                    responses.Add(string.Join(" ", txtRecord.Text));
                    break;
            }
        }

        records.AddRange(from string data in responses select new PronounRecordParser().Parse(data));

        var pronounResult = PronounResult.FromRecords(records);
        return pronounResult;

    }
}
