Console.WriteLine(new Producto("Café", 4500));

class Producto(string nombre, decimal precio)
{
    public override string ToString() => $"{nombre} - {precio}";
}