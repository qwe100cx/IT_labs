namespace Task2App.Models;

public abstract class LivingCreature
{
    protected LivingCreature(double maxSpeed, double speedStep)
    {
        if (maxSpeed <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxSpeed), "Максимальная скорость должна быть больше 0.");
        }

        if (speedStep <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(speedStep), "Шаг изменения скорости должен быть больше 0.");
        }

        MaxSpeed = maxSpeed;
        SpeedStep = speedStep;
        MovementSpeed = 0;
    }

    public double MovementSpeed { get; protected set; }

    public double MaxSpeed { get; }

    protected double SpeedStep { get; }

    public abstract void Move();

    public abstract void Stand();

    protected void IncreaseSpeed()
    {
        MovementSpeed = Math.Min(MaxSpeed, MovementSpeed + SpeedStep);
    }

    protected void DecreaseSpeed()
    {
        MovementSpeed = Math.Max(0, MovementSpeed - SpeedStep);
    }
}

public interface IVoiceCreature
{
    event EventHandler<string>? VoiceGiven;

    void GiveVoice();
}

public interface ITreeClimber
{
    string ClimbTree();
}

public sealed class Panther : LivingCreature, IVoiceCreature, ITreeClimber
{
    public Panther(double maxSpeed, double speedStep)
        : base(maxSpeed, speedStep)
    {
    }

    public event EventHandler<string>? VoiceGiven;

    public override void Move()
    {
        IncreaseSpeed();
    }

    public override void Stand()
    {
        DecreaseSpeed();
    }

    public void GiveVoice()
    {
        VoiceGiven?.Invoke(this, "Пантера рычит: Р-р-р!");
    }

    public string ClimbTree()
    {
        return "Пантера ловко залезла на дерево.";
    }
}

public sealed class Dog : LivingCreature, IVoiceCreature
{
    public Dog(double maxSpeed, double speedStep)
        : base(maxSpeed, speedStep)
    {
    }

    public event EventHandler<string>? VoiceGiven;

    public override void Move()
    {
        IncreaseSpeed();
    }

    public override void Stand()
    {
        DecreaseSpeed();
    }

    public void GiveVoice()
    {
        VoiceGiven?.Invoke(this, "Собака лает: Гав-гав!");
    }
}

public sealed class Turtle : LivingCreature
{
    public Turtle(double maxSpeed, double speedStep)
        : base(maxSpeed, speedStep)
    {
    }

    public override void Move()
    {
        IncreaseSpeed();
    }

    public override void Stand()
    {
        DecreaseSpeed();
    }
}
