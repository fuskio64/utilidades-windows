using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace CensurarZonaApp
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

    // --- Pixelar (mosaico) una zona de una imagen, en el sitio ---
    static class Pixelado
    {
        public static void Aplicar(Bitmap img, Rectangle zona, int bloque)
        {
            zona = Rectangle.Intersect(zona, new Rectangle(0, 0, img.Width, img.Height));
            if (zona.Width <= 1 || zona.Height <= 1) return;

            int wPeq = Math.Max(1, zona.Width / bloque);
            int hPeq = Math.Max(1, zona.Height / bloque);

            using (Bitmap recorte = img.Clone(zona, img.PixelFormat))
            using (Bitmap pequeno = new Bitmap(wPeq, hPeq))
            {
                using (Graphics gPeq = Graphics.FromImage(pequeno))
                {
                    gPeq.InterpolationMode = InterpolationMode.NearestNeighbor;
                    gPeq.PixelOffsetMode = PixelOffsetMode.Half;
                    gPeq.DrawImage(recorte, new Rectangle(0, 0, wPeq, hPeq));
                }

                using (Bitmap grande = new Bitmap(zona.Width, zona.Height))
                {
                    using (Graphics gGrande = Graphics.FromImage(grande))
                    {
                        gGrande.InterpolationMode = InterpolationMode.NearestNeighbor;
                        gGrande.PixelOffsetMode = PixelOffsetMode.Half;
                        gGrande.DrawImage(pequeno, new Rectangle(0, 0, zona.Width, zona.Height));
                    }

                    using (Graphics gDest = Graphics.FromImage(img))
                    {
                        gDest.DrawImageUnscaled(grande, zona.Location);
                    }
                }
            }
        }
    }

    // --- Ventana a pantalla completa (solo la pantalla donde esta el raton) para elegir zonas ---
    // Todo el bucle "censurar otra zona" ocurre dentro de esta ventana: asi, mientras se
    // pregunta, se sigue viendo la captura con las zonas ya pixeladas y su marco rojo.
    class SelectorPantalla : Form
    {
        public static readonly Color ColorMarco = Color.FromArgb(230, 40, 40);
        public const int GrosorMarco = 3;

        Bitmap fondo;
        Point inicio, actual;
        bool seleccionando = false;
        List<Rectangle> zonas = new List<Rectangle>();

        public List<Rectangle> Zonas { get { return zonas; } }

        public SelectorPantalla(Bitmap imagenActual, Rectangle pantalla)
        {
            fondo = imagenActual;

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = pantalla;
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
            if (e.Button != MouseButtons.Left) return;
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
            if (!seleccionando) return;
            seleccionando = false;
            Rectangle r = RectanguloActual();
            if (r.Width < 4 || r.Height < 4) { Invalidate(); return; }

            Pixelado.Aplicar(fondo, r, 16);
            zonas.Add(r);
            Invalidate();
            Update();

            using (PreguntaForm pregunta = new PreguntaForm(PointToScreen(new Point(r.Right, r.Bottom))))
            {
                pregunta.ShowDialog(this);
                if (pregunta.Eleccion != PreguntaForm.OTRA_ZONA) Close();
            }
        }

        void SelectorPantalla_KeyDown(object sender, KeyEventArgs e)
        {
            // Esc: termina. Si ya hay zonas censuradas se guardan; si no, se cancela todo.
            if (e.KeyCode == Keys.Escape) Close();
        }

        public static void DibujarMarco(Graphics g, Rectangle r)
        {
            using (Pen pen = new Pen(ColorMarco, GrosorMarco))
            {
                pen.Alignment = PenAlignment.Inset;
                g.DrawRectangle(pen, r);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.DrawImage(fondo, 0, 0);

            using (SolidBrush oscuro = new SolidBrush(Color.FromArgb(130, 0, 0, 0)))
            {
                e.Graphics.FillRectangle(oscuro, ClientRectangle);
            }

            // Zonas ya censuradas: se ven sin oscurecer y con su marco rojo.
            foreach (Rectangle z in zonas)
            {
                e.Graphics.DrawImage(fondo, z, z, GraphicsUnit.Pixel);
                DibujarMarco(e.Graphics, z);
            }

            if (seleccionando)
            {
                Rectangle r = RectanguloActual();
                if (r.Width > 0 && r.Height > 0)
                {
                    e.Graphics.DrawImage(fondo, r, r, GraphicsUnit.Pixel);
                    DibujarMarco(e.Graphics, r);

                    string txt = r.Width + " x " + r.Height;
                    using (Font f = new Font("Segoe UI", 9))
                    {
                        SizeF sz = e.Graphics.MeasureString(txt, f);
                        float etiquetaY = r.Top - sz.Height - 4;
                        if (etiquetaY < 0) etiquetaY = r.Top + 4;
                        using (SolidBrush fondoTxt = new SolidBrush(Color.FromArgb(190, 0, 0, 0)))
                        {
                            e.Graphics.FillRectangle(fondoTxt, r.Left, etiquetaY, sz.Width + 8, sz.Height + 2);
                        }
                        using (SolidBrush blanco = new SolidBrush(Color.White))
                        {
                            e.Graphics.DrawString(txt, f, blanco, r.Left + 4, etiquetaY + 1);
                        }
                    }
                }
            }

            string ayuda = zonas.Count == 0
                ? Localizacion.T("Arrastra para seleccionar la zona a censurar. Esc para cancelar.")
                : Localizacion.T("Arrastra para censurar otra zona. Esc para terminar y guardar.");
            using (Font fAyuda = new Font("Segoe UI", 9.5F))
            using (SolidBrush fondoAyuda = new SolidBrush(Color.FromArgb(170, 0, 0, 0)))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            {
                SizeF sz = e.Graphics.MeasureString(ayuda, fAyuda);
                e.Graphics.FillRectangle(fondoAyuda, 10, 10, sz.Width + 12, sz.Height + 8);
                e.Graphics.DrawString(ayuda, fAyuda, blanco, 16, 14);
            }
        }
    }

    // --- Mini ventana flotante: preguntar si se quiere censurar otra zona ---
    class PreguntaForm : Form
    {
        public const int OTRA_ZONA = 1;
        public const int GUARDAR = 2;
        public const int DESCARTAR = 3;
        public int Eleccion = GUARDAR;

        public PreguntaForm(Point cercaDe)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(40, 40, 40);
            Width = 330;
            Height = 86;

            int x = cercaDe.X - Width / 2;
            int y = cercaDe.Y + 16;
            Rectangle area = Screen.FromPoint(cercaDe).WorkingArea;
            if (x < area.Left) x = area.Left + 4;
            if (x + Width > area.Right) x = area.Right - Width - 4;
            if (y + Height > area.Bottom) y = cercaDe.Y - Height - 16;
            Location = new Point(x, y);

            Label l = new Label();
            l.Text = Localizacion.T("Zona censurada. ¿Quieres censurar otra zona mas?");
            l.ForeColor = Color.White;
            l.Font = new Font("Segoe UI", 9F);
            l.AutoSize = false;
            l.Size = new Size(Width - 16, 24);
            l.Location = new Point(8, 6);
            Controls.Add(l);

            Button b1 = new Button();
            b1.Text = Localizacion.T("+ Censurar otra zona");
            b1.Size = new Size(160, 32);
            b1.Location = new Point(8, 36);
            Estilo.Principal(b1);
            b1.ForeColor = Color.White;
            b1.FlatStyle = FlatStyle.Flat;
            b1.Click += delegate { Eleccion = OTRA_ZONA; Close(); };
            Controls.Add(b1);

            Button b2 = new Button();
            b2.Text = Localizacion.T("Guardar y copiar");
            b2.Size = new Size(140, 32);
            b2.Location = new Point(176, 36);
            Estilo.Plano(b2, Color.FromArgb(70, 150, 90));
            b2.ForeColor = Color.White;
            b2.FlatStyle = FlatStyle.Flat;
            b2.Click += delegate { Eleccion = GUARDAR; Close(); };
            Controls.Add(b2);

            KeyPreview = true;
            KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) { Eleccion = GUARDAR; Close(); }
            };
        }
    }

    // --- Ventana final: muestra el resultado y permite guardar/copiar ---
    class ResultadoForm : Form
    {
        Bitmap imagenFinal;

        public ResultadoForm(Bitmap imagen)
        {
            imagenFinal = imagen;
            Text = Localizacion.T("Zona(s) censurada(s)");
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            Font = new Font("Segoe UI", 9.5F);

            int maxW = 760, maxH = 560;
            double escala = Math.Min(1.0, Math.Min((double)maxW / imagen.Width, (double)maxH / imagen.Height));
            int previewW = (int)(imagen.Width * escala);
            int previewH = (int)(imagen.Height * escala);

            ClientSize = new Size(Math.Max(404, previewW + 28), previewH + 98);
            MinimumSize = Size;

            PictureBox pic = new PictureBox();
            pic.Image = imagen;
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.Location = new Point(14, 14);
            pic.Size = new Size(previewW, previewH);
            pic.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(pic);

            try { Clipboard.SetImage(imagenFinal); } catch { }

            Label lblCopiado = new Label();
            lblCopiado.Text = Localizacion.T("Copiado al portapapeles.");
            lblCopiado.ForeColor = Color.FromArgb(40, 140, 60);
            lblCopiado.AutoSize = true;
            lblCopiado.Location = new Point(16, previewH + 24);
            Controls.Add(lblCopiado);

            Button btnGuardar = new Button();
            btnGuardar.Text = Localizacion.T("Guardar como...");
            btnGuardar.Size = new Size(140, 32);
            btnGuardar.Location = new Point(ClientSize.Width - 294, ClientSize.Height - 48);
            btnGuardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGuardar.Click += delegate { GuardarComo(); };
            Controls.Add(btnGuardar);

            Button btnCopiar = new Button();
            btnCopiar.Text = Localizacion.T("Copiar de nuevo");
            btnCopiar.Size = new Size(130, 32);
            btnCopiar.Location = new Point(ClientSize.Width - 144, ClientSize.Height - 48);
            btnCopiar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCopiar.Click += delegate
            {
                try { Clipboard.SetImage(imagenFinal); lblCopiado.Text = Localizacion.T("Copiado al portapapeles."); } catch { }
            };
            Controls.Add(btnCopiar);
            Estilo.Principal(btnGuardar);
            Estilo.Aplicar(this);        }

        void GuardarComo()
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = Localizacion.T("Imagen PNG (*.png)|*.png");
                dlg.FileName = "censurado_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        imagenFinal.Save(dlg.FileName, ImageFormat.Png);
                        MessageBox.Show(this, Localizacion.T("Guardado en:\n") + dlg.FileName, Localizacion.T("Censurar zona"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, Localizacion.T("No se pudo guardar:\n") + ex.Message, Localizacion.T("Censurar zona"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }

    public class MainForm : Form
    {
        const int HOTKEY_ID = 1;
        const uint MOD_CONTROL = 0x0002;
        const uint MOD_ALT = 0x0001;

        NotifyIcon trayIcon;
        Button btnIniciar;
        Label lblEstado;
        CheckBox chkMarcoFinal;
        bool enCurso = false;

        const string RutaRegistro = "Software\\Utilidades\\CensurarZona";

        static bool LeerMarcoFinal()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RutaRegistro))
                    return k == null || !"0".Equals(k.GetValue("MarcoEnImagenFinal"));
            }
            catch { return true; }
        }

        static void GuardarMarcoFinal(bool si)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RutaRegistro))
                    k.SetValue("MarcoEnImagenFinal", si ? "1" : "0");
            }
            catch { }
        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Censurar zona"),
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
                    Text = Localizacion.T("Pixela zonas de la pantalla antes de capturarla.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Censurar zona"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        public MainForm()
        {
            Text = Localizacion.T("Censurar zona de pantalla");
            ClientSize = new Size(380, 260);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            Label lblTitulo = new Label();
            lblTitulo.Text = Localizacion.T("Censurar zona de pantalla");
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 16);
            Controls.Add(lblTitulo);

            Label lblSub = new Label();
            lblSub.Text = Localizacion.T("Pixela zonas de la pantalla antes de capturarla");
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(20, 46);
            Controls.Add(lblSub);

            btnIniciar = new Button();
            btnIniciar.Text = Localizacion.T("Empezar a censurar");
            btnIniciar.Location = new Point(20, 84);
            btnIniciar.Size = new Size(320, 44);
            btnIniciar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIniciar.BackColor = Color.FromArgb(60, 120, 200);
            btnIniciar.ForeColor = Color.White;
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.Click += delegate { Iniciar(); };
            Controls.Add(btnIniciar);

            Label lblAtajo = new Label();
            lblAtajo.Text = Localizacion.T("Atajo global: Ctrl + Alt + C");
            lblAtajo.AutoSize = true;
            lblAtajo.ForeColor = Color.DimGray;
            lblAtajo.Location = new Point(20, 140);
            Controls.Add(lblAtajo);

            chkMarcoFinal = new CheckBox();
            chkMarcoFinal.Text = Localizacion.T("Dejar también el marco rojo en la imagen final");
            chkMarcoFinal.AutoSize = true;
            chkMarcoFinal.Location = new Point(20, 164);
            chkMarcoFinal.Checked = LeerMarcoFinal();
            chkMarcoFinal.CheckedChanged += delegate { GuardarMarcoFinal(chkMarcoFinal.Checked); };
            Controls.Add(chkMarcoFinal);

            lblEstado = new Label();
            lblEstado.Text = Localizacion.T("Captura solo la pantalla donde tengas el ratón.");
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = Color.DimGray;
            lblEstado.Location = new Point(20, 192);
            Controls.Add(lblEstado);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 114, ClientSize.Height - 41),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            Estilo.PonerCabecera(this, Localizacion.T("Censurar zona"), Localizacion.T("Pixela zonas de la pantalla antes de capturarla"), lblTitulo, lblSub);
            Estilo.Principal(btnIniciar);
            Estilo.Aplicar(this);
            trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Text = Localizacion.T("Censurar zona de pantalla");
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { Iniciar(); };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("Empezar a censurar"), null, delegate { Iniciar(); });
            menu.Items.Add(Localizacion.T("Mostrar ventana"), null, delegate { Show(); WindowState = FormWindowState.Normal; Activate(); });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Salir"), null, delegate { trayIcon.Visible = false; Application.Exit(); });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);

            Resize += delegate { if (WindowState == FormWindowState.Minimized) Hide(); };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Nativo.RegisterHotKey(Handle, HOTKEY_ID, MOD_CONTROL | MOD_ALT, (uint)Keys.C);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Nativo.WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                Iniciar();
            }
            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Nativo.UnregisterHotKey(Handle, HOTKEY_ID);
            trayIcon.Visible = false;
            base.OnFormClosing(e);
        }

        void Iniciar()
        {
            if (enCurso) return;
            enCurso = true;

            bool estabaVisible = Visible;
            Hide();
            Application.DoEvents();
            Thread.Sleep(150);

            // Solo la pantalla donde esta el raton (si hay varios monitores).
            Rectangle pantalla = Screen.FromPoint(Cursor.Position).Bounds;
            Bitmap trabajo = new Bitmap(pantalla.Width, pantalla.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(trabajo))
            {
                g.CopyFromScreen(pantalla.Left, pantalla.Top, 0, 0, pantalla.Size);
            }

            List<Rectangle> zonas;
            using (SelectorPantalla sel = new SelectorPantalla(trabajo, pantalla))
            {
                sel.ShowDialog();
                zonas = sel.Zonas;
            }

            if (zonas.Count > 0)
            {
                if (chkMarcoFinal.Checked)
                {
                    using (Graphics g = Graphics.FromImage(trabajo))
                    {
                        foreach (Rectangle z in zonas) SelectorPantalla.DibujarMarco(g, z);
                    }
                }
                ResultadoForm rf = new ResultadoForm(trabajo);
                rf.Show();
                lblEstado.Text = Localizacion.T("Listo. Resultado copiado al portapapeles.");
            }
            else
            {
                trabajo.Dispose();
                lblEstado.Text = Localizacion.T("Cancelado.");
            }

            if (estabaVisible) { Show(); Activate(); }
            enCurso = false;
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(224, 49, 49);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
