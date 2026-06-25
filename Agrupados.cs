using system;

namespace sistemaejercicios
{
    class program
    {
        static void main(string[] args)
        {
            int opcionprincipal;

            do
            {
                console.clear();
                console.writeline("===================================================================");
                console.writeline("                sistema de ejercicios c# - menú principal          ");
                console.writeline("===================================================================");
                console.writeline("\n seleccione una categoría para ver los programas disponibles:\n");
                console.writeline("  1. operaciones matemáticas y procesamiento de números (12 ejercicios)");
                console.writeline("  2. gestión financiera, costos y control de salarios (9 ejercicios)");
                console.writeline("  3. análisis estadístico, filtros y conteo de datos (6 ejercicios)");
                console.writeline("  4. lógica de caracteres, validaciones y juegos       (3 ejercicios)");
                console.writeline("\n  0. salir del sistema");
                console.writeline("===================================================================");
                console.write("seleccione una opción (0-4): ");

                if (!int.tryparse(console.readline(), out opcionprincipal)) opcionprincipal = -1;

                switch (opcionprincipal)
                {
                    case 1: submenumatematicas(); break;
                    case 2: submenufinanzas(); break;
                    case 3: submenuestadistica(); break;
                    case 4: submenuvalidaciones(); break;
                    case 0:
                        console.writeline("\nsaliendo del sistema... ¡hasta luego!");
                        break;
                    default:
                        console.writeline("\nopción no válida. presione enter para continuar...");
                        console.readline();
                        break;
                }

            } while (opcionprincipal != 0);
        }

        // ===================================================================
        // submenús de navegación
        // ===================================================================

        static void submenumatematicas()
        {
            int opcion;
            do
            {
                console.clear();
                console.writeline("===================================================================");
                console.writeline("        categoría 1: operaciones matemáticas y números             ");
                console.writeline("===================================================================");
                console.writeline("  1. calcular segundos restantes para un minuto (ej. 04)");
                console.writeline("  2. convertir minutos a días, horas y minutos (ej. 05)");
                console.writeline("  3. sumar los n primeros números naturales (ej. 06)");
                console.writeline("  4. sumar los dígitos de un número entero (ej. 10)");
                console.writeline("  5. calculadora aritmética básica (ej. 12)");
                console.writeline("  6. calcular potencia de un número (a elevado a b) (ej. 14)");
                console.writeline("  7. descomposición en factores primos (ej. 15)");
                console.writeline("  8. invertir un número entero (ej. 16)");
                console.writeline("  9. resolver ecuación cuadrática (fórmula general) (ej. 21)");
                console.writeline(" 10. convertir número decimal a binario (ej. 22)");
                console.writeline(" 11. verificar si un número es primo (ej. 23)");
                console.writeline(" 12. generar serie de fibonacci hasta n términos (ej. 24)");
                console.writeline("\n  0. <-- volver al menú principal");
                console.writeline("===================================================================");
                console.write("seleccione un ejercicio (0-12): ");

                if (!int.tryparse(console.readline(), out opcion)) opcion = -1;

                console.clear();
                switch (opcion)
                {
                    case 1: ejercicio04(); break;
                    case 2: ejercicio05(); break;
                    case 3: ejercicio06(); break;
                    case 4: ejercicio10(); break;
                    case 5: ejercicio12(); break;
                    case 6: ejercicio14(); break;
                    case 7: ejercicio15(); break;
                    case 8: ejercicio16(); break;
                    case 9: ejercicio21(); break;
                    case 10: ejercicio22(); break;
                    case 11: ejercicio23(); break;
                    case 12: ejercicio24(); break;
                    case 0: break;
                    default: console.writeline("opción inválida."); break;
                }

                if (opcion > 0 && opcion <= 12)
                {
                    console.writeline("\npresione enter para regresar a esta categoría...");
                    console.readline();
                }
            } while (opcion != 0);
        }

