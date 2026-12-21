using System;
using System.Collections.Generic;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Enumerable.Tuple.Tests;

public class EnumerableTupleExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task MatchesTupleComponentsInSet()
    {
        var items = new HashSet<Tuple<string, int>> { null!, System.Tuple.Create("key", 42) };
        await Assert.That(items.ContainsItem("key", 42)).IsTrue();
        await Assert.That(items.ContainsItem("key", 41)).IsFalse();
    }
}
