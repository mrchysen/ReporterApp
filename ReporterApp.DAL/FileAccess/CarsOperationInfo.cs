namespace DAL.FileAccess;

public class CarsOperationInfo
{
    public FileOperationResult Result { get; set; }

    public List<Car> Cars { get; set; } = new();

    public string Group { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public string Message { get; set; } = string.Empty;

    public override string ToString() 
        => $"{Result.ToString()}: {Message}";
}