        static void submenufinanzas()
        {
            int opcion;
            do
            {
                console.clear();
                console.writeline("===================================================================");
                console.writeline("        categoría 2: gestión financiera y control de salarios      ");
                console.writeline("===================================================================");
                console.writeline("  1. calcular salario con incremento de horas extras (ej. 01)");
                console.writeline("  2. calcular descuentos progresivos de sueldo (ej. 02)");
                console.writeline("  3. calcular descuento fijo por monto límite (ej. 03)");
                console.writeline("  4. planilla: suma total de salarios de trabajadores (ej. 07)");
                console.writeline("  5. calcular salario básico directo (ej. 08)");
                console.writeline("  6. facturación: cálculo de iva, descuentos y total (ej. 11)");
                console.writeline("  7. calcular comisiones de venta y sueldo final (ej. 19)");
                console.writeline("  8. desglose mínimo de billetes y monedas para cambio (ej. 20)");
                console.writeline("  9. calcular depreciación de activos (ej. 30)");
                console.writeline("\n  0. <-- volver al menú principal");
                console.writeline("===================================================================");
                console.write("seleccione un ejercicio (0-9): ");

                if (!int.tryparse(console.readline(), out opcion)) opcion = -1;

                console.clear();
                switch (opcion)
                {
                    case 1: ejercicio01(); break;
                    case 2: ejercicio02(); break;
                    case 3: ejercicio03(); break;
                    case 4: ejercicio07(); break;
                    case 5: ejercicio08(); break;
                    case 6: ejercicio11(); break;
                    case 7: ejercicio19(); break;
                    case 8: ejercicio20(); break;
                    case 9: ejercicio30(); break;
                    case 0: break;
                    default: console.writeline("opción inválida."); break;
                }

                if (opcion > 0 && opcion <= 9)
                {
                    console.writeline("\npresione enter para regresar a esta categoría...");
                    console.readline();
                }
            } while (opcion != 0);
        }

        static void submenuestadistica()
        {
            int opcion;
            do
            {
                console.clear();
                console.writeline("===================================================================");
                console.writeline("        categoría 3: análisis estadístico y filtrado de datos      ");
                console.writeline("===================================================================");
                console.writeline("  1. control de notas (promedios, aprobados/desaprobados) (ej. 09)");
                console.writeline("  2. contar números pares, impares, positivos y negativos (ej. 13)");
                console.writeline("  3. suma y producto de pares en rango (20 al 80) (ej. 17)");
                console.writeline("  4. encontrar el valor máximo y mínimo de una lista (ej. 25)");
                console.writeline("  5. calcular media, mediana y desviación estándar (ej. 26)");
                console.writeline("  6. clasificación y conteo de personas por edad (ej. 27)");
                console.writeline("\n  0. <-- volver al menú principal");
                console.writeline("===================================================================");
                console.write("seleccione un ejercicio (0-6): ");

                if (!int.tryparse(console.readline(), out opcion)) opcion = -1;

                console.clear();
                switch (opcion)
                {
                    case 1: ejercicio09(); break;
                    case 2: ejercicio13(); break;
                    case 3: ejercicio17(); break;
                    case 4: ejercicio25(); break;
                    case 5: ejercicio26(); break;
                    case 6: ejercicio27(); break;
                    case 0: break;
                    default: console.writeline("opción inválida."); break;
                }

                if (opcion > 0 && opcion <= 6)
                {
                    console.writeline("\npresione enter para regresar a esta categoría...");
                    console.readline();
                }
            } while (opcion != 0);
        }

        static void submenuvalidaciones()
        {
            int opcion;
            do
            {
                console.clear();
                console.writeline("===================================================================");
                console.writeline("        categoría 4: caracteres, validaciones y simulación         ");
                console.writeline("===================================================================");
                console.writeline("  1. identificar la primera vocal ingresada (ej. 18)");
                console.writeline("  2. validar formato de cadena / correo electrónico (ej. 28)");
                console.writeline("  3. juego: adivinar el número aleatorio (ej. 29)");
                console.writeline("\n  0. <-- volver al menú principal");
                console.writeline("===================================================================");
                console.write("seleccione un ejercicio (0-3): ");

                if (!int.tryparse(console.readline(), out opcion)) opcion = -1;

                console.clear();
                switch (opcion)
                {
                    case 1: ejercicio18(); break;
                    case 2: ejercicio28(); break;
                    case 3: ejercicio29(); break;
                    case 0: break;
                    default: console.writeline("opción inválida."); break;
                }

                if (opcion > 0 && opcion <= 3)
                {
                    console.writeline("\npresione enter para regresar a esta categoría...");
                    console.readline();
                }
            } while (opcion != 0);
        }

        // ===================================================================
        // --- categoría 1: operaciones matemáticas ---
        // ===================================================================

