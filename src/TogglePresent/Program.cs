using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace TogglePresentApp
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

    // --- Interfaces COM minimas para controlar el volumen del sistema (Core Audio) ---
    [Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDevice
    {
        int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
    }

    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDeviceEnumerator
    {
        int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IntPtr ppDevices);
        int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
    }

    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    class MMDeviceEnumeratorComObject { }

    [Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioEndpointVolume
    {
        int NotImpl1();
        int NotImpl2();
        int GetChannelCount(out int pnChannelCount);
        int SetMasterVolumeLevel(float fLevelDB, ref Guid pguidEventContext);
        int SetMasterVolumeLevelScalar(float fLevel, ref Guid pguidEventContext);
        int GetMasterVolumeLevel(out float pfLevelDB);
        int GetMasterVolumeLevelScalar(out float pfLevel);
        int SetChannelVolumeLevel(int nChannel, float fLevelDB, ref Guid pguidEventContext);
        int SetChannelVolumeLevelScalar(int nChannel, float fLevel, ref Guid pguidEventContext);
        int GetChannelVolumeLevel(int nChannel, out float pfLevelDB);
        int GetChannelVolumeLevelScalar(int nChannel, out float pfLevel);
        int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid pguidEventContext);
        int GetMute(out bool pbMute);
    }

    static class VolumeControl
    {
        static IAudioEndpointVolume ObtenerEndpoint()
        {
            IMMDeviceEnumerator enumerador = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
            IMMDevice dispositivo;
            enumerador.GetDefaultAudioEndpoint(0 /* eRender */, 1 /* eMultimedia */, out dispositivo);
            Guid iidIAudioEndpointVolume = typeof(IAudioEndpointVolume).GUID;
            object o;
            dispositivo.Activate(ref iidIAudioEndpointVolume, 0 /* CLSCTX_INPROC_SERVER */, IntPtr.Zero, out o);
            return (IAudioEndpointVolume)o;
        }

        public static bool ObtenerMute()
        {
            try
            {
                bool m;
                ObtenerEndpoint().GetMute(out m);
                return m;
            }
            catch { return false; }
        }

        public static void EstablecerMute(bool mute)
        {
            try
            {
                Guid ctx = Guid.Empty;
                ObtenerEndpoint().SetMute(mute, ref ctx);
            }
            catch { }
        }
    }

    // --- Ocultar/mostrar los iconos del escritorio ---
    static class EscritorioIconos
    {
        [DllImport("user32.dll")]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        [DllImport("user32.dll")]
        static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);
        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        const int SW_HIDE = 0;
        const int SW_SHOW = 5;

        static IntPtr ObtenerListViewEscritorio()
        {
            IntPtr progman = FindWindow("Progman", null);
            IntPtr defView = FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);

            if (defView == IntPtr.Zero)
            {
                // En algunos sistemas (fondo con Spotlight, varios monitores) la vista
                // del escritorio vive en una ventana "WorkerW" en vez de en Progman.
                EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
                {
                    IntPtr posible = FindWindowEx(hWnd, IntPtr.Zero, "SHELLDLL_DefView", null);
                    if (posible != IntPtr.Zero)
                    {
                        defView = posible;
                        return false;
                    }
                    return true;
                }, IntPtr.Zero);
            }

            if (defView == IntPtr.Zero) return IntPtr.Zero;
            return FindWindowEx(defView, IntPtr.Zero, "SysListView32", null);
        }

        public static void Ocultar()
        {
            IntPtr lv = ObtenerListViewEscritorio();
            if (lv != IntPtr.Zero) ShowWindow(lv, SW_HIDE);
        }

        public static void Mostrar()
        {
            IntPtr lv = ObtenerListViewEscritorio();
            if (lv != IntPtr.Zero) ShowWindow(lv, SW_SHOW);
        }
    }

    // --- Notificaciones (toasts) ---
    static class Notificaciones
    {
        const string Ruta = "Software\\Microsoft\\Windows\\CurrentVersion\\PushNotifications";
        const string Valor = "ToastEnabled";

        public static int LeerValorActual()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Ruta))
                {
                    if (k == null) return 1;
                    object v = k.GetValue(Valor);
                    if (v == null) return 1;
                    return (int)v;
                }
            }
            catch { return 1; }
        }

        public static void Establecer(int valor)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Ruta))
                {
                    k.SetValue(Valor, valor, RegistryValueKind.DWord);
                }
            }
            catch { }
        }
    }

    // --- Minimizar / restaurar todas las ventanas (como "Mostrar escritorio") ---
    static class Ventanas
    {
        public static void MinimizarTodas()
        {
            try
            {
                Type tipo = Type.GetTypeFromProgID("Shell.Application");
                object shell = Activator.CreateInstance(tipo);
                tipo.InvokeMember("MinimizeAll", BindingFlags.InvokeMethod, null, shell, null);
            }
            catch { }
        }

        public static void RestaurarTodas()
        {
            try
            {
                Type tipo = Type.GetTypeFromProgID("Shell.Application");
                object shell = Activator.CreateInstance(tipo);
                tipo.InvokeMember("UndoMinimizeALL", BindingFlags.InvokeMethod, null, shell, null);
            }
            catch { }
        }
    }

    // --- Fondo de escritorio ---
    static class FondoEscritorio
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        const int SPI_SETDESKWALLPAPER = 20;
        const int SPIF_UPDATEINIFILE = 0x01;
        const int SPIF_SENDCHANGE = 0x02;

        public static string ObtenerActual()
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop"))
                return k == null ? "" : Convert.ToString(k.GetValue("WallPaper", ""));
        }

        public static void Establecer(string rutaImagen)
        {
            if (SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, rutaImagen, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE) == 0)
                throw new System.ComponentModel.Win32Exception();
        }

        public static string Preparar(string imagen)
        {
            string ruta = Path.Combine(Path.GetTempPath(), "modo-presentacion-" + Guid.NewGuid().ToString("N") + ".bmp");
            try
            {
                using (Bitmap bmp = imagen == null ? new Bitmap(1920, 1080) : new Bitmap(imagen))
                {
                    if (imagen == null)
                        using (Graphics g = Graphics.FromImage(bmp)) g.Clear(Color.FromArgb(32, 34, 38));
                    bmp.Save(ruta, System.Drawing.Imaging.ImageFormat.Bmp);
                }
                return ruta;
            }
            catch
            {
                BorrarTemporal(ruta);
                throw;
            }
        }

        public static void BorrarTemporal(string ruta)
        {
            if (ruta == null) return;
            try { File.Delete(ruta); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    public class MainForm : Form
    {
        CheckBox chkIconos, chkNotificaciones, chkAudio, chkVentanas, chkFondo;
        Button btnToggle, btnElegirFondo, btnFondoGris;
        Label lblFondo;
        ToolStripMenuItem itemRestaurar;
        string imagenElegida;
        string fondoTemporal;
        static string AvisoRestaurar { get { return Localizacion.T("Para restaurar las ventanas, haz clic derecho en el icono de Modo presentación junto al reloj de Windows y elige Restaurar todo. Si el icono está oculto, pulsa primero la flecha junto al reloj."); } }
        Label lblEstado;
        NotifyIcon trayIcon;

        bool activo = false;

        // Estados originales guardados para poder restaurar con precision.
        bool muteOriginal = false;
        int toastOriginal = 1;
        string wallpaperOriginal = "";

        public MainForm()
        {
            Text = Localizacion.T("Modo presentación");
            ClientSize = new Size(440, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);
            TopMost = true;

            Label lblTitulo = new Label();
            lblTitulo.Text = Localizacion.T("Modo presentación");
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 16);
            Controls.Add(lblTitulo);

            Label lblSub = new Label();
            lblSub.Text = Localizacion.T("Prepara tu PC para presentar con un clic");
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(20, 46);
            Controls.Add(lblSub);

            int y = 80;
            chkIconos = CrearCheck(Localizacion.T("Ocultar iconos del escritorio"), y); y += 28;
            chkNotificaciones = CrearCheck(Localizacion.T("Silenciar notificaciones"), y); y += 28;
            chkAudio = CrearCheck(Localizacion.T("Silenciar audio"), y); y += 28;
            chkVentanas = CrearCheck(Localizacion.T("Minimizar ventanas abiertas"), y); y += 28;
            chkFondo = CrearCheck(Localizacion.T("Cambiar fondo de pantalla"), y); y += 28;

            btnElegirFondo = new Button {
                Text = Localizacion.T("Elegir imagen…"), Location = new Point(24, y), Size = new Size(140, 30)
            };
            btnElegirFondo.Click += ElegirFondo;
            Controls.Add(btnElegirFondo);
            btnFondoGris = new Button {
                Text = Localizacion.T("Usar gris"), Location = new Point(174, y), Size = new Size(100, 30), Enabled = false
            };
            btnFondoGris.Click += delegate { SeleccionarFondo(null); };
            Controls.Add(btnFondoGris);
            lblFondo = new Label {
                Text = Localizacion.T("Fondo gris"), Location = new Point(24, y + 36), Size = new Size(392, 22), AutoEllipsis = true
            };
            Controls.Add(lblFondo);
            Localizacion.NoTraducir(lblFondo);
            Localizacion.CuandoCambie(this, delegate { SeleccionarFondo(imagenElegida); });
            chkFondo.CheckedChanged += delegate { ActualizarOpcionesFondo(); };
            y += 55;

            btnToggle = new Button();
            btnToggle.Text = Localizacion.T("Activar modo presentación");
            btnToggle.Location = new Point(20, y + 10);
            btnToggle.Size = new Size(400, 42);
            btnToggle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            Estilo.Principal(btnToggle);
            btnToggle.ForeColor = Color.White;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.Click += BtnToggle_Click;
            Controls.Add(btnToggle);

            lblEstado = new Label();
            lblEstado.MaximumSize = new Size(280, 0);
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = Color.DimGray;
            lblEstado.Location = new Point(22, y + 58);
            Controls.Add(lblEstado);

            ClientSize = new Size(ClientSize.Width, y + 122);
            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 114, ClientSize.Height - 41),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            Estilo.PonerCabecera(this, Localizacion.T("Modo presentación"), Localizacion.T("Prepara tu PC para presentar con un clic"), lblTitulo, lblSub);
            Estilo.Principal(btnToggle);
            Estilo.Aplicar(this);
            trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Text = Localizacion.T("Modo presentación");
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { Show(); WindowState = FormWindowState.Normal; Activate(); };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("Mostrar"), null, delegate { Show(); WindowState = FormWindowState.Normal; Activate(); });
            itemRestaurar = new ToolStripMenuItem(Localizacion.T("Restaurar todo"), null, delegate { Restaurar(); });
            itemRestaurar.Enabled = false;
            menu.Items.Add(itemRestaurar);
            menu.Items.Add(Localizacion.T("Salir"), null, delegate { Close(); });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);

            Resize += delegate
            {
                if (WindowState == FormWindowState.Minimized) Hide();
            };
        }

        CheckBox CrearCheck(string texto, int y)
        {
            CheckBox c = new CheckBox();
            c.Text = texto;
            c.Checked = true;
            c.AutoSize = true;
            c.Location = new Point(24, y);
            Controls.Add(c);
            return c;
        }

        void BtnToggle_Click(object sender, EventArgs e)
        {
            if (!activo)
                Activar();
            else
                Restaurar();
        }

        void Activar()
        {
            if (chkVentanas.Checked && MessageBox.Show(this, AvisoRestaurar + Localizacion.T("\r\n\r\n¿Activar el modo presentación?"),
                Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Information) != DialogResult.OK) return;

            if (chkFondo.Checked)
            {
                try
                {
                    wallpaperOriginal = FondoEscritorio.ObtenerActual();
                    fondoTemporal = FondoEscritorio.Preparar(imagenElegida);
                    FondoEscritorio.Establecer(fondoTemporal);
                }
                catch (Exception ex)
                {
                    FondoEscritorio.BorrarTemporal(fondoTemporal);
                    fondoTemporal = null;
                    MessageBox.Show(this, Localizacion.T("No se pudo aplicar el fondo de pantalla.\r\n") + ex.Message,
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (chkIconos.Checked) EscritorioIconos.Ocultar();

            if (chkNotificaciones.Checked)
            {
                toastOriginal = Notificaciones.LeerValorActual();
                Notificaciones.Establecer(0);
            }

            if (chkAudio.Checked)
            {
                muteOriginal = VolumeControl.ObtenerMute();
                VolumeControl.EstablecerMute(true);
            }

            activo = true;
            itemRestaurar.Enabled = true;
            btnToggle.Text = Localizacion.T("Restaurar todo");
            Estilo.Plano(btnToggle, Color.FromArgb(190, 70, 70));
            HabilitarChecks(false);
            lblEstado.Text = Localizacion.T("Modo presentación activado.");

            if (chkVentanas.Checked) Ventanas.MinimizarTodas();
        }

        void Restaurar()
        {
            if (fondoTemporal != null)
            {
                try
                {
                    FondoEscritorio.Establecer(wallpaperOriginal);
                    FondoEscritorio.BorrarTemporal(fondoTemporal);
                    fondoTemporal = null;
                }
                catch (System.ComponentModel.Win32Exception ex)
                {
                    MessageBox.Show(Localizacion.T("No se pudo restaurar el fondo de pantalla. Puedes volver a intentarlo.\r\n") + ex.Message,
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (chkIconos.Checked) EscritorioIconos.Mostrar();
            if (chkNotificaciones.Checked) Notificaciones.Establecer(toastOriginal);
            if (chkAudio.Checked) VolumeControl.EstablecerMute(muteOriginal);
            if (chkVentanas.Checked) Ventanas.RestaurarTodas();

            activo = false;
            itemRestaurar.Enabled = false;
            btnToggle.Text = Localizacion.T("Activar modo presentación");
            Estilo.Principal(btnToggle);
            HabilitarChecks(true);
            lblEstado.Text = Localizacion.T("Todo restaurado.");
        }

        void HabilitarChecks(bool valor)
        {
            chkIconos.Enabled = valor;
            chkNotificaciones.Enabled = valor;
            chkAudio.Enabled = valor;
            chkVentanas.Enabled = valor;
            chkFondo.Enabled = valor;
            ActualizarOpcionesFondo();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (activo) Restaurar();
            if (activo && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            base.OnFormClosing(e);
            if (!e.Cancel) trayIcon.Dispose();
        }

        void ElegirFondo(object sender, EventArgs e)
        {
            using (var selector = new OpenFileDialog {
                Title = Localizacion.T("Elige un fondo de pantalla"),
                Filter = Localizacion.T("Imágenes (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp")
            })
            {
                if (selector.ShowDialog(this) == DialogResult.OK) SeleccionarFondo(selector.FileName);
            }
        }

        void SeleccionarFondo(string ruta)
        {
            imagenElegida = ruta;
            lblFondo.Text = ruta == null ? Localizacion.T("Fondo gris") : Path.GetFileName(ruta);
            ActualizarOpcionesFondo();
        }

        void ActualizarOpcionesFondo()
        {
            btnElegirFondo.Enabled = !activo && chkFondo.Checked;
            btnFondoGris.Enabled = btnElegirFondo.Enabled && imagenElegida != null;
        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Modo presentación"),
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
                    Text = Localizacion.T("Prepara el escritorio de Windows para presentar.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Modo presentación"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(79, 70, 229);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
