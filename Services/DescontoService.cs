namespace AgenciaDeTurismo.Services
{
    public delegate decimal CalculateDelegate(decimal valor);
    public class DescontoService
    {
        public decimal AplicarDesconto(decimal valor)
        {
            return valor * 0.9m;
        }
    }
}
