using App.Topics.Classes.TomatoesTask;

namespace App.Tests.Topics.Classes.TomatoesTask;

public class Step3Tests
{
    [Test]
    public void Tomato_Grow_ExtendedStates_1_2_3_4_5_5_5_6()
    {
        var t = new Tomato();
        int[] expected = { 1, 2, 3, 4, 5, 5, 5, 6, 6, 6 };
        for (int i = 0; i < expected.Length - 1; i++)
            t.Grow();
        Assert.That(t.State, Is.EqualTo(6));
    }

    [Test]
    public void Bush_RemoveTomatoes_RemovesState6()
    {
        var b = new Bush(new FixedRandom(1.0)); // не добавляет новые томаты
                                                // Добавим несколько томатов вручную
        b.Tomatoes.Add(new Tomato());
        b.Tomatoes.Add(new Tomato());
        // Доведём один до 6-го состояния по логике этапа 3 (после внедрения студентом)
        for (int i = 0; i < 7; i++) b.Tomatoes[0].Grow();
        // Второй пусть будет на 4
        for (int i = 0; i < 3; i++) b.Tomatoes[1].Grow();

        // Вызов Grow должен вызвать удаление спелых (RemoveTomatoes)
        b.Grow();

        Assert.That(b.Tomatoes.Count, Is.EqualTo(1)); // остался только несозревший
        Assert.That(b.Tomatoes[0].State, Is.Not.EqualTo(6));
    }

    private sealed class FixedRandom : IRandom
    {
        private readonly double _d;
        public FixedRandom(double d) { _d = d; }
        public double NextDouble() => _d; // >=0.3
        public int Next(int minInclusive, int maxExclusive) => minInclusive;
    }
}
