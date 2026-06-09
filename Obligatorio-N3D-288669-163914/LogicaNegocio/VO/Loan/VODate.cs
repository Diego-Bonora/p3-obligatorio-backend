using LogicaNegocio.Excepciones.Loan;

namespace LogicaNegocio.Entidades;

public record VODate
{
    public DateTime Value { get; private set; }
    
    public VODate(DateTime value)
    {
        Value = value;
        Validate();
    }
    private void Validate()                                                                                                                                                                                                          
    {                                                                                                                                                                                                                                
        if (Value == DateTime.MinValue)                                                                                                                                                                                              
        {                                                                                                                                                                                                                            
            throw new DateInvalidException("La fecha no puede estar vacía.");                                                                                                                                                      
        }                                   
    }

}