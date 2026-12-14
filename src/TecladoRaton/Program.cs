using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TecladoRatonApp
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
        public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")] public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll")] public static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")] public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll")] public static extern IntPtr GetModuleHandle(string lpModuleName);
        [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public const int WH_KEYBOARD_LL = 13;
        public const int WH_MOUSE_LL = 14;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_HOTKEY = 0x0312;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;
        public const int VK_SHIFT = 0x10;
        public const int VK_Q = 0x51;

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT { public uint vkCode; public uint scanCode; public uint flags; public uint time; public IntPtr dwExtraInfo; }
    }

    // Ventana invisible: duena de los hooks globales y del atajo para reactivar el raton.
    public class VentanaOculta : Form
    {
        IntPtr hookTeclado = IntPtr.Zero;
        IntPtr hookRaton = IntPtr.Zero;
        Nativo.HookProc delegadoTeclado;
        Nativo.HookProc delegadoRaton;

        const int HOTKEY_RATON_ID = 1;
        public string AtajoRaton { get; private set; }
        public string InstruccionRaton { get { return Localizacion.T("Pulsa ") + Localizacion.Vista(AtajoRaton) + Localizacion.T(" para reactivar el ratón."); } }
        const uint MOD_CONTROL = 0x0002;
        const uint MOD_ALT = 0x0001;
        const uint MOD_SHIFT = 0x0004;

        public event EventHandler EstadoCambiado;

        public IntPtr HandleHookTeclado { get { return hookTeclado; } }
        public IntPtr HandleHookRaton { get { return hookRaton; } }
        public bool TecladoDesactivado { get { return hookTeclado != IntPtr.Zero; } }
        public bool RatonDesactivado { get { return hookRaton != IntPtr.Zero; } }

        public VentanaOculta()
        {
            ShowInTaskbar = false;
            WindowState = FormWindowState.Minimized;
            Opacity = 0;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Size = new Size(1, 1);
            Load += delegate { Hide(); };

            delegadoTeclado = HookTeclado;
            delegadoRaton = HookRaton;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Nativo.WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_RATON_ID)
            {
                ReactivarRaton();
            }
            base.WndProc(ref m);
        }

        void Avisar()
        {
            if (EstadoCambiado != null) EstadoCambiado(this, EventArgs.Empty);
        }

        public void DesactivarTeclado()
        {
            if (RatonDesactivado) return; // seguridad: nunca los dos a la vez
            if (hookTeclado != IntPtr.Zero) return;
            ctrlAbajo = altAbajo = shiftAbajo = false;
            hookTeclado = Nativo.SetWindowsHookEx(Nativo.WH_KEYBOARD_LL, delegadoTeclado, Nativo.GetModuleHandle(null), 0);
            Avisar();
        }

        public void ReactivarTeclado()
        {
            if (hookTeclado != IntPtr.Zero)
            {
                Nativo.UnhookWindowsHookEx(hookTeclado);
                hookTeclado = IntPtr.Zero;
            }
            Avisar();
        }

        bool RegistrarAtajoRaton()
        {
            return AtajoRaton != null
                || ProbarAtajo(MOD_CONTROL | MOD_ALT, Keys.M, "Ctrl + Alt + M")
                || ProbarAtajo(MOD_CONTROL | MOD_ALT | MOD_SHIFT, Keys.M, Localizacion.T("Ctrl + Alt + Mayús + M"))
                || ProbarAtajo(MOD_CONTROL | MOD_ALT | MOD_SHIFT, Keys.F9, Localizacion.T("Ctrl + Alt + Mayús + F9"));
        }

        bool ProbarAtajo(uint modificadores, Keys tecla, string nombre)
        {
            if (!Nativo.RegisterHotKey(Handle, HOTKEY_RATON_ID, modificadores, (uint)tecla)) return false;
            AtajoRaton = nombre;
            return true;
        }

        void LiberarAtajoRaton()
        {
            if (AtajoRaton == null) return;
            Nativo.UnregisterHotKey(Handle, HOTKEY_RATON_ID);
            AtajoRaton = null;
        }

        public void AlternarTeclado()
        {
            if (TecladoDesactivado) ReactivarTeclado();
            else DesactivarTeclado();
        }

        public void AlternarRaton()
        {
            if (RatonDesactivado) ReactivarRaton();
            else DesactivarRaton();
        }

        public void DesactivarRaton()
        {
            if (TecladoDesactivado) return; // seguridad: nunca los dos a la vez
            if (hookRaton != IntPtr.Zero) return;
            if (!RegistrarAtajoRaton())
            {
                MessageBox.Show(Localizacion.T("Los atajos para recuperar el ratón están ocupados. El ratón sigue activo."),
                    ProgramaTecladoRaton.Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            hookRaton = Nativo.SetWindowsHookEx(Nativo.WH_MOUSE_LL, delegadoRaton, Nativo.GetModuleHandle(null), 0);
            if (!RatonDesactivado)
            {
                LiberarAtajoRaton();
                MessageBox.Show(Localizacion.T("No se pudo desactivar el ratón."), ProgramaTecladoRaton.Titulo,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Avisar();
        }

        public void ReactivarRaton()
        {
            if (hookRaton != IntPtr.Zero)
            {
                Nativo.UnhookWindowsHookEx(hookRaton);
                hookRaton = IntPtr.Zero;
            }
            LiberarAtajoRaton();
            Avisar();
        }

        // El propio hook lleva la cuenta de que modificadores estan pulsados, en vez de
        // fiarse de GetAsyncKeyState (que en algunos entornos no refleja a tiempo lo que
        // acaba de pasar por el propio hook).
        bool ctrlAbajo = false, altAbajo = false, shiftAbajo = false;

        static bool EsControl(uint vk) { return vk == 0x11 || vk == 0xA2 || vk == 0xA3; } // VK_CONTROL, L/RCONTROL
        static bool EsAlt(uint vk) { return vk == 0x12 || vk == 0xA4 || vk == 0xA5; } // VK_MENU, L/RMENU
        static bool EsShift(uint vk) { return vk == 0x10 || vk == 0xA0 || vk == 0xA1; } // VK_SHIFT, L/RSHIFT

        IntPtr HookTeclado(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                Nativo.KBDLLHOOKSTRUCT info = (Nativo.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Nativo.KBDLLHOOKSTRUCT));
                bool esKeyDown = (wParam == (IntPtr)Nativo.WM_KEYDOWN) || (wParam == (IntPtr)Nativo.WM_SYSKEYDOWN);

                if (EsControl(info.vkCode)) ctrlAbajo = esKeyDown;
                else if (EsAlt(info.vkCode)) altAbajo = esKeyDown;
                else if (EsShift(info.vkCode)) shiftAbajo = esKeyDown;
                else if (esKeyDown && info.vkCode == Nativo.VK_Q && ctrlAbajo && altAbajo && shiftAbajo)
                {
                    // Atajo de emergencia: SIEMPRE reactiva el teclado, pase lo que pase.
                    BeginInvoke(new Action(ReactivarTeclado));
                }

                return (IntPtr)1; // Mientras esta "desactivado", se traga todo lo demas.
            }
            return Nativo.CallNextHookEx(hookTeclado, nCode, wParam, lParam);
        }

        IntPtr HookRaton(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                return (IntPtr)1; // Se traga clics, movimiento y rueda mientras esta desactivado.
            }
            return Nativo.CallNextHookEx(hookRaton, nCode, wParam, lParam);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            ReactivarTeclado();
            ReactivarRaton();
            base.OnFormClosing(e);
        }
    }

    // Ventanita que explica en una frase que hace el programa. Sale al abrirlo, salvo que se
    // marque "No volver a mostrar" (se guarda en HKCU\Software\Utilidades\<programa>).
    // Es la misma clase en todas las utilidades "de bandeja": si se cambia, cambiarla en todas.
    class Bienvenida : Form
    {
        static Bienvenida abierta;
        readonly VentanaOculta controles;
        readonly Button btnTeclado;
        readonly Button btnRaton;
        readonly Label estado;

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

        public static void Mostrar(string programa, string titulo, string explicacion, VentanaOculta controles)
        {
            if (abierta != null && !abierta.IsDisposed) { abierta.Activate(); return; }
            abierta = new Bienvenida(programa, titulo, explicacion, controles);
            abierta.Show();
            abierta.Activate();
        }

        Bienvenida(string programa, string titulo, string explicacion, VentanaOculta controles)
        {
            this.controles = controles;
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
            btnOk.Location = new Point(280, y + 107);
            btnOk.Click += delegate { Close(); };
            Controls.Add(btnOk);
            AcceptButton = btnOk;

            btnTeclado = new Button { Location = new Point(20, y + 34), Size = new Size(180, 32) };
            btnTeclado.Click += delegate { controles.AlternarTeclado(); };
            Controls.Add(btnTeclado);

            btnRaton = new Button { Location = new Point(210, y + 34), Size = new Size(180, 32) };
            btnRaton.Click += delegate { controles.AlternarRaton(); };
            Controls.Add(btnRaton);

            estado = new Label { Location = new Point(20, y + 73), Size = new Size(370, 28) };
            Controls.Add(estado);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"), Location = new Point(170, y + 107), Size = new Size(100, 34)
            };
            acerca.Click += ProgramaTecladoRaton.MostrarAcercaDe;
            Controls.Add(acerca);

            ClientSize = new Size(410, y + 157);
            Estilo.PonerCabecera(this, titulo, null);
            Estilo.Principal(btnOk);
            Estilo.Aplicar(this);
            controles.EstadoCambiado += ActualizarEstado;
            Localizacion.CuandoCambie(this, delegate { ActualizarEstado(this, EventArgs.Empty); });
            ActualizarEstado(this, EventArgs.Empty);
            FormClosed += delegate {
                controles.EstadoCambiado -= ActualizarEstado;
                Recordar(programa, chkNoMostrar.Checked);
            };
        }

        void ActualizarEstado(object sender, EventArgs e)
        {
            btnTeclado.Text = controles.TecladoDesactivado ? Localizacion.T("Reactivar teclado") : Localizacion.T("Desactivar teclado");
            btnRaton.Text = controles.RatonDesactivado ? Localizacion.T("Reactivar ratón") : Localizacion.T("Desactivar ratón");
            btnTeclado.Enabled = !controles.RatonDesactivado;
            btnRaton.Enabled = !controles.TecladoDesactivado;
            estado.Text = controles.RatonDesactivado ? controles.InstruccionRaton
                : controles.TecladoDesactivado ? Localizacion.T("Pulsa Ctrl + Alt + Mayús + Q para reactivar el teclado.")
                : "";
        }
    }

    public static class ProgramaTecladoRaton
    {
        internal static string Titulo { get { return Localizacion.T("Desactivar teclado o ratón"); } }
        internal static void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de ") + Titulo,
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
                    Text = Localizacion.T("Pausa temporalmente el teclado o el ratón.\r\n\r\n")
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
                var control = sender as Control;
                var propietario = control == null ? null : control.FindForm();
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Titulo,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(91, 107, 127);


            VentanaOculta oculta = new VentanaOculta();
            oculta.Show();

            NotifyIcon trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Visible = true;

            ContextMenuStrip menu = new ContextMenuStrip();

            ToolStripMenuItem itemTeclado = new ToolStripMenuItem();
            itemTeclado.Click += delegate
            {
                oculta.AlternarTeclado();
            };
            menu.Items.Add(itemTeclado);

            ToolStripMenuItem itemRaton = new ToolStripMenuItem();
            itemRaton.Click += delegate
            {
                oculta.AlternarRaton();
            };
            menu.Items.Add(itemRaton);

            menu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem itemInfo = new ToolStripMenuItem(Localizacion.T("Emergencia: Ctrl+Alt+Mayus+Q reactiva el teclado"));
            itemInfo.Enabled = false;
            menu.Items.Add(itemInfo);
            ToolStripMenuItem itemInfo2 = new ToolStripMenuItem(Localizacion.T("El atajo del ratón se indica al pausarlo"));
            itemInfo2.Enabled = false;
            menu.Items.Add(itemInfo2);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Acerca de…"), null, MostrarAcercaDe);
            menu.Items.Add(Localizacion.T("Salir"), null, delegate
            {
                oculta.ReactivarTeclado();
                oculta.ReactivarRaton();
                trayIcon.Visible = false;
                Application.Exit();
            });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);

            bool ratonEstabaDesactivado = false;
            EventHandler actualizar = delegate
            {
                itemTeclado.Text = oculta.TecladoDesactivado ? Localizacion.T("Reactivar teclado") : Localizacion.T("Desactivar teclado");
                itemTeclado.Enabled = !oculta.RatonDesactivado;
                itemRaton.Text = oculta.RatonDesactivado ? Localizacion.T("Reactivar raton") : Localizacion.T("Desactivar raton");
                itemRaton.Enabled = !oculta.TecladoDesactivado;
                trayIcon.Text = Localizacion.T("Teclado: ") + (oculta.TecladoDesactivado ? Localizacion.T("desactivado") : Localizacion.T("activo"))
                    + Localizacion.T(" | Ratón: ") + (oculta.RatonDesactivado ? Localizacion.T("desactivado") : Localizacion.T("activo"));
                itemInfo2.Text = oculta.RatonDesactivado ? oculta.InstruccionRaton : Localizacion.T("El atajo del ratón se indica al pausarlo");
                if (oculta.RatonDesactivado && !ratonEstabaDesactivado)
                    trayIcon.ShowBalloonTip(5000, Localizacion.T("Ratón desactivado"), oculta.InstruccionRaton, ToolTipIcon.Info);
                ratonEstabaDesactivado = oculta.RatonDesactivado;
            };
            oculta.EstadoCambiado += actualizar;
            Localizacion.CuandoCambie(trayIcon, delegate { actualizar(null, EventArgs.Empty); });
            actualizar(null, EventArgs.Empty);

            string explicacion = Localizacion.T("Usa los botones para pausar temporalmente el teclado o el ratón, uno cada vez.\r\n\r\n") +
                Localizacion.T("Para reactivar el teclado, usa Ctrl + Alt + Mayús + Q. Al pausar el ratón se indica su atajo.");
            Action mostrar = delegate { Bienvenida.Mostrar("TecladoRaton", Titulo, Localizacion.Vista(explicacion), oculta); };
            menu.Items.Insert(0, new ToolStripSeparator());
            menu.Items.Insert(0, new ToolStripMenuItem(Localizacion.T("Mostrar ventana"), null, delegate { mostrar(); }));
            trayIcon.DoubleClick += delegate { mostrar(); };

            if (Bienvenida.DebeMostrarse("TecladoRaton")) mostrar();
            Application.Run();
        }
    }
}
