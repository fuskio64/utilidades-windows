using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CafeinaApp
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

    static class Energia
    {
        [DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint esFlags);

        const uint ES_CONTINUOUS = 0x80000000;
        const uint ES_SYSTEM_REQUIRED = 0x00000001;
        const uint ES_DISPLAY_REQUIRED = 0x00000002;

        public static void Activar()
        {
            SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED);
        }

        public static void Desactivar()
        {
            SetThreadExecutionState(ES_CONTINUOUS);
        }
    }

    // Ventanita que explica en una frase que hace el programa. Sale al abrirlo, salvo que se
    // marque "No volver a mostrar" (se guarda en HKCU\Software\Utilidades\<programa>).
    // Es la misma clase en todas las utilidades "de bandeja": si se cambia, cambiarla en todas.
    class Bienvenida : Form
    {
        static Bienvenida abierta;
        Button btnEstado;

        public static void ActualizarEstado()
        {
            if (abierta != null && !abierta.IsDisposed)
                abierta.btnEstado.Text = ProgramaCafeina.AccionActual;
        }

        public static bool DebeMostrarse(string programa)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\Utilidades\\" + programa))
                    return k == null || !"1".Equals(k.GetValue("NoMostrarBienvenida"));
            }
            catch { return true; }
        }

        public static void Recordar(string programa, bool noMostrar)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\Utilidades\\" + programa))
                {
                    if (noMostrar) k.SetValue("NoMostrarBienvenida", "1");
                    else k.DeleteValue("NoMostrarBienvenida", false);
                }
            }
            catch { }
        }

        // alArrancar = true: al cerrarla, un globo en la bandeja recuerda donde se ha quedado el programa.
        public static void Mostrar(string programa, string titulo, string explicacion, NotifyIcon bandeja, bool alArrancar)
        {
            if (abierta != null && !abierta.IsDisposed) { abierta.Activate(); return; }
            abierta = new Bienvenida(programa, titulo, explicacion, bandeja, alArrancar);
            abierta.Show();
            abierta.Activate();
        }

        Bienvenida(string programa, string titulo, string explicacion, NotifyIcon bandeja, bool alArrancar)
        {
            Text = titulo;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            Label lblTexto = new Label();
            lblTexto.AutoSize = true;
            lblTexto.MaximumSize = new Size(360, 0);
            lblTexto.ForeColor = Estilo.Texto;
            lblTexto.Text = explicacion;
            lblTexto.Location = new Point(20, 18);
            Controls.Add(lblTexto);
            int y = lblTexto.Bottom + 12;

            Label lblBandeja = new Label();
            lblBandeja.AutoSize = true;
            lblBandeja.ForeColor = Estilo.TextoSuave;
            lblBandeja.Font = new Font("Segoe UI", 8.5F);
            lblBandeja.Text = Localizacion.T("Sigue funcionando en la bandeja, junto al reloj (clic derecho en su icono para ver opciones).");
            lblBandeja.MaximumSize = new Size(360, 0);
            lblBandeja.Location = new Point(20, y);
            Controls.Add(lblBandeja);
            y = lblBandeja.Bottom + 16;

            CheckBox chkNoMostrar = new CheckBox();
            chkNoMostrar.Text = Localizacion.T("No volver a mostrar al abrir");
            chkNoMostrar.AutoSize = true;
            chkNoMostrar.ForeColor = Estilo.TextoSuave;
            chkNoMostrar.Checked = !DebeMostrarse(programa);
            chkNoMostrar.Location = new Point(20, y + 6);
            Controls.Add(chkNoMostrar);

            Button btnOk = new Button();
            btnOk.Text = Localizacion.T("Entendido");
            btnOk.Size = new Size(110, 34);
            btnOk.Location = new Point(280, y + 34);
            btnOk.Click += delegate { Close(); };
            Controls.Add(btnOk);
            AcceptButton = btnOk;

            btnEstado = new Button {
                Text = ProgramaCafeina.AccionActual,
                Location = new Point(20, y + 34), Size = new Size(250, 34)
            };
            btnEstado.Click += delegate { ProgramaCafeina.Alternar(); };
            Controls.Add(btnEstado);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(280, y + 76), Size = new Size(110, 30)
            };
            acerca.Click += ProgramaCafeina.MostrarAcercaDe;
            Controls.Add(acerca);

            ClientSize = new Size(410, y + 122);
            Estilo.PonerCabecera(this, titulo, null);
            Estilo.Principal(btnOk);
            Estilo.Aplicar(this);
            FormClosed += delegate
            {
                Recordar(programa, chkNoMostrar.Checked);
                if (alArrancar && bandeja != null && bandeja.Visible)
                    bandeja.ShowBalloonTip(3000, titulo, Localizacion.T("Sigo aquí, en la bandeja junto al reloj."), ToolTipIcon.Info);
            };
        }
    }

    public static class ProgramaCafeina
    {
        static NotifyIcon trayIcon;
        static ToolStripMenuItem itemActivada;
        static bool activa = false;

        static Icon iconoEncendida, iconoApagada;

        [DllImport("user32.dll")]
        static extern bool DestroyIcon(IntPtr icono);

        static Icon CrearIconoBandeja(bool activa)
        {
            int tam = SystemInformation.SmallIconSize.Width;
            using (var imagen = new Bitmap(tam, tam))
            using (Graphics g = Graphics.FromImage(imagen))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.ScaleTransform(tam / 16f, tam / 16f);
                Color tinta = Color.FromArgb(29, 26, 23);
                Color fondo = activa ? Color.FromArgb(255, 194, 48) : Color.FromArgb(232, 238, 246);
                using (var relleno = new SolidBrush(fondo))
                using (var borde = new Pen(tinta, 1f))
                using (var trazo = new Pen(tinta, 1.4f) { LineJoin = System.Drawing.Drawing2D.LineJoin.Round })
                {
                    g.FillEllipse(relleno, 0.6f, 0.6f, 14.8f, 14.8f);
                    g.DrawEllipse(borde, 0.7f, 0.7f, 14.6f, 14.6f);
                    g.DrawArc(trazo, 9f, 5.8f, 3.5f, 3.3f, -90, 180);
                    g.DrawLines(trazo, new PointF[] {
                        new PointF(4.2f, 5.4f), new PointF(10.3f, 5.4f),
                        new PointF(10.3f, 8.9f), new PointF(9f, 10.7f),
                        new PointF(5.5f, 10.7f), new PointF(4.2f, 8.9f), new PointF(4.2f, 5.4f)
                    });
                    g.DrawLine(trazo, 4.2f, 12.1f, 11.4f, 12.1f);
                }

                IntPtr handle = imagen.GetHicon();
                try
                {
                    using (Icon prestado = Icon.FromHandle(handle)) return (Icon)prestado.Clone();
                }
                finally { DestroyIcon(handle); }
            }
        }

        public static string AccionActual
        {
            get { return activa ? Localizacion.T("Desactivar (ahora está activado)") : Localizacion.T("Activar (ahora está desactivado)"); }
        }

        static void Actualizar()
        {
            trayIcon.Icon = activa ? iconoEncendida : iconoApagada;
            trayIcon.Text = Localizacion.T("Cafeína: ") + AccionActual;
            itemActivada.Text = AccionActual;
            Bienvenida.ActualizarEstado();
        }

        internal static void Alternar()
        {
            activa = !activa;
            if (activa) Energia.Activar(); else Energia.Desactivar();
            Actualizar();
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(124, 74, 45);

            iconoEncendida = CrearIconoBandeja(true);
            iconoApagada = CrearIconoBandeja(false);
            trayIcon = new NotifyIcon();
            trayIcon.Visible = true;
            trayIcon.Click += delegate (object s, EventArgs e)
            {
                MouseEventArgs me = e as MouseEventArgs;
                if (me == null || me.Button == MouseButtons.Left) Alternar();
            };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("¿Qué hace esto?"), null, delegate { MostrarBienvenida(false); });
            menu.Items.Add(new ToolStripSeparator());
            itemActivada = new ToolStripMenuItem(AccionActual);
            itemActivada.Click += delegate { Alternar(); };
            menu.Items.Add(itemActivada);
            menu.Items.Add(Localizacion.T("Acerca de…"), null, MostrarAcercaDe);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Salir"), null, delegate
            {
                if (activa) Energia.Desactivar();
                trayIcon.Visible = false;
                Application.Exit();
            });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);
            Localizacion.CuandoCambie(trayIcon, Actualizar);

            Actualizar();
            if (Bienvenida.DebeMostrarse("Cafeina")) MostrarBienvenida(true);
            Application.Run();
            trayIcon.Dispose();
            iconoEncendida.Dispose();
            iconoApagada.Dispose();
        }

        internal static void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Cafeína"),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                Font = new Font("Segoe UI", 9.5F)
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
                    Text = Localizacion.T("Mantiene la pantalla activa mientras lo necesites.\r\n\r\n")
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
                Control control = sender as Control;
                Form propietario = control == null ? null : control.FindForm();
                if (propietario == null)
                {
                    dialogo.StartPosition = FormStartPosition.CenterScreen;
                    dialogo.ShowDialog();
                }
                else dialogo.ShowDialog(propietario);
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Cafeína"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        static void MostrarBienvenida(bool alArrancar)
        {
            Bienvenida.Mostrar("Cafeina", Localizacion.T("Cafeína"),
                Localizacion.T("Mientras está activada, la pantalla no se apaga ni se bloquea sola.\n\n") +
                Localizacion.T("Puedes cambiar el estado aquí o con un clic en la taza junto al reloj. La taza es amarilla al activar y clara al desactivar."),
                trayIcon, alArrancar);
        }
    }
}