        static void ejercicio04()
        {
            console.writeline("=== ejercicio 04: segundos restantes para un minuto ===");
            console.write("ingrese el tiempo en segundos: ");

            if (int.tryparse(console.readline(), out int tiemposegundos) && tiemposegundos >= 0)
            {
                int minutos = tiemposegundos / 60;
                int segundosrestantes = tiemposegundos % 60;

                console.writeline($"\nequivale a {minutos} minutos.");
                if (segundosrestantes > 0)
                {
                    int faltaparaminuto = 60 - segundosrestantes;
                    console.writeline($"le faltan {faltaparaminuto} segundos para convertirse en el siguiente minuto completo.");
                }
                else
                {
                    console.writeline("es un minuto exacto.");
                }
            }
            else
            {
                console.writeline("\nerror: la cantidad de segundos debe ser un número entero positivo.");
            }
        }

        static void ejercicio05()
        {
            console.writeline("=== ejercicio 05: convertir minutos a días, horas y minutos ===");
            console.write("ingrese un tiempo en minutos: ");

            if (int.tryparse(console.readline(), out int tiempo) && tiempo >= 0)
            {
                int dias = tiempo / 1440;
                int restodias = tiempo % 1440;
                int horas = restodias / 60;
                int minutos = restodias % 60;

                console.writeline($"\nequivale a: {dias} días, {horas} horas y {minutos} minutos.");
            }
            else
            {
                console.writeline("\nerror: el tiempo no puede ser negativo o inválido.");
            }
        }

        static void ejercicio06()
        {
            console.writeline("=== ejercicio 06: suma de los n primeros números naturales ===");
            console.write("ingrese el número n: ");

            if (int.tryparse(console.readline(), out int numero) && numero > 0)
            {
                int suma = 0;
                console.writeline("\nserie generada:");
                for (int x = 1; x <= numero; x++)
                {
                    console.writeline($"n{x}: {x}");
                    suma += x;
                }
                console.writeline($"\nla suma de la serie es: {suma}");
            }
            else
            {
                console.writeline("\nerror: ingrese un número entero mayor a 0.");
            }
        }

        static void ejercicio10()
        {
            console.writeline("=== ejercicio 10: sumar los dígitos de un número ===");
            console.write("ingrese un número entero: ");

            if (int.tryparse(console.readline(), out int numero))
            {
                int absoluto = math.abs(numero);
                int suma = 0;
                int temporal = absoluto;

                while (temporal > 0)
                {
                    suma += temporal % 10;
                    temporal /= 10;
                }

                console.writeline($"\nla suma de los dígitos de {numero} es: {suma}");
            }
            else
            {
                console.writeline("\nerror: entrada no válida.");
            }
        }

        static void ejercicio12()
        {
            console.writeline("=== ejercicio 12: calculadora aritmética básica ===");
            console.write("ingrese el primer número: ");
            if (!double.tryparse(console.readline(), out double num1)) { console.writeline("número inválido."); return; }

            console.write("ingrese el segundo número: ");
            if (!double.tryparse(console.readline(), out double num2)) { console.writeline("número inválido."); return; }

            console.writeline("\nresultados:");
            console.writeline($"suma: {num1} + {num2} = {num1 + num2}");
            console.writeline($"resta: {num1} - {num2} = {num1 - num2}");
            console.writeline($"multiplicación: {num1} * {num2} = {num1 * num2}");

            if (num2 != 0)
                console.writeline($"división: {num1} / {num2} = {math.round(num1 / num2, 2)}");
            else
                console.writeline("división: error, no se puede dividir entre cero.");
        }

        static void ejercicio14()
        {
            console.writeline("=== ejercicio 14: calcular potencia (a^b) ===");
            console.write("ingrese la base (a): ");
            if (!double.tryparse(console.readline(), out double basea)) { console.writeline("entrada inválida."); return; }

            console.write("ingrese el exponente entero (b): ");
            if (!int.tryparse(console.readline(), out int exponenteb)) { console.writeline("entrada inválida."); return; }

            double resultado = math.pow(basea, exponenteb);
            console.writeline($"\nresultado: {basea} elevado a la {exponenteb} es = {resultado}");
        }

