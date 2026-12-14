using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ApagadoProgramadoApp
{
    // Aspecto comun de toda la coleccion: cabecera de color con icono, fondo blanco y botones
    // planos. Es la MISMA clase en todas las utilidades: si se cambia, cambiarla en todas.
    // El icono (icono.ico de la carpeta de cada app, generado con _Iconos\GenerarIconos.cs)
    // va dentro del exe dos veces: /win32icon (el que ve el Explorador) y
    // /resource:icono.ico (el que se carga aqui, en el tamano justo para cada sitio).
    static class Estilo
    {
        public static Color Acento = Color.FromArgb(37, 99, 235); // cada app pone el suyo en Main
        public static readonly Color Fondo = Color.FromArgb(245, 230, 201);
        public static readonly Color Texto = Color.FromArgb(23, 25, 18);
        public static readonly Color TextoSuave = Color.FromArgb(93, 77, 58);
        public static readonly Color GrisBoton = Color.FromArgb(255, 246, 226);
        public static readonly Color Borde = Color.FromArgb(157, 134, 102);
        static readonly Color Rojo = Color.FromArgb(145, 39, 50);
        static readonly Color Amarillo = Color.FromArgb(239, 182, 45);

        public static Color Mezclar(Color a, Color b, double t)
        {
            return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        public static Icon Icono(int tam)
        {
            try
            {
                using (System.IO.Stream s = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("icono.ico"))
                    if (s != null) return new Icon(s, tam, tam);
            }
            catch { }
            return SystemIcons.Application;
        }

        public static Icon IconoBandeja { get { return Icono(SystemInformation.SmallIconSize.Width); } }
        public static Icon IconoVentana { get { return Icono(32); } }

        // Fondo de papel, icono propio y botones planos.
        public static void Aplicar(Form f)
        {
            AplicarA(f.Controls);
            f.BackColor = Fondo;
            f.Icon = IconoVentana;
        }

        static void AplicarA(Control.ControlCollection controles)
        {
            foreach (Control c in controles)
            {
                Button b = c as Button;
                if (b != null && !"estilo-hecho".Equals(b.Tag))
                {
                    /* Sin color propio = mismo color que su contenedor (o el gris de siempre). */
                    if (b.BackColor == SystemColors.Control || b.BackColor.A == 0 || (b.Parent != null && b.BackColor == b.Parent.BackColor)) Secundario(b);
                    else Plano(b, b.BackColor);
                }
                if (c is TextBoxBase || c is ListView || c is ListBox || c is NumericUpDown || c is ComboBox)
                {
                    if (c.BackColor == SystemColors.Window || c.BackColor == SystemColors.Control)
                        c.BackColor = GrisBoton;
                    if (c.ForeColor == SystemColors.WindowText || c.ForeColor == SystemColors.ControlText)
                        c.ForeColor = Texto;
                }

                LinkLabel enlace = c as LinkLabel;
                if (enlace != null)
                {
                    enlace.LinkColor = Rojo;
                    enlace.ActiveLinkColor = Texto;
                }
                if (c.HasChildren) AplicarA(c.Controls); /* antes de pintar de blanco el contenedor */
                TabPage tp = c as TabPage;
                if (tp != null) { tp.UseVisualStyleBackColor = false; tp.BackColor = Fondo; }
            }
        }

        public static void Plano(Button b, Color fondo)
        {
            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = fondo;
            b.FlatAppearance.MouseOverBackColor = Mezclar(fondo, Color.Black, 0.10);
            b.FlatAppearance.MouseDownBackColor = Mezclar(fondo, Color.Black, 0.22);
            b.Cursor = Cursors.Hand;
            b.Tag = "estilo-hecho";
        }

        // Rojo de la web, oscurecido para que el texto claro tenga contraste.
        public static void Principal(Button b)
        {
            Plano(b, Rojo);
            b.ForeColor = GrisBoton;
        }

        public static void Secundario(Button b)
        {
            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Borde;
            b.BackColor = GrisBoton;
            b.ForeColor = Texto;
            b.FlatAppearance.MouseOverBackColor = Mezclar(GrisBoton, Amarillo, 0.23);
            b.FlatAppearance.MouseDownBackColor = Mezclar(GrisBoton, Amarillo, 0.40);
            b.Cursor = Cursors.Hand;
            b.Tag = "estilo-hecho";
        }

        // Pone la cabecera de color arriba, quita los rotulos de titulo viejos y baja el resto
        // del contenido para hacerle sitio. Llamar al final del constructor, antes de Aplicar.
        public static void PonerCabecera(Form f, string titulo, string subtitulo, params Control[] quitar)
        {
            foreach (Control c in quitar) if (c != null) f.Controls.Remove(c);

            Cabecera cab = new Cabecera(titulo, subtitulo);
            int minTop = int.MaxValue;
            bool hayRelleno = false;
            foreach (Control c in f.Controls)
            {
                if (c.Dock == DockStyle.None) minTop = Math.Min(minTop, c.Top);
                if (c.Dock == DockStyle.Fill) hayRelleno = true;
            }
            int desplazar = (hayRelleno || minTop == int.MaxValue) ? cab.Height : cab.Height + 16 - minTop;

            // Primero crece la ventana (lo anclado abajo baja solo); luego se baja lo demas.
            f.ClientSize = new Size(f.ClientSize.Width, f.ClientSize.Height + desplazar);
            if (!hayRelleno)
            {
                foreach (Control c in f.Controls)
                {
                    if (c.Dock != DockStyle.None) continue;
                    bool arriba = (c.Anchor & AnchorStyles.Top) != 0;
                    bool abajo = (c.Anchor & AnchorStyles.Bottom) != 0;
                    if (arriba && abajo) { c.Top += desplazar; c.Height -= desplazar; }
                    else if (!abajo) c.Top += desplazar;
                }
            }
            f.Controls.Add(cab);
            cab.SendToBack(); // se acopla la primera: si hay algo con Dock=Fill, queda debajo
        }

        class Cabecera : Panel
        {
            string titulo, subtitulo;
            Bitmap icono;

            public Cabecera(string titulo, string subtitulo)
            {
                this.titulo = titulo;
                this.subtitulo = subtitulo;
                Dock = DockStyle.Top;
                Height = string.IsNullOrEmpty(subtitulo) ? 52 : 66;
                BackColor = Fondo;
                DoubleBuffered = true;
                var idioma = new Localizacion.BotonIdioma {
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Location = new Point(Width - 48, 10)
                };
                Controls.Add(idioma);
                using (Icon ic = Icono(32)) icono = ic.ToBitmap();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                int yIcono = (Height - 32) / 2;
                g.DrawImage(icono, 16, yIcono, 32, 32);
                using (var tinta = new Pen(Texto))
                    g.DrawLine(tinta, 14, Height - 2, Math.Max(14, Width - 15), Height - 2);

                int ancho = Width - 118;
                if (ancho <= 0) return;
                using (var fTitulo = new Font("Georgia", 14F, FontStyle.Bold))
                using (var fSub = new Font("Segoe UI", 9F))
                using (var marcador = new SolidBrush(Amarillo))
                {
                    const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.EndEllipsis
                        | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
                    bool tieneSubtitulo = !string.IsNullOrEmpty(subtitulo);
                    int yTitulo = tieneSubtitulo ? 8 : (Height - 26) / 2;
                    string tituloVisible = Localizacion.Vista(titulo);
                    int largo = Math.Min(ancho, TextRenderer.MeasureText(tituloVisible, fTitulo).Width);
                    g.FillRectangle(marcador, 62, yTitulo + 19, largo, 5);
                    TextRenderer.DrawText(g, tituloVisible, fTitulo, new Rectangle(62, yTitulo, ancho, 26), Texto, flags);
                    if (tieneSubtitulo)
                        TextRenderer.DrawText(g, Localizacion.Vista(subtitulo), fSub, new Rectangle(63, 38, ancho, 20), TextoSuave, flags);
                }
            }
        }
    }

    public class MainForm : Form
    {
        Label lblCuentaAtras;
        Button btnCancelar;
        Timer timerUI = new Timer();
        DateTime? horaObjetivo = null;
        bool esReinicio = false;
        NotifyIcon trayIcon;
        NumericUpDown nudH, nudM;

        public MainForm()
        {
            Text = Localizacion.T("Apagado programado");
            Width = 360;
            Height = 330;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            Label lblTitulo = new Label();
            lblTitulo.Text = Localizacion.T("Apagado / reinicio programado");
            lblTitulo.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 14);
            Controls.Add(lblTitulo);

            Label lblPresets = new Label();
            lblPresets.Text = Localizacion.T("Apagar en:");
            lblPresets.AutoSize = true;
            lblPresets.Location = new Point(20, 54);
            Controls.Add(lblPresets);

            FlowLayoutPanel presetsApagar = new FlowLayoutPanel();
            presetsApagar.Location = new Point(18, 74);
            presetsApagar.Size = new Size(320, 34);
            int[] minutosApagar = new int[] { 15, 30, 60, 120, 240 };
            foreach (int m in minutosApagar)
            {
                int valor = m;
                Button b = new Button();
                b.Text = valor < 60 ? (valor + " min") : ((valor / 60) + " h");
                b.Size = new Size(58, 28);
                b.Margin = new Padding(2);
                b.Click += delegate { Programar(valor, false); };
                presetsApagar.Controls.Add(b);
            }
            Controls.Add(presetsApagar);

            Label lblPresets2 = new Label();
            lblPresets2.Text = Localizacion.T("Reiniciar en:");
            lblPresets2.AutoSize = true;
            lblPresets2.Location = new Point(20, 112);
            Controls.Add(lblPresets2);

            FlowLayoutPanel presetsReiniciar = new FlowLayoutPanel();
            presetsReiniciar.Location = new Point(18, 132);
            presetsReiniciar.Size = new Size(320, 34);
            foreach (int m in minutosApagar)
            {
                int valor = m;
                Button b = new Button();
                b.Text = valor < 60 ? (valor + " min") : ((valor / 60) + " h");
                b.Size = new Size(58, 28);
                b.Margin = new Padding(2);
                b.Click += delegate { Programar(valor, true); };
                presetsReiniciar.Controls.Add(b);
            }
            Controls.Add(presetsReiniciar);

            Label lblPersonalizado = new Label();
            lblPersonalizado.Text = Localizacion.T("Personalizado (h / m):");
            lblPersonalizado.AutoSize = true;
            lblPersonalizado.Location = new Point(20, 172);
            Controls.Add(lblPersonalizado);

            nudH = new NumericUpDown();
            nudH.Minimum = 0; nudH.Maximum = 23; nudH.Value = 0;
            nudH.Location = new Point(20, 194);
            nudH.Width = 55;
            Controls.Add(nudH);

            nudM = new NumericUpDown();
            nudM.Minimum = 0; nudM.Maximum = 59; nudM.Value = 10;
            nudM.Location = new Point(82, 194);
            nudM.Width = 55;
            Controls.Add(nudM);

            Button btnApagarPersonalizado = new Button();
            btnApagarPersonalizado.Text = Localizacion.T("Apagar");
            btnApagarPersonalizado.Location = new Point(146, 192);
            btnApagarPersonalizado.Size = new Size(80, 28);
            btnApagarPersonalizado.Click += delegate { Programar((int)nudH.Value * 60 + (int)nudM.Value, false); };
            Controls.Add(btnApagarPersonalizado);

            Button btnReiniciarPersonalizado = new Button();
            btnReiniciarPersonalizado.Text = Localizacion.T("Reiniciar");
            btnReiniciarPersonalizado.Location = new Point(230, 192);
            btnReiniciarPersonalizado.Size = new Size(80, 28);
            btnReiniciarPersonalizado.Click += delegate { Programar((int)nudH.Value * 60 + (int)nudM.Value, true); };
            Controls.Add(btnReiniciarPersonalizado);

            lblCuentaAtras = new Label();
            lblCuentaAtras.Text = Localizacion.T("Nada programado.");
            lblCuentaAtras.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblCuentaAtras.TextAlign = ContentAlignment.MiddleCenter;
            lblCuentaAtras.Location = new Point(20, 232);
            lblCuentaAtras.Size = new Size(306, 36);
            Controls.Add(lblCuentaAtras);

            btnCancelar = new Button();
            btnCancelar.Text = Localizacion.T("Cancelar apagado/reinicio programado");
            btnCancelar.Location = new Point(20, 272);
            btnCancelar.Size = new Size(306, 32);
            btnCancelar.BackColor = Color.FromArgb(190, 90, 70);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Enabled = false;
            btnCancelar.Click += delegate { Cancelar(); };
            Controls.Add(btnCancelar);

            // Frase de explicacion bajo el titulo: se baja todo lo demas para hacerle hueco.
            foreach (Control c in Controls) if (c.Top >= 50) c.Top += 22;
            Label lblSub = new Label();
            lblSub.Text = Localizacion.T("Apaga o reinicia el PC pasado el tiempo que elijas.");
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(20, 44);
            Controls.Add(lblSub);
            ClientSize = new Size(ClientSize.Width, btnCancelar.Bottom + 57);
            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 114, ClientSize.Height - 41),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            Estilo.PonerCabecera(this, Localizacion.T("Apagado programado"), Localizacion.T("Apaga o reinicia el PC pasado el tiempo que elijas"), lblTitulo, lblSub);
            Estilo.Aplicar(this);
            trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Text = Localizacion.T("Apagado programado");
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { Show(); WindowState = FormWindowState.Normal; Activate(); };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("Mostrar ventana"), null, delegate { Show(); WindowState = FormWindowState.Normal; Activate(); });
            menu.Items.Add(Localizacion.T("Cancelar programado"), null, delegate { Cancelar(); });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Salir"), null, delegate
            {
                trayIcon.Visible = false;
                Application.Exit();
            });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);

            Resize += delegate { if (WindowState == FormWindowState.Minimized) Hide(); };

            timerUI.Interval = 1000;
            timerUI.Tick += TimerUI_Tick;
            timerUI.Start();
        }

        void Programar(int minutos, bool reiniciar)
        {
            if (minutos <= 0) return;
            esReinicio = reiniciar;
            int segundos = minutos * 60;

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "shutdown.exe";
                psi.Arguments = (reiniciar ? "/r " : "/s ") + "/t " + segundos;
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                Process.Start(psi);

                horaObjetivo = DateTime.Now.AddSeconds(segundos);
                btnCancelar.Enabled = true;
                trayIcon.Text = (reiniciar ? Localizacion.T("Reinicio") : Localizacion.T("Apagado")) + Localizacion.T(" programado en ") + minutos + " min";
                ActualizarEtiqueta();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Localizacion.T("No se pudo programar:\n") + ex.Message, Localizacion.T("Apagado programado"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void Cancelar()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "shutdown.exe";
                psi.Arguments = "/a";
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                Process.Start(psi);
            }
            catch { }

            horaObjetivo = null;
            btnCancelar.Enabled = false;
            lblCuentaAtras.Text = Localizacion.T("Cancelado. Nada programado.");
            trayIcon.Text = Localizacion.T("Apagado programado");
        }

        void TimerUI_Tick(object sender, EventArgs e)
        {
            ActualizarEtiqueta();
        }

        void ActualizarEtiqueta()
        {
            if (!horaObjetivo.HasValue) return;
            TimeSpan restante = horaObjetivo.Value - DateTime.Now;
            if (restante <= TimeSpan.Zero)
            {
                lblCuentaAtras.Text = (esReinicio ? Localizacion.T("Reiniciando...") : Localizacion.T("Apagando..."));
                horaObjetivo = null;
                btnCancelar.Enabled = false;
                return;
            }
            string accion = esReinicio ? Localizacion.T("Reinicio") : Localizacion.T("Apagado");
            string tiempo = restante.TotalHours >= 1
                ? string.Format("{0}:{1:D2}:{2:D2}", (int)restante.TotalHours, restante.Minutes, restante.Seconds)
                : string.Format("{0:D2}:{1:D2}", restante.Minutes, restante.Seconds);
            lblCuentaAtras.Text = accion + Localizacion.T(" en ") + tiempo;
            trayIcon.Text = accion + Localizacion.T(" en ") + tiempo;
        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Apagado programado"),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                Font = Font
            })
            {
                var contenido = new FlowLayoutPanel {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    Padding = new Padding(20)
                };
                contenido.Controls.Add(new Label {
                    AutoSize = true,
                    MaximumSize = new Size(330, 0),
                    Margin = new Padding(3, 3, 3, 12),
                    Text = Localizacion.T("Programa el apagado o el reinicio del ordenador.\r\n\r\n")
                        + Localizacion.T("El precio del programa es de 1 €. Confío en ti para decidir si quieres pagarlo. ")
                        + Localizacion.T("Si no puedes, no pagues. Puedes usar el programa completo igualmente.")
                });
                AgregarEnlace(contenido, Localizacion.T("Invítame a un café · Buy Me a Coffee"), "https://buymeacoffee.com/eugecomic");
                AgregarEnlace(contenido, "eugenioms.com", "https://eugenioms.com/");
                var cerrar = new Button { Text = Localizacion.T("Cerrar"), AutoSize = true, DialogResult = DialogResult.Cancel };
                contenido.Controls.Add(cerrar);
                dialogo.Controls.Add(contenido);
                dialogo.CancelButton = cerrar;
                dialogo.ActiveControl = cerrar;
                Estilo.Aplicar(dialogo);
                dialogo.ShowDialog(this);
            }
        }

        static void AgregarEnlace(Control contenedor, string texto, string url)
        {
            var enlace = new LinkLabel { Text = texto, AutoSize = true, Margin = new Padding(3, 4, 3, 8) };
            enlace.LinkClicked += delegate {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch (System.ComponentModel.Win32Exception)
                {
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Apagado programado"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Cerrar con la X NO cancela el apagado programado (sigue siendo responsabilidad
            // del propio Windows, independiente de esta ventana); solo la escondemos.
            // "Salir" desde el menu de la bandeja si cierra la app de verdad (CloseReason
            // distinto de UserClosing en ese caso, via Application.Exit()).
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }
            trayIcon.Visible = false;
            base.OnFormClosing(e);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(31, 41, 55);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
