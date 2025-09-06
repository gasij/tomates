using System.Text;
using System.Text.Json;

namespace App.Topics.Classes.TomatoesTask;

/// <summary>
/// Куст, управляющий коллекцией томатов и их ростом.
/// </summary>
public class Bush
{
    public List<Tomato> Tomatoes { get; private set; }
    private readonly IRandom _random;

    public Bush(IRandom random)
    {
        _random = random;
        Tomatoes = new List<Tomato>();
    }

    public void Grow()
    {
        // Сначала удаляем спелые томаты (состояние 6)
        Tomatoes.RemoveAll(t => t.State == 6);

        // Затем растем существующие томаты
        if (Tomatoes.Count > 0)
        {
            // Выбираем случайное количество томатов для роста (от 1 до всех)
            int k = _random.Next(1, Tomatoes.Count + 1);

            // Выбираем k уникальных случайных индексов
            var indicesToGrow = new HashSet<int>();
            while (indicesToGrow.Count < k)
            {
                int index = _random.Next(0, Tomatoes.Count);
                indicesToGrow.Add(index);
            }

            // Растим только выбранные томаты
            foreach (int index in indicesToGrow)
            {
                Tomatoes[index].Grow();
            }
        }

        // Удаляем томаты, которые стали спелыми после роста
        Tomatoes.RemoveAll(t => t.State == 6);

        // С вероятностью 30% добавляем новый томат
        if (_random.NextDouble() < 0.3)
        {
            Tomatoes.Add(new Tomato());
        }
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append("{ \"tomatoes\": [");

        for (int i = 0; i < Tomatoes.Count; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append(Tomatoes[i].ToString());
        }

        sb.Append("] }");
        return sb.ToString();
    }
}