using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Camera
{
    public VOSensorType SensorType { get; set; }

    public VOResolution Resolution { get; set; }

    public VOPixelSize PixelSize { get; set; }

    private Camera()
    {
        
    }

    public Camera(VOSensorType sensorType, VOResolution resolution, VOPixelSize pixelSize)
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