using espacioPersonal;

Empleado[] listaEmpleados = new Empleado[]
{
    // Empleado 1
    new Empleado 
    { 
        nombre = "Juan", 
        apellido = "Pérez",
        EstadoCivil = 'S',
        SueldoBasico = 500000,
        FechaNacimiento = new DateTime(1990, 5, 15),
        FechaIngreso = new DateTime(2015, 3, 1),
        CargoDelEmpleado = TipoCargo.Ingeniero
    },
    
    // Empleado 2
    new Empleado 
    { 
        nombre = "María", 
        apellido = "Gómez",
        EstadoCivil = 'C',
        SueldoBasico = 450000,
        FechaNacimiento = new DateTime(1995, 8, 20),
        FechaIngreso = new DateTime(2021, 6, 15),
        CargoDelEmpleado = TipoCargo.Especialista
    },

    // Empleado 3
    new Empleado 
    { 
        nombre = "Ana", 
        apellido = "Baigorria",
        EstadoCivil = 'C',
        SueldoBasico = 780000,
        FechaNacimiento = new DateTime(1995, 8, 20),
        FechaIngreso = new DateTime(2021, 6, 15),
        CargoDelEmpleado = TipoCargo.Administrativo
    }
};

double totalSalarios = 0;
Empleado masproximo = null;
int max = 100;
foreach (var empleado in listaEmpleados)
{
    totalSalarios += empleado.CalcularSalario();

    int faltante = empleado.TiempoJubilacion();
    
    if (faltante < max)
    {
        max = faltante;
        masproximo = empleado;
    }
}
Console.WriteLine($"El monto total en concepto de salarios es: ${totalSalarios}");

if (masproximo != null)
{
    Console.WriteLine("El empleado más próximo a jubilarse es:");
    mostrarDatos(masproximo); // Le paso 0 al índice porque es uno solo
}

void mostrarDatos(Empleado mostrar)
{
    Console.WriteLine($"--- {mostrar.nombre},{mostrar.apellido} - {mostrar.FechaNacimiento} ---");
    Console.WriteLine($"- Estado Civil: {mostrar.EstadoCivil}");
    Console.WriteLine($"- Sueldo basico: ${mostrar.SueldoBasico}");
    Console.WriteLine($"- Fecha de ingreso: {mostrar.FechaIngreso}");
    Console.WriteLine($"- Cargo: {mostrar.CargoDelEmpleado}");
    Console.WriteLine($"------------------------------------------------------------------------");
}