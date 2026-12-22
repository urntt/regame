using System;
using System.Collections;
using NUnit.Framework;
using ReGame.Core;
using UnityEngine;

namespace ReGame.Tests
{
    public class DomainTests
    {
        public static IEnumerable Cases
        {
            get
            {
                foreach (Action test in RuleCases.All)
                    yield return new TestCaseData(test).SetName(test.Method.Name);
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void Gameplay(Action run) => run();

        [Test]
        public void UnitySaveCodecRecoversTheLastGoodRevision() =>
            RuleCases.Storage(profile => JsonUtility.ToJson(profile), JsonUtility.FromJson<Profile>);

        [Test]
        public void DuplicateSavesPreserveTheOlderRevisionAndDetectStaleData() =>
            RuleCases.PreservePreviousSave(profile => JsonUtility.ToJson(profile), JsonUtility.FromJson<Profile>);

        [Test]
        public void UnitySaveCodecMigratesAndPreservesV1() =>
            RuleCases.Migration(profile => JsonUtility.ToJson(profile), JsonUtility.FromJson<Profile>);

        [Test]
        public void UnitySaveCodecMigratesAndPreservesV2() =>
            RuleCases.MigrateCompanion(profile => JsonUtility.ToJson(profile), JsonUtility.FromJson<Profile>);

        [Test]
        public void UnitySaveCodecMigratesAndPreservesV3() =>
            RuleCases.MigrateUntimedWins(profile => JsonUtility.ToJson(profile), JsonUtility.FromJson<Profile>);

        [Test]
        public void UnitySaveCodecMigratesAndPreservesV4() =>
            RuleCases.MigrateLighthouse(profile => JsonUtility.ToJson(profile), JsonUtility.FromJson<Profile>);

        [Test]
        public void UnitySaveCodecMigratesAndPreservesV5() =>
            RuleCases.MigrateFlights(profile => JsonUtility.ToJson(profile), JsonUtility.FromJson<Profile>);

        [Test]
        public void UnitySaveCodecMigratesAndPreservesV6() =>
            RuleCases.MigrateClocks(profile => JsonUtility.ToJson(profile), JsonUtility.FromJson<Profile>);

        [Test]
        public void UnitySaveCodecMigratesAndPreservesV7() =>
            RuleCases.MigrateTide(profile => JsonUtility.ToJson(profile), JsonUtility.FromJson<Profile>);
    }
}
