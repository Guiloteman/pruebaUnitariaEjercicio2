
namespace CodigoDePrueba
{
    public class Venta
    {
        public Random _venta { get; set; } = new Random();
        public Venta() 
        {
            _venta.NextDouble();
        }

        public double getTotal() 
        {
            return _venta.NextDouble();
        }
    }
}