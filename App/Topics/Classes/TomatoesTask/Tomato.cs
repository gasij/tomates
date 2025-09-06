using System.Text;

namespace App.Topics.Classes.TomatoesTask;

public class Tomato
{
    public int State { get; private set; }

    public Tomato()
    {
        State = 1;
    }

    public void Grow()
    {
        if (State < 6) // Растет до 6 состояния
        {
            State++;
        }
    }

    public override string ToString()
    {
        return $"{{ \"state\": {State} }}";
    }
}