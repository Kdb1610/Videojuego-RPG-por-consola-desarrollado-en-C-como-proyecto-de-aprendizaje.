int level = 0;
int Poder = 0;
bool continuar = true;
Random aleatorio = new Random();
string Enemigo = "Goblin";
int VidaEnemigo = 1500;
int DañoEnemigo = 100;
int Daño = 300;
int VidaPersonaje = 2000;
int habilidad = 600;


Console.WriteLine("Bienvenido a tu personaje, elige una opcion del 1 al 5: ");
Console.WriteLine("/////////////////////////");
Console.WriteLine("   Menu De Personaje     ");
Console.WriteLine("");
Console.WriteLine("1. Consultar Nivel");
Console.WriteLine("");
Console.WriteLine("2. Subir de Nivel");
Console.WriteLine("La subida de Nivel es de 100");
Console.WriteLine("");
Console.WriteLine("3. Entrenar Personaje");
Console.WriteLine("La probabilidad de exito es del 50% puedes obtener 1000 puntos de poder o -300");
Console.WriteLine("");
Console.WriteLine("4. Combate");
Console.WriteLine("");
Console.WriteLine("5. Salir");
Console.WriteLine("");
Console.WriteLine("Selecciona una opcion");
Console.WriteLine("");


while (continuar)
{
    string Opcion = Console.ReadLine();

    switch (Opcion)
    {
        case "1":
            Console.WriteLine("este es el level de tu personaje " + level);
            break;

        case "2":
            level++;
            Poder += 100;

            Console.WriteLine("subiste de nivel, tu nuevo level es: " + level);
            Console.WriteLine("tu poder es: " + Poder);
            break;


        case "3":

            int Probabilidad = aleatorio.Next(1, 101);

            if (Probabilidad <= 50)
            {
                Poder += 1000;
                Console.WriteLine("El entrenamiento fue exitoso: ");
                Console.WriteLine("tu poder es: " + Poder);

            }
            else
            {
                Poder -= 300;

                if (Poder < 0)

                {
                    Poder = 0;
                }

                Console.WriteLine("Has fracasado");
                Console.WriteLine("El entrenamiento no fue exitoso, tu poder ahora es: " + Poder);
                Console.WriteLine("No lograste aumentar tu poder. ");
                Console.WriteLine("Tu poder sigue siendo: " + Poder);
            }


            break;

        case "4":

            {
                Console.WriteLine("Has entrado a un combate ");
                Console.WriteLine("");

                VidaEnemigo = 1500;
                VidaPersonaje = 2000;

      

                while (VidaEnemigo > 0 && VidaPersonaje > 0)
                {

                Console.WriteLine("1, Ataque normal");
                Console.WriteLine("2. Usar habilidad");
                Console.WriteLine("3. Consultar estadísticas");

                Console.WriteLine("Vida antes del ataque: " + VidaEnemigo);
                Console.WriteLine("");
                Console.WriteLine("Daño aplicado: " + Daño);

                    string Accion = Console.ReadLine();

                    switch (Accion)
                    {
                        case "1":
                            // Aquí va el ataque normal.

                            VidaEnemigo -= Daño;

                            if (VidaEnemigo < 0)
                            {
                                VidaEnemigo = 0;
                            }

                            Console.WriteLine("¡Has realizado un ataque normal! ");
                            Console.WriteLine("Vida restante del enemigo: " + VidaEnemigo);
                            break;

                        case "2":
                            // Aquí va la habilidad.

                            if (Poder < 400)
                            {
                                Console.WriteLine("No tienes suficiente poder para usar tu habilidad.");
                            }
                            else
                            {
                                Poder -= 400;

                                VidaEnemigo -= habilidad;

                                if (VidaEnemigo < 0)
                                {
                                    VidaEnemigo = 0;
                                }

                                Console.WriteLine("¡Has realizado una Habilidad!");
                                Console.WriteLine("Vida restante del enemigo: " + VidaEnemigo);
                                Console.WriteLine("Tu poder ahora es: " + Poder);

                            }

                            break;

                        case "3":
                            // Aquí mostramos las estadísticas

                            Console.WriteLine("===== ESTADÍSTICAS =====");

                            Console.WriteLine("Nivel: " + level);
                            Console.WriteLine("Poder: " + Poder);
                            Console.WriteLine("Vida del personaje: " + VidaPersonaje);
                            Console.WriteLine("Daño normal: " + Daño);
                            Console.WriteLine("habilidad: " + habilidad);

                            Console.WriteLine("=======================");
                            break;

                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }



                    VidaPersonaje -= DañoEnemigo ;

                        if (VidaPersonaje < 0)
                        {
                            VidaPersonaje = 0;
                        }

                Console.WriteLine("El enemigo te ha atacado.");
                Console.WriteLine("");
                Console.WriteLine("Tu vida actual: " + VidaPersonaje);

                    if (VidaPersonaje <= 0)
                        {
                            Console.WriteLine("Te han derrotado ");
                        break;
                    }

                    Console.WriteLine("");
                    Console.WriteLine("Presiona ENTER para continuar el combate...");
                    Console.ReadLine();
                }
                break;
            }

        case "5":
            Console.WriteLine("saliendo del programa...");
            continuar = false;
            break;

        default:
            Console.WriteLine("opcion invalida, por favor elige una opcion del 1 al 5");
            break;


    }
}