using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Cronom_IAR
{
    public partial class ProjectionForm : Form
    {
        private Label lblTime;
        private RichTextBox rtbMessage;

        public ProjectionForm()
        {
            ConfigurarVentana();
        }

        private void ConfigurarVentana()
        {
            BackColor = Color.Black;
            StartPosition = FormStartPosition.Manual;

            var segunda = Screen.AllScreens.FirstOrDefault(s => !s.Primary);
            if (segunda != null)
            {
                // Si hay segunda pantalla, fullscreen total sin bordes
                Bounds = segunda.Bounds;
                FormBorderStyle = FormBorderStyle.None;
            }
            else
            {
                // Modo prueba: ajustado al 60% de la pantalla para que no se salga
                int w = (int)(Screen.PrimaryScreen.Bounds.Width * 0.6);
                int h = (int)(Screen.PrimaryScreen.Bounds.Height * 0.6);
                Size = new Size(w, h);
                StartPosition = FormStartPosition.CenterScreen;
                FormBorderStyle = FormBorderStyle.Sizable; // Permite redimensionar
                Text = "Proyección (modo prueba)";
            }

            lblTime = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                BackColor = Color.Black,
                Font = new Font("Segoe UI", 150, FontStyle.Bold),
                Text = "00:00"
            };
            Controls.Add(lblTime);

            rtbMessage = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = Color.Black,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 60, FontStyle.Bold),
                ReadOnly = true,
                Visible = false,
                ScrollBars = RichTextBoxScrollBars.Vertical // Para textos largos
            };
            Controls.Add(rtbMessage);
        }

        // Método inteligente que ajusta la letra
        private void AjustarFuenteTiempo()
        {
            if (lblTime.Width == 0 || lblTime.Height == 0) return;

            float fontSize = 150f; // Empezamos grande
            Font testFont = new Font("Segoe UI", fontSize, FontStyle.Bold);
            Size proposedSize = TextRenderer.MeasureText(lblTime.Text, testFont);

            // Mientras el texto sea más ancho que el 90% de la pantalla, achicamos la letra
            while (proposedSize.Width > (lblTime.Width * 0.9) && fontSize > 20)
            {
                fontSize -= 5;
                testFont.Dispose();
                testFont = new Font("Segoe UI", fontSize, FontStyle.Bold);
                proposedSize = TextRenderer.MeasureText(lblTime.Text, testFont);
            }
            lblTime.Font = testFont;
        }

        public void MostrarTiempo(string texto, Color color)
        {
            lblTime.Visible = true;
            rtbMessage.Visible = false;
            lblTime.Text = texto;
            lblTime.ForeColor = color;
            AjustarFuenteTiempo(); // Ajustamos la letra cada vez que cambia el texto
        }

        public void MostrarMensaje(string texto, Color colorTexto, Color colorFondo, int tamañoFuente, HorizontalAlignment alineacion)
        {
            lblTime.Visible = false;
            rtbMessage.Visible = true;

            rtbMessage.BackColor = colorFondo;
            rtbMessage.ForeColor = colorTexto;
            rtbMessage.Font = new Font("Segoe UI", tamañoFuente, FontStyle.Bold);
            rtbMessage.Text = texto;

            rtbMessage.SelectAll();
            rtbMessage.SelectionAlignment = alineacion;
            rtbMessage.DeselectAll();
        }

        // Si el usuario cambia el tamaño de la ventana, reajustamos la letra
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (lblTime != null && lblTime.Visible) AjustarFuenteTiempo();
        }
    }
}