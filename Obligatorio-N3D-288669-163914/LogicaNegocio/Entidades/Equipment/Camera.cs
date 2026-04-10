using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Camera:Equipment
{
    public SensorType SensorType { get; set; }
    public VOResolution Resolution { get; set; }
    public VOPixelSize PixelSize { get; set; }

    private Camera()
    {
        
    }

    public Camera(SensorType sensorType, VOResolution resolution, VOPixelSize pixelSize)
    {
        SensorType = sensorType;
        Resolution = resolution;
        PixelSize = pixelSize;
        Validate();
    }

    public void Validate()
    {
        
    }
}