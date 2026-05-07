namespace AppWeb.Models.Equipment;

public record VMEquipment
{
    public int Id { get; set; }
    public string Type { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }

    public int Stock { get; set; }

    // Telescope
    public double? Opening { get; set; }
    public string? FocalRatio { get; set; }
    public double? FocalDistance { get; set; }

    public double? Weight { get; set; }

    // Camera
    public string? SensorType { get; set; }
    public double? Resolution { get; set; }

    public double? PixelSize { get; set; }

    // Mount
    public string? FrameType { get; set; }
    public double? Payload { get; set; }

    public bool? Computerized { get; set; }

    // Eyepiece
    public double? Diameter { get; set; }
    public double? ViewingAngle { get; set; }
}