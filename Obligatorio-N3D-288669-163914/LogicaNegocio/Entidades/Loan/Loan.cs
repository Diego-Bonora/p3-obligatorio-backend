using LogicaNegocio.Excepciones.Loan;

namespace LogicaNegocio.Entidades;

public class Loan
{
    private Loan()
    {
    }

    public Loan(int id, VODate startDate, VODate endDate, Member member, Telescope telescope, Mount mount,
        Camera? camera, Eyepiece? eyepiece)
    {
        Id = id;
        StartDate = startDate;
        EndDate = endDate;
        Member = member;
        Telescope = telescope;
        Mount = mount;
        Camera = camera;
        Eyepiece = eyepiece;
        Status = new OnLoan(0);
        Validate();
    }

    public int Id { get; private set; }
    public VODate StartDate { get; private set; }
    public VODate EndDate { get; private set; }
    public Member Member { get; private set; }
    public Telescope Telescope { get; private set; }
    public Mount Mount { get; private set; }
    public Camera? Camera { get; private set; }
    public Eyepiece? Eyepiece { get; private set; }
    public Status Status { get; set; }

    public void Validate()
    {
        if (Camera == null && Eyepiece == null)
            throw new CameraOrEyepieceRequiredException("Se debe solicitar al menos una cámara o un ocular.");

        if (EndDate.Value < StartDate.Value)
            throw new DateInvalidException("La fecha de fin debe ser posterior a la fecha de inicio.");

        if (Mount.Payload.Value < Telescope.Weight.Value)
            throw new MountIncompatibleException(
                $"La carga útil de la montura ({Mount.Payload.Value} kg) no soporta el peso del telescopio ({Telescope.Weight.Value} kg).");

        if (Camera != null && Mount.FrameType is not (Equatorial or Hybrid))
            throw new MountTypeRequiredForCameraException(
                "Para astrofotografía se requiere una montura ecuatorial o híbrida.");
    }
}