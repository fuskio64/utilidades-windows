using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CuentagotasApp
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

    static class Nativo
    {
        [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        public const int WM_HOTKEY = 0x0312;
    }

    static class LectorPantalla
    {
        public static Color LeerPixel(int x, int y)
        {
            using (Bitmap bmp = new Bitmap(1, 1))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(x, y, 0, 0, new Size(1, 1));
                }
                return bmp.GetPixel(0, 0);
            }
        }
    }

    // Overlay invisible a pantalla completa: solo pinta un pequeno recuadro junto al cursor.
    class SelectorColor : Form
    {
        Color colorBajoCursor = Color.White;
        public Color ColorElegido = Color.White;
        public bool Confirmado = false;
        static readonly Color ColorClave = Color.FromArgb(1, 2, 3);

        public SelectorColor()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = SystemInformation.VirtualScreen;
            TopMost = true;
            ShowInTaskbar = false;
            Cursor = Cursors.Cross;
            BackColor = ColorClave;
            TransparencyKey = ColorClave;
            DoubleBuffered = true;

            MouseMove += SelectorColor_MouseMove;
            MouseDown += SelectorColor_MouseDown;
            KeyDown += SelectorColor_KeyDown;
            KeyPreview = true;
        }

        void SelectorColor_MouseMove(object sender, MouseEventArgs e)
        {
            colorBajoCursor = LectorPantalla.LeerPixel(Left + e.X, Top + e.Y);
            Invalidate();
        }

        void SelectorColor_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ColorElegido = colorBajoCursor;
            Confirmado = true;
            Close();
        }

        void SelectorColor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Confirmado = false;
                Close();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Point cursor = PointToClient(Cursor.Position);
            int cajaX = cursor.X + 20;
            int cajaY = cursor.Y + 20;
            int ancho = 160, alto = 58;
            if (cajaX + ancho > ClientSize.Width) cajaX = cursor.X - ancho - 20;
            if (cajaY + alto > ClientSize.Height) cajaY = cursor.Y - alto - 20;

            string hex = string.Format("#{0:X2}{1:X2}{2:X2}", colorBajoCursor.R, colorBajoCursor.G, colorBajoCursor.B);
            string rgb = string.Format("RGB {0}, {1}, {2}", colorBajoCursor.R, colorBajoCursor.G, colorBajoCursor.B);

            using (SolidBrush fondo = new SolidBrush(Color.FromArgb(235, 30, 30, 30)))
            {
                e.Graphics.FillRectangle(fondo, cajaX, cajaY, ancho, alto);
            }
            using (SolidBrush swatch = new SolidBrush(colorBajoCursor))
            {
                e.Graphics.FillRectangle(swatch, cajaX + 8, cajaY + 8, 42, 42);
            }
            using (Pen borde = new Pen(Color.White, 1))
            {
                e.Graphics.DrawRectangle(borde, cajaX + 8, cajaY + 8, 42, 42);
            }
            using (Font f = new Font("Consolas", 9F))
            using (SolidBrush texto = new SolidBrush(Color.White))
            {
                e.Graphics.DrawString(hex, f, texto, cajaX + 56, cajaY + 10);
                e.Graphics.DrawString(rgb, f, texto, cajaX + 56, cajaY + 30);
            }

            using (Pen pCruz = new Pen(Color.FromArgb(200, 255, 255, 255), 1))
            {
                e.Graphics.DrawLine(pCruz, cursor.X - 8, cursor.Y, cursor.X + 8, cursor.Y);
                e.Graphics.DrawLine(pCruz, cursor.X, cursor.Y - 8, cursor.X, cursor.Y + 8);
            }
        }
    }

    // Pequena ventana de resultado, se cierra sola.
    class ResultadoForm : Form
    {
        public ResultadoForm(Color c, Point puntoPantalla)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(200, 90);
            TopMost = true;
            ShowInTaskbar = false;

            int x = puntoPantalla.X - 20;
            int y = puntoPantalla.Y - 20;
            Rectangle area = Screen.FromPoint(puntoPantalla).WorkingArea;
            if (x + Width > area.Right) x = area.Right - Width - 4;
            if (y + Height > area.Bottom) y = area.Bottom - Height - 4;
            if (x < area.Left) x = area.Left + 4;
            if (y < area.Top) y = area.Top + 4;
            Location = new Point(x, y);

            BackColor = Color.FromArgb(40, 40, 40);

            string hex = string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
            try { Clipboard.SetText(hex); } catch { }

            Panel swatch = new Panel();
            swatch.BackColor = c;
            swatch.Location = new Point(10, 10);
            swatch.Size = new Size(50, 50);
            swatch.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(swatch);

            Label l1 = new Label();
            l1.Text = hex;
            l1.ForeColor = Color.White;
            l1.Font = new Font("Consolas", 11F, FontStyle.Bold);
            l1.AutoSize = true;
            l1.Location = new Point(70, 14);
            Controls.Add(l1);

            Label l2 = new Label();
            l2.Text = "RGB " + c.R + ", " + c.G + ", " + c.B;
            l2.ForeColor = Color.Gainsboro;
            l2.Font = new Font("Segoe UI", 8.5F);
            l2.AutoSize = true;
            l2.Location = new Point(70, 36);
            Controls.Add(l2);

            Label l3 = new Label();
            l3.Text = Localizacion.T("Copiado al portapapeles");
            l3.ForeColor = Color.FromArgb(140, 220, 150);
            l3.Font = new Font("Segoe UI", 8F);
            l3.AutoSize = true;
            l3.Location = new Point(10, 68);
            Controls.Add(l3);

            Click += delegate { Close(); };
            swatch.Click += delegate { Close(); };
            l1.Click += delegate { Close(); };

            Timer t = new Timer();
            t.Interval = 3000;
            t.Tick += delegate { t.Stop(); Close(); };
            t.Start();
        }
    }

    // "No mostrar esta ventana al abrir": misma clave de Registro que usan las demas utilidades.
    static class Preferencias
    {
        const string Ruta = "Software\\Utilidades\\Cuentagotas";

        public static bool MostrarAlAbrir()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Ruta))
                    return k == null || !"1".Equals(k.GetValue("NoMostrarBienvenida"));
            }
            catch { return true; }
        }

        public static void GuardarMostrarAlAbrir(bool mostrar)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(Ruta))
                {
                    if (mostrar) k.DeleteValue("NoMostrarBienvenida", false);
                    else k.SetValue("NoMostrarBienvenida", "1");
                }
            }
            catch { }
        }
    }

    // Ventana principal. Al cerrarla con la X se esconde en la bandeja; el atajo sigue funcionando.
    public class MainForm : Form
    {
        const int HOTKEY_ID = 1;
        const uint MOD_CONTROL = 0x0002;
        const uint MOD_ALT = 0x0001;
        const int MAX_RECIENTES = 8;

        public NotifyIcon TrayIcon;
        bool enCurso = false;
        bool saliendo = false;
        bool avisoBandejaDado = false;

        Panel swatch;
        Label lblHex, lblRgb, lblEstado;
        Button btnCopiarHex, btnCopiarRgb;
        Panel[] recientes = new Panel[MAX_RECIENTES];
        System.Collections.Generic.List<Color> historial = new System.Collections.Generic.List<Color>();
        Color? actual = null;

        public MainForm()
        {
            Text = Localizacion.T("Cuentagotas");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);
            ClientSize = new Size(380, 365);

            Label lblTitulo = new Label();
            lblTitulo.Text = Localizacion.T("Cuentagotas");
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 14);
            Controls.Add(lblTitulo);

            Label lblSub = new Label();
            lblSub.Text = Localizacion.T("Copia el color de cualquier punto de la pantalla.");
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(20, 44);
            Controls.Add(lblSub);

            Button btnElegir = new Button();
            btnElegir.Text = Localizacion.T("Elegir color   (Ctrl + Alt + P)");
            btnElegir.Location = new Point(20, 74);
            btnElegir.Size = new Size(340, 42);
            btnElegir.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnElegir.BackColor = Color.FromArgb(60, 120, 200);
            btnElegir.ForeColor = Color.White;
            btnElegir.FlatStyle = FlatStyle.Flat;
            btnElegir.Click += delegate { IniciarSeleccion(); };
            Controls.Add(btnElegir);

            swatch = new Panel();
            swatch.Location = new Point(20, 130);
            swatch.Size = new Size(70, 70);
            swatch.BorderStyle = BorderStyle.FixedSingle;
            swatch.BackColor = SystemColors.Control;
            Controls.Add(swatch);

            lblHex = new Label();
            lblHex.Text = "—";
            lblHex.Font = new Font("Consolas", 15F, FontStyle.Bold);
            lblHex.AutoSize = true;
            lblHex.Location = new Point(102, 130);
            Controls.Add(lblHex);

            lblRgb = new Label();
            lblRgb.Text = Localizacion.T("Aún no has elegido ningún color");
            lblRgb.ForeColor = Color.DimGray;
            lblRgb.AutoSize = true;
            lblRgb.Location = new Point(104, 158);
            Controls.Add(lblRgb);

            btnCopiarHex = new Button();
            btnCopiarHex.Text = Localizacion.T("Copiar HEX");
            btnCopiarHex.Location = new Point(102, 178);
            btnCopiarHex.Size = new Size(100, 26);
            btnCopiarHex.Enabled = false;
            btnCopiarHex.Click += delegate { if (actual.HasValue) Copiar(Hex(actual.Value)); };
            Controls.Add(btnCopiarHex);

            btnCopiarRgb = new Button();
            btnCopiarRgb.Text = Localizacion.T("Copiar RGB");
            btnCopiarRgb.Location = new Point(208, 178);
            btnCopiarRgb.Size = new Size(100, 26);
            btnCopiarRgb.Enabled = false;
            btnCopiarRgb.Click += delegate { if (actual.HasValue) Copiar(Rgb(actual.Value)); };
            Controls.Add(btnCopiarRgb);

            Label lblRecientes = new Label();
            lblRecientes.Text = Localizacion.T("Últimos colores (clic para volver a usarlo):");
            lblRecientes.AutoSize = true;
            lblRecientes.Location = new Point(20, 216);
            Controls.Add(lblRecientes);

            ToolTip tip = new ToolTip();
            for (int i = 0; i < MAX_RECIENTES; i++)
            {
                int indice = i;
                Panel p = new Panel();
                p.Location = new Point(20 + i * 42, 238);
                p.Size = new Size(34, 34);
                p.BorderStyle = BorderStyle.FixedSingle;
                p.BackColor = SystemColors.Control;
                p.Cursor = Cursors.Hand;
                p.Visible = false;
                p.Click += delegate
                {
                    if (indice < historial.Count) { MostrarColor(historial[indice]); Copiar(Hex(historial[indice])); }
                };
                recientes[i] = p;
                Controls.Add(p);
            }
            tip.SetToolTip(swatch, Localizacion.T("Color actual"));

            lblEstado = new Label();
            lblEstado.Text = "";
            lblEstado.ForeColor = Color.FromArgb(40, 140, 60);
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(20, 280);
            Controls.Add(lblEstado);

            CheckBox chkNoMostrar = new CheckBox();
            chkNoMostrar.Text = Localizacion.T("No mostrar esta ventana al abrir (seguirá en la bandeja)");
            chkNoMostrar.AutoSize = true;
            chkNoMostrar.Font = new Font("Segoe UI", 8.5F);
            chkNoMostrar.ForeColor = Color.DimGray;
            chkNoMostrar.Checked = !Preferencias.MostrarAlAbrir();
            chkNoMostrar.CheckedChanged += delegate { Preferencias.GuardarMostrarAlAbrir(!chkNoMostrar.Checked); };
            chkNoMostrar.Location = new Point(20, 302);
            Controls.Add(chkNoMostrar);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 114, ClientSize.Height - 41),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            Estilo.PonerCabecera(this, Localizacion.T("Cuentagotas"), Localizacion.T("Copia el color de cualquier punto de la pantalla"), lblTitulo, lblSub);
            Estilo.Principal(btnElegir);
            Estilo.Aplicar(this);
            Resize += delegate { if (WindowState == FormWindowState.Minimized) Hide(); };
        }

        internal void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Cuentagotas"),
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
                    Text = Localizacion.T("Copia el color de cualquier punto de la pantalla.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Cuentagotas"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        static string Hex(Color c) { return string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B); }
        static string Rgb(Color c) { return string.Format("rgb({0}, {1}, {2})", c.R, c.G, c.B); }

        void Copiar(string texto)
        {
            try { Clipboard.SetText(texto); lblEstado.Text = Localizacion.T("Copiado: ") + texto; }
            catch { lblEstado.Text = Localizacion.T("No se pudo copiar al portapapeles."); }
        }

        void MostrarColor(Color c)
        {
            actual = c;
            swatch.BackColor = c;
            lblHex.Text = Hex(c);
            lblRgb.ForeColor = SystemColors.ControlText;
            lblRgb.Text = "RGB " + c.R + ", " + c.G + ", " + c.B;
            btnCopiarHex.Enabled = true;
            btnCopiarRgb.Enabled = true;
        }

        void AnadirAlHistorial(Color c)
        {
            historial.RemoveAll(delegate (Color x) { return x.ToArgb() == c.ToArgb(); });
            historial.Insert(0, c);
            if (historial.Count > MAX_RECIENTES) historial.RemoveAt(historial.Count - 1);
            for (int i = 0; i < MAX_RECIENTES; i++)
            {
                recientes[i].Visible = i < historial.Count;
                if (i < historial.Count) recientes[i].BackColor = historial[i];
            }
        }

        public void MostrarVentana()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Nativo.RegisterHotKey(Handle, HOTKEY_ID, MOD_CONTROL | MOD_ALT, (uint)Keys.P);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Nativo.WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                IniciarSeleccion();
            }
            base.WndProc(ref m);
        }

        public void IniciarSeleccion()
        {
            if (enCurso) return;
            enCurso = true;
            bool estabaVisible = Visible && WindowState != FormWindowState.Minimized;
            if (estabaVisible) { Hide(); Application.DoEvents(); }
            using (SelectorColor sel = new SelectorColor())
            {
                sel.ShowDialog();
                if (sel.Confirmado)
                {
                    MostrarColor(sel.ColorElegido);
                    AnadirAlHistorial(sel.ColorElegido);
                    Copiar(Hex(sel.ColorElegido));
                    if (!estabaVisible)
                    {
                        ResultadoForm r = new ResultadoForm(sel.ColorElegido, Cursor.Position);
                        r.Show();
                    }
                }
            }
            if (estabaVisible) MostrarVentana();
            enCurso = false;
        }

        public void Salir()
        {
            saliendo = true;
            if (TrayIcon != null) TrayIcon.Visible = false;
            Close();
            Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!saliendo && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                if (!avisoBandejaDado && TrayIcon != null)
                {
                    avisoBandejaDado = true;
                    TrayIcon.ShowBalloonTip(3000, Localizacion.T("Cuentagotas"), Localizacion.T("Sigo en la bandeja. Ctrl + Alt + P para elegir un color."), ToolTipIcon.Info);
                }
                return;
            }
            Nativo.UnregisterHotKey(Handle, HOTKEY_ID);
            base.OnFormClosing(e);
        }
    }

    public static class ProgramaCuentagotas
    {
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(139, 63, 217);
            Application.SetCompatibleTextRenderingDefault(false);

            MainForm ventana = new MainForm();
            IntPtr crearHandle = ventana.Handle; // registra el atajo aunque la ventana empiece escondida

            NotifyIcon trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Text = Localizacion.T("Cuentagotas de color - Ctrl+Alt+P");
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { ventana.MostrarVentana(); };
            ventana.TrayIcon = trayIcon;

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("Mostrar ventana"), null, delegate { ventana.MostrarVentana(); });
            menu.Items.Add(Localizacion.T("Elegir color"), null, delegate { ventana.IniciarSeleccion(); });
            ToolStripMenuItem info = new ToolStripMenuItem(Localizacion.T("Atajo: Ctrl + Alt + P"));
            info.Enabled = false;
            menu.Items.Add(info);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Acerca de…"), null, ventana.MostrarAcercaDe);
            menu.Items.Add(Localizacion.T("Salir"), null, delegate { ventana.Salir(); });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);

            if (Preferencias.MostrarAlAbrir()) ventana.Show();
            Application.Run();
        }
    }
}