        static void ejercicio15()
        {
            console.writeline("=== ejercicio 15: descomposición en factores primos ===");
            console.write("ingrese un número entero mayor que 1: ");

            if (int.tryparse(console.readline(), out int numero) && numero > 1)
            {
                console.write($"\nfactores primos de {numero}: ");
                int divisor = 2;
                while (numero > 1)
                {
                    if (numero % divisor == 0)
                    {
                        console.write(divisor + " ");
                        numero /= divisor;
                    }
                    else
                    {
                        divisor++;
                    }
                }
                console.writeline();
            }
            else
            {
                console.writeline("\nerror: debe ingresar un número entero positivo mayor que 1.");
            }
        }

        static void ejercicio16()
        {
            console.writeline("=== ejercicio 16: invertir un número entero ===");
            console.write("ingrese un número entero: ");

            if (int.tryparse(console.readline(), out int numero))
            {
                int temporal = math.abs(numero);
                int invertido = 0;

                while (temporal > 0)
                {
                    int ultimodigito = temporal % 10;
                    invertido = (invertido * 10) + ultimodigito;
                    temporal /= 10;
                }

                if (numero < 0) invertido *= -1;

                console.writeline($"\nel número invertido es: {invertido}");
            }
            else
            {
                console.writeline("\nerror: entrada no válida.");
            }
        }

        static void ejercicio21()
        {
            console.writeline("=== ejercicio 21: resolución de ecuación cuadrática (ax² + bx + c = 0) ===");
            console.write("ingrese el coeficiente a: ");
            if (!double.tryparse(console.readline(), out double a) || a == 0) { console.writeline("el coeficiente 'a' no puede ser 0."); return; }

            console.write("ingrese el coeficiente b: ");
            if (!double.tryparse(console.readline(), out double b)) return;

            console.write("ingrese el coeficiente c: ");
            if (!double.tryparse(console.readline(), out double c)) return;

            double discriminante = (b * b) - (4 * a * c);
            console.writeline($"\nel discriminante es: {discriminante}");

            if (discriminante > 0)
            {
                double x1 = (-b + math.sqrt(discriminante)) / (2 * a);
                double x2 = (-b - math.sqrt(discriminante)) / (2 * a);
                console.writeline($"las raíces reales son distintas:\nx1 = {math.round(x1, 4)}\nx2 = {math.round(x2, 4)}");
            }
            else if (discriminante == 0)
            {
                double x = -b / (2 * a);
                console.writeline($"tiene una única raíz real (raíces dobles):\nx = {math.round(x, 4)}");
            }
            else
            {
                double partereal = -b / (2 * a);
                double parteimaginaria = math.sqrt(-discriminante) / (2 * a);
                console.writeline("las raíces son imaginarias/complejas:");
                console.writeline($"x1 = {math.round(partereal, 4)} + {math.round(parteimaginaria, 4)}i");
                console.writeline($"x2 = {math.round(partereal, 4)} - {math.round(parteimaginaria, 4)}i");
            }
        }

        static void ejercicio22()
        {
            console.writeline("=== ejercicio 22: convertir decimal a binario ===");
            console.write("ingrese un número entero positivo: ");

            if (int.tryparse(console.readline(), out int numero) && numero >= 0)
            {
                if (numero == 0)
                {
                    console.writeline("\nel número en binario es: 0");
                    return;
                }

                string binario = "";
                int temporal = numero;

                while (temporal > 0)
                {
                    int residuo = temporal % 2;
                    binario = residuo + binario;
                    temporal /= 2;
                }

                console.writeline($"\nel número {numero} en binario es: {binario}");
            }
            else
            {
                console.writeline("\nerror: ingrese un número entero no negativo válido.");
            }
        }

        static void ejercicio23()
        {
            console.writeline("=== ejercicio 23: verificar si un número es primo ===");
            console.write("ingrese un número entero positivo: ");

            if (int.tryparse(console.readline(), out int numero))
            {
                if (numero <= 1)
                {
                    console.writeline($"\nel número {numero} no es primo.");
                    return;
                }

                bool esprimo = true;
                for (int i = 2; i <= math.sqrt(numero); i++)
                {
                    if (numero % i == 0)
                    {
                        esprimo = false;
                        break;
                    }
                }

                if (esprimo)
                    console.writeline($"\n¡el número {numero} sí es primo!");
                else
                    console.writeline($"\nel número {numero} no es primo.");
            }
            else
            {
                console.writeline("\nerror: entrada inválida.");
            }
        }

