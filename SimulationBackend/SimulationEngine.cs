namespace SimulationBackend;

public class Product {
    public int Id { get; set; }
}

public class GanttTask
{
    public string Machine { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}

public class SimulationEngine
{
    private int _productId = 0;
    private readonly List<GanttTask> _tasks = new();
    public IReadOnlyList<GanttTask> Tasks => _tasks;

    public async Task RunSimulation(Action onUpdated, CancellationToken token)
    {
        for (int i = 0; i < 10 && !token.IsCancellationRequested; i++)
        {
            var product = new Product { Id = _productId++ };

            await SimulateStep(product, "Machine A", TimeSpan.FromSeconds(1), onUpdated);
            await SimulateStep(product, "Machine B", TimeSpan.FromSeconds(0.5), onUpdated);
        }   
    }

    private async Task SimulateStep(Product product, string machine, TimeSpan duration, Action onUpdated)
    {
        var start = DateTime.Now;
        await Task.Delay(duration);
        var end = DateTime.Now;

        _tasks.Add(new GanttTask
        {
            Machine = machine,
            Start = start,
            End = end
        });
        onUpdated?.Invoke();
    }
}