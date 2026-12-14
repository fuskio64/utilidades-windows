using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace RemapeadorTeclasApp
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
        [DllImport("user32.dll")] public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll", SetLastError = true)] public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        public const int WH_KEYBOARD_LL = 13;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const uint INPUT_KEYBOARD = 1;
        public const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        public const uint KEYEVENTF_KEYUP = 0x0002;
        public const uint LLKHF_INJECTED = 0x10;

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT { public uint vkCode; public uint scanCode; public uint flags; public uint time; public IntPtr dwExtraInfo; }

        // OJO: la union de INPUT tiene que incluir MOUSEINPUT (su miembro mas grande). Sin el,
        // el struct mide 32 bytes en vez de 40 en x64 y SendInput lo rechaza entero (error 87):
        // ese era el fallo por el que la primera version "se tragaba" la tecla y no enviaba nada.
        [StructLayout(LayoutKind.Explicit)]
        public struct INPUT
        {
            [FieldOffset(0)] public uint type;
            [FieldOffset(8)] public MOUSEINPUT mi;
            [FieldOffset(8)] public KEYBDINPUT ki;
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        // Teclas que en el teclado real llevan el prefijo "extendido" (flechas, Inicio, Fin...).
        // Sin esta marca, Windows las interpreta como las del teclado numerico.
        static bool EsExtendida(ushort vk)
        {
            switch (vk)
            {
                case 0x21: case 0x22: case 0x23: case 0x24: // RePag, AvPag, Fin, Inicio
                case 0x25: case 0x26: case 0x27: case 0x28: // flechas
                case 0x2C: case 0x2D: case 0x2E:            // ImprPant, Insert, Supr
                case 0x5B: case 0x5C: case 0x5D:            // Windows izq/dcha, Menu
                case 0x6F: case 0x90:                       // "/" del numerico, BloqNum
                case 0xA3: case 0xA5:                       // Ctrl dcho, Alt Gr
                    return true;
            }
            return false;
        }

        public static uint EnviarTecla(ushort vk, bool arriba)
        {
            INPUT[] inputs = new INPUT[1];
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].ki.wVk = vk;
            inputs[0].ki.wScan = (ushort)MapVirtualKey(vk, 0);
            inputs[0].ki.dwFlags = (arriba ? KEYEVENTF_KEYUP : 0) | (EsExtendida(vk) ? KEYEVENTF_EXTENDEDKEY : 0);
            return SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        public static bool EsModificador(uint vk)
        {
            return vk == 0x10 || vk == 0x11 || vk == 0x12 || (vk >= 0xA0 && vk <= 0xA5);
        }

        // Nombre legible de una tecla ("1" en vez de "D1", "Enter" en vez de "Return"...).
        public static string NombreTecla(int vk)
        {
            switch (vk)
            {
                case 0x08: return Localizacion.T("Retroceso");
                case 0x09: return "Tab";
                case 0x0D: return "Enter";
                case 0x10: return Localizacion.T("Mayus");
                case 0x11: return "Ctrl";
                case 0x12: return "Alt";
                case 0x13: return Localizacion.T("Pausa");
                case 0x14: return Localizacion.T("Bloq Mayus");
                case 0x1B: return "Esc";
                case 0x20: return Localizacion.T("Espacio");
                case 0x21: return Localizacion.T("RePag");
                case 0x22: return Localizacion.T("AvPag");
                case 0x23: return Localizacion.T("Fin");
                case 0x24: return Localizacion.T("Inicio");
                case 0x25: return Localizacion.T("Flecha izq.");
                case 0x26: return Localizacion.T("Flecha arriba");
                case 0x27: return Localizacion.T("Flecha dcha.");
                case 0x28: return Localizacion.T("Flecha abajo");
                case 0x2C: return Localizacion.T("Impr Pant");
                case 0x2D: return "Insert";
                case 0x2E: return Localizacion.T("Supr");
                case 0x5B: return Localizacion.T("Windows izq.");
                case 0x5C: return Localizacion.T("Windows dcha.");
                case 0x5D: return Localizacion.T("Menu");
                case 0xA0: return Localizacion.T("Mayus izq.");
                case 0xA1: return Localizacion.T("Mayus dcha.");
                case 0xA2: return Localizacion.T("Ctrl izq.");
                case 0xA3: return Localizacion.T("Ctrl dcho.");
                case 0xA4: return "Alt";
                case 0xA5: return "Alt Gr";
            }
            if (vk >= 0x30 && vk <= 0x39) return ((char)vk).ToString();
            if (vk >= 0x41 && vk <= 0x5A) return ((char)vk).ToString();
            if (vk >= 0x60 && vk <= 0x69) return "Num " + (vk - 0x60);
            if (vk >= 0x70 && vk <= 0x87) return "F" + (vk - 0x6F);
            uint c = MapVirtualKey((uint)vk, 2) & 0x7FFF; // el caracter que escribe (teclas de signos)
            if (c > 32) return ((char)c).ToString();
            return ((Keys)vk).ToString();
        }
    }

    static class InicioAutomatico
    {
        const string Ruta = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        const string Nombre = "RemapeadorTeclas";

        public static bool EstaActivado()
        {
            try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Ruta)) return k != null && k.GetValue(Nombre) != null; }
            catch { return false; }
        }
        public static void Activar()
        {
            try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Ruta, true)) { if (k != null) k.SetValue(Nombre, "\"" + Application.ExecutablePath + "\""); } }
            catch { }
        }
        public static void Desactivar()
        {
            try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Ruta, true)) { if (k != null && k.GetValue(Nombre) != null) k.DeleteValue(Nombre); } }
            catch { }
        }
    }

    class PasoTecla
    {
        public int Vk;
        public bool Ctrl, Alt, Shift;
        public override string ToString()
        {
            string s = "";
            if (Ctrl) s += "Ctrl+";
            if (Alt) s += "Alt+";
            if (Shift) s += Localizacion.T("Mayus+");
            return s + Nativo.NombreTecla(Vk);
        }
    }

    class Remapeo
    {
        public int OrigenVk;
        public List<PasoTecla> Pasos = new List<PasoTecla>();
    }

    static class Almacen
    {
        static string Carpeta { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RemapeadorTeclas"); } }
        static string Ruta { get { return Path.Combine(Carpeta, "remapeos.dat"); } }

        public static List<Remapeo> Cargar()
        {
            List<Remapeo> lista = new List<Remapeo>();
            if (!File.Exists(Ruta)) return lista;
            try
            {
                foreach (string linea in File.ReadAllLines(Ruta))
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;
                    string[] partes = linea.Split('|');
                    if (partes.Length < 2) continue;
                    Remapeo r = new Remapeo();
                    r.OrigenVk = int.Parse(partes[0]);
                    string[] pasos = partes[1].Split(',');
                    foreach (string p in pasos)
                    {
                        if (string.IsNullOrEmpty(p)) continue;
                        string[] campos = p.Split(':');
                        if (campos.Length < 4) continue;
                        PasoTecla pt = new PasoTecla();
                        pt.Vk = int.Parse(campos[0]);
                        pt.Ctrl = campos[1] == "1";
                        pt.Alt = campos[2] == "1";
                        pt.Shift = campos[3] == "1";
                        r.Pasos.Add(pt);
                    }
                    if (r.Pasos.Count > 0) lista.Add(r);
                }
            }
            catch { }
            return lista;
        }

        public static void Guardar(List<Remapeo> lista)
        {
            try
            {
                if (!Directory.Exists(Carpeta)) Directory.CreateDirectory(Carpeta);
                StringBuilder sb = new StringBuilder();
                foreach (Remapeo r in lista)
                {
                    StringBuilder pasos = new StringBuilder();
                    for (int i = 0; i < r.Pasos.Count; i++)
                    {
                        PasoTecla p = r.Pasos[i];
                        if (i > 0) pasos.Append(",");
                        pasos.Append(p.Vk).Append(':').Append(p.Ctrl ? "1" : "0").Append(':').Append(p.Alt ? "1" : "0").Append(':').Append(p.Shift ? "1" : "0");
                    }
                    sb.AppendLine(r.OrigenVk + "|" + pasos);
                }
                File.WriteAllText(Ruta, sb.ToString());
            }
            catch { }
        }
    }

    public class MainForm : Form
    {
        // La captura de teclas se hace desde el propio hook, no con el KeyDown del formulario:
        // WinForms se come Tab, flechas, Enter o Alt (mueven el foco, pulsan botones...) antes
        // de que lleguen a KeyDown, asi que esas teclas no se podian elegir.
        const int MODO_NORMAL = 0;
        const int MODO_ORIGEN = 1;
        const int MODO_SECUENCIA = 2;

        List<Remapeo> remapeos = new List<Remapeo>();
        Dictionary<int, Remapeo> activos = new Dictionary<int, Remapeo>();

        IntPtr hookTeclado = IntPtr.Zero;
        Nativo.HookProc delegadoHook;

        int modo = MODO_NORMAL;
        int origenCapturado = 0;
        List<PasoTecla> secuenciaCapturada = new List<PasoTecla>();
        bool ctrlAbajo, altAbajo, shiftAbajo;
        // Teclas cuya pulsacion nos hemos tragado: solo nos tragamos su "soltar" si nos
        // tragamos tambien su "pulsar" (si no, Windows creeria que sigue pulsada).
        HashSet<uint> tragadas = new HashSet<uint>();

        Button btnNuevo, btnGuardar, btnCancelar;
        Label lblEstadoCaptura;
        ListView lista;
        CheckBox chkInicio;
        NotifyIcon trayIcon;

        public MainForm()
        {
            Text = Localizacion.T("Remapeador de teclas");
            ClientSize = new Size(468, 510);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            Label lblTitulo = new Label();
            lblTitulo.Text = Localizacion.T("Remapeador de teclas");
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 14);
            Controls.Add(lblTitulo);

            Label lblSub = new Label();
            lblSub.Text = Localizacion.T("Haz que una tecla escriba otra cosa: otra tecla o varias seguidas.");
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(20, 44);
            Controls.Add(lblSub);

            btnNuevo = new Button();
            btnNuevo.Text = Localizacion.T("Nuevo remapeo");
            btnNuevo.Location = new Point(20, 74);
            btnNuevo.Size = new Size(150, 32);
            btnNuevo.Click += delegate { EmpezarCaptura(); };
            Controls.Add(btnNuevo);

            btnGuardar = new Button();
            btnGuardar.Text = Localizacion.T("Guardar");
            btnGuardar.Location = new Point(180, 74);
            btnGuardar.Size = new Size(110, 32);
            btnGuardar.Enabled = false;
            btnGuardar.Click += delegate { TerminarCaptura(true); };
            Controls.Add(btnGuardar);

            btnCancelar = new Button();
            btnCancelar.Text = Localizacion.T("Cancelar");
            btnCancelar.Location = new Point(300, 74);
            btnCancelar.Size = new Size(110, 32);
            btnCancelar.Enabled = false;
            btnCancelar.Click += delegate { TerminarCaptura(false); };
            Controls.Add(btnCancelar);

            lblEstadoCaptura = new Label();
            lblEstadoCaptura.Text = Localizacion.T("Pulsa \"Nuevo remapeo\" para empezar.");
            lblEstadoCaptura.AutoSize = false;
            lblEstadoCaptura.Size = new Size(430, 48);
            lblEstadoCaptura.Location = new Point(20, 112);
            lblEstadoCaptura.ForeColor = Color.DimGray;
            Controls.Add(lblEstadoCaptura);

            lista = new ListView();
            lista.View = View.Details;
            lista.FullRowSelect = true;
            lista.GridLines = true;
            lista.Location = new Point(20, 164);
            lista.Size = new Size(430, 220);
            lista.Columns.Add(Localizacion.T("Tecla original"), 150);
            lista.Columns.Add(Localizacion.T("Hace esto en su lugar"), 260);
            Controls.Add(lista);

            Button btnResetear = new Button();
            btnResetear.Text = Localizacion.T("Quitar el remapeo seleccionado");
            btnResetear.Location = new Point(20, 392);
            btnResetear.Size = new Size(220, 30);
            btnResetear.Click += delegate { ResetearSeleccionado(); };
            Controls.Add(btnResetear);

            chkInicio = new CheckBox();
            chkInicio.Text = Localizacion.T("Iniciar con Windows");
            chkInicio.AutoSize = true;
            chkInicio.Location = new Point(260, 398);
            chkInicio.Checked = InicioAutomatico.EstaActivado();
            if (chkInicio.Checked) InicioAutomatico.Activar(); // Actualiza la ruta si se ha movido el ejecutable.
            chkInicio.CheckedChanged += delegate
            {
                if (chkInicio.Checked) InicioAutomatico.Activar(); else InicioAutomatico.Desactivar();
            };
            Controls.Add(chkInicio);

            Label lblNota = new Label();
            lblNota.Text = Localizacion.T("Cerrar esta ventana la minimiza a la bandeja; los remapeos siguen activos. Sal desde el icono de la bandeja para pararlos del todo.");
            lblNota.AutoSize = false;
            lblNota.Size = new Size(430, 32);
            lblNota.ForeColor = Color.DimGray;
            lblNota.Font = new Font("Segoe UI", 8F);
            lblNota.Location = new Point(20, 430);
            Controls.Add(lblNota);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 114, ClientSize.Height - 41),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            Estilo.PonerCabecera(this, Localizacion.T("Remapeador de teclas"), Localizacion.T("Haz que una tecla escriba otra cosa"), lblTitulo, lblSub);
            Estilo.Principal(btnNuevo);
            Estilo.Aplicar(this);
            trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Text = Localizacion.T("Remapeador de teclas");
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { MostrarVentana(); };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("Mostrar ventana"), null, delegate { MostrarVentana(); });
            menu.Items.Add(Localizacion.T("Acerca de…"), null, MostrarAcercaDe);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Salir (detiene todos los remapeos)"), null, delegate
            {
                DesinstalarHook();
                trayIcon.Visible = false;
                Application.Exit();
            });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);

            Resize += delegate { if (WindowState == FormWindowState.Minimized) { TerminarCaptura(false); Hide(); } };

            delegadoHook = HookTeclado;
            remapeos = Almacen.Cargar();
            ReconstruirActivos();
            InstalarHook();
            RefrescarLista();
            Localizacion.CuandoCambie(this, delegate {
                var seleccion = lista.SelectedItems.Count == 0 ? null : lista.SelectedItems[0].Tag;
                RefrescarLista();
                foreach (ListViewItem item in lista.Items)
                    if (item.Tag == seleccion) item.Selected = true;
            });
        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Remapeador de teclas"),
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
                    Text = Localizacion.T("Asigna a una tecla otra tecla o una secuencia.\r\n\r\n")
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
                if (Visible) dialogo.ShowDialog(this);
                else
                {
                    dialogo.StartPosition = FormStartPosition.CenterScreen;
                    dialogo.ShowDialog();
                }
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Remapeador de teclas"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        void MostrarVentana()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        void EmpezarCaptura()
        {
            modo = MODO_ORIGEN;
            ctrlAbajo = altAbajo = shiftAbajo = false;
            secuenciaCapturada = new List<PasoTecla>();
            btnNuevo.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = true;
            lblEstadoCaptura.ForeColor = Color.FromArgb(30, 90, 170);
            lblEstadoCaptura.Text = Localizacion.T("1) Pulsa la tecla que quieres cambiar.");
        }

        void TerminarCaptura(bool guardar)
        {
            if (modo == MODO_NORMAL) return;
            bool habiaSecuencia = modo == MODO_SECUENCIA && secuenciaCapturada.Count > 0;
            modo = MODO_NORMAL;
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            lblEstadoCaptura.ForeColor = Color.DimGray;
            if (guardar && habiaSecuencia)
            {
                GuardarRemapeo(origenCapturado, secuenciaCapturada);
                lblEstadoCaptura.Text = Localizacion.T("Guardado. Ya funciona en cualquier programa.");
            }
            else
            {
                lblEstadoCaptura.Text = Localizacion.T("Cancelado. Pulsa \"Nuevo remapeo\" para empezar.");
            }
        }

        // Llamado (via BeginInvoke) desde el hook mientras se esta capturando.
        void TeclaCapturada(uint vk, bool ctrl, bool alt, bool shift)
        {
            if (modo == MODO_ORIGEN)
            {
                origenCapturado = (int)vk;
                modo = MODO_SECUENCIA;
                lblEstadoCaptura.Text = Localizacion.T("Tecla elegida: ") + Nativo.NombreTecla((int)vk)
                    + Localizacion.T("\r\n2) Ahora pulsa lo que quieres que haga (una o varias teclas) y luego \"Guardar\".");
                return;
            }
            if (modo == MODO_SECUENCIA)
            {
                PasoTecla p = new PasoTecla();
                p.Vk = (int)vk;
                p.Ctrl = ctrl;
                p.Alt = alt;
                p.Shift = shift;
                secuenciaCapturada.Add(p);
                btnGuardar.Enabled = true;

                StringBuilder vista = new StringBuilder();
                foreach (PasoTecla paso in secuenciaCapturada) vista.Append(paso).Append("  ");
                lblEstadoCaptura.Text = Nativo.NombreTecla(origenCapturado) + Localizacion.T(" hara:  ") + vista
                    + Localizacion.T("\r\nSigue pulsando teclas o dale a \"Guardar\".");
            }
        }

        void GuardarRemapeo(int origen, List<PasoTecla> pasos)
        {
            remapeos.RemoveAll(delegate (Remapeo r) { return r.OrigenVk == origen; });
            Remapeo nuevo = new Remapeo();
            nuevo.OrigenVk = origen;
            nuevo.Pasos = new List<PasoTecla>(pasos);
            remapeos.Add(nuevo);
            Almacen.Guardar(remapeos);
            ReconstruirActivos();
            RefrescarLista();
        }

        void ResetearSeleccionado()
        {
            if (lista.SelectedItems.Count == 0) return;
            Remapeo r = (Remapeo)lista.SelectedItems[0].Tag;
            remapeos.Remove(r);
            Almacen.Guardar(remapeos);
            ReconstruirActivos();
            RefrescarLista();
        }

        void ReconstruirActivos()
        {
            activos.Clear();
            foreach (Remapeo r in remapeos) activos[r.OrigenVk] = r;
        }

        void RefrescarLista()
        {
            lista.Items.Clear();
            foreach (Remapeo r in remapeos)
            {
                StringBuilder vista = new StringBuilder();
                foreach (PasoTecla p in r.Pasos) vista.Append(p).Append("  ");
                ListViewItem item = new ListViewItem(Nativo.NombreTecla(r.OrigenVk));
                item.SubItems.Add(vista.ToString());
                item.Tag = r;
                lista.Items.Add(item);
            }
        }

        void InstalarHook()
        {
            if (hookTeclado != IntPtr.Zero) return;
            hookTeclado = Nativo.SetWindowsHookEx(Nativo.WH_KEYBOARD_LL, delegadoHook, Nativo.GetModuleHandle(null), 0);
        }

        void DesinstalarHook()
        {
            if (hookTeclado != IntPtr.Zero)
            {
                Nativo.UnhookWindowsHookEx(hookTeclado);
                hookTeclado = IntPtr.Zero;
            }
        }

        Remapeo BuscarRemapeo(uint vk)
        {
            Remapeo r;
            if (activos.TryGetValue((int)vk, out r)) return r;
            // Remapeos guardados con el codigo generico (Mayus/Ctrl/Alt sin lado).
            int generico = 0;
            if (vk == 0xA0 || vk == 0xA1) generico = 0x10;
            else if (vk == 0xA2 || vk == 0xA3) generico = 0x11;
            else if (vk == 0xA4 || vk == 0xA5) generico = 0x12;
            if (generico != 0 && activos.TryGetValue(generico, out r)) return r;
            return null;
        }

        public IntPtr HookTeclado(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                Nativo.KBDLLHOOKSTRUCT info = (Nativo.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Nativo.KBDLLHOOKSTRUCT));
                bool esDown = (wParam == (IntPtr)Nativo.WM_KEYDOWN) || (wParam == (IntPtr)Nativo.WM_SYSKEYDOWN);
                bool esUp = (wParam == (IntPtr)Nativo.WM_KEYUP) || (wParam == (IntPtr)Nativo.WM_SYSKEYUP);
                // Las teclas que enviamos nosotros mismos (SendInput) no se vuelven a remapear:
                // si no, "A -> Mayus+A" entraria en bucle, y un intercambio A<->B no funcionaria.
                bool inyectada = (info.flags & Nativo.LLKHF_INJECTED) != 0;
                uint vk = info.vkCode;

                if (!inyectada && (esDown || esUp))
                {
                    if (modo != MODO_NORMAL)
                    {
                        if (vk == 0x10 || vk == 0xA0 || vk == 0xA1) shiftAbajo = esDown;
                        else if (vk == 0x11 || vk == 0xA2 || vk == 0xA3) ctrlAbajo = esDown;
                        else if (vk == 0x12 || vk == 0xA4 || vk == 0xA5) altAbajo = esDown;

                        // Como tecla original vale cualquiera; en la secuencia, Ctrl/Alt/Mayus
                        // solos no son un paso, sino modificadores del siguiente.
                        bool cuenta = modo == MODO_ORIGEN || !Nativo.EsModificador(vk);
                        if (esDown && cuenta && !tragadas.Contains(vk))
                        {
                            bool c = ctrlAbajo, a = altAbajo, s = shiftAbajo;
                            BeginInvoke(new Action(delegate { TeclaCapturada(vk, c, a, s); }));
                        }
                        if (esDown) { tragadas.Add(vk); return (IntPtr)1; }
                        if (tragadas.Remove(vk)) return (IntPtr)1;
                    }
                    else
                    {
                        Remapeo r = BuscarRemapeo(vk);
                        if (r != null && esDown)
                        {
                            tragadas.Add(vk);
                            List<PasoTecla> pasos = r.Pasos;
                            // Se envia la secuencia justo despues de salir del hook, para no
                            // retenerlo (Windows lo desinstala si tarda demasiado en responder).
                            BeginInvoke(new Action(delegate { ReproducirSecuencia(pasos); }));
                            return (IntPtr)1;
                        }
                        if (esUp && tragadas.Remove(vk)) return (IntPtr)1;
                    }
                }
            }
            return Nativo.CallNextHookEx(hookTeclado, nCode, wParam, lParam);
        }

        static void ReproducirSecuencia(List<PasoTecla> pasos)
        {
            foreach (PasoTecla p in pasos)
            {
                if (p.Ctrl) Nativo.EnviarTecla(0x11, false);
                if (p.Alt) Nativo.EnviarTecla(0x12, false);
                if (p.Shift) Nativo.EnviarTecla(0x10, false);

                Nativo.EnviarTecla((ushort)p.Vk, false);
                Nativo.EnviarTecla((ushort)p.Vk, true);

                if (p.Shift) Nativo.EnviarTecla(0x10, true);
                if (p.Alt) Nativo.EnviarTecla(0x12, true);
                if (p.Ctrl) Nativo.EnviarTecla(0x11, true);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                TerminarCaptura(false);
                Hide();
                return;
            }
            DesinstalarHook();
            trayIcon.Visible = false;
            base.OnFormClosing(e);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(13, 148, 136);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
