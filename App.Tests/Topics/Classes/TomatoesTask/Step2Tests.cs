using App.Topics.Classes.TomatoesTask;

namespace App.Tests.Topics.Classes.TomatoesTask;

public class Step2Tests
{
    [Test]
    public void Bush_NewTomato_TriggeredWith30PercentProbability()
    {
        // Для детерминизма проверим оба варианта: добавление и не добавление.
        var alwaysAddBush = new Bush(new FixedRandom(nextDouble: 0.2)); // < 0.3 => добавит
        var neverAddBush = new Bush(new FixedRandom(nextDouble: 0.9)); // >= 0.3 => не добавит

        alwaysAddBush.Grow();
        Assert.That(alwaysAddBush.Tomatoes.Count, Is.EqualTo(1));

        neverAddBush.Grow();
        Assert.That(neverAddBush.Tomatoes.Count, Is.EqualTo(0));
    }

    private sealed class FixedRandom : IRandom
    {
        private readonly double _value;
        public FixedRandom(double nextDouble) { _value = nextDouble; }
        public double NextDouble() => _value;
        public int Next(int minInclusive, int maxExclusive) => minInclusive;
    }
}
