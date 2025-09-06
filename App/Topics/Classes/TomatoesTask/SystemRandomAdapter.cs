namespace App.Topics.Classes.TomatoesTask;

// Адаптер над System.Random. В проде можно использовать его по умолчанию.
public sealed class SystemRandomAdapter : IRandom
{
    private readonly Random _random;

    public SystemRandomAdapter() : this(new Random()) { }

    public SystemRandomAdapter(Random random)
    {
        _random = random;
    }

    public double NextDouble() => _random.NextDouble();

    public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
}
