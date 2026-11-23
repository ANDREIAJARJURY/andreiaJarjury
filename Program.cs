using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace SimuladorNexus
{
    // ========================================================
    // 1. MOTOR DE AUDIO SINTETIZADO (EFECTOS DE SONIDO REALES)
    // ========================================================
    public static class AudioFX
    {
        public static bool Silenciado = false;

        private static void Tono(int freq, int duracion)
        {
            if (Silenciado) return;
            try
            {
                if (OperatingSystem.IsWindows())
                    Console.Beep(freq, duracion);
            }
            catch { /* Ignorar en terminales sin altavoz */ }
        }

        public static void InicioSistema()
        {
            Tono(440, 80); Tono(554, 80); Tono(659, 80); Tono(880, 180);
        }

        public static void Navegar() => Tono(600, 25);
        public static void Seleccionar() => Tono(900, 60);

        public static void DisparoBlaster()
        {
            Tono(1200, 40); Tono(800, 40); Tono(400, 60);
        }

        public static void DisparoPlasma()
        {
            Tono(300, 50); Tono(600, 50); Tono(1400, 90);
        }

        public static void DanoRecibido()
        {
            Tono(200, 100); Tono(130, 180);
        }

        public static void AlertaCritica()
        {
            Tono(950, 90); Thread.Sleep(40); Tono(950, 90);
        }

        public static void Victoria()
        {
            Tono(523, 100); Tono(659, 100); Tono(784, 100); Tono(1046, 250);
        }
    }

    // ========================================================
    // 2. SISTEMA DE INVENTARIO Y OBJETOS
    // ========================================================
    public class Item
    {
        public string Nombre { get; set; }
        public string Tipo { get; set; } // "Energia", "Estabilidad", "Salud", "Arma"
        public int Valor { get; set; }
        public string Rareza { get; set; }
        public string Descripcion { get; set; }

        public Item(string nombre, string tipo, int valor, string rareza, string descripcion)
        {
            Nombre = nombre;
            Tipo = tipo;
            Valor = valor;
            Rareza = rareza;
            Descripcion = descripcion;
        }
    }

    // ========================================================
    // 3. JERARQUÍA DE PERSONAJES (HERENCIA Y POLIMORFISMO)
    // ========================================================
    public abstract class Personaje
    {
        public string Nombre { get; set; }
        public int Salud { get; set; }
        public int SaludMax { get; set; }
        public int AtaqueBase { get; set; }

        public Personaje(string nombre, int salud, int ataqueBase)
        {
            Nombre = nombre;
            Salud = salud;
            SaludMax = salud;
            AtaqueBase = ataqueBase;
        }

        public abstract void Encontrarse();
        public abstract void DibujarRetrato();
    }

    public class Cadete : Personaje
    {
        private int energia;
        private int estabilidad;

        public string ClaseTactica { get; set; }
        public int Evasion { get; set; }
        public int Edad { get; set; }
        public string RealidadAsignada { get; set; }
        public int Nivel { get; set; }
        public int NivelPeligro { get; set; }
        public bool EscudoActivo { get; set; }
        public bool ModoSobrecarga { get; set; }
        public int SectoresExplorados { get; set; }
        public int EnemigosDerrotados { get; set; }
        public int Experiencia { get; set; }
        public List<Item> Inventario { get; set; }

        public int Energia
        {
            get => energia;
            set => energia = Math.Max(0, Math.Min(100, value));
        }

        public int Estabilidad
        {
            get => estabilidad;
            set => estabilidad = Math.Max(0, Math.Min(100, value));
        }

        public Cadete(string nombre, int edad, string clase, string realidad, int energiaInicial, int estabilidadInicial)
            : base(nombre, 100, 20)
        {
            Edad = edad;
            ClaseTactica = clase;
            RealidadAsignada = realidad;
            Energia = energiaInicial;
            Estabilidad = estabilidadInicial;

            // Bonificaciones según clase elegida
            if (clase == "VANGUARDIA")
            {
                SaludMax = 135; Salud = 135; AtaqueBase = 20; Evasion = 10;
            }
            else if (clase == "TECNOMANTE")
            {
                SaludMax = 95; Salud = 95; AtaqueBase = 30; Evasion = 15;
            }
            else // ESPECTRO
            {
                SaludMax = 105; Salud = 105; AtaqueBase = 24; Evasion = 32;
            }

            Nivel = 1;
            NivelPeligro = 1;
            EscudoActivo = false;
            ModoSobrecarga = false;
            SectoresExplorados = 0;
            EnemigosDerrotados = 0;
            Experiencia = 0;
            Inventario = new List<Item>();
        }

        public override void Encontrarse()
        {
            UI.RegistrarBitacora($"Enlace establecido con {Nombre} [{ClaseTactica}].");
        }

        public override void DibujarRetrato()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"      .---.      ");
            Console.WriteLine(@"     /  _  \     ");
            Console.WriteLine(@"    | [===] |    ");
            Console.WriteLine(@"     \  -  /     ");
            Console.WriteLine(@"    .-'---'-.    ");
            Console.ResetColor();
        }

        public void RecibirDanoAnomalia(int danoEnergia, int danoEstabilidad)
        {
            AudioFX.DanoRecibido();
            if (EscudoActivo)
            {
                Energia -= danoEnergia;
                UI.Alerta($"Escudo deflector absorbió la anomalía (-{danoEnergia}% Energía).", ConsoleColor.Cyan);
                UI.RegistrarBitacora($"Escudo bloqueó anomalía (-{danoEnergia}% E).");
            }
            else
            {
                Energia -= danoEnergia + 10;
                Estabilidad -= danoEstabilidad;
                Salud -= 15;
                UI.Alerta($"¡IMPACTO DE ANOMALÍA! (-{danoEnergia + 10}% E | -{danoEstabilidad}% Est | -15 HP)", ConsoleColor.Red);
                UI.RegistrarBitacora($"Daño crítico por anomalía (-15 HP).");
            }
        }

        public void Descansar()
        {
            int ganancia = ModoSobrecarga ? 45 : 28;
            Energia += ganancia;
            Salud = Math.Min(SaludMax, Salud + 15);
            Estabilidad += 10;
            if (Estabilidad > 50 && NivelPeligro > 1) NivelPeligro--;
            AudioFX.Seleccionar();
            UI.Alerta($"Ciclo de estasis completado: +{ganancia}% Energía, +15 HP, +10% Estabilidad.", ConsoleColor.Green);
            UI.RegistrarBitacora($"Sistemas recargados (+{ganancia}% E).");
        }

        public void SubirNivel()
        {
            while (Experiencia >= 100)
            {
                Experiencia -= 100;
                Nivel++;
                SaludMax += 20;
                Salud = SaludMax;
                AtaqueBase += 7;
                AudioFX.Victoria();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n ╔═══════════════════════════════════════════════════════════════╗");
                Console.WriteLine($" ║   ★ ¡ASCENSO DE RANGO TÁCTICO! AHORA ERES NIVEL {Nivel,-2} ★          ║");
                Console.WriteLine($" ║   Salud Max: {SaludMax} HP  |  Daño Base: {AtaqueBase} ATK  |  Salud 100%    ║");
                Console.WriteLine(" ╚═══════════════════════════════════════════════════════════════╝");
                Console.ResetColor();
                UI.RegistrarBitacora($"¡Ascenso a Nivel {Nivel}!");
            }
        }

        public void MostrarInventario()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n ╔═══════════════════════ ARMERÍA E INVENTARIO ═══════════════════════╗");
            Console.ResetColor();
            if (Inventario.Count == 0)
            {
                Console.WriteLine(" ║  [ Compartimento vacío - Explora sectores para hallar equipo ]     ║");
                Console.WriteLine(" ╚════════════════════════════════════════════════════════════════════╝");
                return;
            }
            for (int i = 0; i < Inventario.Count; i++)
            {
                Item it = Inventario[i];
                Console.ForegroundColor = it.Rareza == "ÉPICO" ? ConsoleColor.Magenta :
                                          it.Rareza == "RARO" ? ConsoleColor.Cyan : ConsoleColor.White;
                string linea = $"[{i + 1}] {it.Nombre} ({it.Rareza}) -> +{it.Valor} {it.Tipo}";
                Console.WriteLine($" ║  {linea,-66}║");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($" ║      └─ {it.Descripcion,-59}║");
            }
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" ╚════════════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public void UsarItem(int indice)
        {
            if (indice < 0 || indice >= Inventario.Count)
            {
                UI.Alerta("Ranura inválida.", ConsoleColor.Red);
                return;
            }

            Item objeto = Inventario[indice];
            if (objeto.Tipo == "Energia") Energia += objeto.Valor;
            else if (objeto.Tipo == "Estabilidad") Estabilidad += objeto.Valor;
            else if (objeto.Tipo == "Salud") Salud = Math.Min(SaludMax, Salud + objeto.Valor);
            else if (objeto.Tipo == "Arma") AtaqueBase += objeto.Valor;

            AudioFX.Seleccionar();
            UI.Alerta($"Activado: {objeto.Nombre}. Sistemas potenciados.", ConsoleColor.Green);
            UI.RegistrarBitacora($"Usó {objeto.Nombre}.");
            Inventario.RemoveAt(indice);
        }
    }

    public class Robot : Personaje
    {
        public Robot(string nombre, int salud, int ataque) : base(nombre, salud, ataque) { }
        public override void Encontrarse()
        {
            AudioFX.AlertaCritica();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n [!] CONTACTO MECÁNICO: '{Nombre}' fija sus torretas láser.");
            Console.ResetColor();
        }
        public override void DibujarRetrato()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"        .---.        ");
            Console.WriteLine(@"       |[■_■]|       ");
            Console.WriteLine(@"      /|═╬═╬═|\      ");
            Console.WriteLine(@"     / |  O  | \     ");
            Console.WriteLine(@"       d     b       ");
            Console.ResetColor();
        }
    }

    public class Enemigo : Personaje
    {
        public Enemigo(string nombre, int salud, int ataque) : base(nombre, salud, ataque) { }
        public override void Encontrarse()
        {
            AudioFX.AlertaCritica();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n [☠] ANOMALÍA HOSTIL: '{Nombre}' distorsiona el espacio a tu alrededor.");
            Console.ResetColor();
        }
        public override void DibujarRetrato()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"      .oO(X)Oo.      ");
            Console.WriteLine(@"     / /|\ /|\ \     ");
            Console.WriteLine(@"    ~  | | | |  ~    ");
            Console.WriteLine(@"     \ \|/ \|/ /     ");
            Console.WriteLine(@"       / / \ \       ");
            Console.ResetColor();
        }
    }

    public class JefeFinal : Personaje
    {
        public JefeFinal() : base("ARQUITECTO DEL VACÍO [OMEGA]", 220, 28) { }
        public override void Encontrarse()
        {
            AudioFX.AlertaCritica();
            AudioFX.DanoRecibido();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n ╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine(" ║  ☠ ALERTA NIVEL OMEGA: EL ARQUITECTO DEL VACÍO HA DESPERTADO  ║");
            Console.WriteLine(" ╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }
        public override void DibujarRetrato()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"        / \   / \        ");
            Console.WriteLine(@"       ( ◉ ) ( ◉ )       ");
            Console.WriteLine(@"     ___\   ▼   /___     ");
            Console.WriteLine(@"    / / | ╬╬╬╬╬ | \ \    ");
            Console.WriteLine(@"   /_/  |_______|  \_\   ");
            Console.ResetColor();
        }
    }

    // ========================================================
    // 4. MOTOR GRÁFICO DE INTERFAZ Y MENÚS INTERACTIVOS
    // ========================================================
    public static class UI
    {
        private static Queue<string> bitacora = new Queue<string>();

        public static void RegistrarBitacora(string evento)
        {
            string hora = DateTime.Now.ToString("HH:mm:ss");
            bitacora.Enqueue($"[{hora}] {evento}");
            if (bitacora.Count > 3) bitacora.Dequeue();
        }

        public static void MostrarBitacora()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(" ┌─ BITÁCORA DEL SISTEMA ───────────────────────────────────────────┐");
            if (bitacora.Count == 0)
                Console.WriteLine(" │  Esperando telemetría...                                         │");
            else
                foreach (var log in bitacora)
                    Console.WriteLine($" │  {log,-64}│");
            Console.WriteLine(" └──────────────────────────────────────────────────────────────────┘");
            Console.ResetColor();
        }

        public static int MenuInteractivo(string titulo, string[] opciones, Action dibujarCabecera = null)
        {
            int seleccionado = 0;
            ConsoleKey tecla;

            do
            {
                Console.Clear();
                dibujarCabecera?.Invoke();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($" ╔══ {titulo} ══╗");
                Console.ResetColor();

                for (int i = 0; i < opciones.Length; i++)
                {
                    if (i == seleccionado)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkCyan;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($"  ▶ {opciones[i],-62} ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.WriteLine($"    {opciones[i],-62} ");
                    }
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\n  [Usa ↑ / ↓ para moverte y ENTER para confirmar]");
                Console.ResetColor();

                tecla = Console.ReadKey(true).Key;
                if (tecla == ConsoleKey.UpArrow)
                {
                    seleccionado = (seleccionado == 0) ? opciones.Length - 1 : seleccionado - 1;
                    AudioFX.Navegar();
                }
                else if (tecla == ConsoleKey.DownArrow)
                {
                    seleccionado = (seleccionado == opciones.Length - 1) ? 0 : seleccionado + 1;
                    AudioFX.Navegar();
                }

            } while (tecla != ConsoleKey.Enter);

            AudioFX.Seleccionar();
            return seleccionado;
        }

        public static void EscribirLento(string texto, int velocidadMs = 12, ConsoleColor color = ConsoleColor.Gray)
        {
            Console.ForegroundColor = color;
            foreach (char c in texto)
            {
                Console.Write(c);
                Thread.Sleep(velocidadMs);
            }
            Console.WriteLine();
            Console.ResetColor();
        }

        public static void Alerta(string mensaje, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine($"\n >> [NEXUS OS]: {mensaje}");
            Console.ResetColor();
        }

        public static void DibujarLogoInicio()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
      ███╗   ██╗███████╗██╗  ██╗██╗   ██╗███████╗    ██╗   ██╗██╗  ██╗
      ████╗  ██║██╔════╝╚██╗██╔╝██║   ██║██╔════╝    ██║   ██║██║  ██║
      ██╔██╗ ██║█████╗   ╚███╔╝ ██║   ██║███████╗    ██║   ██║███████║
      ██║╚██╗██║██╔══╝   ██╔██╗ ██║   ██║╚════██║    ╚██╗ ██╔╝╚════██║
      ██║ ╚████║███████╗██╔╝ ██╗╚██████╔╝███████║     ╚████╔╝      ██║
      ╚═╝  ╚═══╝╚══════╝╚═╝  ╚═╝ ╚═════╝ ╚══════╝      ╚═══╝       ╚═╝");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("        ═══ TERMINAL DE SIMULACIÓN CUÁNTICA // EDICIÓN ÉLITE ═══\n");
            Console.ResetColor();
        }

        public static void DibujarBarra(string etiqueta, int actual, int maximo, ConsoleColor colorBase)
        {
            int anchoTotal = 22;
            double porcentaje = Math.Max(0, Math.Min(1, (double)actual / maximo));
            int llenos = (int)(porcentaje * anchoTotal);

            Console.Write($"{etiqueta,-12} [");
            if (porcentaje > 0.5) Console.ForegroundColor = colorBase;
            else if (porcentaje >= 0.25) Console.ForegroundColor = ConsoleColor.Yellow;
            else Console.ForegroundColor = ConsoleColor.Red;

            Console.Write(new string('█', llenos));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(new string('░', anchoTotal - llenos));
            Console.ResetColor();
            Console.WriteLine($"] {actual,3}/{maximo,-3}");
        }
    }

    // ========================================================
    // 5. MOTOR PRINCIPAL DEL SIMULADOR
    // ========================================================
    class Program
    {
        static Cadete cadete = new Cadete("Desconocido", 20, "VANGUARDIA", "Ninguna", 100, 100);
        static Cadete exploradorCaido = new Cadete("Vanguard-01", 30, "VANGUARDIA", "IRIS-07", 15, 10);
        static bool exploradorRescatado = false;
        static bool jefeDerrotado = false;

        static bool conectado = true;
        static Random random = new Random();
        static string[] listaRealidades = {
            "IRIS-07 // Valle de Cristal",
            "IRIS-12 // Sector Abisal",
            "IRIS-21 // Zona de Interferencia"
        };
        static char[][,] mapasNEXUS = new char[3][,];

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;
            Console.Title = "NEXUS v4.0 - Quantum Tactical RPG";

            InicializarMapas();
            Console.Clear();
            UI.DibujarLogoInicio();
            AudioFX.InicioSistema();

            UI.EscribirLento(" [BOOT] Cargando núcleo neuronal... OK", 15, ConsoleColor.DarkCyan);
            UI.EscribirLento(" [BOOT] Sincronizando matriz multidimensional... OK\n", 15, ConsoleColor.DarkCyan);

            Console.CursorVisible = true;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" > Ingrese Alias del Cadete: ");
            string nom = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nom)) nom = "Shadow-07";

            int ed = LeerEntero(" > Edad del Cadete (15-99): ", 15, 99);
            int ene = LeerEntero(" > Energía inicial del traje (30-100): ", 0, 100);
            int est = LeerEntero(" > Estabilidad neuronal inicial (30-100): ", 0, 100);
            Console.CursorVisible = false;

            // Selección interactiva de Clase
            string[] clasesOpciones = {
                "VANGUARDIA  -> [135 HP | 20 ATK | Blindaje pesado]",
                "TECNOMANTE  -> [ 95 HP | 30 ATK | Daño crítico de plasma]",
                "ESPECTRO    -> [105 HP | 24 ATK | 32% Evasión táctica]"
            };
            int claseIdx = UI.MenuInteractivo("SELECCIONA ESPECIALIZACIÓN TÁCTICA", clasesOpciones, UI.DibujarLogoInicio);
            string[] nombresClases = { "VANGUARDIA", "TECNOMANTE", "ESPECTRO" };

            // Selección interactiva de Realidad
            int secIdx = UI.MenuInteractivo("SELECCIONA SECTOR DE INMERSIÓN", listaRealidades, UI.DibujarLogoInicio);

            cadete = new Cadete(nom, ed, nombresClases[claseIdx], listaRealidades[secIdx], ene, est);
            cadete.Inventario.Add(new Item("Célula de Energía", "Energia", 30, "COMÚN", "Restaura 30% de energía."));
            cadete.Inventario.Add(new Item("Nanobots Médicos", "Salud", 45, "RARO", "Repara 45 puntos de salud."));

            Console.Clear();
            UI.DibujarLogoInicio();
            MostrarAnimacionEscaneo("Verificando parámetros biométricos...");

            if (cadete.Energia >= 30 && cadete.Estabilidad >= 30)
            {
                AudioFX.Victoria();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n ╔═══════════════════════════════════════════════════════╗");
                Console.WriteLine(" ║          >>> ENLACE NEURONAL AUTORIZADO <<<           ║");
                Console.WriteLine(" ╚═══════════════════════════════════════════════════════╝");
                Console.ResetColor();
                UI.RegistrarBitacora($"Inmersión exitosa en {cadete.RealidadAsignada}.");
                Console.WriteLine(" Presione cualquier tecla para acceder al puente de mando...");
                Console.ReadKey(true);
                BucleSimulacion();
            }
            else
            {
                AudioFX.DanoRecibido();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n ╔═══════════════════════════════════════════════════════╗");
                Console.WriteLine(" ║     >>> INMERSIÓN RECHAZADA: SIGNOS CRÍTICOS <<<      ║");
                Console.WriteLine(" ╚═══════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.ReadKey(true);
            }
        }

        static void InicializarMapas()
        {
            mapasNEXUS[0] = new char[,] {
                { '▓', '▓', '▓', '▓', '▓', '▓', '▓', '▓' },
                { '▓', '⌂', '·', '·', '◆', '·', '?', '▓' },
                { '▓', '·', '▓', '·', '⚠', '·', '·', '▓' },
                { '▓', '·', '·', '·', '·', '▓', '◆', '▓' },
                { '▓', '▓', '▓', '▓', '▓', '▓', '▓', '▓' }
            };
            mapasNEXUS[1] = new char[,] {
                { '▓', '▓', '·', '≈', '≈', '◆', '▓' },
                { '▓', '⌂', '◆', '≈', '⚠', '·', '▓' },
                { '▓', '·', '·', '≈', '?', '·', '▓' },
                { '▓', '▓', '▓', '▓', '▓', '▓', '▓' }
            };
            mapasNEXUS[2] = new char[,] {
                { '▓', '?', '·', '⚠', '?', '▓' },
                { '▓', '⌂', '⚠', '·', '◆', '▓' },
                { '▓', '?', '·', '⚠', '?', '▓' },
                { '▓', '▓', '▓', '▓', '▓', '▓' }
            };
        }

        static void BucleSimulacion()
        {
            while (conectado && cadete.Salud > 0 && cadete.Energia > 0)
            {
                bool jefeDisponible = (cadete.Nivel >= 2 || cadete.SectoresExplorados >= 5) && !jefeDerrotado;

                string[] opcionesMenu = {
                    "Explorar sector actual (Radar de eventos)",
                    "Inventario y equipamiento táctico",
                    "Sistemas de Escudo y Sobrecarga",
                    "Descansar y estabilizar núcleo",
                    "Satélite Cartográfico (Mapa interactivo W/A/S/D)",
                    "Señal de Socorro: Rescate de Vanguard-01",
                    jefeDisponible ? "☠ [DISPONIBLE] ENFRENTAR AL ARQUITECTO DEL VACÍO" : "🔒 [BLOQUEADO] Anomalía Omega (Req: Nivel 2 o 5 Sectores)",
                    $"Audio FX: {(AudioFX.Silenciado ? "SILENCIADO [OFF]" : "ACTIVADO [ON]")}",
                    "Finalizar sesión y desconectar"
                };

                int opcion = UI.MenuInteractivo("CONSOLA DE COMANDO NEXUS", opcionesMenu, DibujarHUD);

                Console.WriteLine();
                switch (opcion)
                {
                    case 0: Explorar(); break;
                    case 1: GestionarInventario(); break;
                    case 2: GestionarEscudo(); break;
                    case 3:
                        MostrarAnimacionEscaneo("Refrigerando reactores...");
                        cadete.Descansar();
                        break;
                    case 4: MenuCartografia(); break;
                    case 5: RescatarExplorador(); break;
                    case 6:
                        if (jefeDisponible) EnfrentarJefeFinal();
                        else UI.Alerta("Aún no tienes suficiente sincronización para entrar a la Grieta Omega.", ConsoleColor.Yellow);
                        break;
                    case 7:
                        AudioFX.Silenciado = !AudioFX.Silenciado;
                        UI.Alerta($"Efectos de sonido {(AudioFX.Silenciado ? "desactivados" : "activados")}.", ConsoleColor.Cyan);
                        break;
                    case 8:
                        conectado = false;
                        break;
                }

                VerificarSituacionCritica();
                cadete.SubirNivel();

                if (conectado && opcion != 4 && opcion != 7)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n [Presione cualquier tecla para volver al puente...]");
                    Console.ResetColor();
                    Console.ReadKey(true);
                }
            }

            PantallaFinal();
        }

        static void DibujarHUD()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine(" ╔══════════════════════════════════════════════════════════════════╗");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($" ║ {cadete.Nombre.ToUpper(),-13} [{cadete.ClaseTactica,-10}] │ NVL {cadete.Nivel,-2} ({cadete.Experiencia}/100 XP) │ BAJAS: {cadete.EnemigosDerrotados,-2} ║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($" ║ SECTOR: {cadete.RealidadAsignada,-34} │ MAPEO: {cadete.SectoresExplorados,-3}    ║");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine(" ╠══════════════════════════════════════════════════════════════════╣");
            Console.ResetColor();

            Console.Write(" ║ "); UI.DibujarBarra("SALUD (HP)", cadete.Salud, cadete.SaludMax, ConsoleColor.Green);
            Console.Write(" ║ "); UI.DibujarBarra("ENERGÍA", cadete.Energia, 100, ConsoleColor.Cyan);
            Console.Write(" ║ "); UI.DibujarBarra("ESTABILIDAD", cadete.Estabilidad, 100, ConsoleColor.Magenta);

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine(" ╠══════════════════════════════════════════════════════════════════╣");
            Console.ResetColor();

            string esc = cadete.EscudoActivo ? "ON" : "OFF";
            string sob = cadete.ModoSobrecarga ? "ON" : "OFF";
            Console.WriteLine($" ║ ESCUDO: {esc,-4} │ SOBRECARGA: {sob,-4} │ ATK: {cadete.AtaqueBase,-3} │ EVASIÓN: {cadete.Evasion}%       ║");

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine(" ╚══════════════════════════════════════════════════════════════════╝");
            UI.MostrarBitacora();
            Console.WriteLine();
        }

        static void Explorar()
        {
            if (cadete.Energia < 15)
            {
                UI.Alerta("ENERGÍA CRÍTICA: Imposible desplegar sondas.", ConsoleColor.Red);
                return;
            }

            MostrarAnimacionEscaneo("Desplegando drones de reconocimiento...");

            int gastoEnergia = cadete.EscudoActivo ? 18 : 14;
            cadete.Energia -= gastoEnergia;
            cadete.SectoresExplorados++;
            UI.RegistrarBitacora($"Sector #{cadete.SectoresExplorados} explorado.");

            int evento = random.Next(1, 101);

            if (evento <= 22)
            {
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("\n [SONDA]: Zona vacía. Solo ecos electromagnéticos.");
                Console.ResetColor();
            }
            else if (evento <= 55)
            {
                Item[] botin = {
                    new Item("Batería de Fusión", "Energia", 40, "RARO", "Recarga 40% de energía."),
                    new Item("Suero Neuro-Estable", "Estabilidad", 30, "RARO", "Restaura 30% de estabilidad."),
                    new Item("Núcleo de Sobrecarga", "Arma", 8, "ÉPICO", "Aumenta permanentemente +8 ATK."),
                    new Item("Inyector de Nanobots", "Salud", 50, "RARO", "Cura 50 HP al instante.")
                };
                Item hallazgo = botin[random.Next(botin.Length)];
                cadete.Inventario.Add(hallazgo);
                AudioFX.Victoria();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n ╔════════════════════════════════════════════════╗");
                Console.WriteLine(" ║       🎁 CÁPSULA DE SUMINISTROS HALLADA        ║");
                Console.WriteLine(" ╚════════════════════════════════════════════════╝");
                Console.WriteLine($"  + Añadido: {hallazgo.Nombre} [{hallazgo.Rareza}]");
                Console.ResetColor();
                UI.RegistrarBitacora($"Halló: {hallazgo.Nombre}.");
            }
            else if (evento <= 78)
            {
                Robot robot = new Robot("Centinela Táctico V-400", 70, 15);
                robot.Encontrarse();
                SistemaCombate(robot);
            }
            else if (evento <= 92)
            {
                Enemigo enemigo = new Enemigo("Espectro del Vacío", 95, 21);
                enemigo.Encontrarse();
                SistemaCombate(enemigo);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("\n ⚡ ¡TORMENTA CUÁNTICA DETECTADA!");
                Console.ResetColor();
                cadete.RecibirDanoAnomalia(15, 20);
            }
        }

        static void SistemaCombate(Personaje rival)
        {
            Thread.Sleep(700);
            bool enCombate = true;

            while (enCombate && cadete.Salud > 0 && rival.Salud > 0)
            {
                string[] accionesCombate = {
                    $"Disparo de Bláster ({cadete.AtaqueBase} DMG | -5% Energía)",
                    $"Cañón de Plasma Sobrecargado ({cadete.AtaqueBase * 2} DMG | -20% Energía)",
                    "Abrir Inventario Táctico",
                    "Maniobra Evasiva / Retirada (-15% Energía)"
                };

                int accion = UI.MenuInteractivo($"COMBATE VS {rival.Nombre.ToUpper()}", accionesCombate, () =>
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" ╔══════════════════════ ZONA DE COMBATE ══════════════════════╗");
                    Console.ResetColor();
                    rival.DibujarRetrato();
                    Console.WriteLine($"  OBJETIVO: {rival.Nombre}");
                    UI.DibujarBarra("HP RIVAL", rival.Salud, rival.SaludMax, ConsoleColor.Red);
                    Console.WriteLine(" ──────────────────────────────────────────────────────────────");
                    UI.DibujarBarra("TU SALUD", cadete.Salud, cadete.SaludMax, ConsoleColor.Green);
                    UI.DibujarBarra("ENERGÍA", cadete.Energia, 100, ConsoleColor.Cyan);
                    Console.WriteLine();
                });

                Console.WriteLine();
                if (accion == 0)
                {
                    if (cadete.Energia >= 5)
                    {
                        cadete.Energia -= 5;
                        AudioFX.DisparoBlaster();
                        int dano = cadete.AtaqueBase + random.Next(-2, 6);
                        rival.Salud -= dano;
                        UI.Alerta($"¡Impacto de bláster! -{dano} HP a {rival.Nombre}.", ConsoleColor.Yellow);
                    }
                    else UI.Alerta("¡Sin energía suficiente!", ConsoleColor.Red);
                }
                else if (accion == 1)
                {
                    if (cadete.Energia >= 20)
                    {
                        cadete.Energia -= 20;
                        AudioFX.DisparoPlasma();
                        int dano = (cadete.AtaqueBase * 2) + random.Next(2, 12);
                        rival.Salud -= dano;
                        UI.Alerta($"¡DESCARGA DE PLASMA DEVASTADORA! -{dano} HP.", ConsoleColor.Magenta);
                    }
                    else UI.Alerta("Energía insuficiente para plasma.", ConsoleColor.Red);
                }
                else if (accion == 2)
                {
                    GestionarInventario();
                    Console.ReadKey(true);
                    continue;
                }
                else if (accion == 3)
                {
                    if (random.Next(1, 101) <= 65)
                    {
                        cadete.Energia -= 15;
                        UI.Alerta("Propulsores al máximo. Escape exitoso.", ConsoleColor.Cyan);
                        UI.RegistrarBitacora($"Escapó de {rival.Nombre}.");
                        return;
                    }
                    else UI.Alerta("¡Ruta bloqueada! No pudiste escapar.", ConsoleColor.Red);
                }

                // Turno del enemigo
                if (rival.Salud > 0)
                {
                    Thread.Sleep(600);
                    if (random.Next(1, 101) <= cadete.Evasion)
                    {
                        UI.Alerta($"¡EVASIÓN PERFECTA! Esquivaste el ataque de {rival.Nombre}.", ConsoleColor.Green);
                    }
                    else
                    {
                        AudioFX.DanoRecibido();
                        int danoEnemigo = rival.AtaqueBase + random.Next(-2, 5);
                        if (cadete.EscudoActivo)
                        {
                            danoEnemigo /= 2;
                            UI.Alerta($"Escudo activo: Daño reducido a {danoEnemigo} HP.", ConsoleColor.Cyan);
                        }
                        else
                        {
                            UI.Alerta($"{rival.Nombre} te golpea por {danoEnemigo} HP.", ConsoleColor.Red);
                        }
                        cadete.Salud -= danoEnemigo;
                    }
                    Thread.Sleep(950);
                }
            }

            if (rival.Salud <= 0)
            {
                AudioFX.Victoria();
                int xp = (rival is JefeFinal) ? 150 : random.Next(45, 70);
                cadete.Experiencia += xp;
                cadete.EnemigosDerrotados++;
                UI.RegistrarBitacora($"Derrotó a {rival.Nombre} (+{xp} XP).");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n ★ ¡VICTORIA TÁCTICA! {rival.Nombre} eliminado. (+{xp} XP)");
                Console.ResetColor();

                if (rival is JefeFinal)
                {
                    jefeDerrotado = true;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(" ★★★ HAS PURGADO LA ANOMALÍA CENTRAL DEL NEXUS ★★★");
                    Console.ResetColor();
                }
            }
        }

        static void EnfrentarJefeFinal()
        {
            JefeFinal boss = new JefeFinal();
            boss.Encontrarse();
            SistemaCombate(boss);
        }

        static void GestionarInventario()
        {
            cadete.MostrarInventario();
            if (cadete.Inventario.Count > 0)
            {
                Console.CursorVisible = true;
                Console.Write("\n > Ingrese número de objeto a activar (0 para salir): ");
                if (int.TryParse(Console.ReadLine(), out int sel) && sel > 0)
                {
                    cadete.UsarItem(sel - 1);
                }
                Console.CursorVisible = false;
            }
        }

        static void GestionarEscudo()
        {
            string[] opc = {
                $"Alternar Escudo Deflector (Actual: {(cadete.EscudoActivo ? "ACTIVO" : "APAGADO")})",
                $"Alternar Modo Sobrecarga (Actual: {(cadete.ModoSobrecarga ? "ACTIVO" : "APAGADO")})",
                "Volver"
            };
            int sel = UI.MenuInteractivo("GESTIÓN DE REACTOR Y ESCUDOS", opc);
            if (sel == 0)
            {
                if (!cadete.EscudoActivo && cadete.Energia < 5)
                    UI.Alerta("Energía insuficiente.", ConsoleColor.Red);
                else
                {
                    if (!cadete.EscudoActivo) cadete.Energia -= 5;
                    cadete.EscudoActivo = !cadete.EscudoActivo;
                    UI.Alerta($"Escudo {(cadete.EscudoActivo ? "ACTIVADO" : "DESACTIVADO")}.", ConsoleColor.Cyan);
                }
            }
            else if (sel == 1)
            {
                cadete.ModoSobrecarga = !cadete.ModoSobrecarga;
                UI.Alerta($"Sobrecarga {(cadete.ModoSobrecarga ? "ACTIVADA" : "DESACTIVADA")}.", ConsoleColor.Yellow);
            }
        }

        static void RescatarExplorador()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n ⚠ SEÑAL SOS: {exploradorCaido.Nombre} atrapado en {exploradorCaido.RealidadAsignada}");
            Console.ResetColor();

            if (exploradorRescatado)
            {
                UI.Alerta("Vanguard-01 ya está a salvo en la estación.", ConsoleColor.Green);
                return;
            }

            if (cadete.Energia > 40)
            {
                MostrarAnimacionEscaneo("Estableciendo puente de energía...");
                cadete.Energia -= 30;
                exploradorCaido.Energia += 30;
                exploradorRescatado = true;
                cadete.Experiencia += 75;
                cadete.Inventario.Add(new Item("Rifle Cuántico Vanguard", "Arma", 12, "ÉPICO", "Arma legendaria (+12 ATK)."));
                AudioFX.Victoria();
                UI.Alerta("¡RESCATE COMPLETADO! +75 XP y Rifle Cuántico obtenido.", ConsoleColor.Green);
                UI.RegistrarBitacora("Rescató a Vanguard-01.");
            }
            else
            {
                UI.Alerta("Requiere >40% de energía para realizar el rescate.", ConsoleColor.Red);
            }
        }

        static void MenuCartografia()
        {
            int sel = UI.MenuInteractivo("SELECCIONA SATÉLITE CARTOGRÁFICO", listaRealidades);
            ExplorarMapaInteractivo(sel);
        }

        static void ExplorarMapaInteractivo(int indice)
        {
            char[,] mapa = (char[,])mapasNEXUS[indice].Clone();
            int posX = 1, posY = 1;

            for (int y = 0; y < mapa.GetLength(0); y++)
                for (int x = 0; x < mapa.GetLength(1); x++)
                    if (mapa[y, x] == '⌂') { posX = x; posY = y; }

            bool enMapa = true;
            while (enMapa)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($" ═══ SATÉLITE EN VIVO: {listaRealidades[indice]} ═══\n");
                Console.ResetColor();

                for (int y = 0; y < mapa.GetLength(0); y++)
                {
                    Console.Write("        ");
                    for (int x = 0; x < mapa.GetLength(1); x++)
                    {
                        if (x == posX && y == posY)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("▲ ");
                        }
                        else
                        {
                            char c = mapa[y, x];
                            Console.ForegroundColor = c switch
                            {
                                '▓' => ConsoleColor.DarkGray,
                                '⚠' => ConsoleColor.Red,
                                '◆' => ConsoleColor.Yellow,
                                '≈' => ConsoleColor.Blue,
                                '?' => ConsoleColor.Magenta,
                                _ => ConsoleColor.Gray
                            };
                            Console.Write(c + " ");
                        }
                    }
                    Console.WriteLine();
                }

                Console.ResetColor();
                Console.WriteLine("\n  [▲] Tu Unidad   [◆] Suministro   [⚠] Anomalía   [?] Datos   [▓] Muro");
                Console.WriteLine("  Controles: Flechas o [W/A/S/D] para moverte | [ESC / X] Salir");

                ConsoleKey tecla = Console.ReadKey(true).Key;
                int nx = posX, ny = posY;

                if (tecla == ConsoleKey.W || tecla == ConsoleKey.UpArrow) ny--;
                else if (tecla == ConsoleKey.S || tecla == ConsoleKey.DownArrow) ny++;
                else if (tecla == ConsoleKey.A || tecla == ConsoleKey.LeftArrow) nx--;
                else if (tecla == ConsoleKey.D || tecla == ConsoleKey.RightArrow) nx++;
                else if (tecla == ConsoleKey.X || tecla == ConsoleKey.Escape) enMapa = false;

                if (ny >= 0 && ny < mapa.GetLength(0) && nx >= 0 && nx < mapa.GetLength(1) && mapa[ny, nx] != '▓')
                {
                    posX = nx; posY = ny;
                    AudioFX.Navegar();
                    char celda = mapa[posY, posX];

                    if (celda == '◆')
                    {
                        mapa[posY, posX] = '·';
                        cadete.Inventario.Add(new Item("Cristal de Datos", "Estabilidad", 25, "RARO", "+25% Estabilidad."));
                        AudioFX.Victoria();
                        UI.Alerta("¡Cristal de Datos recolectado!", ConsoleColor.Yellow);
                        Thread.Sleep(700);
                    }
                    else if (celda == '⚠')
                    {
                        mapa[posY, posX] = '·';
                        cadete.RecibirDanoAnomalia(10, 15);
                        Thread.Sleep(900);
                    }
                    else if (celda == '?')
                    {
                        mapa[posY, posX] = '·';
                        cadete.Experiencia += 35;
                        AudioFX.Seleccionar();
                        UI.Alerta("¡Archivo encriptado recuperado! +35 XP.", ConsoleColor.Magenta);
                        Thread.Sleep(700);
                    }
                }
            }
        }

        static void VerificarSituacionCritica()
        {
            if (cadete.Estabilidad <= 20)
            {
                cadete.Energia -= 5;
                UI.Alerta("ALERTA NEURONAL: Drenaje de energía por inestabilidad (-5%).", ConsoleColor.Red);
            }
        }

        static void MostrarAnimacionEscaneo(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"\n {mensaje} ");
            char[] frames = { '⠋', '⠙', '⠹', '⠸', '⠼', '⠴', '⠦', '⠧', '⠇', '⠏' };
            for (int i = 0; i < 12; i++)
            {
                Console.Write(frames[i % frames.Length]);
                Thread.Sleep(60);
                Console.Write("\b");
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[COMPLETADO]");
            Console.ResetColor();
        }

        static void PantallaFinal()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(" ╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine(" ║                  REPORTE FINAL DE MISIÓN NEXUS               ║");
            Console.WriteLine(" ╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            if (cadete.Salud <= 0)
            {
                AudioFX.DanoRecibido();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n  [ESTADO: CAÍDO EN COMBATE] - {cadete.Nombre} no sobrevivió.");
            }
            else if (jefeDerrotado)
            {
                AudioFX.Victoria();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n  [ESTADO: LEYENDA DEL NEXUS] - ¡Has derrotado al Arquitecto del Vacío!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n  [ESTADO: DESCONEXIÓN SEGURA] - Sesión finalizada correctamente.");
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\n  • Cadete: {cadete.Nombre} ({cadete.ClaseTactica})");
            Console.WriteLine($"  • Rango Final: Nivel {cadete.Nivel}");
            Console.WriteLine($"  • Sectores Explorados: {cadete.SectoresExplorados}");
            Console.WriteLine($"  • Amenazas Neutralizadas: {cadete.EnemigosDerrotados}");
            Console.ResetColor();

            Console.WriteLine("\n Presione cualquier tecla para cerrar la terminal...");
            Console.ReadKey(true);
        }

        static int LeerEntero(string mensaje, int min, int max)
        {
            Console.Write(mensaje);
            int v;
            while (!int.TryParse(Console.ReadLine(), out v) || v < min || v > max)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($" [!] Rango permitido ({min}-{max}): ");
                Console.ResetColor();
            }
            return v;
        }
    }
}