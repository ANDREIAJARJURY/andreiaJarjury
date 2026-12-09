using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SimuladorNexusWinForms
{
    public enum TipoItem { Energia, Estabilidad, Salud, Arma }
    public enum RarezaItem { Comun, Raro, Epico }
    public enum ClaseTactica { Vanguardia, Tecnomante, Espectro }
    public enum TipoAlerta { Info, Exito, Advertencia, Peligro, Sistema }

    public static class AudioFX
    {
        public static bool Silenciado { get; set; } = false;

        private static void TonoAsync(params (int freq, int dur)[] notas)
        {
            if (Silenciado) return;
            Task.Run(() =>
            {
                try
                {
                    foreach (var nota in notas)
                    {
                        Console.Beep(nota.freq, nota.dur);
                    }
                }
                catch { }
            });
        }

        public static void InicioSistema() => TonoAsync((440, 70), (554, 70), (659, 70), (880, 150));
        public static void Navegar() => TonoAsync((600, 20));
        public static void Seleccionar() => TonoAsync((900, 50));
        public static void DisparoBlaster() => TonoAsync((1200, 35), (800, 35), (400, 50));
        public static void DisparoPlasma() => TonoAsync((300, 45), (600, 45), (1400, 80));
        public static void DanoRecibido() => TonoAsync((200, 90), (130, 150));
        public static void AlertaCritica() => TonoAsync((950, 80), (950, 80));
        public static void Victoria() => TonoAsync((523, 90), (659, 90), (784, 90), (1046, 200));
    }

    public class Item
    {
        public string Nombre { get; }
        public TipoItem Tipo { get; }
        public int Valor { get; }
        public RarezaItem Rareza { get; }
        public string Descripcion { get; }

        public Item(string nombre, TipoItem tipo, int valor, RarezaItem rareza, string descripcion)
        {
            Nombre = nombre;
            Tipo = tipo;
            Valor = valor;
            Rareza = rareza;
            Descripcion = descripcion;
        }

        public override string ToString() => $"[{Rareza}] {Nombre} (+{Valor} {Tipo}) - {Descripcion}";
    }

    public abstract class Personaje
    {
        public string Nombre { get; protected set; }
        public int Salud { get; set; }
        public int SaludMax { get; protected set; }
        public int AtaqueBase { get; set; }
        public string ArteAscii { get; protected set; } = "";

        protected Personaje(string nombre, int salud, int ataqueBase)
        {
            Nombre = nombre;
            Salud = salud;
            SaludMax = salud;
            AtaqueBase = ataqueBase;
        }
    }

    public class Cadete : Personaje
    {
        private int _energia;
        private int _estabilidad;

        public ClaseTactica Clase { get; }
        public int Evasion { get; private set; }
        public int Edad { get; }
        public string RealidadAsignada { get; set; }
        public int Nivel { get; private set; } = 1;
        public bool EscudoActivo { get; set; }
        public bool ModoSobrecarga { get; set; }
        public int SectoresExplorados { get; set; }
        public int EnemigosDerrotados { get; set; }
        public int Experiencia { get; set; }
        public List<Item> Inventario { get; } = new List<Item>();

        public int Energia
        {
            get => _energia;
            set => _energia = Math.Max(0, Math.Min(100, value));
        }

        public int Estabilidad
        {
            get => _estabilidad;
            set => _estabilidad = Math.Max(0, Math.Min(100, value));
        }

        public Cadete(string nombre, int edad, ClaseTactica clase, string realidad, int energia, int estabilidad)
            : base(nombre, 100, 20)
        {
            Edad = edad;
            Clase = clase;
            RealidadAsignada = realidad;
            Energia = energia;
            Estabilidad = estabilidad;

            switch (clase)
            {
                case ClaseTactica.Vanguardia:
                    SaludMax = Salud = 135; AtaqueBase = 20; Evasion = 10;
                    break;
                case ClaseTactica.Tecnomante:
                    SaludMax = Salud = 95; AtaqueBase = 30; Evasion = 15;
                    break;
                case ClaseTactica.Espectro:
                    SaludMax = Salud = 105; AtaqueBase = 24; Evasion = 32;
                    break;
            }
        }

        public bool SubirNivelSiCorresponde()
        {
            bool subio = false;
            while (Experiencia >= 100)
            {
                Experiencia -= 100;
                Nivel++;
                SaludMax += 20;
                Salud = SaludMax;
                AtaqueBase += 7;
                subio = true;
            }
            return subio;
        }
    }

    public class EnemigoBase : Personaje
    {
        public bool EsJefe { get; }
        public EnemigoBase(string nombre, int salud, int ataque, string ascii, bool esJefe = false)
            : base(nombre, salud, ataque)
        {
            ArteAscii = ascii;
            EsJefe = esJefe;
        }
    }

    public class MotorNexus
    {
        public Cadete Jugador { get; private set; }
        public EnemigoBase EnemigoActual { get; private set; }
        public bool EnCombate => EnemigoActual != null && EnemigoActual.Salud > 0;
        public bool ExploradorRescatado { get; private set; }
        public bool JefeDerrotado { get; private set; }

        public string[] Realidades { get; } = {
            "IRIS-07 // Valle de Cristal",
            "IRIS-12 // Sector Abisal",
            "IRIS-21 // Zona de Interferencia"
        };

        private readonly char[][,] _mapasBase = new char[3][,];
        public char[,] MapaActivo { get; private set; }
        public int PosX { get; private set; }
        public int PosY { get; private set; }
        public int IndiceMapaActual { get; private set; }

        private readonly Random _rng = new Random();

        public event Action<string, TipoAlerta> OnLog;
        public event Action OnEstadoActualizado;

        public MotorNexus()
        {
            InicializarMapas();
            MapaActivo = (char[,])_mapasBase[0].Clone();
            Jugador = new Cadete("Shadow-07", 22, ClaseTactica.Vanguardia, Realidades[0], 100, 100);
        }

        public void IniciarNuevaPartida(string nombre, int edad, ClaseTactica clase, int indiceRealidad, int energia, int estabilidad)
        {
            Jugador = new Cadete(nombre, edad, clase, Realidades[indiceRealidad], energia, estabilidad);
            Jugador.Inventario.Add(new Item("Célula de Energía", TipoItem.Energia, 30, RarezaItem.Comun, "Restaura 30% de energía."));
            Jugador.Inventario.Add(new Item("Nanobots Médicos", TipoItem.Salud, 45, RarezaItem.Raro, "Repara 45 HP."));

            EnemigoActual = null;
            ExploradorRescatado = false;
            JefeDerrotado = false;
            CargarMapa(indiceRealidad);

            AudioFX.InicioSistema();
            Log($"Enlace neuronal autorizado para {Jugador.Nombre} [{Jugador.Clase}].", TipoAlerta.Exito);
            Notificar();
        }

        private void InicializarMapas()
        {
            _mapasBase[0] = new char[,] {
                { '▓', '▓', '▓', '▓', '▓', '▓', '▓', '▓' },
                { '▓', '⌂', '·', '·', '◆', '·', '?', '▓' },
                { '▓', '·', '▓', '·', '⚠', '·', '·', '▓' },
                { '▓', '·', '·', '·', '·', '▓', '◆', '▓' },
                { '▓', '▓', '▓', '▓', '▓', '▓', '▓', '▓' }
            };
            _mapasBase[1] = new char[,] {
                { '▓', '▓', '·', '≈', '≈', '◆', '▓' },
                { '▓', '⌂', '◆', '≈', '⚠', '·', '▓' },
                { '▓', '·', '·', '≈', '?', '·', '▓' },
                { '▓', '▓', '▓', '▓', '▓', '▓', '▓' }
            };
            _mapasBase[2] = new char[,] {
                { '▓', '?', '·', '⚠', '?', '▓' },
                { '▓', '⌂', '⚠', '·', '◆', '▓' },
                { '▓', '?', '·', '⚠', '?', '▓' },
                { '▓', '▓', '▓', '▓', '▓', '▓' }
            };
        }

        public void CargarMapa(int indice)
        {
            IndiceMapaActual = indice;
            MapaActivo = (char[,])_mapasBase[indice].Clone();
            for (int y = 0; y < MapaActivo.GetLength(0); y++)
            {
                for (int x = 0; x < MapaActivo.GetLength(1); x++)
                {
                    if (MapaActivo[y, x] == '⌂')
                    {
                        PosX = x;
                        PosY = y;
                        MapaActivo[y, x] = '·';
                        return;
                    }
                }
            }
        }

        public void MoverEnMapa(int dx, int dy)
        {
            if (EnCombate) return;
            int nx = PosX + dx;
            int ny = PosY + dy;

            if (ny < 0 || ny >= MapaActivo.GetLength(0) || nx < 0 || nx >= MapaActivo.GetLength(1)) return;
            if (MapaActivo[ny, nx] == '▓') return;

            PosX = nx;
            PosY = ny;
            AudioFX.Navegar();

            char celda = MapaActivo[PosY, PosX];
            if (celda == '◆')
            {
                MapaActivo[PosY, PosX] = '·';
                Jugador.Inventario.Add(new Item("Cristal de Datos", TipoItem.Estabilidad, 25, RarezaItem.Raro, "+25% Estabilidad."));
                AudioFX.Victoria();
                Log("¡Cristal de Datos recolectado en el mapa!", TipoAlerta.Exito);
            }
            else if (celda == '⚠')
            {
                MapaActivo[PosY, PosX] = '·';
                RecibirDanoAnomalia(10, 15);
            }
            else if (celda == '?')
            {
                MapaActivo[PosY, PosX] = '·';
                Jugador.Experiencia += 35;
                AudioFX.Seleccionar();
                Log("Archivo encriptado recuperado (+35 XP).", TipoAlerta.Info);
                VerificarSubidaNivel();
            }

            Notificar();
        }

        public void ExplorarSector()
        {
            if (EnCombate) return;
            if (Jugador.Energia < 15)
            {
                Log("ENERGÍA CRÍTICA: Imposible desplegar sondas.", TipoAlerta.Peligro);
                return;
            }

            Jugador.Energia -= Jugador.EscudoActivo ? 18 : 14;
            Jugador.SectoresExplorados++;
            int evento = _rng.Next(1, 101);

            if (evento <= 22)
            {
                Log($"Sector #{Jugador.SectoresExplorados} despejado. Sin anomalías.", TipoAlerta.Info);
            }
            else if (evento <= 55)
            {
                Item[] botin = {
                    new Item("Batería de Fusión", TipoItem.Energia, 40, RarezaItem.Raro, "Recarga 40% de energía."),
                    new Item("Suero Neuro-Estable", TipoItem.Estabilidad, 30, RarezaItem.Raro, "Restaura 30% estabilidad."),
                    new Item("Núcleo de Sobrecarga", TipoItem.Arma, 8, RarezaItem.Epico, "+8 ATK permanente."),
                    new Item("Inyector de Nanobots", TipoItem.Salud, 50, RarezaItem.Raro, "Cura 50 HP.")
                };
                var hallazgo = botin[_rng.Next(botin.Length)];
                Jugador.Inventario.Add(hallazgo);
                AudioFX.Victoria();
                Log($"🎁 Suministro hallado: {hallazgo.Nombre} [{hallazgo.Rareza}].", TipoAlerta.Exito);
            }
            else if (evento <= 78)
            {
                AudioFX.AlertaCritica();
                EnemigoActual = new EnemigoBase("Centinela Táctico V-400", 70, 15,
                    "   .---.   \r\n  |[■_■]|  \r\n /|═╬═╬═|\\ \r\n/ |  O  | \\\r\n  d     b  ");
                Log($"[!] CONTACTO MECÁNICO: {EnemigoActual.Nombre} bloquea el sector.", TipoAlerta.Advertencia);
            }
            else if (evento <= 92)
            {
                AudioFX.AlertaCritica();
                EnemigoActual = new EnemigoBase("Espectro del Vacío", 95, 21,
                    "  .oO(X)Oo.  \r\n / /|\\ /|\\ \\ \r\n~  | | | |  ~\r\n \\ \\|/ \\|/ / \r\n   / / \\ \\   ");
                Log($"[☠] ANOMALÍA HOSTIL: {EnemigoActual.Nombre} emerge de la grieta.", TipoAlerta.Peligro);
            }
            else
            {
                Log("⚡ ¡TORMENTA CUÁNTICA DETECTADA!", TipoAlerta.Peligro);
                RecibirDanoAnomalia(15, 20);
            }

            VerificarSituacionCritica();
            Notificar();
        }

        public void InvocarJefeFinal()
        {
            if (EnCombate || JefeDerrotado) return;
            if (Jugador.Nivel < 2 && Jugador.SectoresExplorados < 5)
            {
                Log("Requiere Nivel 2 o 5 sectores explorados para abrir la Grieta Omega.", TipoAlerta.Advertencia);
                return;
            }

            AudioFX.AlertaCritica();
            EnemigoActual = new EnemigoBase("ARQUITECTO DEL VACÍO [OMEGA]", 220, 28,
                "    / \\   / \\    \r\n   ( ◉ ) ( ◉ )   \r\n ___\\   ▼   /___ \r\n/ / | ╬╬╬╬╬ | \\ \\\r\n/_/ |_______| \\_\\", true);
            Log("☠ ALERTA NIVEL OMEGA: ¡EL ARQUITECTO DEL VACÍO HA DESPERTADO!", TipoAlerta.Peligro);
            Notificar();
        }

        public void EjecutarAccionCombate(int tipoAtaque)
        {
            if (!EnCombate || EnemigoActual == null) return;

            if (tipoAtaque == 0)
            {
                if (Jugador.Energia < 5) { Log("Sin energía para Bláster.", TipoAlerta.Peligro); return; }
                Jugador.Energia -= 5;
                AudioFX.DisparoBlaster();
                int dano = Jugador.AtaqueBase + _rng.Next(-2, 6);
                EnemigoActual.Salud = Math.Max(0, EnemigoActual.Salud - dano);
                Log($"Disparo de Bláster: -{dano} HP a {EnemigoActual.Nombre}.", TipoAlerta.Info);
            }
            else if (tipoAtaque == 1)
            {
                if (Jugador.Energia < 20) { Log("Requiere 20% Energía para Cañón de Plasma.", TipoAlerta.Peligro); return; }
                Jugador.Energia -= 20;
                AudioFX.DisparoPlasma();
                int dano = (Jugador.AtaqueBase * 2) + _rng.Next(2, 12);
                EnemigoActual.Salud = Math.Max(0, EnemigoActual.Salud - dano);
                Log($"¡DESCARGA DE PLASMA! -{dano} HP devastadores.", TipoAlerta.Exito);
            }
            else if (tipoAtaque == 2)
            {
                if (Jugador.Energia < 15) { Log("Energía insuficiente para maniobra evasiva.", TipoAlerta.Peligro); return; }
                Jugador.Energia -= 15;
                if (_rng.Next(1, 101) <= 65)
                {
                    Log($"Escape exitoso de {EnemigoActual.Nombre}.", TipoAlerta.Info);
                    EnemigoActual = null;
                    Notificar();
                    return;
                }
                Log("¡Ruta bloqueada! No lograste escapar.", TipoAlerta.Advertencia);
            }

            if (EnemigoActual.Salud <= 0)
            {
                AudioFX.Victoria();
                int xp = EnemigoActual.EsJefe ? 150 : _rng.Next(45, 70);
                Jugador.Experiencia += xp;
                Jugador.EnemigosDerrotados++;
                Log($"★ ¡VICTORIA! {EnemigoActual.Nombre} neutralizado (+{xp} XP).", TipoAlerta.Exito);

                if (EnemigoActual.EsJefe)
                {
                    JefeDerrotado = true;
                    Log("★★★ HAS PURGADO LA ANOMALÍA CENTRAL DEL NEXUS ★★★", TipoAlerta.Exito);
                }

                EnemigoActual = null;
                VerificarSubidaNivel();
                Notificar();
                return;
            }

            if (_rng.Next(1, 101) <= Jugador.Evasion)
            {
                Log($"¡EVASIÓN PERFECTA! Esquivaste el ataque de {EnemigoActual.Nombre}.", TipoAlerta.Exito);
            }
            else
            {
                AudioFX.DanoRecibido();
                int danoEnemigo = EnemigoActual.AtaqueBase + _rng.Next(-2, 5);
                if (Jugador.EscudoActivo)
                {
                    danoEnemigo /= 2;
                    Log($"Escudo deflector absorbe impacto: -{danoEnemigo} HP.", TipoAlerta.Info);
                }
                else
                {
                    Log($"{EnemigoActual.Nombre} te golpea por -{danoEnemigo} HP.", TipoAlerta.Peligro);
                }
                Jugador.Salud = Math.Max(0, Jugador.Salud - danoEnemigo);
            }

            Notificar();
        }

        public void Descansar()
        {
            if (EnCombate) return;
            int ganancia = Jugador.ModoSobrecarga ? 45 : 28;
            Jugador.Energia += ganancia;
            Jugador.Salud = Math.Min(Jugador.SaludMax, Jugador.Salud + 15);
            Jugador.Estabilidad += 10;
            AudioFX.Seleccionar();
            Log($"Estasis completada: +{ganancia}% Energía, +15 HP, +10% Estabilidad.", TipoAlerta.Exito);
            Notificar();
        }

        public void UsarItem(int indice)
        {
            if (indice < 0 || indice >= Jugador.Inventario.Count) return;
            var item = Jugador.Inventario[indice];

            switch (item.Tipo)
            {
                case TipoItem.Energia: Jugador.Energia += item.Valor; break;
                case TipoItem.Estabilidad: Jugador.Estabilidad += item.Valor; break;
                case TipoItem.Salud: Jugador.Salud = Math.Min(Jugador.SaludMax, Jugador.Salud + item.Valor); break;
                case TipoItem.Arma: Jugador.AtaqueBase += item.Valor; break;
            }

            Jugador.Inventario.RemoveAt(indice);
            AudioFX.Seleccionar();
            Log($"Equipado/Usado: {item.Nombre}.", TipoAlerta.Exito);
            Notificar();
        }

        public void AlternarEscudo()
        {
            if (!Jugador.EscudoActivo && Jugador.Energia < 5)
            {
                Log("Energía insuficiente para activar escudo.", TipoAlerta.Peligro);
                return;
            }
            if (!Jugador.EscudoActivo) Jugador.Energia -= 5;
            Jugador.EscudoActivo = !Jugador.EscudoActivo;
            AudioFX.Seleccionar();
            Log($"Escudo Deflector {(Jugador.EscudoActivo ? "ACTIVADO" : "DESACTIVADO")}.", TipoAlerta.Info);
            Notificar();
        }

        public void AlternarSobrecarga()
        {
            Jugador.ModoSobrecarga = !Jugador.ModoSobrecarga;
            AudioFX.Seleccionar();
            Log($"Modo Sobrecarga {(Jugador.ModoSobrecarga ? "ACTIVADO" : "DESACTIVADA")}.", TipoAlerta.Advertencia);
            Notificar();
        }

        public void RescatarExplorador()
        {
            if (ExploradorRescatado)
            {
                Log("Vanguard-01 ya se encuentra a salvo en la estación.", TipoAlerta.Info);
                return;
            }
            if (Jugador.Energia <= 40)
            {
                Log("Requiere >40% de energía para establecer puente de rescate.", TipoAlerta.Peligro);
                return;
            }

            Jugador.Energia -= 30;
            ExploradorRescatado = true;
            Jugador.Experiencia += 75;
            Jugador.Inventario.Add(new Item("Rifle Cuántico Vanguard", TipoItem.Arma, 12, RarezaItem.Epico, "Arma legendaria (+12 ATK)."));
            AudioFX.Victoria();
            Log("¡RESCATE COMPLETADO! +75 XP y Rifle Cuántico obtenido.", TipoAlerta.Exito);
            VerificarSubidaNivel();
            Notificar();
        }

        private void RecibirDanoAnomalia(int danoE, int danoEst)
        {
            AudioFX.DanoRecibido();
            if (Jugador.EscudoActivo)
            {
                Jugador.Energia -= danoE;
                Log($"Escudo absorbió anomalía (-{danoE}% Energía).", TipoAlerta.Info);
            }
            else
            {
                Jugador.Energia -= (danoE + 10);
                Jugador.Estabilidad -= danoEst;
                Jugador.Salud = Math.Max(0, Jugador.Salud - 15);
                Log($"¡IMPACTO DE ANOMALÍA! (-15 HP | -{danoE + 10}% E | -{danoEst}% Est).", TipoAlerta.Peligro);
            }
        }

        private void VerificarSituacionCritica()
        {
            if (Jugador.Estabilidad <= 20)
            {
                Jugador.Energia -= 5;
                Log("ALERTA NEURONAL: Drenaje por baja estabilidad (-5% Energía).", TipoAlerta.Peligro);
            }
        }

        private void VerificarSubidaNivel()
        {
            if (Jugador.SubirNivelSiCorresponde())
            {
                AudioFX.Victoria();
                Log($"★ ¡ASCENSO DE RANGO! Ahora eres Nivel {Jugador.Nivel} (Salud restaurada al 100%).", TipoAlerta.Exito);
            }
        }

        private void Log(string msg, TipoAlerta tipo) => OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {msg}", tipo);
        private void Notificar() => OnEstadoActualizado?.Invoke();
    }
}