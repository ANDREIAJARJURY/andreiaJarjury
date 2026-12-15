using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

        public void ConfigurarEstadisticasGuardadas(int salud, int saludMax, int ataqueBase)
        {
            SaludMax = Math.Max(1, saludMax);
            Salud = Math.Max(0, Math.Min(SaludMax, salud));
            AtaqueBase = Math.Max(0, ataqueBase);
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
            Edad = Math.Max(15, Math.Min(99, edad));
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

        public void AplicarEstadoCargado(int nivel, int experiencia, int evasion, int salud, int saludMax, int ataqueBase, bool escudoActivo, bool modoSobrecarga, int sectoresExplorados, int enemigosDerrotados)
        {
            Nivel = Math.Max(1, nivel);
            Experiencia = Math.Max(0, experiencia);
            Evasion = Math.Max(0, Math.Min(100, evasion));
            ConfigurarEstadisticasGuardadas(salud, saludMax, ataqueBase);
            EscudoActivo = escudoActivo;
            ModoSobrecarga = modoSobrecarga;
            SectoresExplorados = Math.Max(0, sectoresExplorados);
            EnemigosDerrotados = Math.Max(0, enemigosDerrotados);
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

        public void RestaurarDesdePersistencia(
            string nombre,
            int edad,
            ClaseTactica clase,
            int evasion,
            int ataqueBase,
            int indiceMapa,
            int posX,
            int posY,
            int sectoresExplorados,
            int enemigosDerrotados,
            bool exploradorRescatado,
            bool jefeDerrotado,
            int salud,
            int saludMax,
            int energia,
            int estabilidad,
            int nivel,
            int experiencia,
            bool escudoActivo,
            bool modoSobrecarga,
            List<Item> inventario)
        {
            int indiceValido = Math.Max(0, Math.Min(_mapasBase.Length - 1, indiceMapa));
            string realidad = Realidades[indiceValido];

            var cadeteCargado = new Cadete(nombre, edad, clase, realidad, energia, estabilidad);
            cadeteCargado.AplicarEstadoCargado(
                nivel,
                experiencia,
                evasion,
                salud,
                saludMax,
                ataqueBase,
                escudoActivo,
                modoSobrecarga,
                sectoresExplorados,
                enemigosDerrotados);

            foreach (var item in inventario)
            {
                cadeteCargado.Inventario.Add(item);
            }

            Jugador = cadeteCargado;
            EnemigoActual = null;
            ExploradorRescatado = exploradorRescatado;
            JefeDerrotado = jefeDerrotado;

            IndiceMapaActual = indiceValido;
            MapaActivo = (char[,])_mapasBase[indiceValido].Clone();
            int maxY = MapaActivo.GetLength(0) - 1;
            int maxX = MapaActivo.GetLength(1) - 1;
            int destinoX = Math.Max(0, Math.Min(maxX, posX));
            int destinoY = Math.Max(0, Math.Min(maxY, posY));
            if (MapaActivo[destinoY, destinoX] == '▓')
            {
                CargarMapa(indiceValido);
            }
            else
            {
                PosX = destinoX;
                PosY = destinoY;
            }

            AudioFX.Seleccionar();
            Log($"Partida cargada desde SQL Server: {Jugador.Nombre} en {Jugador.RealidadAsignada}.", TipoAlerta.Exito);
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

        public void RegistrarBitacora(string msg, TipoAlerta tipo) => Log(msg, tipo);

        private void Log(string msg, TipoAlerta tipo) => OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {msg}", tipo);
        private void Notificar() => OnEstadoActualizado?.Invoke();
    }

    public class RepositorioPartidaSql
    {
        public static string CadenaConexionPorDefecto =>
            "Server=localhost\\SQLEXPRESS;Database=SimuladorNexusDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string _connectionString;

        public RepositorioPartidaSql(string connectionString = null)
        {
            _connectionString = string.IsNullOrWhiteSpace(connectionString)
                ? CadenaConexionPorDefecto
                : connectionString.Trim();
        }

        public int GuardarPartida(MotorNexus motor)
        {
            if (motor == null || motor.Jugador == null)
                throw new ArgumentNullException(nameof(motor));

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int idSector = ObtenerOInsertarSector(conn, tx, motor.IndiceMapaActual, motor.Realidades);
                        int idCadete = InsertarCadete(conn, tx, motor.Jugador);
                        int idPartida = InsertarPartida(conn, tx, idCadete, idSector, motor);
                        InsertarEstadoVital(conn, tx, idPartida, motor.Jugador);
                        InsertarInventario(conn, tx, idPartida, motor.Jugador.Inventario);

                        tx.Commit();
                        return idPartida;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool CargarUltimaPartida(MotorNexus motor)
        {
            if (motor == null)
                throw new ArgumentNullException(nameof(motor));

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                int idPartida = 0;
                int idCadete = 0;
                int indiceMapa = 0;
                int posX = 1;
                int posY = 1;
                int sectoresExplorados = 0;
                int enemigosDerrotados = 0;
                bool exploradorRescatado = false;
                bool jefeDerrotado = false;

                const string sqlPartida = @"
                    SELECT TOP (1)
                        p.IdPartida,
                        p.IdCadete,
                        p.PosX,
                        p.PosY,
                        p.SectoresExplorados,
                        p.EnemigosDerrotados,
                        p.ExploradorRescatado,
                        p.JefeDerrotado,
                        s.IndiceMapa
                    FROM dbo.PARTIDAS p
                    INNER JOIN dbo.SECTORES_REALIDAD s ON p.IdSector = s.IdSector
                    ORDER BY p.IdPartida DESC;";

                using (var cmd = new SqlCommand(sqlPartida, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return false;

                    idPartida = reader.GetInt32(reader.GetOrdinal("IdPartida"));
                    idCadete = reader.GetInt32(reader.GetOrdinal("IdCadete"));
                    posX = reader.GetInt32(reader.GetOrdinal("PosX"));
                    posY = reader.GetInt32(reader.GetOrdinal("PosY"));
                    sectoresExplorados = reader.GetInt32(reader.GetOrdinal("SectoresExplorados"));
                    enemigosDerrotados = reader.GetInt32(reader.GetOrdinal("EnemigosDerrotados"));
                    exploradorRescatado = reader.GetBoolean(reader.GetOrdinal("ExploradorRescatado"));
                    jefeDerrotado = reader.GetBoolean(reader.GetOrdinal("JefeDerrotado"));
                    indiceMapa = reader.GetInt32(reader.GetOrdinal("IndiceMapa"));
                }

                string nombre = "Shadow-07";
                int edad = 22;
                ClaseTactica clase = ClaseTactica.Vanguardia;
                int evasion = 10;
                int ataqueBase = 20;

                const string sqlCadete = @"
                    SELECT Nombre, Edad, ClaseTactica, Evasion, AtaqueBase
                    FROM dbo.CADETES
                    WHERE IdCadete = @IdCadete;";

                using (var cmd = new SqlCommand(sqlCadete, conn))
                {
                    cmd.Parameters.Add("@IdCadete", SqlDbType.Int).Value = idCadete;
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nombre = reader.GetString(reader.GetOrdinal("Nombre"));
                            edad = reader.GetInt32(reader.GetOrdinal("Edad"));
                            string claseTexto = reader.GetString(reader.GetOrdinal("ClaseTactica"));
                            if (!Enum.TryParse(claseTexto, true, out clase))
                            {
                                clase = ClaseTactica.Vanguardia;
                            }
                            evasion = reader.GetInt32(reader.GetOrdinal("Evasion"));
                            ataqueBase = reader.GetInt32(reader.GetOrdinal("AtaqueBase"));
                        }
                    }
                }

                int salud = 100;
                int saludMax = 100;
                int energia = 100;
                int estabilidad = 100;
                int nivel = 1;
                int experiencia = 0;
                bool escudoActivo = false;
                bool modoSobrecarga = false;

                const string sqlEstado = @"
                    SELECT Salud, SaludMax, Energia, Estabilidad, Nivel, Experiencia, EscudoActivo, ModoSobrecarga
                    FROM dbo.ESTADO_VITAL
                    WHERE IdPartida = @IdPartida;";

                using (var cmd = new SqlCommand(sqlEstado, conn))
                {
                    cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            salud = reader.GetInt32(reader.GetOrdinal("Salud"));
                            saludMax = reader.GetInt32(reader.GetOrdinal("SaludMax"));
                            energia = reader.GetInt32(reader.GetOrdinal("Energia"));
                            estabilidad = reader.GetInt32(reader.GetOrdinal("Estabilidad"));
                            nivel = reader.GetInt32(reader.GetOrdinal("Nivel"));
                            experiencia = reader.GetInt32(reader.GetOrdinal("Experiencia"));
                            escudoActivo = reader.GetBoolean(reader.GetOrdinal("EscudoActivo"));
                            modoSobrecarga = reader.GetBoolean(reader.GetOrdinal("ModoSobrecarga"));
                        }
                    }
                }

                var itemsCargados = new List<Item>();
                const string sqlInventario = @"
                    SELECT NombreItem, TipoItem, RarezaItem, Valor, Descripcion
                    FROM dbo.INVENTARIO_PARTIDA
                    WHERE IdPartida = @IdPartida
                    ORDER BY IdItemPartida ASC;";

                using (var cmd = new SqlCommand(sqlInventario, conn))
                {
                    cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nombreItem = reader.GetString(reader.GetOrdinal("NombreItem"));
                            string tipoTexto = reader.GetString(reader.GetOrdinal("TipoItem"));
                            string rarezaTexto = reader.GetString(reader.GetOrdinal("RarezaItem"));
                            int valor = reader.GetInt32(reader.GetOrdinal("Valor"));
                            string descripcion = reader.GetString(reader.GetOrdinal("Descripcion"));

                            if (!Enum.TryParse(tipoTexto, true, out TipoItem tipoItem))
                                tipoItem = TipoItem.Energia;
                            if (!Enum.TryParse(rarezaTexto, true, out RarezaItem rarezaItem))
                                rarezaItem = RarezaItem.Comun;

                            itemsCargados.Add(new Item(nombreItem, tipoItem, valor, rarezaItem, descripcion));
                        }
                    }
                }

                motor.RestaurarDesdePersistencia(
                    nombre,
                    edad,
                    clase,
                    evasion,
                    ataqueBase,
                    indiceMapa,
                    posX,
                    posY,
                    sectoresExplorados,
                    enemigosDerrotados,
                    exploradorRescatado,
                    jefeDerrotado,
                    salud,
                    saludMax,
                    energia,
                    estabilidad,
                    nivel,
                    experiencia,
                    escudoActivo,
                    modoSobrecarga,
                    itemsCargados);

                return true;
            }
        }

        // Actualiza la partida más reciente sin crear una nueva.
        public bool ActualizarUltimaPartida(MotorNexus motor)
        {
            if (motor == null || motor.Jugador == null)
                throw new ArgumentNullException(nameof(motor));

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int idPartida;
                        int idCadete;
                        const string sqlBuscar = @"
                            SELECT TOP (1) IdPartida, IdCadete
                            FROM dbo.PARTIDAS
                            ORDER BY IdPartida DESC;";
                        using (var cmd = new SqlCommand(sqlBuscar, conn, tx))
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                reader.Close();
                                tx.Rollback();
                                return false;
                            }
                            idPartida = reader.GetInt32(0);
                            idCadete = reader.GetInt32(1);
                        }

                        int idSector = ObtenerOInsertarSector(conn, tx, motor.IndiceMapaActual, motor.Realidades);

                        const string sqlCadete = @"
                            UPDATE dbo.CADETES
                            SET Nombre=@Nombre, Edad=@Edad, ClaseTactica=@ClaseTactica,
                                Evasion=@Evasion, AtaqueBase=@AtaqueBase
                            WHERE IdCadete=@IdCadete;";
                        using (var cmd = new SqlCommand(sqlCadete, conn, tx))
                        {
                            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = motor.Jugador.Nombre;
                            cmd.Parameters.Add("@Edad", SqlDbType.Int).Value = motor.Jugador.Edad;
                            cmd.Parameters.Add("@ClaseTactica", SqlDbType.NVarChar, 30).Value = motor.Jugador.Clase.ToString();
                            cmd.Parameters.Add("@Evasion", SqlDbType.Int).Value = motor.Jugador.Evasion;
                            cmd.Parameters.Add("@AtaqueBase", SqlDbType.Int).Value = motor.Jugador.AtaqueBase;
                            cmd.Parameters.Add("@IdCadete", SqlDbType.Int).Value = idCadete;
                            cmd.ExecuteNonQuery();
                        }

                        const string sqlPartida = @"
                            UPDATE dbo.PARTIDAS
                            SET IdSector=@IdSector, PosX=@PosX, PosY=@PosY,
                                SectoresExplorados=@SectoresExplorados,
                                EnemigosDerrotados=@EnemigosDerrotados,
                                ExploradorRescatado=@ExploradorRescatado,
                                JefeDerrotado=@JefeDerrotado
                            WHERE IdPartida=@IdPartida;";
                        using (var cmd = new SqlCommand(sqlPartida, conn, tx))
                        {
                            cmd.Parameters.Add("@IdSector", SqlDbType.Int).Value = idSector;
                            cmd.Parameters.Add("@PosX", SqlDbType.Int).Value = Math.Max(0, motor.PosX);
                            cmd.Parameters.Add("@PosY", SqlDbType.Int).Value = Math.Max(0, motor.PosY);
                            cmd.Parameters.Add("@SectoresExplorados", SqlDbType.Int).Value = Math.Max(0, motor.Jugador.SectoresExplorados);
                            cmd.Parameters.Add("@EnemigosDerrotados", SqlDbType.Int).Value = Math.Max(0, motor.Jugador.EnemigosDerrotados);
                            cmd.Parameters.Add("@ExploradorRescatado", SqlDbType.Bit).Value = motor.ExploradorRescatado;
                            cmd.Parameters.Add("@JefeDerrotado", SqlDbType.Bit).Value = motor.JefeDerrotado;
                            cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                            cmd.ExecuteNonQuery();
                        }

                        const string sqlVital = @"
                            UPDATE dbo.ESTADO_VITAL
                            SET Salud=@Salud, SaludMax=@SaludMax, Energia=@Energia,
                                Estabilidad=@Estabilidad, Nivel=@Nivel, Experiencia=@Experiencia,
                                EscudoActivo=@EscudoActivo, ModoSobrecarga=@ModoSobrecarga
                            WHERE IdPartida=@IdPartida;";
                        using (var cmd = new SqlCommand(sqlVital, conn, tx))
                        {
                            cmd.Parameters.Add("@Salud", SqlDbType.Int).Value = Math.Max(0, motor.Jugador.Salud);
                            cmd.Parameters.Add("@SaludMax", SqlDbType.Int).Value = Math.Max(1, motor.Jugador.SaludMax);
                            cmd.Parameters.Add("@Energia", SqlDbType.Int).Value = motor.Jugador.Energia;
                            cmd.Parameters.Add("@Estabilidad", SqlDbType.Int).Value = motor.Jugador.Estabilidad;
                            cmd.Parameters.Add("@Nivel", SqlDbType.Int).Value = Math.Max(1, motor.Jugador.Nivel);
                            cmd.Parameters.Add("@Experiencia", SqlDbType.Int).Value = Math.Max(0, motor.Jugador.Experiencia);
                            cmd.Parameters.Add("@EscudoActivo", SqlDbType.Bit).Value = motor.Jugador.EscudoActivo;
                            cmd.Parameters.Add("@ModoSobrecarga", SqlDbType.Bit).Value = motor.Jugador.ModoSobrecarga;
                            cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("No se encontró el estado vital de la partida.");
                        }

                        using (var cmd = new SqlCommand("DELETE FROM dbo.INVENTARIO_PARTIDA WHERE IdPartida=@IdPartida;", conn, tx))
                        {
                            cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                            cmd.ExecuteNonQuery();
                        }
                        InsertarInventario(conn, tx, idPartida, motor.Jugador.Inventario);

                        tx.Commit();
                        return true;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // Elimina la partida más reciente y sus registros dependientes.
        public bool EliminarUltimaPartida()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int idPartida;
                        int idCadete;
                        const string sqlBuscar = @"
                            SELECT TOP (1) IdPartida, IdCadete
                            FROM dbo.PARTIDAS
                            ORDER BY IdPartida DESC;";
                        using (var cmd = new SqlCommand(sqlBuscar, conn, tx))
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                reader.Close();
                                tx.Rollback();
                                return false;
                            }
                            idPartida = reader.GetInt32(0);
                            idCadete = reader.GetInt32(1);
                        }

                        using (var cmd = new SqlCommand("DELETE FROM dbo.INVENTARIO_PARTIDA WHERE IdPartida=@IdPartida;", conn, tx))
                        {
                            cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand("DELETE FROM dbo.ESTADO_VITAL WHERE IdPartida=@IdPartida;", conn, tx))
                        {
                            cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand("DELETE FROM dbo.PARTIDAS WHERE IdPartida=@IdPartida;", conn, tx))
                        {
                            cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand(@"
                            DELETE FROM dbo.CADETES
                            WHERE IdCadete=@IdCadete
                              AND NOT EXISTS (SELECT 1 FROM dbo.PARTIDAS WHERE IdCadete=@IdCadete);", conn, tx))
                        {
                            cmd.Parameters.Add("@IdCadete", SqlDbType.Int).Value = idCadete;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return true;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private static int ObtenerOInsertarSector(SqlConnection conn, SqlTransaction tx, int indiceMapa, string[] realidades)
        {
            int idx = Math.Max(0, Math.Min(realidades.Length - 1, indiceMapa));
            string nombreSector = realidades[idx];
            string codigoSector = nombreSector.Split(new[] { " //" }, StringSplitOptions.None)[0].Trim();

            const string sqlBuscar = "SELECT IdSector FROM dbo.SECTORES_REALIDAD WHERE CodigoSector = @CodigoSector;";
            using (var cmdBuscar = new SqlCommand(sqlBuscar, conn, tx))
            {
                cmdBuscar.Parameters.Add("@CodigoSector", SqlDbType.NVarChar, 20).Value = codigoSector;
                object existente = cmdBuscar.ExecuteScalar();
                if (existente != null && existente != DBNull.Value)
                {
                    return Convert.ToInt32(existente);
                }
            }

            const string sqlInsertar = @"
                INSERT INTO dbo.SECTORES_REALIDAD (CodigoSector, NombreSector, IndiceMapa)
                VALUES (@CodigoSector, @NombreSector, @IndiceMapa);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var cmdInsert = new SqlCommand(sqlInsertar, conn, tx))
            {
                cmdInsert.Parameters.Add("@CodigoSector", SqlDbType.NVarChar, 20).Value = codigoSector;
                cmdInsert.Parameters.Add("@NombreSector", SqlDbType.NVarChar, 100).Value = nombreSector;
                cmdInsert.Parameters.Add("@IndiceMapa", SqlDbType.Int).Value = idx;
                return Convert.ToInt32(cmdInsert.ExecuteScalar());
            }
        }

        private static int InsertarCadete(SqlConnection conn, SqlTransaction tx, Cadete jugador)
        {
            const string sql = @"
                INSERT INTO dbo.CADETES (Nombre, Edad, ClaseTactica, Evasion, AtaqueBase)
                VALUES (@Nombre, @Edad, @ClaseTactica, @Evasion, @AtaqueBase);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = jugador.Nombre;
                cmd.Parameters.Add("@Edad", SqlDbType.Int).Value = jugador.Edad;
                cmd.Parameters.Add("@ClaseTactica", SqlDbType.NVarChar, 30).Value = jugador.Clase.ToString();
                cmd.Parameters.Add("@Evasion", SqlDbType.Int).Value = jugador.Evasion;
                cmd.Parameters.Add("@AtaqueBase", SqlDbType.Int).Value = jugador.AtaqueBase;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static int InsertarPartida(SqlConnection conn, SqlTransaction tx, int idCadete, int idSector, MotorNexus motor)
        {
            const string sql = @"
                INSERT INTO dbo.PARTIDAS (
                    IdCadete, IdSector, PosX, PosY, SectoresExplorados,
                    EnemigosDerrotados, ExploradorRescatado, JefeDerrotado
                )
                VALUES (
                    @IdCadete, @IdSector, @PosX, @PosY, @SectoresExplorados,
                    @EnemigosDerrotados, @ExploradorRescatado, @JefeDerrotado
                );
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@IdCadete", SqlDbType.Int).Value = idCadete;
                cmd.Parameters.Add("@IdSector", SqlDbType.Int).Value = idSector;
                cmd.Parameters.Add("@PosX", SqlDbType.Int).Value = Math.Max(0, motor.PosX);
                cmd.Parameters.Add("@PosY", SqlDbType.Int).Value = Math.Max(0, motor.PosY);
                cmd.Parameters.Add("@SectoresExplorados", SqlDbType.Int).Value = Math.Max(0, motor.Jugador.SectoresExplorados);
                cmd.Parameters.Add("@EnemigosDerrotados", SqlDbType.Int).Value = Math.Max(0, motor.Jugador.EnemigosDerrotados);
                cmd.Parameters.Add("@ExploradorRescatado", SqlDbType.Bit).Value = motor.ExploradorRescatado;
                cmd.Parameters.Add("@JefeDerrotado", SqlDbType.Bit).Value = motor.JefeDerrotado;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static void InsertarEstadoVital(SqlConnection conn, SqlTransaction tx, int idPartida, Cadete jugador)
        {
            const string sql = @"
                INSERT INTO dbo.ESTADO_VITAL (
                    IdPartida, Salud, SaludMax, Energia, Estabilidad,
                    Nivel, Experiencia, EscudoActivo, ModoSobrecarga
                )
                VALUES (
                    @IdPartida, @Salud, @SaludMax, @Energia, @Estabilidad,
                    @Nivel, @Experiencia, @EscudoActivo, @ModoSobrecarga
                );";

            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                cmd.Parameters.Add("@Salud", SqlDbType.Int).Value = Math.Max(0, jugador.Salud);
                cmd.Parameters.Add("@SaludMax", SqlDbType.Int).Value = Math.Max(1, jugador.SaludMax);
                cmd.Parameters.Add("@Energia", SqlDbType.Int).Value = jugador.Energia;
                cmd.Parameters.Add("@Estabilidad", SqlDbType.Int).Value = jugador.Estabilidad;
                cmd.Parameters.Add("@Nivel", SqlDbType.Int).Value = Math.Max(1, jugador.Nivel);
                cmd.Parameters.Add("@Experiencia", SqlDbType.Int).Value = Math.Max(0, jugador.Experiencia);
                cmd.Parameters.Add("@EscudoActivo", SqlDbType.Bit).Value = jugador.EscudoActivo;
                cmd.Parameters.Add("@ModoSobrecarga", SqlDbType.Bit).Value = jugador.ModoSobrecarga;
                cmd.ExecuteNonQuery();
            }
        }

        private static void InsertarInventario(SqlConnection conn, SqlTransaction tx, int idPartida, IEnumerable<Item> inventario)
        {
            const string sql = @"
                INSERT INTO dbo.INVENTARIO_PARTIDA (
                    IdPartida, NombreItem, TipoItem, RarezaItem, Valor, Descripcion
                )
                VALUES (
                    @IdPartida, @NombreItem, @TipoItem, @RarezaItem, @Valor, @Descripcion
                );";

            foreach (var item in inventario)
            {
                using (var cmd = new SqlCommand(sql, conn, tx))
                {
                    cmd.Parameters.Add("@IdPartida", SqlDbType.Int).Value = idPartida;
                    cmd.Parameters.Add("@NombreItem", SqlDbType.NVarChar, 80).Value = item.Nombre;
                    cmd.Parameters.Add("@TipoItem", SqlDbType.NVarChar, 25).Value = item.Tipo.ToString();
                    cmd.Parameters.Add("@RarezaItem", SqlDbType.NVarChar, 20).Value = item.Rareza.ToString();
                    cmd.Parameters.Add("@Valor", SqlDbType.Int).Value = item.Valor;
                    cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 200).Value = item.Descripcion;
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}