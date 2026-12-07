Notificador[] canales = [new Email("ana@mail.com"), new Sms("3001234567")];
foreach (var c in canales)
    c.Notificar("Tu pedido salió");

abstract class Notificador
{
    protected abstract string Canal { get; }
    protected abstract void Enviar(string mensaje);

    public void Notificar(string mensaje)
    {
        Console.WriteLine($"[LOG] Enviando por {Canal}");
        Enviar(mensaje);
    }
}

class Email(string direccion) : Notificador
{
    protected override string Canal => "Email";
    protected override void Enviar(string mensaje) =>
        Console.WriteLine($"Email a {direccion}: {mensaje}");
}

class Sms(string numero) : Notificador
{
    protected override string Canal => "Sms";
    protected override void Enviar(string mensaje) =>
        Console.WriteLine($"Sms a {numero}: {mensaje}");
}