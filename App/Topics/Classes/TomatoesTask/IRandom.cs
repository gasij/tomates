// Интерфейс абстракции случайности для детерминируемых тестов.
namespace App.Topics.Classes.TomatoesTask;

public interface IRandom
{
    // Возвращает вещественное число в диапазоне [0, 1).
    double NextDouble();

    // Возвращает целое число в диапазоне [minInclusive, maxExclusive).
    int Next(int minInclusive, int maxExclusive);
}
