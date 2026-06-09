namespace LogicaNegocio.Excepciones;

public record VOPhone
{
    public string Value { get; private set; }

    public VOPhone(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()                                                                                                                                                                                                          
    {                                                                                                                                                                                                                                
        if (string.IsNullOrEmpty(Value.Trim()))                                                                                                                                                                                      
        {                                                                                                                                                                                                                            
            throw new PhoneInvalidException("El teléfono no puede estar vacío.");                                                                                                                                                    
        }
        if (!Value.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == ' '))                                                                                                                                                    
        {                                       
            throw new PhoneInvalidException("El teléfono solo puede contener dígitos.");                                                                                                                                             
        }           
    }  
}