namespace LogicaNegocio.Entidades;

using LogicaNegocio.Excepciones;

public class Loan
{
    public int Id { get; set; }
    public VODate StartDate { get; set; }
    public VODate EndDate { get; set; }
    public Member Member { get; set; }
    public Equipment Telescope { get; set; }
    public Equipment Mount { get; set; }
    public Equipment Camera { get; set; }
    public Equipment Eyepiece { get; set; }
    
    
    private Loan(){ }
    
    public Loan(int id, VODate startDate, VODate endDate, Member member,  Equipment telescope, Equipment mount, Equipment camera, Equipment eyepiece )
    {
        Id = id;
        StartDate = startDate;
        EndDate = endDate;
        Member = member;
        Telescope = telescope;
        Mount = mount;
        Camera = camera;
        Eyepiece = eyepiece;
        Validate();
    }
    public void Validate()
    {
        
    }
}