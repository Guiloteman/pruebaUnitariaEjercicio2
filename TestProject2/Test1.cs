namespace TestProject2
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            CodigoDePrueba.Venta venta = new CodigoDePrueba.Venta();
            var valor = CodigoDePrueba.ReglaDeDescuento.calcular(venta);
            Assert.IsNotNull(valor);
        }
    }
}
