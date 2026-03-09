//class eje1
//{
//    public static void Main(String[] args)
//    {
//        int edad;
//        Console.WriteLine("Ingrese su edad");
//        edad = int.Parse(Console.ReadLine());

//        if (edad >= 18 && edad <= 30)
//        {
//            Console.WriteLine("Joven");
//        }
//        if (edad < 12)
//        {
//            Console.WriteLine("Niño");
//        }
//        else
//        {
//            Console.WriteLine("Es un adulto");
//        }

//    }

//}

//class eje2
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("Usuario:");
//        string usuario=Console.ReadLine();

//        Console.WriteLine("Passw:");
//        string pass = Console.ReadLine();

//        if(usuario =="admin")
//        {
//            if(pass == "123")
//            {
//                Console.WriteLine("Acceso correcto");
//            }
//            else
//            {
//                Console.WriteLine("Contraseña incorrecta");
//            }
//        }
//        else
//        {
//            Console.WriteLine("Usuario incorrecto");
//        }
//    }
//}
//class eje3
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("Ingrese su rol (1-Admin, 2-User):");
//        int rol=int.Parse(Console.ReadLine());

//        if(rol == 1)
//        {
//            Console.WriteLine("Menu admin");
//            Console.WriteLine("1. Crear usuario");
//            Console.WriteLine("2. Eliminar usuario");

//            int op=int.Parse(Console.ReadLine());

//            switch(op)
//            {
//                case 1:
//                    Console.WriteLine("Usuario creado");
//                    break;
//                case 2:
//                    Console.WriteLine("Usuario eliminado");
//                    break;
//                default:
//                    Console.WriteLine("Opción invaluda");
//                    break ;
//            }
//        }
//        else
//        {
//            Console.WriteLine("Acceso incorrecto");
//        }
//    }
//}

class ejem4
{
    public static void Main(string[] args)
    {
        string pass = "";
        int intentos = 0;

        while (intentos < 3)
        {
            Console.WriteLine("Ingrese la contraseña");
            pass=Console.ReadLine();

            if (pass=="hola")
            {
                Console.WriteLine("Accesso correcto"); break;
            }
            else
            {
                Console.WriteLine("Contraseña incorrecta");
            }
            intentos++;
        }
        if (intentos ==3)
        {
            Console.WriteLine("Cuenta bloequeada");
        }
        Console.Clear();
    }
}