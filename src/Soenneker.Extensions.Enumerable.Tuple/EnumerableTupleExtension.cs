using System;
using System.Collections.Generic;

namespace Soenneker.Extensions.Enumerable.Tuple;

/// <summary>
/// Provides extension methods for working with sequences of tuples, enabling convenient operations such as checking for
/// the presence of specific tuple elements within an enumerable collection.
/// </summary>
/// <remarks>This static class contains methods that extend them to simplify common
/// tuple-based queries. All methods are implemented as extension methods and can be called directly on compatible
/// enumerable collections. Methods in this class use the default equality comparers for tuple element types unless
/// otherwise specified.</remarks>
public static class EnumerableTupleExtension
{
    /// <summary>
    /// Checks if <paramref name="item1"/> and <paramref name="item2"/> match any tuple (Item1 &amp; Item2) in <paramref name="source"/>.
    /// </summary>
    /// <returns><see langword="true"/> when <paramref name="item1"/> and <paramref name="item2"/> match any tuple (Item1 &amp; Item2) in <paramref name="source"/>; otherwise <see langword="false"/>.</returns>
    public static bool ContainsItem<TFirst, TSecond>(this IEnumerable<Tuple<TFirst, TSecond>> source, TFirst item1, TSecond item2)
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        if (source is Tuple<TFirst, TSecond>[] array)
        {
            foreach (var item in array)
            {
                if (Matches(item, item1, item2))
                    return true;
            }

            return false;
        }

        if (source is List<Tuple<TFirst, TSecond>> list)
        {
            foreach (var item in list)
            {
                if (Matches(item, item1, item2))
                    return true;
            }

            return false;
        }

        if (source is HashSet<Tuple<TFirst, TSecond>> set)
        {
            foreach (var item in set)
            {
                if (Matches(item, item1, item2))
                    return true;
            }

            return false;
        }

        return ContainsRemaining(source, item1, item2);

        static bool ContainsRemaining(IEnumerable<Tuple<TFirst, TSecond>> source, TFirst item1, TSecond item2)
        {
            if (source is Queue<Tuple<TFirst, TSecond>> queue && queue.GetType() == typeof(Queue<Tuple<TFirst, TSecond>>))
            {
                foreach (var item in queue)
                {
                    if (Matches(item, item1, item2))
                        return true;
                }

                return false;
            }

            if (source is Stack<Tuple<TFirst, TSecond>> stack && stack.GetType() == typeof(Stack<Tuple<TFirst, TSecond>>))
            {
                foreach (var item in stack)
                {
                    if (Matches(item, item1, item2))
                        return true;
                }

                return false;
            }

            foreach (var item in source)
            {
                if (Matches(item, item1, item2))
                    return true;
            }

            return false;

        }

        static bool Matches(Tuple<TFirst, TSecond>? item, TFirst first, TSecond second) =>
            item is not null && EqualityComparer<TFirst>.Default.Equals(item.Item1, first) &&
            EqualityComparer<TSecond>.Default.Equals(item.Item2, second);
    }

    /// <summary>
    /// Checks if <paramref name="item"/> matches any tuple (Item1 &amp; Item2) in <paramref name="source"/>.
    /// </summary>
    /// <returns><see langword="true"/> when <paramref name="item"/> matches any tuple (Item1 &amp; Item2) in <paramref name="source"/>; otherwise <see langword="false"/>.</returns>
    public static bool ContainsItem<TFirst, TSecond>(this IEnumerable<Tuple<TFirst, TSecond>> source, Tuple<TFirst, TSecond> item)
    {
        if (item is null)
            throw new ArgumentNullException(nameof(item));

        return source.ContainsItem(item.Item1, item.Item2);
    }
}