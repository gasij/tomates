using App.Topics.Classes.TomatoesTask;

namespace App.Tests.Topics.Classes.TomatoesTask;

// Тесты помечены как * (дополнительные). Можно пропустить, если этап 4 не реализуется.
public class Step4_Tests_Optional
{
    [Test]
    public void RandomGrow_GrowsAtLeastOneAndAtMostAll_NoDuplicates()
    {
        // Куст с 5 томатами
        var fake = new SequenceRandom(
            nextDoubles: new double[] { 0.9 }, // не важно для добавления
            nextInts: new Queue<int>(new[] {
                 // Схема выбора:
                 // 1) количество k = Next(1, N+1) => пусть вернём 3
                 3,
                 // 2) индексы k штук уникально: 0,2,4
                 0,2,4
            })
        );

        var b = new Bush(fake);
        for (int i = 0; i < 5; i++) b.Tomatoes.Add(new Tomato());

        b.Grow(); // на этапе 4 внутри должен вызываться RandomGrow вместо GrowAll

        var states = b.Tomatoes.Select(t => t.State).ToArray();
        // Ровно три поднялись с 1 до 2: индексы 0,2,4
        Assert.That(states, Is.EqualTo(new[] { 2, 1, 2, 1, 2 }));
    }

    private sealed class SequenceRandom : IRandom
    {
        private readonly Queue<double> _doubles;
        private readonly Queue<int> _ints;
        public SequenceRandom(IEnumerable<double> nextDoubles, Queue<int> nextInts)
        {
            _doubles = new Queue<double>(nextDoubles);
            _ints = nextInts;
        }
        public double NextDouble() => _doubles.Count > 0 ? _doubles.Dequeue() : 1.0;
        public int Next(int minInclusive, int maxExclusive) => _ints.Count > 0 ? _ints.Dequeue() : minInclusive;
    }
}
