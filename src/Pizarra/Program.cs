using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PizarraApp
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

    // --- Interop de bajo nivel para ventanas en capas (transparencia real pixel a pixel) ---
    static class NativeLayered
    {
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
            IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, uint dwFlags);

        [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);
        [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr hObject);
        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO bmi, uint usage, out IntPtr ppvBits, IntPtr hSection, uint offset);

        [DllImport("user32.dll")] public static extern bool ReleaseCapture();
        [DllImport("user32.dll")] public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int X; public int Y; public POINT(int x, int y) { X = x; Y = y; } }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE { public int cx; public int cy; public SIZE(int x, int y) { cx = x; cy = y; } }

        [StructLayout(LayoutKind.Sequential)]
        public struct BLENDFUNCTION { public byte BlendOp; public byte BlendFlags; public byte SourceConstantAlpha; public byte AlphaFormat; }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public uint biSize;
            public int biWidth;
            public int biHeight;
            public ushort biPlanes;
            public ushort biBitCount;
            public uint biCompression;
            public uint biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public uint biClrUsed;
            public uint biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFO
        {
            public BITMAPINFOHEADER bmiHeader;
            public uint bmiColors;
        }

        public const int ULW_ALPHA = 2;
        public const byte AC_SRC_OVER = 0;
        public const byte AC_SRC_ALPHA = 1;
        public const int WS_EX_LAYERED = 0x80000;
        public const int WS_THICKFRAME = 0x00040000;
        public const int WM_NCLBUTTONDOWN = 0x00A1;
        public const int HTCAPTION = 2;
        public const int HTBOTTOMRIGHT = 17;
    }

    // Mantiene el bitmap en capas (DIB de 32 bpp) y lo envia a pantalla con UpdateLayeredWindow.
    class SuperficieCapa
    {
        IntPtr hBitmap = IntPtr.Zero;
        IntPtr memDC = IntPtr.Zero;
        IntPtr bits = IntPtr.Zero;
        int ancho, alto;

        void AsegurarTamano(int w, int h)
        {
            if (w == ancho && h == alto && hBitmap != IntPtr.Zero) return;
            Liberar();
            if (w <= 0 || h <= 0) return;
            ancho = w; alto = h;

            IntPtr screenDC = NativeLayered.GetDC(IntPtr.Zero);
            memDC = NativeLayered.CreateCompatibleDC(screenDC);
            NativeLayered.ReleaseDC(IntPtr.Zero, screenDC);

            NativeLayered.BITMAPINFO bmi = new NativeLayered.BITMAPINFO();
            bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(NativeLayered.BITMAPINFOHEADER));
            bmi.bmiHeader.biWidth = w;
            bmi.bmiHeader.biHeight = -h; // top-down
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32;
            bmi.bmiHeader.biCompression = 0; // BI_RGB

            hBitmap = NativeLayered.CreateDIBSection(memDC, ref bmi, 0, out bits, IntPtr.Zero, 0);
            NativeLayered.SelectObject(memDC, hBitmap);
        }

        public unsafe void Actualizar(IntPtr hwnd, Bitmap compuestoStraightAlpha, Point ubicacionPantalla)
        {
            int w = compuestoStraightAlpha.Width;
            int h = compuestoStraightAlpha.Height;
            if (w <= 0 || h <= 0) return;
            AsegurarTamano(w, h);
            if (hBitmap == IntPtr.Zero) return;

            BitmapData datos = compuestoStraightAlpha.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                byte* src = (byte*)datos.Scan0;
                byte* dst = (byte*)bits;
                int totalBytes = w * h * 4;
                for (int i = 0; i < totalBytes; i += 4)
                {
                    byte b = src[i + 0];
                    byte g = src[i + 1];
                    byte r = src[i + 2];
                    byte a = src[i + 3];
                    dst[i + 0] = (byte)(b * a / 255);
                    dst[i + 1] = (byte)(g * a / 255);
                    dst[i + 2] = (byte)(r * a / 255);
                    dst[i + 3] = a;
                }
            }
            finally
            {
                compuestoStraightAlpha.UnlockBits(datos);
            }

            NativeLayered.POINT pptDst = new NativeLayered.POINT(ubicacionPantalla.X, ubicacionPantalla.Y);
            NativeLayered.SIZE size = new NativeLayered.SIZE(w, h);
            NativeLayered.POINT pptSrc = new NativeLayered.POINT(0, 0);
            NativeLayered.BLENDFUNCTION blend = new NativeLayered.BLENDFUNCTION();
            blend.BlendOp = NativeLayered.AC_SRC_OVER;
            blend.BlendFlags = 0;
            blend.SourceConstantAlpha = 255;
            blend.AlphaFormat = NativeLayered.AC_SRC_ALPHA;

            NativeLayered.UpdateLayeredWindow(hwnd, IntPtr.Zero, ref pptDst, ref size, memDC, ref pptSrc, 0, ref blend, NativeLayered.ULW_ALPHA);
        }

        public void Liberar()
        {
            if (hBitmap != IntPtr.Zero) { NativeLayered.DeleteObject(hBitmap); hBitmap = IntPtr.Zero; }
            if (memDC != IntPtr.Zero) { NativeLayered.DeleteDC(memDC); memDC = IntPtr.Zero; }
            ancho = 0; alto = 0;
        }
    }

    // La pizarra en si: ventana sin bordes, redimensionable, movible y con transparencia real.
    public class CanvasForm : Form
    {
        SuperficieCapa capa = new SuperficieCapa();
        Bitmap capaDibujo;
        Point? ultimoPunto = null;
        bool dibujando = false;

        // Deshacer: una copia de la capa de dibujo antes de cada trazo (o de borrar/abrir).
        List<Bitmap> historial = new List<Bitmap>();
        const int MAX_DESHACER = 40;

        public Color ColorTrazo = Color.Red;
        public int GrosorTrazo = 4;
        public int OpacidadTrazo = 255;
        public int OpacidadPizarra = 225;
        public Color ColorPizarra = Color.White;

        const int ESQUINA = 20;
        const int AltoBarra = 24;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeLayered.WS_EX_LAYERED;
                cp.Style |= NativeLayered.WS_THICKFRAME;
                return cp;
            }
        }

        public CanvasForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = true;
            TopMost = true;
            MinimumSize = new Size(200, 150 + AltoBarra);

            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            int w = 900, h = 600 + AltoBarra;
            Bounds = new Rectangle(area.Left + (area.Width - w) / 2, area.Top + (area.Height - h) / 2, w, h);

            capaDibujo = new Bitmap(Width, Height - AltoBarra, PixelFormat.Format32bppArgb);

            SetStyle(ControlStyles.Opaque, true);

            MouseDown += CanvasForm_MouseDown;
            MouseMove += CanvasForm_MouseMove;
            MouseUp += CanvasForm_MouseUp;
            Resize += delegate { RedimensionarCapa(); };
            Load += delegate { Recomponer(); };
            Localizacion.CuandoCambie(this, Recomponer);
            KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.Control && e.KeyCode == Keys.Z) Deshacer();
            };
        }

        void GuardarParaDeshacer()
        {
            historial.Add((Bitmap)capaDibujo.Clone());
            if (historial.Count > MAX_DESHACER)
            {
                historial[0].Dispose();
                historial.RemoveAt(0);
            }
        }

        public void Deshacer()
        {
            if (historial.Count == 0) return;
            Bitmap anterior = historial[historial.Count - 1];
            historial.RemoveAt(historial.Count - 1);
            using (Graphics g = Graphics.FromImage(capaDibujo))
            {
                g.CompositingMode = CompositingMode.SourceCopy;
                g.Clear(Color.Transparent);
                g.DrawImage(anterior, 0, 0, anterior.Width, anterior.Height);
            }
            anterior.Dispose();
            Recomponer();
        }

        // conFondo = false: PNG con fondo transparente (solo el dibujo; ideal para volver a abrirlo aqui).
        // conFondo = true: el dibujo sobre el color de la pizarra, opaco (para verlo o compartirlo).
        public void GuardarImagen(string ruta, bool conFondo, ImageFormat formato)
        {
            using (Bitmap b = new Bitmap(capaDibujo.Width, capaDibujo.Height, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(b))
                {
                    if (conFondo) g.Clear(ColorPizarra);
                    g.DrawImage(capaDibujo, 0, 0, capaDibujo.Width, capaDibujo.Height);
                }
                b.Save(ruta, formato);
            }
        }

        // Carga una imagen como capa de dibujo (un dibujo guardado antes, o cualquier foto para
        // dibujar encima). La pizarra se adapta al tamano de la imagen, sin pasarse de la pantalla.
        public void AbrirImagen(string ruta)
        {
            Bitmap img;
            using (Image tmp = Image.FromFile(ruta)) img = new Bitmap(tmp); // copia: no deja el archivo bloqueado
            using (img)
            {
                GuardarParaDeshacer();
                Rectangle area = Screen.FromControl(this).WorkingArea;
                int w = Math.Max(MinimumSize.Width, Math.Min(img.Width, area.Width));
                int h = Math.Max(MinimumSize.Height, Math.Min(img.Height + AltoBarra, area.Height));
                double escala = Math.Min(1.0, Math.Min((double)w / img.Width, (double)(h - AltoBarra) / img.Height));

                int x = Math.Min(Left, area.Right - w);
                int y = Math.Min(Top, area.Bottom - h);
                Bounds = new Rectangle(Math.Max(area.Left, x), Math.Max(area.Top, y), w, h);

                using (Graphics g = Graphics.FromImage(capaDibujo))
                {
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.Clear(Color.Transparent);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(img, 0, 0, (int)(img.Width * escala), (int)(img.Height * escala));
                }
            }
            Recomponer();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Nada: el contenido visible lo gestiona UpdateLayeredWindow, no el pintado normal.
        }

        void RedimensionarCapa()
        {
            if (Width <= 0 || Height <= AltoBarra) return;
            Bitmap nueva = new Bitmap(Width, Height - AltoBarra, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(nueva))
            {
                g.DrawImage(capaDibujo, 0, 0);
            }
            capaDibujo.Dispose();
            capaDibujo = nueva;
            Recomponer();
        }

        bool EnEsquinaResize(Point p)
        {
            return p.X >= Width - ESQUINA && p.Y >= Height - ESQUINA;
        }

        void CanvasForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (EnEsquinaResize(e.Location))
            {
                NativeLayered.ReleaseCapture();
                NativeLayered.SendMessage(Handle, NativeLayered.WM_NCLBUTTONDOWN, NativeLayered.HTBOTTOMRIGHT, 0);
                return;
            }

            if (e.Y < AltoBarra || (ModifierKeys & Keys.Shift) == Keys.Shift)
            {
                NativeLayered.ReleaseCapture();
                NativeLayered.SendMessage(Handle, NativeLayered.WM_NCLBUTTONDOWN, NativeLayered.HTCAPTION, 0);
                return;
            }

            GuardarParaDeshacer();
            dibujando = true;
            Point punto = new Point(e.X, e.Y - AltoBarra);
            ultimoPunto = punto;

            // Un punto suelto (clic sin arrastrar) tambien deja marca.
            using (Graphics g = Graphics.FromImage(capaDibujo))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush b = new SolidBrush(ColorTrazo))
                {
                    float r = GrosorTrazo / 2f;
                    g.FillEllipse(b, punto.X - r, punto.Y - r, GrosorTrazo, GrosorTrazo);
                }
            }
            Recomponer();
        }

        void CanvasForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dibujando)
            {
                if (e.Y < AltoBarra) Cursor = Cursors.SizeAll;
                else Cursor = EnEsquinaResize(e.Location) ? Cursors.SizeNWSE : Cursors.Cross;
                return;
            }
            if (ultimoPunto.HasValue)
            {
                Point punto = new Point(e.X, e.Y - AltoBarra);
                using (Graphics g = Graphics.FromImage(capaDibujo))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (Pen pen = new Pen(ColorTrazo, GrosorTrazo))
                    {
                        pen.StartCap = LineCap.Round;
                        pen.EndCap = LineCap.Round;
                        g.DrawLine(pen, ultimoPunto.Value, punto);
                    }
                }
                ultimoPunto = punto;
                Recomponer();
            }
        }

        void CanvasForm_MouseUp(object sender, MouseEventArgs e)
        {
            dibujando = false;
            ultimoPunto = null;
        }

        public void Recomponer()
        {
            if (Width <= 0 || Height <= 0) return;
            using (Bitmap final = new Bitmap(Width, Height, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(final))
                {
                    g.CompositingMode = CompositingMode.SourceCopy;
                    // Windows deja pasar los clics en los pixeles con alfa cero de una ventana en capas.
                    int opacidadInteractiva = Math.Max(1, OpacidadPizarra);
                    using (SolidBrush fondo = new SolidBrush(Color.FromArgb(opacidadInteractiva, ColorPizarra)))
                    {
                        g.FillRectangle(fondo, 0, 0, Width, Height);
                    }

                    g.CompositingMode = CompositingMode.SourceOver;
                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        float af = OpacidadTrazo / 255f;
                        float[][] elementos = new float[][]
                        {
                            new float[] {1,0,0,0,0},
                            new float[] {0,1,0,0,0},
                            new float[] {0,0,1,0,0},
                            new float[] {0,0,0,af,0},
                            new float[] {0,0,0,0,1}
                        };
                        ColorMatrix cm = new ColorMatrix(elementos);
                        ia.SetColorMatrix(cm);
                        g.DrawImage(capaDibujo, new Rectangle(0, AltoBarra, Width, Height - AltoBarra),
                            0, 0, capaDibujo.Width, capaDibujo.Height, GraphicsUnit.Pixel, ia);
                    }

                    Rectangle barra = new Rectangle(0, 0, Width, AltoBarra);
                    using (SolidBrush colorBarra = new SolidBrush(Estilo.Acento))
                        g.FillRectangle(colorBarra, barra);
                    using (Font fuente = new Font("Segoe UI", 9F))
                    using (StringFormat centro = new StringFormat {
                        Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center
                    })
                        g.DrawString(Localizacion.T("Arrastra para mover la pizarra"), fuente, Brushes.White, barra, centro);

                    using (Pen pGrip = new Pen(Color.FromArgb(160, 120, 120, 120), 2))
                    {
                        g.DrawLine(pGrip, Width - 4, Height - 12, Width - 12, Height - 4);
                        g.DrawLine(pGrip, Width - 4, Height - 7, Width - 7, Height - 4);
                    }
                }

                capa.Actualizar(Handle, final, Location);
            }
        }

        public void Limpiar()
        {
            GuardarParaDeshacer();
            using (Graphics g = Graphics.FromImage(capaDibujo))
            {
                g.Clear(Color.Transparent);
            }
            Recomponer();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            capa.Liberar();
            capaDibujo.Dispose();
            foreach (Bitmap b in historial) b.Dispose();
            historial.Clear();
            base.OnFormClosed(e);
        }
    }

    // Panel de controles (opaco, normal) para elegir color, grosor y las dos opacidades.
    public class ToolbarForm : Form
    {
        CanvasForm lienzo;
        Panel colorActualPanel;

        public ToolbarForm(CanvasForm lienzoRef, int numero)
        {
            lienzo = lienzoRef;

            Text = numero == 1 ? Localizacion.T("Pizarra - controles") : Localizacion.T("Pizarra ") + numero + Localizacion.T(" - controles");
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            StartPosition = FormStartPosition.Manual;
            Width = 320;
            TopMost = true;
            Font = new Font("Segoe UI", 9F);
            KeyPreview = true;
            KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.Control && e.KeyCode == Keys.Z) { lienzo.Deshacer(); e.Handled = true; }
            };

            int y = 10;

            Label lblInfo = new Label();
            lblInfo.Text = Localizacion.T("Para moverla, arrastra la barra de arriba o usa Mayúsculas.\nArrastra la esquina inferior derecha para cambiar el tamaño.\nCtrl + Z para deshacer.");
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(10, y);
            lblInfo.ForeColor = Color.DimGray;
            Controls.Add(lblInfo);
            y += 68;

            Button btnRojo = new Button();
            btnRojo.Text = Localizacion.T("Rojo");
            btnRojo.BackColor = Color.Red;
            btnRojo.ForeColor = Color.White;
            btnRojo.Location = new Point(10, y);
            btnRojo.Size = new Size(70, 28);
            btnRojo.Click += delegate { lienzo.ColorTrazo = Color.Red; ActualizarColorActual(); };
            Controls.Add(btnRojo);

            Button btnNegro = new Button();
            btnNegro.Text = Localizacion.T("Negro");
            btnNegro.BackColor = Color.Black;
            btnNegro.ForeColor = Color.White;
            btnNegro.Location = new Point(86, y);
            btnNegro.Size = new Size(70, 28);
            btnNegro.Click += delegate { lienzo.ColorTrazo = Color.Black; ActualizarColorActual(); };
            Controls.Add(btnNegro);

            Button btnOtro = new Button();
            btnOtro.Text = Localizacion.T("Otro color...");
            btnOtro.Location = new Point(162, y);
            btnOtro.Size = new Size(100, 28);
            btnOtro.Click += delegate
            {
                using (ColorDialog cd = new ColorDialog())
                {
                    cd.Color = lienzo.ColorTrazo;
                    cd.FullOpen = true;
                    if (cd.ShowDialog(this) == DialogResult.OK)
                    {
                        lienzo.ColorTrazo = cd.Color;
                        ActualizarColorActual();
                    }
                }
            };
            Controls.Add(btnOtro);

            colorActualPanel = new Panel();
            colorActualPanel.Location = new Point(268, y);
            colorActualPanel.Size = new Size(28, 28);
            colorActualPanel.BorderStyle = BorderStyle.FixedSingle;
            colorActualPanel.BackColor = lienzo.ColorTrazo;
            Controls.Add(colorActualPanel);
            y += 38;

            Label lblGrosor = new Label();
            lblGrosor.Text = Localizacion.T("Grosor del rotulador:");
            lblGrosor.AutoSize = true;
            lblGrosor.Location = new Point(10, y);
            Controls.Add(lblGrosor);
            y += 18;
            TrackBar sliderGrosor = new TrackBar();
            sliderGrosor.Minimum = 1;
            sliderGrosor.Maximum = 24;
            sliderGrosor.Value = lienzo.GrosorTrazo;
            sliderGrosor.Location = new Point(4, y);
            sliderGrosor.Width = 296;
            sliderGrosor.TickStyle = TickStyle.None;
            sliderGrosor.Scroll += delegate { lienzo.GrosorTrazo = sliderGrosor.Value; };
            Controls.Add(sliderGrosor);
            y += 42;

            Label lblTrazo = new Label();
            lblTrazo.Text = Localizacion.T("Opacidad del dibujo:");
            lblTrazo.AutoSize = true;
            lblTrazo.Location = new Point(10, y);
            Controls.Add(lblTrazo);
            y += 18;
            TrackBar sliderTrazo = new TrackBar();
            sliderTrazo.Minimum = 0;
            sliderTrazo.Maximum = 255;
            sliderTrazo.Value = lienzo.OpacidadTrazo;
            sliderTrazo.Location = new Point(4, y);
            sliderTrazo.Width = 296;
            sliderTrazo.TickStyle = TickStyle.None;
            sliderTrazo.Scroll += delegate { lienzo.OpacidadTrazo = sliderTrazo.Value; lienzo.Recomponer(); };
            Controls.Add(sliderTrazo);
            y += 42;

            Label lblPizarra = new Label();
            lblPizarra.Text = Localizacion.T("Opacidad de la pizarra:");
            lblPizarra.AutoSize = true;
            lblPizarra.Location = new Point(10, y);
            Controls.Add(lblPizarra);
            y += 18;
            TrackBar sliderPizarra = new TrackBar();
            sliderPizarra.Minimum = 0;
            sliderPizarra.Maximum = 255;
            sliderPizarra.Value = lienzo.OpacidadPizarra;
            sliderPizarra.Location = new Point(4, y);
            sliderPizarra.Width = 296;
            sliderPizarra.TickStyle = TickStyle.None;
            sliderPizarra.Scroll += delegate { lienzo.OpacidadPizarra = sliderPizarra.Value; lienzo.Recomponer(); };
            Controls.Add(sliderPizarra);
            y += 50;

            Button btnDeshacer = new Button();
            btnDeshacer.Text = Localizacion.T("↶ Deshacer");
            btnDeshacer.Location = new Point(10, y);
            btnDeshacer.Size = new Size(145, 30);
            btnDeshacer.Click += delegate { lienzo.Deshacer(); };
            Controls.Add(btnDeshacer);

            Button btnLimpiar = new Button();
            btnLimpiar.Text = Localizacion.T("Borrar todo");
            btnLimpiar.Location = new Point(161, y);
            btnLimpiar.Size = new Size(145, 30);
            btnLimpiar.Click += delegate { lienzo.Limpiar(); };
            Controls.Add(btnLimpiar);
            y += 36;

            Button btnAbrir = new Button();
            btnAbrir.Text = Localizacion.T("Abrir dibujo...");
            btnAbrir.Location = new Point(10, y);
            btnAbrir.Size = new Size(145, 30);
            btnAbrir.Click += delegate { Abrir(); };
            Controls.Add(btnAbrir);

            Button btnGuardar = new Button();
            btnGuardar.Text = Localizacion.T("Guardar dibujo...");
            btnGuardar.Location = new Point(161, y);
            btnGuardar.Size = new Size(145, 30);
            btnGuardar.Click += delegate { Guardar(); };
            Controls.Add(btnGuardar);
            y += 36;

            Button btnNueva = new Button();
            btnNueva.Text = Localizacion.T("+ Nueva pizarra");
            btnNueva.Location = new Point(10, y);
            btnNueva.Size = new Size(145, 30);
            btnNueva.Click += delegate { ProgramaPizarra.NuevaPizarra(lienzo); };
            Controls.Add(btnNueva);

            Button btnCerrar = new Button();
            btnCerrar.Text = Localizacion.T("Cerrar esta pizarra");
            btnCerrar.Location = new Point(161, y);
            btnCerrar.Size = new Size(145, 30);
            btnCerrar.Click += delegate { Close(); };
            Controls.Add(btnCerrar);

            ClientSize = new Size(310, y + 82);
            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 104, ClientSize.Height - 39),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            Estilo.PonerCabecera(this, numero == 1 ? Localizacion.T("Pizarra") : Localizacion.T("Pizarra ") + numero, null);
            Estilo.Aplicar(this);
            // A la izquierda de la pizarra si cabe; si no, encima.
            Rectangle area = Screen.FromControl(lienzo).WorkingArea;
            if (lienzo.Left - Width - 8 >= area.Left)
                Location = new Point(lienzo.Left - Width - 8, Math.Max(area.Top, lienzo.Top));
            else
                Location = new Point(Math.Max(area.Left, lienzo.Left), Math.Max(area.Top, lienzo.Top - Height - 8));

            FormClosed += CerrarPareja;
            lienzo.FormClosed += CerrarPareja;
        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Pizarra"),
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
                    Text = Localizacion.T("Dibuja y anota en pizarras flotantes.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Pizarra"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        void Abrir()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = Localizacion.T("Abrir dibujo o imagen");
                dlg.Filter = Localizacion.T("Imágenes (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Todos los archivos (*.*)|*.*");
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try { lienzo.AbrirImagen(dlg.FileName); }
                catch (Exception ex)
                {
                    MessageBox.Show(this, Localizacion.T("No se pudo abrir la imagen:\n") + ex.Message, Localizacion.T("Pizarra"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void Guardar()
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = Localizacion.T("Guardar dibujo");
                dlg.Filter = Localizacion.T("PNG con fondo transparente - para seguir dibujándolo aquí (*.png)|*.png")
                    + Localizacion.T("|PNG con el fondo de la pizarra (*.png)|*.png")
                    + Localizacion.T("|JPG con el fondo de la pizarra (*.jpg)|*.jpg");
                dlg.FileName = "pizarra_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    if (dlg.FilterIndex == 3) lienzo.GuardarImagen(dlg.FileName, true, ImageFormat.Jpeg);
                    else lienzo.GuardarImagen(dlg.FileName, dlg.FilterIndex == 2, ImageFormat.Png);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, Localizacion.T("No se pudo guardar:\n") + ex.Message, Localizacion.T("Pizarra"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void ActualizarColorActual()
        {
            colorActualPanel.BackColor = lienzo.ColorTrazo;
        }

        void CerrarPareja(object sender, FormClosedEventArgs e)
        {
            // Desconectar ambos eventos antes de cerrar la otra ventana.
            FormClosed -= CerrarPareja;
            lienzo.FormClosed -= CerrarPareja;
            if (sender == lienzo) Close();
            else lienzo.Close();
            ProgramaPizarra.PizarraCerrada();
        }
    }

    public static class ProgramaPizarra
    {
        static int abiertas = 0;
        static int contador = 0;

        // Cada pizarra es una pareja lienzo + panel de controles. El programa termina al cerrar la ultima.
        public static void NuevaPizarra(CanvasForm cercaDe)
        {
            contador++;
            abiertas++;
            CanvasForm lienzo = new CanvasForm();
            lienzo.Text = contador == 1 ? Localizacion.T("Pizarra") : Localizacion.T("Pizarra ") + contador;
            if (cercaDe != null)
            {
                Rectangle area = Screen.FromControl(cercaDe).WorkingArea;
                int x = cercaDe.Left + 40, y = cercaDe.Top + 40;
                if (x + lienzo.Width > area.Right) x = area.Left + 20;
                if (y + lienzo.Height > area.Bottom) y = area.Top + 20;
                lienzo.Location = new Point(x, y);
            }
            else
            {
                // Primera pizarra: pizarra + panel de controles (a su izquierda) centrados juntos,
                // encogiendo la pizarra si la pantalla es pequena para que el panel no la tape.
                Rectangle area = Screen.PrimaryScreen.WorkingArea;
                const int anchoPanel = 320 + 8;
                int w = Math.Min(lienzo.Width, area.Width - anchoPanel - 20);
                int h = Math.Min(lienzo.Height, area.Height - 20);
                int x = area.Left + (area.Width - (w + anchoPanel)) / 2 + anchoPanel;
                int y = area.Top + (area.Height - h) / 2;
                lienzo.Bounds = new Rectangle(x, y, w, h);
            }
            lienzo.Show();

            ToolbarForm barra = new ToolbarForm(lienzo, contador);
            barra.Show();
        }

        public static void PizarraCerrada()
        {
            abiertas--;
            if (abiertas == 0) Application.ExitThread();
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(214, 51, 108);
            Application.SetCompatibleTextRenderingDefault(false);

            NuevaPizarra(null);

            Application.Run();
        }
    }
}
