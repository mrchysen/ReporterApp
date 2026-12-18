namespace ReporterApp.Core.Cars;

public static class CarGroupCars
{
    public static List<Car> CreateFresh(CarGroup group)
    {
        ArgumentNullException.ThrowIfNull(group);

        return group.Numbers
            .Select(number => new Car { Number = number })
            .ToList();
    }

    public static List<Car> Merge(CarGroup group, IEnumerable<Car> existingCars)
    {
        ArgumentNullException.ThrowIfNull(group);

        var carsByNumber = new Dictionary<string, Queue<Car>>(StringComparer.Ordinal);

        foreach (var car in existingCars ?? [])
        {
            var number = car.Number ?? string.Empty;

            if (!carsByNumber.TryGetValue(number, out var queue))
            {
                queue = new Queue<Car>();
                carsByNumber[number] = queue;
            }

            queue.Enqueue(car);
        }

        var result = new List<Car>(group.Numbers.Count);

        foreach (var number in group.Numbers)
        {
            if (carsByNumber.TryGetValue(number, out var queue) && queue.Count > 0)
            {
                result.Add(queue.Dequeue());
            }
            else
            {
                result.Add(new Car { Number = number });
            }
        }

        return result;
    }
}
