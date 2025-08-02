class Empleado
{
    public string Nombre { get; set; }
    public double Salario { get; set; }
}

class Gerente : Empleado
{
    public void TomarDecision()
    {
        Console.WriteLine($"{Nombre} está tomando una decisión.");
    }
}

class Desarrollador : Empleado
{
    public void Programar()
    {
        Console.WriteLine($"{Nombre} está programando.");
    }
}
class Vehiculo
{
    public void Avanzar()
    {
        Console.WriteLine("El vehículo avanza.");
    }
}

class Auto : Vehiculo
{
    public void EncenderRadio()
    {
        Console.WriteLine("La radio del auto está encendida.");
    }
}

class Motocicleta : Vehiculo
{
    public void HacerCaballito()
    {
        Console.WriteLine("La motocicleta está haciendo un caballito.");
    }
}
class Cuenta
{
    public double Saldo { get; set; }

    public void Depositar(double cantidad)
    {
        Saldo += cantidad;
        Console.WriteLine($"Se depositaron {cantidad}. Saldo actual: {Saldo}");
    }

    public virtual void CalcularIntereses()
    {
        
    }
}

class CuentaAhorro : Cuenta
{
    public override void CalcularIntereses()
    {
        double interes = Saldo * 0.03;
        Saldo += interes;
        Console.WriteLine($"Intereses de ahorro: {interes}. Nuevo saldo: {Saldo}");
    }
}

class CuentaCorriente : Cuenta
{
    public override void CalcularIntereses()
    {
        Console.WriteLine("La cuenta corriente no genera intereses.");
    }
}
