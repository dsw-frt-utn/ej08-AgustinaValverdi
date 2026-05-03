namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var helper = new ProductHelper();

            string etiqueta = helper.ObtenerEtiquetaProducto(
                _code: 1234567890,
                _description: "Notebook Dell Inspiron",
                _price: 1599.99m
            );

            Console.WriteLine(etiqueta);
        }
    }
}
