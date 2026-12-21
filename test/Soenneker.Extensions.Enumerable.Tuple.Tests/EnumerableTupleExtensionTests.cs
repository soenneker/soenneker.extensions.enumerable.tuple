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

    [Test]
    public void Queue_and_stack_skip_null_entries()
    {
        var items = new Tuple<string, int>[] { null!, System.Tuple.Create("key", 42) };
        var queue = new Queue<Tuple<string, int>>(items);
        var stack = new Stack<Tuple<string, int>>(items);
        if (!queue.ContainsItem("key", 42) || !stack.ContainsItem("key", 42) || stack.ContainsItem("key", 41))
            throw new InvalidOperationException();
    }
}
