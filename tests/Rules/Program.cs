using System;
using System.Text.Json;
using ReGame.Core;
using ReGame.Tests;

int failed = 0;
var settings = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };
foreach (var test in RuleCases.All)
{
    try
    {
        test();
        Console.WriteLine($"PASS {test.Method.Name}");
    }
    catch (Exception e) { Console.Error.WriteLine($"FAIL {test.Method.Name}: {e}"); failed++; }
}

try
{
    Profile Decode(string json)
    {
        try { return JsonSerializer.Deserialize<Profile>(json, settings); }
        catch (JsonException e) { throw new FormatException("Invalid JSON.", e); }
    }
    RuleCases.Storage(data => JsonSerializer.Serialize(data, settings), Decode);
    Console.WriteLine("PASS save roundtrip and recovery");
}
catch (Exception e) { Console.Error.WriteLine($"FAIL save recovery: {e}"); failed++; }

Console.WriteLine($"{RuleCases.All.Length + 1} checks, {failed} failures");
return failed == 0 ? 0 : 1;
