using System;
using System.Text.Json;
using ReGame.Core;
using ReGame.Tests;

int failed = 0, passed = 0;
var settings = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };

void Run(string name, Action test)
{
    try { test(); Console.WriteLine("PASS " + name); passed++; }
    catch (Exception e) { Console.Error.WriteLine($"FAIL {name}: {e}"); failed++; }
}

Profile Decode(string json)
{
    try { return JsonSerializer.Deserialize<Profile>(json, settings); }
    catch (JsonException e) { throw new FormatException("Invalid JSON.", e); }
}

string Encode(Profile data) => JsonSerializer.Serialize(data, settings);

foreach (var test in RuleCases.All) Run(test.Method.Name,test);
Run(nameof(RuleCases.Storage),() => RuleCases.Storage(Encode,Decode));
Run(nameof(RuleCases.PreservePreviousSave),() => RuleCases.PreservePreviousSave(Encode,Decode));
Run(nameof(RuleCases.Migration),() => RuleCases.Migration(Encode,Decode));
Run(nameof(RuleCases.MigrateCompanion),() => RuleCases.MigrateCompanion(Encode,Decode));
Run(nameof(RuleCases.MigrateUntimedWins),() => RuleCases.MigrateUntimedWins(Encode,Decode));
Run(nameof(RuleCases.MigrateLighthouse),() => RuleCases.MigrateLighthouse(Encode,Decode));
Run(nameof(RuleCases.MigrateFlights),() => RuleCases.MigrateFlights(Encode,Decode));
Run(nameof(RuleCases.MigrateClocks),() => RuleCases.MigrateClocks(Encode,Decode));
Run(nameof(RuleCases.MigrateTide),() => RuleCases.MigrateTide(Encode,Decode));

Console.WriteLine($"{passed+failed} checks, {failed} failures");
return failed == 0 ? 0 : 1;
