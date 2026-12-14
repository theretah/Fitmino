namespace Fitmino.Domain.Entities;

public class Exercise
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid WorkoutPlanId { get; private set; }
    public int Order { get; private set; }
    public string Name { get; private set; } = default!;
    public string Muscle { get; private set; } = default!;
    public int Sets { get; private set; }
    public string Reps { get; private set; } = default!;
    public int RestSeconds { get; private set; }
    public string Intensity { get; private set; } = default!;
    public string Tip { get; private set; } = default!;

    public Exercise() { }

    internal Exercise(
        int order,
        string name,
        string muscle,
        int sets,
        string reps,
        int restSeconds,
        string intensity,
        string tip
    )
    {
        Order = order;
        Name = name;
        Muscle = muscle;
        Sets = sets;
        Reps = reps;
        RestSeconds = restSeconds;
        Intensity = intensity;
        Tip = tip;
    }
}
