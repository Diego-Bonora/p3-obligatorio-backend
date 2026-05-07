namespace LogicaAplicacion.Dtos.Equipment;

public record AddEquipmentDto(
    int Id,
    string Type,
    string Brand,
    string Model,
    int Stock,
    // Telescope                                                                                                                                                                                                                 
    double? Opening,
    string? FocalRatio,
    double? FocalDistance,
    double? Weight,
    // Camera                                                                                                                                                                                                                    
    string? SensorType,
    double? Resolution,
    double? PixelSize,
    // Mount
    string? FrameType,
    double? Payload,
    bool? Computerized,
    // Eyepiece
    double? Diameter,
    double? ViewingAngle
)
{
}