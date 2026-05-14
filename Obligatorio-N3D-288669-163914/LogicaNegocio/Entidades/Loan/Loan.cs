namespace LogicaNegocio.Entidades;

public class Loan
{
    private Loan()
    {
    }

    public Loan(int id, VODate startDate, VODate endDate, Member member, Equipment telescope, Equipment mount,
        Equipment camera, Equipment eyepiece)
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
    public Equipment Telescope { get; private set; }
    public Equipment Mount { get; private set; }
    public Equipment Camera { get; private set; }
    public Equipment Eyepiece { get; private set; }
    public Status Status { get; private set; }

    public void Validate()
    {
    }
}