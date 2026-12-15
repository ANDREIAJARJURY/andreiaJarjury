using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SimuladorNexusWinForms
{
    public partial class Form1 : Form
    {
        private readonly MotorNexus _motor = new MotorNexus();
        private readonly RepositorioPartidaSql _repositorio = new RepositorioPartidaSql();

        private Label lblTituloCadete;
        private Label lblStatsSecundarios;
        private ProgressBar pbSalud;
        private ProgressBar pbEnergia;
        private ProgressBar pbEstabilidad;
        private Label lblSaludVal, lblEnergiaVal, lblEstabilidadVal;

        private Button btnExplorar, btnDescansar, btnEscudo, btnSobrecarga;
        private Button btnRescate, btnJefe, btnAudio, btnNuevaPartida;
        private Button btnGuardarPartida, btnCargarPartida;
        private Button btnActualizarPartida, btnEliminarPartida;

        private GroupBox grpCombate;
        private Label lblEnemigoNombre, lblEnemigoAscii;
        private ProgressBar pbEnemigoSalud;
        private Button btnBlaster, btnPlasma, btnHuir;

        private ListBox lstInventario;
        private Button btnUsarItem;
        private RichTextBox rtbBitacora;
        private Panel pnlMapa;
        private ComboBox cmbSectorMapa;

        private bool _mostrandoColapso = false;

        private readonly Color ColorFondo = Color.FromArgb(14, 18, 26);
        private readonly Color ColorPanel = Color.FromArgb(24, 30, 44);
        private readonly Color ColorCyan = Color.FromArgb(0, 229, 255);
        private readonly Color ColorVerde = Color.FromArgb(0, 230, 118);
        private readonly Color ColorRojo = Color.FromArgb(255, 61, 87);
        private readonly Color ColorAmarillo = Color.FromArgb(255, 214, 0);

        public Form1()
        {
            ConfigurarVentana();
            ConstruirInterfaz();

            _motor.OnLog += AgregarLog;
            _motor.OnEstadoActualizado += ActualizarInterfaz;

            Shown += (s, e) => MostrarDialogoInicio();
        }

        private void ConfigurarVentana()
        {
            Text = "NEXUS v4.0 // Quantum Tactical Command";
            Size = new Size(1180, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ColorFondo;
            ForeColor = Color.White;
            Font = new Font("Consolas", 10F, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            KeyPreview = true;
            KeyDown += Form1_KeyDown;
        }

        private void ConstruirInterfaz()
        {
            Panel pnlHud = CrearPanel(15, 15, 1135, 135);
            lblTituloCadete = new Label
            {
                Location = new Point(15, 12),
                Size = new Size(575, 26),
                Font = new Font("Consolas", 13F, FontStyle.Bold),
                ForeColor = ColorCyan
            };
            lblStatsSecundarios = new Label
            {
                Location = new Point(15, 42),
                Size = new Size(570, 22),
                ForeColor = Color.LightGray
            };

            btnGuardarPartida = CrearBoton("GUARDAR", 600, 15, 105, 35, Color.FromArgb(25, 95, 130));
            btnGuardarPartida.Click += (s, e) => GuardarPartidaEnSql();

            btnCargarPartida = CrearBoton("CARGAR", 713, 15, 105, 35, Color.FromArgb(55, 75, 125));
            btnCargarPartida.Click += (s, e) => CargarPartidaDesdeSql();

            btnAudio = CrearBoton("AUDIO: ON", 826, 15, 125, 35, Color.FromArgb(45, 55, 75));
            btnAudio.Click += (s, e) =>
            {
                AudioFX.Silenciado = !AudioFX.Silenciado;
                btnAudio.Text = AudioFX.Silenciado ? "AUDIO: OFF" : "AUDIO: ON";
            };

            btnNuevaPartida = CrearBoton("NUEVA SESIÓN", 959, 15, 156, 35, Color.FromArgb(45, 55, 75));
            btnNuevaPartida.Click += (s, e) => MostrarDialogoInicio();

            btnActualizarPartida = CrearBoton("ACTUALIZAR", 600, 55, 105, 25, Color.FromArgb(30, 110, 75));
            btnActualizarPartida.Font = new Font("Consolas", 8F, FontStyle.Bold);
            btnActualizarPartida.Click += (s, e) => ActualizarPartidaEnSql();

            btnEliminarPartida = CrearBoton("ELIMINAR", 713, 55, 105, 25, Color.FromArgb(130, 35, 45));
            btnEliminarPartida.Font = new Font("Consolas", 8F, FontStyle.Bold);
            btnEliminarPartida.Click += (s, e) => EliminarPartidaDeSql();

            CrearBarraEstado(pnlHud, "SALUD", 15, 80, out pbSalud, out lblSaludVal);
            CrearBarraEstado(pnlHud, "ENERGÍA", 390, 80, out pbEnergia, out lblEnergiaVal);
            CrearBarraEstado(pnlHud, "ESTABILIDAD", 765, 80, out pbEstabilidad, out lblEstabilidadVal);

            pnlHud.Controls.AddRange(new Control[]
            {
                lblTituloCadete, lblStatsSecundarios,
                btnGuardarPartida, btnCargarPartida, btnAudio, btnNuevaPartida,
                btnActualizarPartida, btnEliminarPartida
            });
            Controls.Add(pnlHud);

            Panel pnlComandos = CrearPanel(15, 165, 360, 520);
            Label lblCmd = new Label { Text = "══ CONSOLA DE COMANDO ══", Location = new Point(15, 12), Size = new Size(330, 22), ForeColor = ColorCyan, Font = new Font("Consolas", 10.5F, FontStyle.Bold) };

            btnExplorar = CrearBoton("🛰 EXPLORAR SECTOR", 15, 45, 330, 38, Color.FromArgb(0, 105, 120));
            btnExplorar.Click += (s, e) => _motor.ExplorarSector();

            btnDescansar = CrearBoton("🔋 CICLO DE ESTASIS (DESCANSAR)", 15, 90, 330, 38, Color.FromArgb(30, 90, 60));
            btnDescansar.Click += (s, e) => _motor.Descansar();

            btnEscudo = CrearBoton("🛡 ESCUDO DEFLECTOR: OFF", 15, 135, 160, 38, Color.FromArgb(45, 55, 75));
            btnEscudo.Click += (s, e) => _motor.AlternarEscudo();

            btnSobrecarga = CrearBoton("⚡ SOBRECARGA: OFF", 185, 135, 160, 38, Color.FromArgb(45, 55, 75));
            btnSobrecarga.Click += (s, e) => _motor.AlternarSobrecarga();

            btnRescate = CrearBoton("🆘 RESCATE: VANGUARD-01", 15, 180, 330, 35, Color.FromArgb(110, 85, 20));
            btnRescate.Click += (s, e) => _motor.RescatarExplorador();

            btnJefe = CrearBoton("☠ ANOMALÍA OMEGA (BLOQUEADO)", 15, 222, 330, 40, Color.FromArgb(90, 25, 35));
            btnJefe.Click += (s, e) => _motor.InvocarJefeFinal();

            grpCombate = new GroupBox
            {
                Text = " ZONA DE COMBATE ",
                Location = new Point(15, 272),
                Size = new Size(330, 232),
                ForeColor = ColorRojo,
                Visible = false
            };

            lblEnemigoNombre = new Label { Location = new Point(10, 22), Size = new Size(310, 20), Font = new Font("Consolas", 9.5F, FontStyle.Bold), ForeColor = ColorAmarillo };
            pbEnemigoSalud = new ProgressBar { Location = new Point(10, 45), Size = new Size(310, 16) };
            lblEnemigoAscii = new Label { Location = new Point(10, 66), Size = new Size(310, 82), Font = new Font("Consolas", 8.5F), TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.Magenta };

            btnBlaster = CrearBoton("BLÁSTER (-5% E)", 10, 155, 150, 32, Color.FromArgb(140, 40, 40));
            btnBlaster.Click += (s, e) => _motor.EjecutarAccionCombate(0);

            btnPlasma = CrearBoton("PLASMA (-20% E)", 170, 155, 150, 32, Color.FromArgb(130, 30, 130));
            btnPlasma.Click += (s, e) => _motor.EjecutarAccionCombate(1);

            btnHuir = CrearBoton("MANIOBRA EVASIVA / HUIR (-15% E)", 10, 192, 310, 30, Color.FromArgb(60, 60, 75));
            btnHuir.Click += (s, e) => _motor.EjecutarAccionCombate(2);

            grpCombate.Controls.AddRange(new Control[] { lblEnemigoNombre, pbEnemigoSalud, lblEnemigoAscii, btnBlaster, btnPlasma, btnHuir });
            pnlComandos.Controls.AddRange(new Control[] { lblCmd, btnExplorar, btnDescansar, btnEscudo, btnSobrecarga, btnRescate, btnJefe, grpCombate });
            Controls.Add(pnlComandos);

            Panel pnlCentro = CrearPanel(390, 165, 430, 520);
            Label lblMapa = new Label { Text = "══ SATÉLITE CARTOGRÁFICO (W/A/S/D) ══", Location = new Point(15, 12), Size = new Size(400, 22), ForeColor = ColorCyan, Font = new Font("Consolas", 10.5F, FontStyle.Bold) };

            cmbSectorMapa = new ComboBox
            {
                Location = new Point(15, 40),
                Size = new Size(400, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ColorPanel,
                ForeColor = Color.White
            };
            cmbSectorMapa.Items.AddRange(_motor.Realidades);
            cmbSectorMapa.SelectedIndex = 0;
            cmbSectorMapa.SelectedIndexChanged += (s, e) =>
            {
                if (cmbSectorMapa.SelectedIndex >= 0 && cmbSectorMapa.SelectedIndex != _motor.IndiceMapaActual)
                {
                    _motor.CargarMapa(cmbSectorMapa.SelectedIndex);
                    pnlMapa.Invalidate();
                }
            };

            pnlMapa = new Panel
            {
                Location = new Point(15, 75),
                Size = new Size(400, 210),
                BackColor = Color.FromArgb(10, 13, 18),
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlMapa.Paint += PnlMapa_Paint;

            Label lblLeyenda = new Label
            {
                Text = "[▲] Unidad  [◆] Suministro  [⚠] Anomalía  [?] Datos  [▓] Muro",
                Location = new Point(15, 290),
                Size = new Size(400, 20),
                Font = new Font("Consolas", 8.5F),
                ForeColor = Color.Gray
            };

            Label lblLog = new Label { Text = "══ BITÁCORA DE TELEMETRÍA ══", Location = new Point(15, 318), Size = new Size(400, 20), ForeColor = ColorCyan, Font = new Font("Consolas", 10F, FontStyle.Bold) };
            rtbBitacora = new RichTextBox
            {
                Location = new Point(15, 342),
                Size = new Size(400, 162),
                BackColor = Color.FromArgb(10, 13, 18),
                ForeColor = Color.LightGray,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                Font = new Font("Consolas", 9F)
            };

            pnlCentro.Controls.AddRange(new Control[] { lblMapa, cmbSectorMapa, pnlMapa, lblLeyenda, lblLog, rtbBitacora });
            Controls.Add(pnlCentro);

            Panel pnlInv = CrearPanel(835, 165, 315, 520);
            Label lblInv = new Label { Text = "══ ARMERÍA E INVENTARIO ══", Location = new Point(15, 12), Size = new Size(285, 22), ForeColor = ColorAmarillo, Font = new Font("Consolas", 10.5F, FontStyle.Bold) };

            lstInventario = new ListBox
            {
                Location = new Point(15, 45),
                Size = new Size(285, 410),
                BackColor = Color.FromArgb(10, 13, 18),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9F)
            };

            btnUsarItem = CrearBoton("ACTIVAR / EQUIPAR OBJETO", 15, 465, 285, 40, Color.FromArgb(0, 110, 80));
            btnUsarItem.Click += (s, e) =>
            {
                if (lstInventario.SelectedIndex >= 0)
                    _motor.UsarItem(lstInventario.SelectedIndex);
            };

            pnlInv.Controls.AddRange(new Control[] { lblInv, lstInventario, btnUsarItem });
            Controls.Add(pnlInv);
        }

        private void GuardarPartidaEnSql()
        {
            try
            {
                int idPartida = _repositorio.GuardarPartida(_motor);
                _motor.RegistrarBitacora($"Partida guardada en SQL Server (ID #{idPartida}).", TipoAlerta.Exito);
                MessageBox.Show($"Partida guardada correctamente en SimuladorNexusDB (Partida #{idPartida}).",
                    "GUARDADO EXITOSO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                _motor.RegistrarBitacora($"Error SQL al guardar partida: {ex.Message}", TipoAlerta.Peligro);
                MessageBox.Show($"No se pudo guardar en SQL Server.\nVerifica que SimuladorNexusDB exista y que el servicio esté activo.\n\nDetalle: {ex.Message}",
                    "ERROR DE BASE DE DATOS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                _motor.RegistrarBitacora($"Error inesperado al guardar: {ex.Message}", TipoAlerta.Peligro);
                MessageBox.Show($"Ocurrió un error al guardar la partida:\n{ex.Message}",
                    "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarPartidaDesdeSql()
        {
            try
            {
                bool cargada = _repositorio.CargarUltimaPartida(_motor);
                if (!cargada)
                {
                    _motor.RegistrarBitacora("No se encontraron partidas guardadas en SimuladorNexusDB.", TipoAlerta.Advertencia);
                    MessageBox.Show("No hay ninguna partida guardada en la base de datos SimuladorNexusDB.",
                        "SIN PARTIDAS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show("Última partida cargada desde SQL Server.",
                    "PARTIDA CARGADA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                _motor.RegistrarBitacora($"Error SQL al cargar partida: {ex.Message}", TipoAlerta.Peligro);
                MessageBox.Show($"No se pudo cargar desde SQL Server.\nVerifica la base de datos SimuladorNexusDB.\n\nDetalle: {ex.Message}",
                    "ERROR DE BASE DE DATOS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                _motor.RegistrarBitacora($"Error inesperado al cargar: {ex.Message}", TipoAlerta.Peligro);
                MessageBox.Show($"Ocurrió un error al cargar la partida:\n{ex.Message}",
                    "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarPartidaEnSql()
        {
            try
            {
                bool actualizada = _repositorio.ActualizarUltimaPartida(_motor);
                if (!actualizada)
                {
                    MessageBox.Show("No existe una partida guardada para actualizar. Primero utiliza GUARDAR.",
                        "SIN PARTIDA", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _motor.RegistrarBitacora("Última partida actualizada en SQL Server.", TipoAlerta.Exito);
                MessageBox.Show("La última partida se actualizó correctamente.",
                    "ACTUALIZACIÓN EXITOSA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _motor.RegistrarBitacora($"Error al actualizar partida: {ex.Message}", TipoAlerta.Peligro);
                MessageBox.Show($"No se pudo actualizar la partida:\n{ex.Message}",
                    "ERROR AL ACTUALIZAR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarPartidaDeSql()
        {
            DialogResult confirmacion = MessageBox.Show(
                "¿Estás segura de que deseas eliminar la última partida guardada de SQL Server?\n\nEsta acción no se puede deshacer.",
                "CONFIRMAR ELIMINACIÓN", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                bool eliminada = _repositorio.EliminarUltimaPartida();
                if (!eliminada)
                {
                    MessageBox.Show("No hay partidas guardadas para eliminar.",
                        "SIN PARTIDAS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _motor.RegistrarBitacora("Última partida eliminada de SQL Server.", TipoAlerta.Advertencia);
                MessageBox.Show("La última partida guardada fue eliminada de la base de datos. La sesión que está abierta continúa en memoria.",
                    "ELIMINACIÓN EXITOSA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _motor.RegistrarBitacora($"Error al eliminar partida: {ex.Message}", TipoAlerta.Peligro);
                MessageBox.Show($"No se pudo eliminar la partida:\n{ex.Message}",
                    "ERROR AL ELIMINAR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PnlMapa_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int filas = _motor.MapaActivo.GetLength(0);
            int cols = _motor.MapaActivo.GetLength(1);
            int cellSize = 36;
            int offsetX = (pnlMapa.Width - (cols * cellSize)) / 2;
            int offsetY = (pnlMapa.Height - (filas * cellSize)) / 2;

            using (Font fontMapa = new Font("Consolas", 14F, FontStyle.Bold))
            {
                for (int y = 0; y < filas; y++)
                {
                    for (int x = 0; x < cols; x++)
                    {
                        Rectangle rect = new Rectangle(offsetX + x * cellSize, offsetY + y * cellSize, cellSize - 2, cellSize - 2);
                        g.FillRectangle(new SolidBrush(Color.FromArgb(20, 26, 38)), rect);

                        string simbolo;
                        Color colorSimbolo;

                        if (x == _motor.PosX && y == _motor.PosY)
                        {
                            simbolo = "▲";
                            colorSimbolo = ColorVerde;
                        }
                        else
                        {
                            char c = _motor.MapaActivo[y, x];
                            simbolo = c.ToString();
                            switch (c)
                            {
                                case '▓': colorSimbolo = Color.DimGray; break;
                                case '⚠': colorSimbolo = ColorRojo; break;
                                case '◆': colorSimbolo = ColorAmarillo; break;
                                case '≈': colorSimbolo = Color.DodgerBlue; break;
                                case '?': colorSimbolo = Color.Magenta; break;
                                default: colorSimbolo = Color.FromArgb(60, 70, 90); break;
                            }
                        }

                        TextRenderer.DrawText(g, simbolo, fontMapa, rect, colorSimbolo, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (_motor.EnCombate) return;
            switch (e.KeyCode)
            {
                case Keys.W: case Keys.Up: _motor.MoverEnMapa(0, -1); break;
                case Keys.S: case Keys.Down: _motor.MoverEnMapa(0, 1); break;
                case Keys.A: case Keys.Left: _motor.MoverEnMapa(-1, 0); break;
                case Keys.D: case Keys.Right: _motor.MoverEnMapa(1, 0); break;
            }
        }

        private void ActualizarInterfaz()
        {
            var j = _motor.Jugador;
            lblTituloCadete.Text = $"{j.Nombre.ToUpper()} [{j.Clase}] │ NIVEL {j.Nivel} ({j.Experiencia}/100 XP)";
            lblStatsSecundarios.Text = $"SECTOR: {j.RealidadAsignada} │ ATK: {j.AtaqueBase} │ EVASIÓN: {j.Evasion}% │ BAJAS: {j.EnemigosDerrotados} │ MAPEO: {j.SectoresExplorados}";

            if (cmbSectorMapa != null && cmbSectorMapa.SelectedIndex != _motor.IndiceMapaActual)
            {
                cmbSectorMapa.SelectedIndex = _motor.IndiceMapaActual;
            }

            pbSalud.Maximum = Math.Max(1, j.SaludMax);
            pbSalud.Value = Math.Max(0, Math.Min(pbSalud.Maximum, j.Salud));
            lblSaludVal.Text = $"{j.Salud}/{j.SaludMax}";

            pbEnergia.Value = Math.Max(0, Math.Min(100, j.Energia));
            lblEnergiaVal.Text = $"{j.Energia}%";

            pbEstabilidad.Value = Math.Max(0, Math.Min(100, j.Estabilidad));
            lblEstabilidadVal.Text = $"{j.Estabilidad}%";

            btnEscudo.Text = $"🛡 ESCUDO: {(j.EscudoActivo ? "ON" : "OFF")}";
            btnEscudo.BackColor = j.EscudoActivo ? Color.FromArgb(0, 110, 140) : Color.FromArgb(45, 55, 75);

            btnSobrecarga.Text = $"⚡ SOBRECARGA: {(j.ModoSobrecarga ? "ON" : "OFF")}";
            btnSobrecarga.BackColor = j.ModoSobrecarga ? Color.FromArgb(140, 100, 0) : Color.FromArgb(45, 55, 75);

            btnRescate.Text = _motor.ExploradorRescatado ? "✔ VANGUARD-01 RESCATADO" : "🆘 RESCATE: VANGUARD-01";
            btnRescate.Enabled = !_motor.ExploradorRescatado && !_motor.EnCombate;

            bool jefeDesbloqueado = (j.Nivel >= 2 || j.SectoresExplorados >= 5) && !_motor.JefeDerrotado;
            btnJefe.Text = _motor.JefeDerrotado ? "★ ANOMALÍA OMEGA PURGADA" :
                           jefeDesbloqueado ? "☠ ENFRENTAR ARQUITECTO DEL VACÍO" : "🔒 ANOMALÍA OMEGA (Req: Nvl 2 o 5 Sec)";
            btnJefe.Enabled = jefeDesbloqueado && !_motor.EnCombate;

            grpCombate.Visible = _motor.EnCombate;
            btnExplorar.Enabled = !_motor.EnCombate;
            btnDescansar.Enabled = !_motor.EnCombate;
            btnGuardarPartida.Enabled = !_motor.EnCombate;
            btnCargarPartida.Enabled = !_motor.EnCombate;
            btnActualizarPartida.Enabled = !_motor.EnCombate;
            btnEliminarPartida.Enabled = !_motor.EnCombate;

            if (_motor.EnCombate && _motor.EnemigoActual != null)
            {
                lblEnemigoNombre.Text = $"{_motor.EnemigoActual.Nombre} ({_motor.EnemigoActual.Salud}/{_motor.EnemigoActual.SaludMax} HP)";
                pbEnemigoSalud.Maximum = Math.Max(1, _motor.EnemigoActual.SaludMax);
                pbEnemigoSalud.Value = Math.Max(0, Math.Min(pbEnemigoSalud.Maximum, _motor.EnemigoActual.Salud));
                lblEnemigoAscii.Text = _motor.EnemigoActual.ArteAscii;
            }

            lstInventario.Items.Clear();
            foreach (var item in j.Inventario)
                lstInventario.Items.Add(item.ToString());

            pnlMapa.Invalidate();

            if (!_mostrandoColapso && (j.Salud <= 0 || j.Energia <= 0))
            {
                _mostrandoColapso = true;
                try
                {
                    MessageBox.Show($"SISTEMA COLAPSADO\n\nCadete: {j.Nombre}\nNivel alcanzado: {j.Nivel}\nEnemigos derrotados: {j.EnemigosDerrotados}",
                        "FIN DE SIMULACIÓN", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MostrarDialogoInicio();
                }
                finally
                {
                    _mostrandoColapso = false;
                }
            }
        }

        private void AgregarLog(string mensaje, TipoAlerta tipo)
        {
            rtbBitacora.SelectionStart = rtbBitacora.TextLength;
            switch (tipo)
            {
                case TipoAlerta.Exito: rtbBitacora.SelectionColor = ColorVerde; break;
                case TipoAlerta.Peligro: rtbBitacora.SelectionColor = ColorRojo; break;
                case TipoAlerta.Advertencia: rtbBitacora.SelectionColor = ColorAmarillo; break;
                case TipoAlerta.Info: rtbBitacora.SelectionColor = ColorCyan; break;
                default: rtbBitacora.SelectionColor = Color.LightGray; break;
            }
            rtbBitacora.AppendText(mensaje + Environment.NewLine);
            rtbBitacora.ScrollToCaret();
        }

        private void MostrarDialogoInicio()
        {
            using (Form dlg = new Form
            {
                Text = "INICIALIZACIÓN NEURONAL NEXUS",
                Size = new Size(420, 360),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = ColorPanel,
                ForeColor = Color.White,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                Label l1 = new Label { Text = "Alias del Cadete:", Location = new Point(20, 20), AutoSize = true };
                TextBox txtNombre = new TextBox { Text = "Shadow-07", Location = new Point(200, 18), Width = 180, BackColor = ColorFondo, ForeColor = ColorCyan };

                Label l2 = new Label { Text = "Edad (15-99):", Location = new Point(20, 60), AutoSize = true };
                NumericUpDown numEdad = new NumericUpDown { Minimum = 15, Maximum = 99, Value = 22, Location = new Point(200, 58), Width = 180, BackColor = ColorFondo, ForeColor = Color.White };

                Label l3 = new Label { Text = "Especialización:", Location = new Point(20, 100), AutoSize = true };
                ComboBox cmbClase = new ComboBox { Location = new Point(200, 98), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = ColorFondo, ForeColor = Color.White };
                cmbClase.Items.AddRange(new object[] { "Vanguardia (Tanque)", "Tecnomante (Daño)", "Espectro (Evasión)" });
                cmbClase.SelectedIndex = 0;

                Label l4 = new Label { Text = "Sector de Inmersión:", Location = new Point(20, 140), AutoSize = true };
                ComboBox cmbRealidad = new ComboBox { Location = new Point(200, 138), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = ColorFondo, ForeColor = Color.White };
                cmbRealidad.Items.AddRange(_motor.Realidades);
                cmbRealidad.SelectedIndex = 0;

                Label l5 = new Label { Text = "Energía Inicial (30-100):", Location = new Point(20, 180), AutoSize = true };
                NumericUpDown numEnergia = new NumericUpDown { Minimum = 30, Maximum = 100, Value = 100, Location = new Point(200, 178), Width = 180, BackColor = ColorFondo, ForeColor = Color.White };

                Label l6 = new Label { Text = "Estabilidad (30-100):", Location = new Point(20, 220), AutoSize = true };
                NumericUpDown numEstabilidad = new NumericUpDown { Minimum = 30, Maximum = 100, Value = 100, Location = new Point(200, 218), Width = 180, BackColor = ColorFondo, ForeColor = Color.White };

                Button btnIniciar = CrearBoton("AUTORIZAR ENLACE NEURONAL", 20, 265, 360, 40, Color.FromArgb(0, 130, 110));
                btnIniciar.Click += (s, e) =>
                {
                    string alias = string.IsNullOrWhiteSpace(txtNombre.Text) ? "Shadow-07" : txtNombre.Text.Trim();
                    ClaseTactica clase = (ClaseTactica)cmbClase.SelectedIndex;
                    rtbBitacora.Clear();
                    _motor.IniciarNuevaPartida(alias, (int)numEdad.Value, clase, cmbRealidad.SelectedIndex, (int)numEnergia.Value, (int)numEstabilidad.Value);
                    cmbSectorMapa.SelectedIndex = cmbRealidad.SelectedIndex;
                    dlg.Close();
                };

                dlg.Controls.AddRange(new Control[] { l1, txtNombre, l2, numEdad, l3, cmbClase, l4, cmbRealidad, l5, numEnergia, l6, numEstabilidad, btnIniciar });
                dlg.ShowDialog(this);
            }
        }

        private Panel CrearPanel(int x, int y, int w, int h) => new Panel
        {
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = ColorPanel,
            BorderStyle = BorderStyle.FixedSingle
        };

        private Button CrearBoton(string texto, int x, int y, int w, int h, Color fondo) => new Button
        {
            Text = texto,
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = fondo,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Consolas", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        private void CrearBarraEstado(Panel padre, string titulo, int x, int y, out ProgressBar pb, out Label lblVal)
        {
            Label lbl = new Label { Text = titulo, Location = new Point(x, y), Size = new Size(110, 20), ForeColor = Color.LightGray, Font = new Font("Consolas", 9.5F, FontStyle.Bold) };
            lblVal = new Label { Location = new Point(x + 260, y), Size = new Size(85, 20), TextAlign = ContentAlignment.MiddleRight, ForeColor = ColorCyan };
            pb = new ProgressBar { Location = new Point(x, y + 22), Size = new Size(345, 18), Maximum = 100 };
            padre.Controls.AddRange(new Control[] { lbl, lblVal, pb });
        }
    }
}