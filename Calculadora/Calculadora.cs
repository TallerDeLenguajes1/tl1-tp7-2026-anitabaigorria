namespace espacioCalculadora
{
    public class Calculadora
    {
        double dato;

        public void Sumar(double valor)
        {
            dato += valor;
        }

        public void Restar(double valor)
        {
            dato -= valor;
        }

        public void Multiplicar(double valor)
        {
            dato *= valor;
        }

        public void Dividir(double valor)
        {
            dato /= valor;
        }

        public void Limpiar()
        {
            dato = 0;
        }

        // variable publica con primera en mayuscula (privadas todo minuscula) generalmente tienen el mismo nombre y se diferencian en eso 
        public double Resultado
        {
            get => dato;
        }
    }
}