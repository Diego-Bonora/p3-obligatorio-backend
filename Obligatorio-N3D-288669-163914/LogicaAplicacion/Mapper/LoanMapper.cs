using LogicaAplicacion.Dtos.Loan;
using LogicaNegocio.Entidades;
using LoanEntity = LogicaNegocio.Entidades.Loan;

namespace LogicaAplicacion.Mappers;

public static class LoanMapper
{
    public static ListLoanDto ToDto(LoanEntity loan)
    {
        return new ListLoanDto(
            loan.Id,
            loan.Member.Id,
            $"{loan.Member.Name.Value} {loan.Member.LastName.Value}",
            $"{loan.Telescope.Brand.Value} {loan.Telescope.Model.Value}",
            $"{loan.Mount.Brand.Value} {loan.Mount.Model.Value}",
            loan.Camera != null ? $"{loan.Camera.Brand.Value} {loan.Camera.Model.Value}" : null,
            loan.Eyepiece != null ? $"{loan.Eyepiece.Brand.Value} {loan.Eyepiece.Model.Value}" : null,
            loan.StartDate.Value,
            loan.EndDate.Value,
            loan.Status.GetType().Name
        );
    }

    public static IEnumerable<ListLoanDto> ToListDto(IEnumerable<LoanEntity> loans)
    {
        return loans.Select(ToDto);
    }
    
     public static ListLoanByMemberDto ToByMemberDto(LoanEntity loan)                                                                                                                                                                 
  {                                                                                                                                                                                                                                
      bool atrasado = loan.Status is OnLoan && DateTime.Now > loan.EndDate.Value;
                                                                                                                                                                                                                                   
      return new ListLoanByMemberDto(                                                                                                                                                                                              
          loan.Id,                                                                                                                                                                                                                 
          $"{loan.Telescope.Brand.Value} {loan.Telescope.Model.Value}",                                                                                                                                                            
          $"{loan.Mount.Brand.Value} {loan.Mount.Model.Value}",
          loan.Camera != null ? $"{loan.Camera.Brand.Value} {loan.Camera.Model.Value}" : null,                                                                                                                                     
          loan.Eyepiece != null ? $"{loan.Eyepiece.Brand.Value} {loan.Eyepiece.Model.Value}" : null,                                                                                                                               
          loan.StartDate.Value,                                                                                                                                                                                                    
          loan.EndDate.Value,                                                                                                                                                                                                      
          loan.Status.GetType().Name,                                                                                                                                                                                              
          atrasado
      );                                                                                                                                                                                                                           
  }               

  public static IEnumerable<ListLoanByMemberDto> ToListByMemberDto(IEnumerable<LoanEntity> loans)                                                                                                                                  
  {
      return loans.Select(ToByMemberDto);                                                                                                                                                                                          
  } 
  public static ListMemberByTelescopeDto MemberByTelescopeDto(Member member)                                                                                         
  {                                                                                                                                                                    
      return new ListMemberByTelescopeDto(                                                                                                                             
          member.Id,                                                                                                                                                   
          $"{member.Name.Value} {member.LastName.Value}"                                                                                                               
      );                                      
  }                                                                                                                                                                    
                  
  public static IEnumerable<ListMemberByTelescopeDto> ListMemberByTelescopeDto(IEnumerable<Member> members)                                                          
  {                                       
      return members.Select(MemberByTelescopeDto);                                                                                                                   
  }   
}
