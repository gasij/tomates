using App.Topics.Classes.TomatoesTask;

namespace App.Tests.Topics.Classes.TomatoesTask;

public class Step1Tests
{
    [Test]
    public void Tomato_DefaultState_IsOne()
    {
        var t = new Tomato();
        Assert.That(t.State, Is.EqualTo(1));
    }

    [Test]
    public void Tomato_Grow_ProgressesToFiveAndStays()
    {
        var t = new Tomato();
        for (int i = 0; i < 10; i++) t.Grow();
        // На этапе 1 Tomato должен остановиться на 5
        Assert.That(t.State, Is.EqualTo(5));
    }

    [Test]
    public void Tomato_ToString_Format()
    {
        var t = new Tomato();
        var s1 = t.ToString();
        Assert.That(s1, Is.EqualTo("{ \"state\": 1 }"));
        t.Grow();
        Assert.That(t.ToString(), Is.EqualTo("{ \"state\": 2 }"));
    }

    [Test]
    public void Bush_ToString_EmptyList()
    {
        var b = new Bush(new TestRandom(alwaysAdd:false));
        Assert.That(b.ToString(), Is.EqualTo("{ \"tomatoes\": [] }"));
    }

    [Test]
    public void Bush_Grow_CallsGrowAll()
    {
        var b = new Bush(new TestRandom(alwaysAdd:false));
        b.Tomatoes.Add(new Tomato());
        b.Tomatoes.Add(new Tomato());
        b.Grow();
        Assert.That(b.Tomatoes.All(t => t.State == 2), Is.True);
    }

    private sealed class TestRandom : IRandom
    {
        private readonly bool _alwaysAdd;
        public TestRandom(bool alwaysAdd) { _alwaysAdd = alwaysAdd; }
        public double NextDouble() => _alwaysAdd ? 0.0 : 1.0; // 0 => добавит, 1 => не добавит
        public int Next(int minInclusive, int maxExclusive) => minInclusive;
    }
}
