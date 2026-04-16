using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Administrator : User
{
    public Administrator(int id, VOName name, VOLastName lastName, VOPhone phone, VOEmail email, VOPassword password,
        VOUsername username)
        : base(id, name, lastName, phone, email, password, username)
    {
    }
}