namespace espacioPersonal
{
    public enum TipoCargo
    {
        Auxiliar,
        Ingeniero,
        Especialista,
        Administrativo, // (Podés inventar otros para rellenar)
        Investigador
    }

    public class Empleado
    {
        public string? nombre { get; set; }
        public string? apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public char EstadoCivil { get; set; }
        public DateTime FechaIngreso { get; set; }  
        public double SueldoBasico { get; set; }
        public TipoCargo CargoDelEmpleado { get; set; }

        public int CalcularAntiguedad()
        {
            int antiguedad = DateTime.Today.Year - FechaIngreso.Year;
            
            return antiguedad;
        }

        public int EdadEmpleado()
        {
            int edad = DateTime.Today.Year - FechaNacimiento.Year;

            return edad;
        }

        public int TiempoJubilacion()
        {
            int cantidad = 65 - EdadEmpleado();

            if (cantidad < 0)
            {
                cantidad = 0;
            }
            return cantidad;
        } 

        public double CalcularSalario()
        {
            double adicional = 0;
            int antiguedad = CalcularAntiguedad();
            if (antiguedad <= 20)
            {
                adicional = SueldoBasico * (0.01 * antiguedad);
            } else
            {
                adicional = SueldoBasico * 0.25;
            }

            if (CargoDelEmpleado == TipoCargo.Ingeniero || CargoDelEmpleado == TipoCargo.Especialista)
            {
                adicional += SueldoBasico * 0.50;
            }

            if (char.ToUpper(EstadoCivil) == 'C')
            {
                adicional += 150000;
            }

            return SueldoBasico + adicional;
        }
    }
}