        static void ejercicio24()
        {
            console.writeline("=== ejercicio 24: serie de fibonacci ===");
            console.write("¿cuántos términos de la serie desea generar?: ");

            if (int.tryparse(console.readline(), out int n) && n > 0)
            {
                int a = 0, b = 1;
                console.write("\nserie generada: ");

                for (int i = 0; i < n; i++)
                {
                    console.write(a + (i < n - 1 ? ", " : ""));
                    int siguiente = a + b;
                    a = b;
                    b = siguiente;
                }
                console.writeline();
            }
            else
            {
                console.writeline("\nerror: ingrese un número entero mayor que 0.");
            }
        }

        // ===================================================================
        // --- categoría 2: gestión financiera ---
        // ===================================================================

        static void ejercicio01()
        {
            console.writeline("=== ejercicio 01: salario y horas extras ===");
            console.write("ingrese las horas trabajadas: ");
            if (!double.tryparse(console.readline(), out double horas) || horas < 0)
            {
                console.writeline("error: horas inválidas.");
                return;
            }

            console.write("ingrese la tarifa por hora: ");
            if (!double.tryparse(console.readline(), out double tarifa) || tarifa < 0)
            {
                console.writeline("error: tarifa inválida.");
                return;
            }

            double salario;
            if (horas <= 40)
            {
                salario = horas * tarifa;
            }
            else
            {
                double horasextra = horas - 40;
                double tarifaextra = tarifa * 1.5;
                salario = (40 * tarifa) + (horasextra * tarifaextra);
            }

            console.writeline($"\nel salario total es: {salario:c}");
        }

        static void ejercicio02()
        {
            console.writeline("=== ejercicio 02: descuentos progresivos de sueldo ===");
            console.write("ingrese el sueldo bruto del trabajador: ");
            if (!double.tryparse(console.readline(), out double sueldobruto) || sueldobruto < 0)
            {
                console.writeline("error: sueldo inválido.");
                return;
            }

            double porcentajedescuento = 0;

            if (sueldobruto > 2000) porcentajedescuento = 0.10;
            else if (sueldobruto > 1000) porcentajedescuento = 0.05;
            else porcentajedescuento = 0.03;

            double descuento = sueldobruto * porcentajedescuento;
            double sueldoneto = sueldobruto - descuento;

            console.writeline($"\nporcentaje aplicado: {porcentajedescuento * 100}%");
            console.writeline($"monto descontado: {descuento:c}");
            console.writeline($"sueldo neto a pagar: {sueldoneto:c}");
        }

        static void ejercicio03()
        {
            console.writeline("=== ejercicio 03: descuento por monto límite ===");
            console.write("ingrese el monto de la compra: ");
            if (!double.tryparse(console.readline(), out double monto) || monto < 0)
            {
                console.writeline("error: monto inválido.");
                return;
            }

            double porcentaje = (monto > 100) ? 0.10 : 0.02;
            double descuento = monto * porcentaje;
            double total = monto - descuento;

            console.writeline($"\ndescuento aplicado ({porcentaje * 100}%): {descuento:c}");
            console.writeline($"total final: {total:c}");
        }

        static void ejercicio07()
        {
            console.writeline("=== ejercicio 07: planilla global de trabajadores ===");
            console.write("¿cuántos trabajadores desea registrar?: ");
            if (!int.tryparse(console.readline(), out int n) || n <= 0)
            {
                console.writeline("cantidad no válida.");
                return;
            }

            double planillatotal = 0;

            for (int i = 1; i <= n; i++)
            {
                console.writeline($"\n--- trabajador #{i} ---");
                console.write("horas trabajadas: ");
                double.tryparse(console.readline(), out double horas);
                console.write("tarifa por hora: ");
                double.tryparse(console.readline(), out double tarifa);

                double salario = horas * tarifa;
                planillatotal += salario;
                console.writeline($"salario calculado para trabajador #{i}: {salario:c}");
            }

            console.writeline($"\n=================================");
            console.writeline($"monto total de la planilla: {planillatotal:c}");
            console.writeline("=================================");
        }

