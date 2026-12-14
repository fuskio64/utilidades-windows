using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SilenciarAppApp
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

    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    class MMDeviceEnumeratorComObject { }

    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDeviceEnumerator
    {
        int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IntPtr ppDevices);
        int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
    }

    [Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMMDevice
    {
        int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
    }

    [Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionManager2
    {
        int NotImpl1(); // GetAudioSessionControl
        int NotImpl2(); // GetSimpleAudioVolume
        int GetSessionEnumerator(out IAudioSessionEnumerator SessionEnum);
    }

    [Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionEnumerator
    {
        int GetCount(out int SessionCount);
        int GetSession(int SessionCount, out IAudioSessionControl Session);
    }

    [Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionControl
    {
        int NotImpl1(); // GetState
        int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string pRetVal);
    }

    [Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAudioSessionControl2
    {
        int NotImpl1(); // GetState
        int NotImpl2(); // GetDisplayName
        int NotImpl3(); // SetDisplayName
        int NotImpl4(); // GetIconPath
        int NotImpl5(); // SetIconPath
        int NotImpl6(); // GetGroupingParam
        int NotImpl7(); // SetGroupingParam
        int NotImpl8(); // RegisterAudioSessionNotification
        int NotImpl9(); // UnregisterAudioSessionNotification
        int NotImpl10(); // GetSessionIdentifier
        int NotImpl11(); // GetSessionInstanceIdentifier
        int GetProcessId(out uint pRetVal);
    }

    [Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ISimpleAudioVolume
    {
        int SetMasterVolume(float fLevel, ref Guid EventContext);
        int GetMasterVolume(out float pfLevel);
        int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid EventContext);
        int GetMute(out bool pbMute);
    }

    class SesionAudio
    {
        public uint Pid;
        public string Nombre;
        public bool Silenciada;
        public ISimpleAudioVolume Volumen;
    }

    static class Audio
    {
        public static List<SesionAudio> ListarSesiones()
        {
            List<SesionAudio> lista = new List<SesionAudio>();

            IMMDeviceEnumerator enumerador = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
            IMMDevice dispositivo;
            enumerador.GetDefaultAudioEndpoint(0 /* eRender */, 1 /* eMultimedia */, out dispositivo);

            Guid iidManager = typeof(IAudioSessionManager2).GUID;
            object objManager;
            dispositivo.Activate(ref iidManager, 0, IntPtr.Zero, out objManager);
            IAudioSessionManager2 manager = (IAudioSessionManager2)objManager;

            IAudioSessionEnumerator sesiones;
            manager.GetSessionEnumerator(out sesiones);

            int total;
            sesiones.GetCount(out total);

            for (int i = 0; i < total; i++)
            {
                try
                {
                    IAudioSessionControl control;
                    sesiones.GetSession(i, out control);
                    if (control == null) continue;

                    IAudioSessionControl2 control2 = (IAudioSessionControl2)control;
                    uint pid;
                    control2.GetProcessId(out pid);
                    if (pid == 0) continue; // sesion del sistema (sonidos de Windows)

                    ISimpleAudioVolume volumen = (ISimpleAudioVolume)control;
                    bool muteado;
                    volumen.GetMute(out muteado);

                    string nombre;
                    try { nombre = Process.GetProcessById((int)pid).ProcessName; }
                    catch { nombre = "PID " + pid; }

                    SesionAudio s = new SesionAudio();
                    s.Pid = pid;
                    s.Nombre = nombre;
                    s.Silenciada = muteado;
                    s.Volumen = volumen;
                    lista.Add(s);
                }
                catch { }
            }

            return lista;
        }
    }

    public class MainForm : Form
    {
        const int WS_EX_NOACTIVATE = 0x08000000;
        const int WM_MOUSEACTIVATE = 0x0021;
        const int MA_NOACTIVATE = 3;

        ListView lista;
        Button btnAlternar;

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams parametros = base.CreateParams;
                parametros.ExStyle |= WS_EX_NOACTIVATE;
                return parametros;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_MOUSEACTIVATE)
            {
                m.Result = new IntPtr(MA_NOACTIVATE);
                return;
            }
            base.WndProc(ref m);
        }
        List<SesionAudio> sesiones = new List<SesionAudio>();
        Label lblEstado;

        public MainForm()
        {
            Text = Localizacion.T("Silenciar aplicacion");
            ClientSize = new Size(448, 422);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            Label lblTitulo = new Label();
            lblTitulo.Text = Localizacion.T("Silenciar una aplicacion");
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 14);
            Controls.Add(lblTitulo);

            Label lblSub = new Label();
            lblSub.Text = Localizacion.T("Solo salen las apps que han sonado hace poco.");
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(20, 44);
            Controls.Add(lblSub);

            Button btnActualizar = new Button();
            btnActualizar.Text = Localizacion.T("Actualizar lista");
            btnActualizar.Location = new Point(20, 70);
            btnActualizar.Size = new Size(140, 30);
            btnActualizar.Click += delegate { Actualizar(); };
            Controls.Add(btnActualizar);

            btnAlternar = new Button();
            btnAlternar.Text = Localizacion.T("Silenciar");
            btnAlternar.Enabled = false;
            btnAlternar.Location = new Point(168, 70);
            btnAlternar.Size = new Size(160, 30);
            btnAlternar.BackColor = Color.FromArgb(60, 120, 200);
            btnAlternar.ForeColor = Color.White;
            btnAlternar.FlatStyle = FlatStyle.Flat;
            btnAlternar.Click += delegate { AlternarSeleccionada(); };
            Controls.Add(btnAlternar);

            lista = new ListView();
            Localizacion.TraducirColumnas(lista, 2);
            lista.View = View.Details;
            lista.FullRowSelect = true;
            lista.GridLines = true;
            lista.MultiSelect = false;
            lista.HideSelection = false;
            lista.Location = new Point(20, 110);
            lista.Size = new Size(408, 230);
            lista.Columns.Add(Localizacion.T("Aplicacion"), 180);
            lista.Columns.Add("PID", 80);
            lista.Columns.Add(Localizacion.T("Estado"), 130);
            lista.SelectedIndexChanged += delegate { ActualizarAccion(); };
            lista.DoubleClick += delegate { AlternarSeleccionada(); };
            Controls.Add(lista);

            lblEstado = new Label();
            lblEstado.Text = Localizacion.T("Pulsa \"Actualizar lista\" para empezar.");
            lblEstado.AutoSize = true;
            lblEstado.MaximumSize = new Size(408, 0);
            lblEstado.ForeColor = Color.DimGray;
            lblEstado.Location = new Point(20, 348);
            Controls.Add(lblEstado);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 114, ClientSize.Height - 41),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            Estilo.PonerCabecera(this, Localizacion.T("Silenciar una aplicación"), Localizacion.T("Silencia una app sin tocar el volumen general"), lblTitulo);
            Estilo.Principal(btnAlternar);
            Estilo.Aplicar(this);
            Load += delegate { Actualizar(); };
        }

        void Actualizar()
        {
            lista.Items.Clear();
            try
            {
                sesiones = Audio.ListarSesiones();
            }
            catch (Exception ex)
            {
                lblEstado.Text = Localizacion.T("Error: ") + ex.Message;
                return;
            }

            foreach (SesionAudio s in sesiones)
            {
                ListViewItem item = new ListViewItem(s.Nombre);
                item.SubItems.Add(s.Pid.ToString());
                item.SubItems.Add(s.Silenciada ? Localizacion.T("Silenciada") : Localizacion.T("Sonando"));
                item.Tag = s;
                lista.Items.Add(item);
            }

            lblEstado.Text = sesiones.Count + Localizacion.T(" aplicacion(es) con audio activo.");
        }

        void ActualizarAccion()
        {
            var seleccionada = lista.SelectedItems.Count == 0 ? null : (SesionAudio)lista.SelectedItems[0].Tag;
            btnAlternar.Enabled = seleccionada != null;
            btnAlternar.Text = seleccionada != null && seleccionada.Silenciada ? Localizacion.T("Activar sonido") : Localizacion.T("Silenciar");
        }

        void AlternarSeleccionada()
        {
            if (lista.SelectedItems.Count == 0) return;
            ListViewItem item = lista.SelectedItems[0];
            SesionAudio sesion = (SesionAudio)item.Tag;
            try
            {
                Guid contexto = Guid.Empty;
                bool silenciada;
                sesion.Volumen.GetMute(out silenciada);
                sesion.Volumen.SetMute(!silenciada, ref contexto);
                sesion.Volumen.GetMute(out sesion.Silenciada);
                item.SubItems[2].Text = sesion.Silenciada ? Localizacion.T("Silenciada") : Localizacion.T("Sonando");
                ActualizarAccion();
                lblEstado.Text = sesion.Silenciada ? Localizacion.T("Aplicación silenciada.") : Localizacion.T("Sonido activado.");
            }
            catch (COMException)
            {
                lblEstado.Text = Localizacion.T("No se pudo cambiar el sonido. Actualiza la lista y vuelve a intentarlo.");
            }
        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Silenciar app"),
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
                    Text = Localizacion.T("Silencia o activa el sonido de una aplicación.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Silenciar app"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(162, 28, 175);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
