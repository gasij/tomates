using System.Text;

namespace App.Topics.Classes.TomatoesTask;

public class Tomato
{
    public int State { get; private set; }
    private int _growthStage;
    private int _stage5Counter;

    public Tomato()
    {
        State = 1;
        _growthStage = 1;
        _stage5Counter = 0;
    }

    public void Grow()
    {
        _growthStage++;

        if (_growthStage <= 4)
        {
            State = _growthStage;
        }
        else if (_growthStage <= 7)
        {
            State = 5;
            _stage5Counter = _growthStage - 4; // Счетчик задержки на состоянии 5
        }
        else
        {
            State = 6;
        }
    }

    public override string ToString()
    {
        return $"{{ \"state\": {State} }}";
    }
}