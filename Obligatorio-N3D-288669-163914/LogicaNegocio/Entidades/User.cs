using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class User
{
    public int Id { get; set; }
    public VOName Name { get; set; }
    public VOLastName LastName { get; set; }
    public VOPhone Phone { get; set; }
    public VOEmail Email { get; set; }
    public VOPassword Password { get; set; }
    public VOUsername Username { get; set; }
    public Role Role { get; set; }
    
    private User(){ }

    public User(int id, VOName name, VOLastName lastName, VOPhone phone, VOEmail email, VOPassword password, VOUsername username, Role role)
    {
        Id = id;
        Name = name;
        LastName = lastName;
        Phone = phone;
        Email = email;
        Password = password;
        Username = username;
        Role = role;
        Validate();
    }

    public void Validate()
    {
        
    }
}