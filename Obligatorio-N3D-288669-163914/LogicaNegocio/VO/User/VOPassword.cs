namespace LogicaNegocio.Excepciones;

public record VOPassword
{
    public string Value { get; private set; }

    public VOPassword(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
            throw new PasswordInvalidException("La contraseña no puede estar vacía");

        if (Value.Length < 8)
            throw new PasswordInvalidException("La contraseña debe tener al menos 8 caracteres");

        if (!Value.Any(char.IsUpper))
            throw new PasswordInvalidException("La contraseña debe contener al menos una mayúscula");

        if (!Value.Any(char.IsLower))
            throw new PasswordInvalidException("La contraseña debe contener al menos una minúscula");

        if (!Value.Any(char.IsDigit))
            throw new PasswordInvalidException("La contraseña debe contener al menos un número");

        if (!Value.Any(ch => !char.IsLetterOrDigit(ch)))
            throw new PasswordInvalidException("La contraseña debe contener al menos un carácter especial");
    }
}