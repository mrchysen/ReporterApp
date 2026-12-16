namespace ReporterApp.Core.Cars;

public static class CarGroupValidator
{
    private static readonly char[] InvalidNameChars = ['<', '>', ':', '"', '/', '\\', '|', '?', '*'];

    public static string? Validate(IReadOnlyList<CarGroup> groups)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var group in groups)
        {
            var name = group.Name.Trim();

            if (string.IsNullOrEmpty(name))
            {
                return "Название группы не может быть пустым.";
            }

            if (name.IndexOfAny(InvalidNameChars) >= 0)
            {
                return $"Название группы «{name}» содержит недопустимые символы: <>:\"/\\|?*.";
            }

            if (!names.Add(name))
            {
                return $"Группа с названием «{name}» уже существует.";
            }
        }

        var numberOwners = new Dictionary<string, string>();

        foreach (var group in groups)
        {
            var name = group.Name.Trim();

            foreach (var number in group.Numbers.Distinct())
            {
                if (numberOwners.TryGetValue(number, out var owner))
                {
                    return $"Номер «{number}» уже указан в группе «{owner}».";
                }

                numberOwners[number] = name;
            }
        }

        return null;
    }
}