        static void ejercicio08()
        {
            console.writeline("=== ejercicio 08: cálculo de salario básico ===");
            console.write("ingrese horas totales: ");
            double.tryparse(console.readline(), out double horas);
            console.write("ingrese tarifa por hora: ");
            double.tryparse(console.readline(), out double tarifa);

            double resultado = horas * tarifa;
            console.writeline($"\nel salario básico directo es: {resultado:c}");
        }

        static void ejercicio11()
        {
            console.writeline("=== ejercicio 11: módulo de facturación ===");
            console.write("ingrese el precio base del producto/servicio: ");
            if (!double.tryparse(console.readline(), out double preciobase) || preciobase < 0) return;

            console.write("ingrese el porcentaje de descuento a aplicar (0-100): ");
            double.tryparse(console.readline(), out double pdesc);

            double descuento = preciobase * (pdesc / 100);
            double subtotalcondesc = preciobase - descuento;
            double iva = subtotalcondesc * 0.18;
            double totalneto = subtotalcondesc + iva;

            console.writeline("\n--- detalle de factura ---");
            console.writeline($"precio base:    {preciobase:c}");
            console.writeline($"descuento:     -{descuento:c}");
            console.writeline($"subtotal:       {subtotalcondesc:c}");
            console.writeline($"iva (18%):      +{iva:c}");
            console.writeline("--------------------------");
            console.writeline($"total a pagar:  {totalneto:c}");
        }

        static void ejercicio19()
        {
            console.writeline("=== ejercicio 19: control de comisiones y sueldo ===");
            console.write("ingrese el sueldo base del vendedor: ");
            if (!double.tryparse(console.readline(), out double sueldobase)) return;

            console.write("ingrese el monto total vendido en el mes: ");
            if (!double.tryparse(console.readline(), out double totalventas)) return;

            double comision = totalventas * 0.10;
            double sueldototal = sueldobase + comision;

            console.writeline($"\nsueldo base: {sueldobase:c}");
            console.writeline($"comisión por ventas (10%): {comision:c}");
            console.writeline($"sueldo final estructurado: {sueldototal:c}");
        }

        static void ejercicio20()
        {
            console.writeline("=== ejercicio 20: optimizador de cambio en efectivo ===");
            console.write("ingrese la cantidad de dinero entera a desglosar: ");
            if (!int.tryparse(console.readline(), out int cantidad) || cantidad < 0)
            {
                console.writeline("cantidad no válida.");
                return;
            }

            int[] denominaciones = { 1000, 500, 200, 100, 50, 25, 10, 5, 1 };

            console.writeline($"\ndesglose óptimo para {cantidad}:");
            foreach (int valor in denominaciones)
            {
                int cantidadbilletesmonedas = cantidad / valor;
                if (cantidadbilletesmonedas > 0)
                {
                    string tipo = (valor >= 50) ? "billete(s)" : "moneda(s)";
                    console.writeline($"- {cantidadbilletesmonedas} {tipo} de {valor}");
                    cantidad %= valor;
                }
            }
        }

        static void ejercicio30()
        {
            console.writeline("=== ejercicio 30: depreciación en línea recta ===");
            console.write("ingrese el valor inicial del activo: ");
            if (!double.tryparse(console.readline(), out double valoractivo)) return;

            console.write("ingrese el valor de rescate/salvamento: ");
            if (!double.tryparse(console.readline(), out double valorrescate)) return;

            console.write("ingrese la vida útil estimada (en años): ");
            if (!int.tryparse(console.readline(), out int vidautil) || vidautil <= 0) return;

            double depreciacionanual = (valoractivo - valorrescate) / vidautil;

            console.writeline($"\ndepreciación anual fija: {depreciacionanual:c}");
            console.writeline("\n--- tabla de depreciación ---");
            double valoractual = valoractivo;

            for (int año = 1; año <= vidautil; año++)
            {
                valoractual -= depreciacionanual;
                console.writeline($"año {año}: valor en libros = {math.max(valoractual, valorrescate):c}");
            }
        }

        // ===================================================================
        // --- categoría 3: análisis estadístico ---
        // ===================================================================

