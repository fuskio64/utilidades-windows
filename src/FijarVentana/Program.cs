using System;
using System.Collections.Generic;
using Microsoft.Win32;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FijarVentanaApp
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
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
        [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll")] public static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool SetProp(IntPtr ventana, string nombre, IntPtr valor);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr GetProp(IntPtr ventana, string nombre);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr RemoveProp(IntPtr ventana, string nombre);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WM_HOTKEY = 0x0312;
    }

    // Marco de color que aparece un instante alrededor de la ventana afectada.
    class Destello : Form
    {
        public Destello(Rectangle zona, Color color)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = zona;
            TopMost = true;
            ShowInTaskbar = false;
            BackColor = Color.Black;

            int grosor = 5;
            System.Drawing.Drawing2D.GraphicsPath ruta = new System.Drawing.Drawing2D.GraphicsPath();
            ruta.AddRectangle(new Rectangle(0, 0, zona.Width, zona.Height));
            ruta.AddRectangle(new Rectangle(grosor, grosor, Math.Max(0, zona.Width - grosor * 2), Math.Max(0, zona.Height - grosor * 2)));
            Region = new Region(ruta);

            Paint += delegate (object s, PaintEventArgs e)
            {
                using (SolidBrush b = new SolidBrush(color))
                {
                    e.Graphics.FillRectangle(b, 0, 0, Width, Height);
                }
            };

            Timer t = new Timer();
            t.Interval = 420;
            t.Tick += delegate { t.Stop(); Close(); };
            t.Start();
        }
    }

    public class VentanaOculta : Form
    {
        NotifyIcon trayIcon;
        readonly HashSet<IntPtr> ventanasFijadas = new HashSet<IntPtr>();
        readonly string marca = "Utilidades.FijarVentana." + Guid.NewGuid().ToString("N");
        static readonly IntPtr MarcaActiva = new IntPtr(1);
        const string RutaPreferencias = @"Software\Utilidades\FijarVentana";
        const string OmitirAviso = "NoMostrarAvisoAlSalir";
        bool saliendo;
        const int HOTKEY_ID = 1;
        const uint MOD_CONTROL = 0x0002;
        const uint MOD_ALT = 0x0001;

        public VentanaOculta()
        {
            ShowInTaskbar = false;
            WindowState = FormWindowState.Minimized;
            Opacity = 0;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Size = new Size(1, 1);
            Load += delegate { Hide(); };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Nativo.RegisterHotKey(Handle, HOTKEY_ID, MOD_CONTROL | MOD_ALT, (uint)Keys.T);
        }

        protected override void WndProc(ref Message m)
        {
            if (!saliendo && m.Msg == Nativo.WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                AlternarVentanaActiva();
            }
            base.WndProc(ref m);
        }

        void AlternarVentanaActiva()
        {
            IntPtr h = Nativo.GetForegroundWindow();
            if (h == IntPtr.Zero || h == Handle) return;

            int ex = Nativo.GetWindowLong(h, Nativo.GWL_EXSTYLE);
            bool esTopmost = (ex & Nativo.WS_EX_TOPMOST) != 0;

            if (!esTopmost && !Nativo.SetProp(h, marca, MarcaActiva)) return;

            IntPtr insertar = esTopmost ? Nativo.HWND_NOTOPMOST : Nativo.HWND_TOPMOST;
            if (!CambiarPosicion(h, insertar))
            {
                if (!esTopmost) Nativo.RemoveProp(h, marca);
                return;
            }

            if (esTopmost) QuitarMarca(h);
            else ventanasFijadas.Add(h);

            Nativo.RECT r;
            Nativo.GetWindowRect(h, out r);
            Rectangle zona = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
            Color color = esTopmost ? Color.FromArgb(210, 90, 90) : Color.FromArgb(90, 190, 110);
            Destello destello = new Destello(zona, color);
            destello.Show();

            if (trayIcon != null)
            {
                trayIcon.Text = esTopmost ? Localizacion.T("Fijar Ventana - desanclada") : Localizacion.T("Fijar Ventana - anclada encima");
            }
        }

        static bool CambiarPosicion(IntPtr ventana, IntPtr posicion)
        {
            return Nativo.SetWindowPos(ventana, posicion, 0, 0, 0, 0,
                Nativo.SWP_NOMOVE | Nativo.SWP_NOSIZE | Nativo.SWP_NOACTIVATE);
        }

        void QuitarMarca(IntPtr ventana)
        {
            ventanasFijadas.Remove(ventana);
            if (Nativo.GetProp(ventana, marca) == MarcaActiva) Nativo.RemoveProp(ventana, marca);
        }

        bool SigueFijada(IntPtr ventana)
        {
            return Nativo.GetProp(ventana, marca) == MarcaActiva
                && (Nativo.GetWindowLong(ventana, Nativo.GWL_EXSTYLE) & Nativo.WS_EX_TOPMOST) != 0;
        }

        public void Salir()
        {
            if (saliendo) return;
            saliendo = true;
            try
            {
                foreach (IntPtr ventana in new List<IntPtr>(ventanasFijadas))
                    if (!SigueFijada(ventana)) QuitarMarca(ventana);

                bool omitirEnAdelante = false;
                if (ventanasFijadas.Count > 0 && !AvisoDesactivado()
                    && !ConfirmarSalida(out omitirEnAdelante)) return;

                foreach (IntPtr ventana in new List<IntPtr>(ventanasFijadas))
                    if (!SigueFijada(ventana) || CambiarPosicion(ventana, Nativo.HWND_NOTOPMOST)) QuitarMarca(ventana);

                if (ventanasFijadas.Count > 0)
                {
                    MessageBox.Show(Localizacion.T("No se pudieron desfijar todas las ventanas. Fijar ventana seguirá abierto."),
                        Localizacion.T("Fijar ventana"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (omitirEnAdelante)
                {
                    try
                    {
                        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RutaPreferencias))
                            k.SetValue(OmitirAviso, "1");
                    }
                    catch { }
                }

                trayIcon.Visible = false;
                Application.Exit();
            }
            finally { saliendo = false; }
        }

        static bool AvisoDesactivado()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RutaPreferencias))
                    return k != null && "1".Equals(k.GetValue(OmitirAviso));
            }
            catch { return false; }
        }

        static bool ConfirmarSalida(out bool omitirEnAdelante)
        {
            using (var dialogo = new Form {
                Text = Localizacion.T("Salir de Fijar ventana"), FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen, ShowInTaskbar = false,
                MinimizeBox = false, MaximizeBox = false, TopMost = true,
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Font = new Font("Segoe UI", 9.5F)
            })
            {
                var contenido = new FlowLayoutPanel {
                    FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false,
                    Padding = new Padding(18)
                };
                contenido.Controls.Add(new Label {
                    Text = Localizacion.T("Al salir se desfijarán las ventanas que sigan fijadas. ¿Quieres salir?"),
                    AutoSize = true, MaximumSize = new Size(330, 0)
                });
                var omitir = new CheckBox { Text = Localizacion.T("No volver a mostrar esta advertencia"), AutoSize = true };
                contenido.Controls.Add(omitir);
                var acciones = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
                var salir = new Button { Text = Localizacion.T("Salir y desfijar"), AutoSize = true, DialogResult = DialogResult.OK };
                var cancelar = new Button { Text = Localizacion.T("Cancelar"), AutoSize = true, DialogResult = DialogResult.Cancel };
                acciones.Controls.Add(salir);
                acciones.Controls.Add(cancelar);
                contenido.Controls.Add(acciones);
                dialogo.Controls.Add(contenido);
                dialogo.AcceptButton = cancelar;
                dialogo.CancelButton = cancelar;
                dialogo.ActiveControl = cancelar;
                Estilo.Aplicar(dialogo);
                bool confirmado = dialogo.ShowDialog() == DialogResult.OK;
                omitirEnAdelante = confirmado && omitir.Checked;
                return confirmado;
            }
        }

        public void AsignarTray(NotifyIcon icono) { trayIcon = icono; }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Nativo.UnregisterHotKey(Handle, HOTKEY_ID);
            base.OnFormClosing(e);
        }
    }

    // Ventanita que explica en una frase que hace el programa. Sale al abrirlo, salvo que se
    // marque "No volver a mostrar" (se guarda en HKCU\Software\Utilidades\<programa>).
    // Es la misma clase en todas las utilidades "de bandeja": si se cambia, cambiarla en todas.
    class Bienvenida : Form
    {
        static Bienvenida abierta;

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

        internal static void MostrarAcercaDe(Form propietario)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Fijar ventana"),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = propietario == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent,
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
                    Text = Localizacion.T("Mantiene una ventana por encima de las demás mediante Ctrl + Alt + T.\r\n\r\n")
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
                if (propietario == null) dialogo.ShowDialog();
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Fijar ventana"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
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
            btnOk.Location = new Point(280, y);
            btnOk.Click += delegate { Close(); };
            Controls.Add(btnOk);
            AcceptButton = btnOk;

            ClientSize = new Size(410, y + 88);
            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 114, ClientSize.Height - 41),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += delegate { MostrarAcercaDe(this); };
            Controls.Add(acerca);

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

    public static class ProgramaFijarVentana
    {
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(37, 99, 235);

            VentanaOculta oculta = new VentanaOculta();
            oculta.Show();

            NotifyIcon trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Text = Localizacion.T("Fijar Ventana - Ctrl+Alt+T");
            trayIcon.Visible = true;
            oculta.AsignarTray(trayIcon);

            string explicacion = Localizacion.T("Pulsa Ctrl + Alt + T y la ventana que estés usando se queda siempre por encima de las demás.\n\n") +
                Localizacion.T("Vuelve a pulsarlo sobre ella para soltarla. Un marco verde o rojo te confirma el cambio.");

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("¿Qué hace esto?"), null, delegate { Bienvenida.Mostrar("FijarVentana", Localizacion.T("Fijar ventana"), Localizacion.Vista(explicacion), trayIcon, false); });
            menu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem info = new ToolStripMenuItem(Localizacion.T("Atajo: Ctrl + Alt + T"));
            info.Enabled = false;
            menu.Items.Add(info);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Acerca de…"), null, delegate { Bienvenida.MostrarAcercaDe(null); });
            menu.Items.Add(Localizacion.T("Salir"), null, delegate { oculta.Salir(); });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);
            trayIcon.DoubleClick += delegate { Bienvenida.Mostrar("FijarVentana", Localizacion.T("Fijar ventana"), Localizacion.Vista(explicacion), trayIcon, false); };

            if (Bienvenida.DebeMostrarse("FijarVentana")) Bienvenida.Mostrar("FijarVentana", Localizacion.T("Fijar ventana"), Localizacion.Vista(explicacion), trayIcon, true);
            Application.Run();
        }
    }
}
