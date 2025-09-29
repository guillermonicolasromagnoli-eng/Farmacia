using Practica_Sistema_Administracion_Informacion_Farmacia;
using System.Numerics;

namespace Practica_Sistema_Administracion_Informacion_Farmacia
{
    public enum TurnoTrabajo
    {
        maniana,
        tarde,
        noche
    }

    public enum SectorAsignado
    {
        Perfumeria,
        Medicamentos,
        Higiene
    }

    public enum TipoProductoLimpieza
    {
        Desinfectante,
        Detergente,
        Jabon
    }

    public abstract class Empleado
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Legajo { get; set; }
        public TurnoTrabajo turnoTrabajo { get; set; }
        public Empleado(string nombre, string apellido, int legajo, TurnoTrabajo turnoTrabajo)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Legajo = legajo;
            this.turnoTrabajo = turnoTrabajo;
        }
        public abstract void MostrarInfo();
    }
    public class Farmaceutico : Empleado
    {
        public int Matricula { get; set; }
        public int aniosExperiencia { get; set; }
        public Farmaceutico(string nombre, string apellido, int legajo, TurnoTrabajo turnoTrabajo, int Matricula, int aniosExperiencia) : base(nombre, apellido, legajo, turnoTrabajo)
        {
            this.Matricula = Matricula;
            this.aniosExperiencia = aniosExperiencia;
        }
        
        public override void MostrarInfo()
        {
            Console.WriteLine($"[Farmaceutico] {Nombre} {Apellido} {Legajo} {turnoTrabajo}, Matricula {Matricula}, aniosExperiencia{aniosExperiencia}");
        }
    }
}


    public class Cajero : Empleado
    {
    public double CajaAsignada { get; set; }
    public Cajero(string nombre, string apellido, int legajo, TurnoTrabajo turnoTrabajo, double CajaAsignada) : base(nombre, apellido, legajo, turnoTrabajo) 
    {
        this.CajaAsignada = CajaAsignada;
    }

    public override void MostrarInfo()
        {
        Console.WriteLine($"[Cajero]: {Nombre} {Apellido} {Legajo} {turnoTrabajo}");
    }
    public virtual void Cobrar() 
    {
        Console.WriteLine("El cajero está cobrando.");

    }    
}

public class Repositor : Empleado
{
    public SectorAsignado SectorAsignado { get; set; }

    public Repositor(string nombre, string apellido, int legajo, TurnoTrabajo turnoTrabajo, SectorAsignado sectorAsignado) : base(nombre, apellido, legajo, turnoTrabajo)
    {
        this.SectorAsignado = sectorAsignado;
    }

