using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public abstract class User
{
    protected User()
    {
    }

    public User(int id, VOName name, VOLastName lastName, VOPhone phone, VOEmail email, VOPassword password,
        VOUsername username)
    {
        Id = id;
        Name = name;
        LastName = lastName;
        Phone = phone;
        Email = email;
        Password = password;
        Username = username;
        Validate();
    }

    public int Id { get; private set; }
    public VOName Name { get; private set; }
    public VOLastName LastName { get; private set; }
    public VOPhone Phone { get; private set; }
    public VOEmail Email { get; private set; }
    public VOPassword Password { get; private set; }
    public VOUsername Username { get; private set; }

    public void Validate()
    {
    }
}