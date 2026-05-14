using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Camera : Equipment
{
    private Camera()
    {
    }

    public Camera(int id, VOBrand brand, VOModel model, VOStock stock, SensorType sensorType, VOResolution resolution,
        VOPixelSize pixelSize) : base(id, brand, model, stock)
    {
        SensorType = sensorType;
        Resolution = resolution;
        PixelSize = pixelSize;
        Validate();
    }

    public SensorType SensorType { get; private set; }
    public VOResolution Resolution { get; private set; }
    public VOPixelSize PixelSize { get; private set; }

    public void Validate()
    {
    }
}