    public override void MostrarInfo()
    {
        Console.WriteLine($"[Repositor] {Nombre} {Apellido} {Legajo} {turnoTrabajo}, sectorAsignado {SectorAsignado}");
    }
    public virtual void ReponeProductos() 
    {
        Console.WriteLine("El repositor está reponiendo productos.");
    }

}
    public abstract class Producto 
    {
        public string Marca { get; set; }
        public double Precio { get; set; }

        public Producto(string marca, double precio)
        {
            this.Marca = marca;
            this.Precio = precio;
        }
        public abstract void MostrarInfo();

    }

    public class Medicamento : Producto
    {
        public bool recetaObligatoria { get; set; }
        public string Laboratorio {get; set;}

        public Medicamento(string marca, double precio, bool recetaObligatoria, string laboratorio) : base(marca, precio)
        {
            this.recetaObligatoria = recetaObligatoria;
            this.Laboratorio = laboratorio;
        }
        public override void MostrarInfo()
        {
            Console.WriteLine($"[Medicamento] {Marca} {Precio} {recetaObligatoria} {Laboratorio}");
        }
    public virtual void MedicamentoRequiereReceta()
    {
        if (recetaObligatoria)
        {
            Console.WriteLine("Este medicamento requiere receta.");
        }
        else
        {
            Console.WriteLine("Este medicamento no requiere receta.");
        }
    }

    public class Perfumeria : Producto
    {
    public string TipoProducto { get; set; }
                       
    public Perfumeria(string marca, double precio, string tipoProducto) : base(marca, precio)
    {
        this.TipoProducto = tipoProducto;
    }
    public override void MostrarInfo()
    {
        Console.WriteLine($"Perfumeria: {Marca} {Precio} {TipoProducto}");
    }
}
    public class ProductoLimpieza : Producto
    {
    public string TipoProductoLimpieza { get; set; }
                        
    public ProductoLimpieza(string marca, double precio, string tipoProductoLimpieza) : base(marca, precio)
    {
        this.TipoProductoLimpieza = tipoProductoLimpieza;
    }
    public override void MostrarInfo()
    {
        Console.WriteLine($"ProductoLimpieza: {Marca} {Precio} {TipoProductoLimpieza}");
    }
}
    public class Farmacia 
    {
        private List<Empleado> empleados=new List<Empleado>();
        private List<Producto> productos=new List<Producto>();  
        public void agregarEmpleado(Empleado e)
        {
            empleados.Add(e);
        }
        public void mostrarEmpleados()
        {
            Console.WriteLine("------------------------------------Empleados----------------------------------------------");
            foreach (var e in empleados)
            {
                e.MostrarInfo();
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------");
        }
        public void eliminarEmpleado(int legajo)
        {
            empleados.RemoveAll(e => e.Legajo == legajo);
        }
                
        public void agregarProducto(Producto p)
        {
            productos.Add(p);
        }
        public void mostrarProductos() 
        {
            Console.WriteLine("------------------------------------------------------Productos----------------------------");
            foreach (var p in productos)
            {
                p.MostrarInfo();
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------");
        }
        public void eliminarProducto(string marca)
        {
            productos.RemoveAll(p => p.Marca == marca);
        }

        public void ContarMedicamentosQueRequierenReceta()
        {
            int count = 0;
            foreach (var p in productos)
            {
                if (p is Medicamento medicamento && medicamento.recetaObligatoria)
                {
                    count++;
                }
            }
            Console.WriteLine($"Cantidad de medicamentos que requieren receta: {count}");
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Farmacia farmacia = new Farmacia();

            Empleado emp1=new Farmaceutico("Guillermo", "Perez", 2222, TurnoTrabajo.maniana, 5522, 10);    // se crean los empleados 
            Empleado emp2=new Farmaceutico("Mirta", "Sorgue", 2445, TurnoTrabajo.tarde, 6322, 5);
            Empleado emp3=new Farmaceutico("Juan", "Roma", 1234, TurnoTrabajo.noche, 7788, 15);
            Empleado emp4=new Cajero("Juan","Gonzalez",2255, TurnoTrabajo.maniana,1);
            Empleado emp5=new Repositor("Pedro","Almodovar",4141, TurnoTrabajo.maniana, SectorAsignado.Medicamentos);
            Empleado emp6=new Repositor("Peter","Capusoto",2556, TurnoTrabajo.tarde, SectorAsignado.Medicamentos);
            Empleado emp7=new Cajero("Fernando","Levy",4455, TurnoTrabajo.noche,1);
            Empleado emp8=new Repositor("Nicolas", "Fernandez", 6969, TurnoTrabajo.noche, SectorAsignado.Perfumeria);
            Empleado emp9=new Cajero("Carolina", "Berge", 4889, TurnoTrabajo.tarde,2);
            Empleado emp10=new Repositor("Juan", "Perez", 1478, TurnoTrabajo.noche, SectorAsignado.Higiene);


            farmacia.agregarEmpleado(emp1);  // se agregan los empleados a la farmacia
            farmacia.agregarEmpleado(emp2);
            farmacia.agregarEmpleado(emp3);
            farmacia.agregarEmpleado(emp4);
            farmacia.agregarEmpleado(emp5);
            farmacia.agregarEmpleado(emp6);
            farmacia.agregarEmpleado(emp7);
            farmacia.agregarEmpleado(emp8);
            farmacia.agregarEmpleado(emp9);
            farmacia.agregarEmpleado(emp10);


            Producto producto1 = new Medicamento("Aspirina", 100, false, "Bayer"); // se crean los productos
            Producto producto2 = new Perfumeria("Shampoo", 200, "Cabello");
            Producto producto3 = new ProductoLimpieza("Detergente", 150, "Desinfectante");
            Producto producto4 = new Medicamento("Paracetamol", 80, false, "Genomma");
            Producto producto5 = new ProductoLimpieza("Jabon", 50, "Cuerpo");
            Producto producto6 = new Medicamento("Ibuprofeno", 120, false, "Pfizer");
            Producto producto7 = new ProductoLimpieza("Limpiador", 90, "Multiusos");
            Producto producto8 = new Perfumeria("Crema", 250, "Rostro");
            Producto producto9 = new Medicamento("Antibiotico", 300, true, "Roche");
            Producto producto10 = new Perfumeria("Perfume", 400, "Mujer");
            Producto producto11 = new ProductoLimpieza("Jabon Liquido", 70, "Manos");
            Producto producto12 = new Perfumeria("Acondicionador", 220, "Cabello");
            Producto producto13 = new ProductoLimpieza("Desinfectante", 110, "Superficies");
            Producto producto14 = new Perfumeria("Protector Solar", 180, "Cuerpo");
            Producto producto15 = new Medicamento("Antigripal", 130, true, "Bayer");
            Producto producto16 = new Perfumeria("Exfoliante", 260, "Rostro");
            Producto producto17 = new ProductoLimpieza("Jabon en Polvo", 95, "Ropa");
            Producto producto18 = new Medicamento("Antiacido", 140, false, "Genomma");
            Producto producto19 = new ProductoLimpieza("Limpiador de Pisos", 85, "Pisos");
            Producto producto20 = new Perfumeria("Esmalte de Uñas", 300, "Uñas");

            farmacia.agregarProducto(producto1);  // se agregan los productos a la farmacia
            farmacia.agregarProducto(producto2);
            farmacia.agregarProducto(producto3);
            farmacia.agregarProducto(producto4);
            farmacia.agregarProducto(producto5);
            farmacia.agregarProducto(producto6);
            farmacia.agregarProducto(producto7);
            farmacia.agregarProducto(producto8);
            farmacia.agregarProducto(producto9);
            farmacia.agregarProducto(producto10);
            farmacia.agregarProducto(producto11);
            farmacia.agregarProducto(producto12);
            farmacia.agregarProducto(producto13);
            farmacia.agregarProducto(producto14);
            farmacia.agregarProducto(producto15);
            farmacia.agregarProducto(producto16);
            farmacia.agregarProducto(producto17);
            farmacia.agregarProducto(producto18);
            farmacia.agregarProducto(producto19);
            farmacia.agregarProducto(producto20);

            farmacia.mostrarEmpleados();
            farmacia.mostrarProductos();
            farmacia.ContarMedicamentosQueRequierenReceta();


        }
    }
}
