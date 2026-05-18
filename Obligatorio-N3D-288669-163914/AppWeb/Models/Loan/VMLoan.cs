namespace AppWeb.Models.Loan;

public class VMLoan
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MemberId { get; set; }
    public int TelescopeId { get; set; }
    public int MountId { get; set; }
    public int? CameraId { get; set; }
    public int? EyepieceId { get; set; }
}
