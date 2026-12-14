using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace GhostTextApp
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

    // Interfaz COM necesaria para acceder a los bytes crudos de un SoftwareBitmap de WinRT.
    [ComImport]
    [Guid("5B0D3235-4DBA-4D44-865E-8F1D0E4FD04D")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    unsafe interface IMemoryBufferByteAccess
    {
        void GetBuffer(out byte* buffer, out uint capacity);
    }

    // Puente entre System.Drawing.Bitmap y el mundo WinRT (SoftwareBitmap / OcrEngine),
    // sin depender de ensamblados de interoperabilidad que puedan no coincidir de version.
    static class OcrBridge
    {
        public static unsafe SoftwareBitmap DesdeBitmap(Bitmap bmp)
        {
            int w = bmp.Width, h = bmp.Height;
            SoftwareBitmap sb = new SoftwareBitmap(BitmapPixelFormat.Bgra8, w, h, BitmapAlphaMode.Premultiplied);

            using (BitmapBuffer buffer = sb.LockBuffer(BitmapBufferAccessMode.Write))
            {
                IMemoryBufferByteAccess acceso = (IMemoryBufferByteAccess)buffer.CreateReference();
                try
                {
                    byte* destPtr;
                    uint capacidad;
                    acceso.GetBuffer(out destPtr, out capacidad);

                    BitmapPlaneDescription desc = buffer.GetPlaneDescription(0);

                    BitmapData datos = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
                    try
                    {
                        byte* srcBase = (byte*)datos.Scan0;
                        int srcStride = datos.Stride;
                        int bytesPorFila = w * 4;

                        for (int fila = 0; fila < h; fila++)
                        {
                            byte* filaOrigen = srcBase + fila * srcStride;
                            byte* filaDestino = destPtr + desc.StartIndex + fila * desc.Stride;
                            for (int b = 0; b < bytesPorFila; b++)
                            {
                                filaDestino[b] = filaOrigen[b];
                            }
                        }
                    }
                    finally
                    {
                        bmp.UnlockBits(datos);
                    }
                }
                finally
                {
                    Marshal.ReleaseComObject(acceso);
                }
            }
            return sb;
        }

        public static T Esperar<T>(IAsyncOperation<T> operacion)
        {
            using (ManualResetEventSlim mre = new ManualResetEventSlim(false))
            {
                Exception error = null;
                T resultado = default(T);
                operacion.Completed = new AsyncOperationCompletedHandler<T>(delegate(IAsyncOperation<T> info, AsyncStatus status)
                {
                    try
                    {
                        if (status == AsyncStatus.Completed) resultado = info.GetResults();
                        else if (status == AsyncStatus.Error) error = info.ErrorCode;
                        else if (status == AsyncStatus.Canceled) error = new OperationCanceledException();
                    }
                    catch (Exception ex) { error = ex; }
                    finally { mre.Set(); }
                });
                mre.Wait();
                if (error != null) throw error;
                return resultado;
            }
        }
    }

    // Capa que hace el OCR de verdad, reutilizando el motor una vez creado.
    static class Extractor
    {
        static OcrEngine _engine;

        public static string ExtraerTexto(Bitmap bmp)
        {
            if (_engine == null)
            {
                _engine = OcrEngine.TryCreateFromUserProfileLanguages();
                if (_engine == null)
                {
                    throw new Exception(Localizacion.T("Windows no tiene instalado un paquete de idioma con reconocimiento de texto (OCR).\n\nVe a Configuracion > Hora e idioma > Idioma y region, anade o revisa tu idioma, y asegurate de instalar el componente de 'reconocimiento optico de caracteres'."));
                }
            }

            SoftwareBitmap sb = OcrBridge.DesdeBitmap(bmp);
            OcrResult resultado = OcrBridge.Esperar(_engine.RecognizeAsync(sb));
            return resultado.Text;
        }
    }

    // Ventana a pantalla completa (todas las pantallas) para elegir la zona a capturar.
    class SelectorPantalla : Form
    {
        Bitmap captura;
        Point inicio, actual;
        bool seleccionando = false;

        public Rectangle ResultadoRect = Rectangle.Empty;
        public Bitmap Captura { get { return captura; } }

        public SelectorPantalla(Bitmap capturaPantalla)
        {
            captura = capturaPantalla;

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = System.Windows.Forms.SystemInformation.VirtualScreen;
            TopMost = true;
            Cursor = Cursors.Cross;
            ShowInTaskbar = false;
            KeyPreview = true;

            MouseDown += SelectorPantalla_MouseDown;
            MouseMove += SelectorPantalla_MouseMove;
            MouseUp += SelectorPantalla_MouseUp;
            KeyDown += SelectorPantalla_KeyDown;
        }

        Rectangle RectanguloActual()
        {
            int x1 = Math.Min(inicio.X, actual.X);
            int y1 = Math.Min(inicio.Y, actual.Y);
            int x2 = Math.Max(inicio.X, actual.X);
            int y2 = Math.Max(inicio.Y, actual.Y);
            return Rectangle.FromLTRB(x1, y1, x2, y2);
        }

        void SelectorPantalla_MouseDown(object sender, MouseEventArgs e)
        {
            inicio = e.Location;
            actual = e.Location;
            seleccionando = true;
            Invalidate();
        }

        void SelectorPantalla_MouseMove(object sender, MouseEventArgs e)
        {
            if (!seleccionando) return;
            actual = e.Location;
            Invalidate();
        }

        void SelectorPantalla_MouseUp(object sender, MouseEventArgs e)
        {
            seleccionando = false;
            Rectangle r = RectanguloActual();
            ResultadoRect = (r.Width >= 4 && r.Height >= 4) ? r : Rectangle.Empty;
            Close();
        }

        void SelectorPantalla_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                ResultadoRect = Rectangle.Empty;
                Close();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.DrawImage(captura, 0, 0);

            using (SolidBrush oscuro = new SolidBrush(Color.FromArgb(130, 0, 0, 0)))
            {
                e.Graphics.FillRectangle(oscuro, ClientRectangle);
            }

            if (seleccionando)
            {
                Rectangle r = RectanguloActual();
                if (r.Width > 0 && r.Height > 0)
                {
                    e.Graphics.DrawImage(captura, r, r, GraphicsUnit.Pixel);
                    using (Pen pen = new Pen(Color.FromArgb(0, 160, 255), 2))
                    {
                        e.Graphics.DrawRectangle(pen, r);
                    }

                    string txt = r.Width + " x " + r.Height;
                    using (Font f = new Font("Segoe UI", 9))
                    {
                        SizeF sz = e.Graphics.MeasureString(txt, f);
                        float etiquetaY = r.Top - sz.Height - 4;
                        if (etiquetaY < 0) etiquetaY = r.Top + 4;
                        using (SolidBrush fondo = new SolidBrush(Color.FromArgb(190, 0, 0, 0)))
                        {
                            e.Graphics.FillRectangle(fondo, r.Left, etiquetaY, sz.Width + 8, sz.Height + 2);
                        }
                        using (SolidBrush blanco = new SolidBrush(Color.White))
                        {
                            e.Graphics.DrawString(txt, f, blanco, r.Left + 4, etiquetaY + 1);
                        }
                    }
                }
            }

            using (Font fAyuda = new Font("Segoe UI", 9.5F))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            {
                e.Graphics.DrawString(Localizacion.T("Arrastra para seleccionar el texto. Esc para cancelar."), fAyuda, blanco, 16, 14);
            }
        }
    }

    // Ventana con el texto reconocido, lista para copiar/pegar.
    class NotaForm : Form
    {
        public NotaForm(string texto)
        {
            Text = Localizacion.T("Texto capturado - Copiar texto de pantalla");
            Width = 480;
            Height = 380;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            Font = new Font("Segoe UI", 9.5F);

            Label lbl = new Label();
            lbl.Text = Localizacion.T("Texto reconocido (ya copiado al portapapeles):");
            lbl.AutoSize = true;
            lbl.Location = new Point(14, 12);
            Controls.Add(lbl);

            TextBox caja = new TextBox();
            caja.Multiline = true;
            caja.ScrollBars = ScrollBars.Vertical;
            caja.Text = texto;
            caja.Location = new Point(14, 38);
            caja.Size = new Size(452, 250);
            caja.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            caja.Font = new Font("Consolas", 10F);
            Controls.Add(caja);
            caja.SelectAll();

            Button btnCopiar = new Button();
            btnCopiar.Text = Localizacion.T("Copiar de nuevo");
            btnCopiar.Location = new Point(14, 298);
            btnCopiar.Size = new Size(140, 32);
            btnCopiar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCopiar.Click += delegate
            {
                try { Clipboard.SetText(caja.Text); } catch { }
                btnCopiar.Text = Localizacion.T("Copiado!");
            };
            Controls.Add(btnCopiar);

            Button btnCerrar = new Button();
            btnCerrar.Text = Localizacion.T("Cerrar");
            btnCerrar.Location = new Point(366, 298);
            btnCerrar.Size = new Size(100, 32);
            btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.Click += delegate { Close(); };
            Controls.Add(btnCerrar);

            ActiveControl = caja;
            Estilo.Principal(btnCopiar);
            Estilo.Aplicar(this);        }
    }

    public class MainForm : Form
    {
        [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        const int HOTKEY_ID = 1;
        const uint MOD_CONTROL = 0x0002;
        const uint MOD_ALT = 0x0001;
        const int WM_HOTKEY = 0x0312;

        NotifyIcon trayIcon;
        Button btnCapturar;
        Label lblEstado;
        bool capturando = false;

        public MainForm()
        {
            Text = Localizacion.T("Copiar texto de pantalla");
            ClientSize = new Size(380, 252);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            Label lblTitulo = new Label();
            lblTitulo.Text = Localizacion.T("Copiar texto de pantalla");
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 16);
            Controls.Add(lblTitulo);

            Label lblSub = new Label();
            lblSub.Text = Localizacion.T("Extrae texto de cualquier parte de la pantalla");
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(20, 46);
            Controls.Add(lblSub);

            btnCapturar = new Button();
            btnCapturar.Text = Localizacion.T("Capturar texto");
            btnCapturar.Location = new Point(20, 86);
            btnCapturar.Size = new Size(320, 44);
            btnCapturar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCapturar.BackColor = Color.FromArgb(60, 120, 200);
            btnCapturar.ForeColor = Color.White;
            btnCapturar.FlatStyle = FlatStyle.Flat;
            btnCapturar.Click += delegate { IniciarCaptura(); };
            Controls.Add(btnCapturar);

            Label lblAtajo = new Label();
            lblAtajo.Text = Localizacion.T("Atajo: Ctrl + Alt + G (también con la ventana cerrada)");
            lblAtajo.AutoSize = true;
            lblAtajo.ForeColor = Color.DimGray;
            lblAtajo.Location = new Point(20, 140);
            Controls.Add(lblAtajo);

            lblEstado = new Label();
            lblEstado.AutoSize = true;
            lblEstado.MaximumSize = new Size(340, 0);
            lblEstado.ForeColor = Color.DimGray;
            lblEstado.Location = new Point(20, 165);
            Controls.Add(lblEstado);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 114, ClientSize.Height - 41),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            Estilo.PonerCabecera(this, Localizacion.T("Copiar texto de pantalla"), Localizacion.T("Extrae texto de cualquier parte de la pantalla"), lblTitulo, lblSub);
            Estilo.Principal(btnCapturar);
            Estilo.Aplicar(this);
            trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Text = Localizacion.T("Copiar texto de pantalla (doble clic para capturar)");
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { IniciarCaptura(); };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("Capturar texto"), null, delegate { IniciarCaptura(); });
            menu.Items.Add(Localizacion.T("Mostrar ventana"), null, delegate { Show(); WindowState = FormWindowState.Normal; Activate(); });
            menu.Items.Add(Localizacion.T("Acerca de…"), null, MostrarAcercaDe);
            menu.Items.Add(Localizacion.T("Salir"), null, delegate { trayIcon.Visible = false; Application.Exit(); });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);

            Resize += delegate
            {
                if (WindowState == FormWindowState.Minimized) Hide();
            };
        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Copiar texto de pantalla"),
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
                    Text = Localizacion.T("Reconoce y copia el texto de una zona de la pantalla.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Copiar texto de pantalla"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!RegisterHotKey(Handle, HOTKEY_ID, MOD_CONTROL | MOD_ALT, (uint)Keys.G))
            {
                lblEstado.Text = Localizacion.T("Aviso: no se pudo registrar el atajo Ctrl+Alt+G (puede estar en uso).");
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                IniciarCaptura();
            }
            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            UnregisterHotKey(Handle, HOTKEY_ID);
            trayIcon.Visible = false;
            base.OnFormClosing(e);
        }

        void IniciarCaptura()
        {
            if (capturando) return;
            capturando = true;

            bool estabaVisible = Visible;
            Hide();
            Application.DoEvents();
            Thread.Sleep(150);

            Rectangle vs = System.Windows.Forms.SystemInformation.VirtualScreen;
            Bitmap pantallaCompleta = new Bitmap(vs.Width, vs.Height, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(pantallaCompleta))
            {
                g.CopyFromScreen(vs.Left, vs.Top, 0, 0, vs.Size);
            }

            Rectangle zona;
            using (SelectorPantalla sel = new SelectorPantalla(pantallaCompleta))
            {
                sel.ShowDialog();
                zona = sel.ResultadoRect;
            }

            if (zona.Width <= 0 || zona.Height <= 0)
            {
                pantallaCompleta.Dispose();
                if (estabaVisible) { Show(); Activate(); }
                lblEstado.Text = Localizacion.T("Captura cancelada.");
                capturando = false;
                return;
            }

            Bitmap recorte = pantallaCompleta.Clone(zona, PixelFormat.Format32bppPArgb);
            pantallaCompleta.Dispose();

            lblEstado.Text = Localizacion.T("Reconociendo texto...");
            Cursor.Current = Cursors.WaitCursor;

            Thread hilo = new Thread(delegate ()
            {
                string texto = null;
                string errorMsg = null;
                try
                {
                    texto = Extractor.ExtraerTexto(recorte);
                }
                catch (Exception ex)
                {
                    errorMsg = ex.Message;
                }
                finally
                {
                    recorte.Dispose();
                }

                BeginInvoke(new Action(delegate ()
                {
                    Cursor.Current = Cursors.Default;
                    capturando = false;
                    if (estabaVisible) Show();

                    if (errorMsg != null)
                    {
                        lblEstado.Text = Localizacion.T("Error al reconocer el texto.");
                        MessageBox.Show(this, errorMsg, Localizacion.T("Copiar texto de pantalla"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (string.IsNullOrWhiteSpace(texto))
                    {
                        lblEstado.Text = Localizacion.T("No se detecto texto en la zona elegida.");
                        MessageBox.Show(this, Localizacion.T("No se ha detectado texto en la zona seleccionada. Prueba a seleccionar una zona mas grande o con mas contraste."), Localizacion.T("Copiar texto de pantalla"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        try { Clipboard.SetText(texto); } catch { }
                        lblEstado.Text = Localizacion.T("Texto copiado al portapapeles.");
                        NotaForm nota = new NotaForm(texto);
                        nota.Show();
                    }
                }));
            });
            hilo.IsBackground = true;
            hilo.SetApartmentState(ApartmentState.MTA);
            hilo.Start();
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(3, 105, 161);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