        static void ejercicio09()
        {
            console.writeline("=== ejercicio 09: control de notas académicas ===");

            int aprobados = 0, desaprobados = 0, totalnotas = 0;
            double sumaaprobados = 0, sumadesaprobados = 0, sumatotal = 0;
            string respuesta;

            do
            {
                console.write("ingrese una nota (0 a 20): ");
                if (double.tryparse(console.readline(), out double nota) && nota >= 0 && nota <= 20)
                {
                    totalnotas++;
                    sumatotal += nota;

                    if (nota >= 10.5)
                    {
                        aprobados++;
                        sumaaprobados += nota;
                    }
                    else
                    {
                        desaprobados++;
                        sumadesaprobados += nota;
                    }
                }
                else
                {
                    console.writeline("nota inválida. debe estar entre 0 y 20.");
                }

                console.write("¿desea ingresar otra nota? (si/no): ");
                respuesta = console.readline().tolower();
                console.writeline();

            } while (respuesta == "si");

            console.clear();
            console.writeline("=== resultados del control de notas ===");
            console.writeline($"cantidad de aprobados: {aprobados}");
            console.writeline($"cantidad de desaprobados: {desaprobados}");

            if (aprobados > 0)
                console.writeline($"promedio de notas aprobadas: {math.round(sumaaprobados / aprobados, 2)}");
            else
                console.writeline("promedio de notas aprobadas: n/a (no hubo aprobados)");

            if (desaprobados > 0)
                console.writeline($"promedio de notas desaprobadas: {math.round(sumadesaprobados / desaprobados, 2)}");
            else
                console.writeline("promedio de notas desaprobadas: n/a (no hubo desaprobados)");

            if (totalnotas > 0)
                console.writeline($"promedio final general: {math.round(sumatotal / totalnotas, 2)}");
        }

        static void ejercicio13()
        {
            console.writeline("=== ejercicio 13: clasificación de números ===");
            console.write("¿cuántos números desea evaluar?: ");
            if (!int.tryparse(console.readline(), out int n) || n <= 0) return;

            int pares = 0, impares = 0, positivos = 0, negativos = 0;

            for (int i = 1; i <= n; i++)
            {
                console.write($"ingrese el número #{i}: ");
                if (int.tryparse(console.readline(), out int num))
                {
                    if (num % 2 == 0) pares++;
                    else impares++;

                    if (num > 0) positivos++;
                    else if (num < 0) negativos++;
                }
            }

            console.writeline("\n--- conteo final ---");
            console.writeline($"números pares: {pares}");
            console.writeline($"números impares: {impares}");
            console.writeline($"números positivos: {positivos}");
            console.writeline($"números negativos: {negativos}");
        }

        static void ejercicio17()
        {
            console.writeline("=== ejercicio 17: rango numérico (20 al 80) ===");

            int suma = 0;
            double producto = 1;

            console.writeline("\nprocesando números pares entre 20 y 80...");
            for (int i = 20; i <= 80; i++)
            {
                if (i % 2 == 0)
                {
                    suma += i;
                    producto *= i;
                }
            }

            console.writeline($"\nla suma de los números pares en el rango es: {suma}");
            console.writeline($"el producto acumulado de los números pares es: {producto:e}");
        }

        static void ejercicio25()
        {
            console.writeline("=== ejercicio 25: valor máximo y mínimo ===");
            console.write("¿cuántos números va a introducir?: ");
            if (!int.tryparse(console.readline(), out int n) || n <= 0) return;

            int maximo = int.minvalue;
            int minimo = int.maxvalue;

            for (int i = 1; i <= n; i++)
            {
                console.write($"ingrese el valor #{i}: ");
                if (int.tryparse(console.readline(), out int num))
                {
                    if (num > maximo) maximo = num;
                    if (num < minimo) minimo = num;
                }
            }

            console.writeline($"\nel número máximo introducido es: {maximo}");
            console.writeline($"el número mínimo introducido es: {minimo}");
        }

        static void ejercicio26()
        {
            console.writeline("=== ejercicio 26: métricas estadísticas elementales ===");
            console.write("¿cuántas muestras desea registrar?: ");
            if (!int.tryparse(console.readline(), out int n) || n <= 1)
            {
                console.writeline("se requieren al menos 2 muestras para calcular estadísticas.");
                return;
            }

            double[] muestras = new double[n];
            double suma = 0;

            for (int i = 0; i < n; i++)
            {
                console.write($"ingrese la muestra #{i + 1}: ");
                double.tryparse(console.readline(), out muestras[i]);
                suma += muestras[i];
            }

            double media = suma / n;

            array.sort(muestras);
            double mediana;
            if (n % 2 == 0)
            {
                mediana = (muestras[(n / 2) - 1] + muestras[n / 2]) / 2.0;
            }
            else
            {
                mediana = muestras[n / 2];
            }

            double sumavarianza = 0;
            for (int i = 0; i < n; i++)
            {
                sumavarianza += math.pow(muestras[i] - media, 2);
            }
            double desviacion = math.sqrt(sumavarianza / n);

            console.writeline("\n--- resultados estadísticos ---");
            console.writeline($"media (promedio):      {math.round(media, 4)}");
            console.writeline($"mediana:               {math.round(mediana, 4)}");
            console.writeline($"desviación estándar:   {math.round(desviacion, 4)}");
        }

