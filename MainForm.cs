using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cronom_IAR
{
    public partial class MainForm : Form
    {
        private ProjectionForm proyeccion;
        private System.Windows.Forms.Timer timer;

        private enum Modo { Temporizador, Cronometro, Reloj, Mensaje }
        private Modo modoActual = Modo.Temporizador;

        private TimeSpan tiempoRestante = TimeSpan.FromMinutes(40);
        private TimeSpan tiempoCronometro = TimeSpan.Zero;
        private bool corriendo = false;
        private bool temporizadorIniciado = false;

        private Label lblPreview;
        private Panel panelControls;
        private Label lblMinutos;
        private TextBox txtMinutos;
        private Button[] btnModos = new Button[4];
        private Button btnIniciar, btnPausar, btnReiniciar;
        private Button btnAdd1Min, btnAdd5Min;
        private RichTextBox txtMensajeEditor;
        private Button btnEnviarMensaje, btnColorTexto, btnColorFondo, btnLimpiar;
        private NumericUpDown numTamañoFuente;
        private ComboBox cmbAlineacion;

        public MainForm()
        {
            ConfigurarFormulario();
            ConstruirUI();
            ConfigurarTimer();
            CambiarModo(Modo.Temporizador);
        }

        private void ConfigurarFormulario()
        {
            Text = "IAR | Control";
            Size = new Size(1000, 720);
            MinimumSize = new Size(780, 550);
            BackColor = Theme.BgMain;
            StartPosition = FormStartPosition.CenterScreen;
            Font = Theme.FontBody;
        }

        private void ConstruirUI()
        {
            var header = new Panel { Height = 65, Dock = DockStyle.Top, BackColor = Theme.BgPanel };
            var lblTitle = new Label
            {
                Text = "Control de Proyección",
                Font = Theme.FontTitle,
                ForeColor = Theme.TextLight,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            header.Controls.Add(lblTitle);

            var rightPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 200,
                Padding = new Padding(0, 12, 20, 0)
            };

            var btnAbrirProy = CrearBoton("Abrir proyección", 170, Theme.Accent, true);
            btnAbrirProy.Dock = DockStyle.Top;
            btnAbrirProy.Height = 40;
            btnAbrirProy.Click += (s, e) => AbrirProyeccion();

            rightPanel.Controls.Add(btnAbrirProy);
            header.Controls.Add(rightPanel);

            //Pestaña de modos
            var tabBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Theme.BgMain,
                Padding = new Padding(15, 10, 0, 0),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            string[] nombres = { "Temporizador", "Cronómetro", "Reloj", "Mensaje" };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                var btn = new Button
                {
                    Text = nombres[i],
                    Font = Theme.FontButton,
                    ForeColor = Theme.TextMuted,
                    BackColor = Theme.BgPanel,
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(150, 40),
                    Margin = new Padding(5, 0, 5, 0),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => CambiarModo((Modo)idx);
                btnModos[i] = btn;
                tabBar.Controls.Add(btn);
            }

            //Vista
            var previewContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.BgMain,
                Padding = new Padding(30)
            };
            var previewFrame = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Black
            };
            lblPreview = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.FontPreview,
                ForeColor = Color.White,
                BackColor = Color.Black,
                Text = "40:00"
            };
            previewFrame.Controls.Add(lblPreview);
            previewContainer.Controls.Add(previewFrame);

    
            panelControls = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 160,
                BackColor = Theme.BgPanel,
                Padding = new Padding(20)
            };

            lblMinutos = new Label
            {
                Text = "Minutos:",
                ForeColor = Theme.TextLight,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, 28),
                AutoSize = true
            };
            txtMinutos = new TextBox
            {
                Location = new Point(125, 24),
                Width = 80,
                Text = "40",
                Font = new Font("Segoe UI", 12),
                BackColor = Theme.BgCard,
                ForeColor = Theme.TextLight,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center
            };
            txtMinutos.TextChanged += (s, e) =>
            {
                if (!temporizadorIniciado && modoActual == Modo.Temporizador)
                    CargarMinutos();
            };

            btnIniciar = CrearBoton("Iniciar", 140, Theme.Success, false);
            btnIniciar.Location = new Point(20, 80);
            btnIniciar.Height = 45;
            btnIniciar.Click += (s, e) => Iniciar();

            btnPausar = CrearBoton("Pausar", 140, Theme.Warning, false);
            btnPausar.Location = new Point(175, 80);
            btnPausar.Height = 45;
            btnPausar.Click += (s, e) => Pausar();

            btnReiniciar = CrearBoton("Reiniciar", 140, Theme.Danger, false);
            btnReiniciar.Location = new Point(330, 80);
            btnReiniciar.Height = 45;
            btnReiniciar.Click += (s, e) => Reiniciar();

            btnAdd1Min = CrearBoton("+ 1 min", 80, Theme.BgCard, false);
            btnAdd1Min.Location = new Point(485, 80);
            btnAdd1Min.Height = 45;
            btnAdd1Min.Click += (s, e) => SumarTiempo(1);

            btnAdd5Min = CrearBoton("+ 5 min", 80, Theme.BgCard, false);
            btnAdd5Min.Location = new Point(575, 80);
            btnAdd5Min.Height = 45;
            btnAdd5Min.Click += (s, e) => SumarTiempo(5);

            panelControls.Controls.Add(btnAdd1Min);
            panelControls.Controls.Add(btnAdd5Min);

            panelControls.Controls.Add(lblMinutos);
            panelControls.Controls.Add(txtMinutos);
            panelControls.Controls.Add(btnIniciar);
            panelControls.Controls.Add(btnPausar);
            panelControls.Controls.Add(btnReiniciar);

            //Modo mensaje
            txtMensajeEditor = new RichTextBox
            {
                Location = new Point(20, 15),
                Size = new Size(450, 125),
                Font = new Font("Segoe UI", 11),
                BackColor = Theme.BgCard,
                ForeColor = Theme.TextLight,
                BorderStyle = BorderStyle.None,
                Text = "Escriba mensaje para mostrar en su pantalla",
                Visible = false
            };

            cmbAlineacion = new ComboBox
            {
                Location = new Point(490, 15), // Arriba
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Theme.BgCard,
                ForeColor = Theme.TextLight,
                Font = new Font("Segoe UI", 10),
                Visible = false
            };
            cmbAlineacion.Items.AddRange(new object[] { "Izquierda", "Centro", "Derecha" });
            cmbAlineacion.SelectedIndex = 0;

            numTamañoFuente = new NumericUpDown
            {
                Location = new Point(600, 15),
                Width = 100,
                Minimum = 20,
                Maximum = 200,
                Value = 60,
                BackColor = Theme.BgCard,
                ForeColor = Theme.TextLight,
                Font = new Font("Segoe UI", 10),
                Visible = false
            };

            btnColorTexto = CrearBoton("Color Texto", 100, Theme.BgCard, false);
            btnColorTexto.Location = new Point(490, 55);
            btnColorTexto.Visible = false;
            btnColorTexto.Tag = Color.White;
            btnColorTexto.Click += (s, e) => ElegirColorTexto();

            btnColorFondo = CrearBoton("Color Fondo", 100, Theme.BgCard, false);
            btnColorFondo.Location = new Point(600, 55);
            btnColorFondo.Visible = false;
            btnColorFondo.Tag = Color.Black;
            btnColorFondo.Click += (s, e) => ElegirColorFondo();

            btnLimpiar = CrearBoton("Limpiar", 100, Theme.Danger, false);
            btnLimpiar.Location = new Point(710, 55);
            btnLimpiar.Visible = false;
            btnLimpiar.Click += (s, e) => LimpiarPantalla();

            btnEnviarMensaje = CrearBoton("Mostrar en pantalla", 320, Theme.Accent, true);
            btnEnviarMensaje.Location = new Point(490, 100);
            btnEnviarMensaje.Visible = false;
            btnEnviarMensaje.Click += (s, e) => EnviarMensaje();

            panelControls.Controls.Add(txtMensajeEditor);
            panelControls.Controls.Add(cmbAlineacion);
            panelControls.Controls.Add(numTamañoFuente);
            panelControls.Controls.Add(btnColorTexto);
            panelControls.Controls.Add(btnColorFondo);
            panelControls.Controls.Add(btnLimpiar);
            panelControls.Controls.Add(btnEnviarMensaje);

            //Ensamblar todo
            Controls.Add(previewContainer);
            Controls.Add(panelControls);
            Controls.Add(tabBar);
            Controls.Add(header);
        }

        private Button CrearBoton(string texto, int width, Color color, bool esAcento)
        {
            var btn = new Button
            {
                Text = texto,
                Font = Theme.FontButton,
                ForeColor = esAcento ? Color.Black : Color.White,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(width, 40),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ConfigurarTimer()
        {
            timer = new System.Windows.Forms.Timer { Interval = 100 };
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (modoActual == Modo.Temporizador && corriendo)
            {
                tiempoRestante = tiempoRestante.Add(TimeSpan.FromMilliseconds(-100));

                // Si llega a cero, sigue restando (se vuelve negativo para el tiempo extra)
                if (tiempoRestante <= TimeSpan.Zero)
                {
                    // Si está en tiempo extra (negativo), hacemos que parpadee y suene
                    if (tiempoRestante.TotalSeconds <= 0 && tiempoRestante.TotalSeconds > -2)
                    {
                        // Parpadeo beep
                        Console.Beep(1000, 200);

                        // Hacemos que parpadee la pantalla de proyección alternando el color
                        if (proyeccion != null && !proyeccion.IsDisposed)
                        {
                            proyeccion.MostrarTiempo("00:00", Color.Red);
                        }
                    }
                }
                ActualizarPreview();
            }
            else if (modoActual == Modo.Cronometro && corriendo)
            {
                tiempoCronometro = tiempoCronometro.Add(TimeSpan.FromMilliseconds(100));
                ActualizarPreview();
            }
            else if (modoActual == Modo.Reloj)
            {
                ActualizarPreview();
            }
        }

        private void Iniciar()
        {
            if (modoActual == Modo.Temporizador)
            {
                if (!temporizadorIniciado)
                {
                    if (!CargarMinutos()) return;
                    temporizadorIniciado = true;
                }
                corriendo = true;
                timer.Start();
            }
            else if (modoActual == Modo.Cronometro)
            {
                corriendo = true;
                timer.Start();
            }
        }

        private bool CargarMinutos()
        {
            if (int.TryParse(txtMinutos.Text, out int min) && min >= 0 && min <= 999)
            {
                tiempoRestante = TimeSpan.FromMinutes(min);
                ActualizarPreview();
                return true;
            }
            MessageBox.Show("Debe ingresar número válido de minutos.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void Pausar()
        {
            corriendo = false;
            timer.Stop();
        }

        private void Reiniciar()
        {
            corriendo = false;
            timer.Stop();
            if (modoActual == Modo.Temporizador)
            {
                temporizadorIniciado = false;
                CargarMinutos();
            }
            else if (modoActual == Modo.Cronometro)
            {
                tiempoCronometro = TimeSpan.Zero;
            }
            ActualizarPreview();
        }

        private void CambiarModo(Modo nuevo)
        {
            modoActual = nuevo;
            corriendo = false;
            timer.Stop();

            for (int i = 0; i < 4; i++)
            {
                bool activo = (Modo)i == nuevo;
                btnModos[i].BackColor = activo ? Theme.Accent : Theme.BgPanel;
                btnModos[i].ForeColor = activo ? Color.Black : Theme.TextMuted;
            }

            bool mostrarMinutos = (nuevo == Modo.Temporizador);
            bool mostrarBotones = (nuevo != Modo.Reloj && nuevo != Modo.Mensaje);
            bool esMensaje = (nuevo == Modo.Mensaje);

            //Controles tiempo
            lblMinutos.Visible = mostrarMinutos;
            txtMinutos.Visible = mostrarMinutos;
            btnIniciar.Visible = mostrarBotones;
            btnPausar.Visible = mostrarBotones;
            btnReiniciar.Visible = mostrarBotones;
            btnAdd1Min.Visible = mostrarMinutos;
            btnAdd5Min.Visible = mostrarMinutos;

            // Controls mensaje
            txtMensajeEditor.Visible = esMensaje;
            cmbAlineacion.Visible = esMensaje;
            numTamañoFuente.Visible = esMensaje;
            btnEnviarMensaje.Visible = esMensaje;
            btnColorTexto.Visible = esMensaje;
            btnColorFondo.Visible = esMensaje;
            btnLimpiar.Visible = esMensaje;

            if (nuevo == Modo.Reloj) timer.Start();

            if (esMensaje)
            {
                lblPreview.Text = "";
                lblPreview.Font = Theme.FontPreview;
                lblPreview.BackColor = Color.Black;
            }
            else
            {
                lblPreview.Font = Theme.FontPreview;
            }

            ActualizarPreview();
        }

        private string FormatTime(TimeSpan t, bool conCentecimas = false)
        {
            string frac = conCentecimas ? $".{t.Milliseconds / 100}" : "";
            if (t.TotalHours >= 1)
                return $"{(int)t.TotalHours:00}:{t.Minutes:00}:{t.Seconds:00}{frac}";
            return $"{t.Minutes:00}:{t.Seconds:00}{frac}";
        }

        private void ActualizarPreview()
        {
            string texto;
            Color color = Color.White;

            if (modoActual == Modo.Temporizador)
            {
                if (tiempoRestante.TotalSeconds < 0)
                {
                    // Tiempo extra (Overtime)
                    TimeSpan overtime = tiempoRestante.Negate();
                    texto = "+" + FormatTime(overtime);
                    color = Theme.Danger; // Rojo
                }
                else
                {
                    texto = FormatTime(tiempoRestante);
                    if (tiempoRestante.TotalSeconds <= 60) color = Theme.Danger;
                    else if (tiempoRestante.TotalSeconds <= 300) color = Theme.Warning;
                }
            }
            else if (modoActual == Modo.Cronometro)
            {
                texto = FormatTime(tiempoCronometro, true);
            }
            else if (modoActual == Modo.Reloj)
            {
                texto = DateTime.Now.ToString("HH:mm:ss");
            }
            else return;

            lblPreview.Text = texto;
            lblPreview.ForeColor = color;

            if (proyeccion != null && !proyeccion.IsDisposed)
                proyeccion.MostrarTiempo(texto, color);
        }

        private void AbrirProyeccion()
        {
            if (proyeccion == null || proyeccion.IsDisposed)
            {
                proyeccion = new ProjectionForm();
                proyeccion.Show();
            }
            else
            {
                proyeccion.Activate();
            }
            ActualizarPreview();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (proyeccion != null && !proyeccion.IsDisposed)
                proyeccion.Close();
        }
        private void SumarTiempo(int minutos)
        {
            if (modoActual == Modo.Temporizador)
            {
                tiempoRestante = tiempoRestante.Add(TimeSpan.FromMinutes(minutos));
                ActualizarPreview();
            }
        }

        private void EnviarMensaje()
        {
            Color colorTexto = (Color)btnColorTexto.Tag;
            Color colorFondo = (Color)btnColorFondo.Tag;

            HorizontalAlignment align = HorizontalAlignment.Left;
            if (cmbAlineacion.SelectedIndex == 1) align = HorizontalAlignment.Center;
            else if (cmbAlineacion.SelectedIndex == 2) align = HorizontalAlignment.Right;

            lblPreview.Text = txtMensajeEditor.Text;
            lblPreview.ForeColor = colorTexto;
            lblPreview.BackColor = colorFondo;
            lblPreview.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            lblPreview.TextAlign = ContentAlignment.MiddleCenter;

            if (proyeccion != null && !proyeccion.IsDisposed)
            {
                proyeccion.MostrarMensaje(
                    txtMensajeEditor.Text,
                    colorTexto,
                    colorFondo,
                    (int)numTamañoFuente.Value,
                    align
                );
            }
        }

        private void ElegirColorTexto()
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    btnColorTexto.Tag = cd.Color;
                    lblPreview.ForeColor = cd.Color;
                }
            }
        }

        private void ElegirColorFondo()
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    btnColorFondo.Tag = cd.Color;
                    lblPreview.BackColor = cd.Color;
                }
            }
        }

        private void LimpiarPantalla()
        {
            lblPreview.BackColor = Color.Black;
            lblPreview.ForeColor = Color.White;
            lblPreview.Text = "00:00";

            if (proyeccion != null && !proyeccion.IsDisposed)
            {
                proyeccion.MostrarTiempo("00:00", Color.White);
            }
        }
        //Atajos de teclado
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            //Barra espaciadora: Iniciar o Pausar
            if (keyData == Keys.Space)
            {
                if (modoActual == Modo.Temporizador || modoActual == Modo.Cronometro)
                {
                    if (corriendo) Pausar();
                    else Iniciar();
                    return true; 
                }
            }
            //Tecla R: Reiniciar
            else if (keyData == Keys.R)
            {
                if (modoActual == Modo.Temporizador || modoActual == Modo.Cronometro)
                {
                    Reiniciar();
                    return true;
                }
            }
            // Flechas: Arriba para sumar 1 y abajo para sumar 5 minutos
            else if (keyData == Keys.Up && modoActual == Modo.Temporizador)
            {
                SumarTiempo(1);
                return true;
            }
            else if (keyData == Keys.Down && modoActual == Modo.Temporizador)
            {
                SumarTiempo(5);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
} 