        static void ejercicio27()
        {
            console.writeline("=== ejercicio 27: filtrado por rangos de edad ===");
            console.write("¿cuántas personas desea clasificar?: ");
            if (!int.tryparse(console.readline(), out int n) || n <= 0) return;

            int menores = 0, adultos = 0, terceraedad = 0;

            for (int i = 1; i <= n; i++)
            {
                console.write($"edad de la persona #{i}: ");
                if (int.tryparse(console.readline(), out int edad) && edad >= 0)
                {
                    if (edad < 18) menores++;
                    else if (edad < 65) adultos++;
                    else terceraedad++;
                }
                else
                {
                    console.writeline("edad no válida. reintente.");
                    i--;
                }
            }

            console.writeline("\n--- demografía del grupo ---");
            console.writeline($"menores de edad (<18):     {menores}");
            console.writeline($"adultos (18-64):           {adultos}");
            console.writeline($"tercera edad (>=65):       {terceraedad}");
        }

        // ===================================================================
        // --- categoría 4: caracteres y validaciones ---
        // ===================================================================

        static void ejercicio18()
        {
            console.writeline("=== ejercicio 18: captura de la primera vocal ===");

            char vocalencontrada = '\0';
            bool vocaldetectada = false;
            string entrada;

            console.writeline("ingrese caracteres uno por uno. el programa se detendrá cuando ingrese una vocal.");

            do
            {
                console.write("ingrese un carácter: ");
                entrada = console.readline();

                if (!string.isnullorempty(entrada))
                {
                    char c = char.tolower(entrada[0]);

                    if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                    {
                        vocalencontrada = c;
                        vocaldetectada = true;
                    }
                }

            } while (!vocaldetectada);

            console.writeline($"\n¡bucle finalizado! la primera vocal detectada fue la: '{char.toupper(vocalencontrada)}'");
        }

        static void ejercicio28()
        {
            console.writeline("=== ejercicio 28: validador de formato de correo ===");
            console.write("ingrese una dirección de correo electrónico: ");
            string correo = console.readline();

            if (!string.isnullorempty(correo))
            {
                int posicionarroba = correo.indexof('@');
                int posicionpunto = correo.lastindexof('.');

                if (posicionarroba > 0 && posicionpunto > posicionarroba && posicionpunto < correo.length - 1)
                {
                    console.writeline("\nel formato del correo electrónico es válido.");
                }
                else
                {
                    console.writeline("\nel formato ingresado no es válido (ejemplo correcto: usuario@dominio.com).");
                }
            }
            else
            {
                console.writeline("\nno ha ingresado ninguna cadena de texto.");
            }
        }

        static void ejercicio29()
        {
            console.writeline("=== ejercicio 29: juego - adivina el número ===");

            random aleatorio = new random();
            int numerosecreto = aleatorio.next(1, 101);
            int intentos = 0;
            int suposicion = 0;

            console.writeline("he seleccionado un número secreto entre 1 y 100. ¡intenta adivinarlo!");

            while (suposicion != numerosecreto)
            {
                console.write("\nintroduce tu número: ");
                if (int.tryparse(console.readline(), out suposicion))
                {
                    intentos++;

                    if (suposicion < numerosecreto)
                    {
                        console.writeline("pista: el número secreto es mayor.");
                    }
                    else if (suposicion > numerosecreto)
                    {
                        console.writeline("pista: el número secreto es menor.");
                    }
                    else
                    {
                        console.writeline($"\n¡felicidades! lograste adivinar el número secreto ({numerosecreto}) en {intentos} intentos.");
                    }
                }
                else
                {
                    console.writeline("por favor, introduce un número entero válido.");
                }
            }
        }
    }
}