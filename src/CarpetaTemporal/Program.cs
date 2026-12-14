using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace CarpetaTemporalApp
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

    static class InicioAutomatico
    {
        const string Ruta = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        const string Nombre = "CarpetaTemporalLimpieza";

        public static bool EstaActivado()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Ruta))
                {
                    return k != null && k.GetValue(Nombre) != null;
                }
            }
            catch { return false; }
        }

        public static void Activar()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Ruta, true))
                {
                    if (k != null) k.SetValue(Nombre, "\"" + Application.ExecutablePath + "\" /vaciar-silencioso");
                }
            }
            catch { }
        }

        public static void Desactivar()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Ruta, true))
                {
                    if (k != null && k.GetValue(Nombre) != null) k.DeleteValue(Nombre);
                }
            }
            catch { }
        }
    }

    static class Carpeta
    {
        public static string Ruta
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Nombre);
            }
        }

        public const string Nombre = "Carpeta Temporal";

        public static void AsegurarExiste(string ruta)
        {
            Directory.CreateDirectory(ruta);
            if ((File.GetAttributes(ruta) & FileAttributes.ReparsePoint) != 0)
                throw new IOException(Localizacion.T("La carpeta temporal es un enlace o punto de montaje."));
        }

        public static void Eliminar(string ruta)
        {
            if (!Directory.Exists(ruta)) return;
            if ((File.GetAttributes(ruta) & FileAttributes.ReparsePoint) != 0)
                throw new IOException(Localizacion.T("La carpeta temporal es un enlace o punto de montaje."));
            Directory.Delete(ruta, true);
        }

        public static int Vaciar(string ruta)
        {
            AsegurarExiste(ruta);
            int borrados = 0;
            try
            {
                foreach (string f in Directory.GetFiles(ruta))
                {
                    try { File.Delete(f); borrados++; } catch { }
                }
                foreach (string d in Directory.GetDirectories(ruta))
                {
                    try { Directory.Delete(d, true); borrados++; } catch { }
                }
            }
            catch { }
            return borrados;
        }
    }

    public class MainForm : Form
    {
        Label lblRuta;
        Label lblEstado;
        CheckBox chkAutoLimpiar;
        readonly CheckBox chkEliminarAlSalir;
        string rutaActual = Carpeta.Ruta;

        public MainForm()
        {
            Text = Localizacion.T("Carpeta Temporal");
            ClientSize = new Size(568, 275);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            Label lblTitulo = new Label();
            lblTitulo.Text = Localizacion.T("Carpeta Temporal");
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 16);
            Controls.Add(lblTitulo);

            Label lblSub = new Label();
            lblSub.Text = Localizacion.T("Todo lo que pongas aqui se borra solo en cada arranque de Windows");
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(20, 46);
            Controls.Add(lblSub);

            lblRuta = new Label();
            lblRuta.Text = rutaActual;
            lblRuta.Size = new Size(ClientSize.Width - 40, 32);
            lblRuta.AutoEllipsis = true;
            Localizacion.NoTraducir(lblRuta);
            lblRuta.Font = new Font("Consolas", 8.5F);
            lblRuta.ForeColor = Color.FromArgb(60, 100, 160);
            lblRuta.Location = new Point(20, 74);
            Controls.Add(lblRuta);

            Button btnAbrir = new Button();
            btnAbrir.Text = Localizacion.T("Abrir la carpeta");
            btnAbrir.Location = new Point(20, 106);
            btnAbrir.Size = new Size(170, 34);
            btnAbrir.Click += delegate {
                EjecutarOperacion(delegate {
                    Carpeta.AsegurarExiste(rutaActual);
                    Process.Start("explorer.exe", "\"" + rutaActual + "\"");
                });
            };
            Controls.Add(btnAbrir);

            Button btnVaciar = new Button();
            btnVaciar.Text = Localizacion.T("Vaciarla ahora");
            btnVaciar.Location = new Point(200, 106);
            btnVaciar.Size = new Size(170, 34);
            btnVaciar.BackColor = Color.FromArgb(190, 90, 70);
            btnVaciar.ForeColor = Color.White;
            btnVaciar.FlatStyle = FlatStyle.Flat;
            btnVaciar.Click += delegate
            {
                if (!ConfirmarBorrado(Localizacion.T("Se borrará todo el contenido de esta carpeta:"), Localizacion.T("Vaciar carpeta temporal")))
                    return;
                EjecutarOperacion(delegate {
                    int n = Carpeta.Vaciar(rutaActual);
                    lblEstado.Text = n + Localizacion.T(" elemento(s) borrado(s).");
                });
            };
            Controls.Add(btnVaciar);

            var examinar = new Button {
                Text = Localizacion.T("Examinar…"),
                Location = new Point(380, 106),
                Size = new Size(168, 34)
            };
            examinar.Click += Examinar;
            Controls.Add(examinar);

            chkAutoLimpiar = new CheckBox();
            chkAutoLimpiar.Text = Localizacion.T("Vaciar la carpeta del Escritorio al iniciar Windows");
            chkAutoLimpiar.AutoSize = true;
            chkAutoLimpiar.Location = new Point(20, 156);
            chkAutoLimpiar.Checked = InicioAutomatico.EstaActivado();
            chkAutoLimpiar.CheckedChanged += delegate
            {
                if (chkAutoLimpiar.Checked) InicioAutomatico.Activar();
                else InicioAutomatico.Desactivar();
            };
            Controls.Add(chkAutoLimpiar);

            chkEliminarAlSalir = new CheckBox {
                Text = Localizacion.T("Eliminar la carpeta activa al cerrar"),
                AutoSize = true,
                Location = new Point(20, 186)
            };
            Controls.Add(chkEliminarAlSalir);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 114, ClientSize.Height - 41),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            lblEstado = new Label();
            lblEstado.Text = Localizacion.T("Listo.");
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = Color.DimGray;
            lblEstado.Location = new Point(20, 237);
            Controls.Add(lblEstado);

            Estilo.PonerCabecera(this, Localizacion.T("Carpeta Temporal"), Localizacion.T("Crea una carpeta para archivos que puedes borrar"), lblTitulo, lblSub);
            Estilo.Principal(btnAbrir);
            Estilo.Aplicar(this);
            Shown += delegate { EjecutarOperacion(delegate { Carpeta.AsegurarExiste(rutaActual); }); };
        }

        void Examinar(object sender, EventArgs e)
        {
            using (var selector = new FolderBrowserDialog {
                Description = Localizacion.T("Elige dónde crear la subcarpeta Carpeta Temporal para esta sesión."),
                SelectedPath = Path.GetDirectoryName(rutaActual)
            })
            {
                if (selector.ShowDialog(this) != DialogResult.OK) return;
                EjecutarOperacion(delegate {
                    string ruta = Path.Combine(selector.SelectedPath, Carpeta.Nombre);
                    if (!string.Equals(ruta, rutaActual, StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(ruta, Carpeta.Ruta, StringComparison.OrdinalIgnoreCase)
                        && (Directory.Exists(ruta) || File.Exists(ruta)))
                    {
                        MessageBox.Show(this, Localizacion.T("Ya existe una carpeta o archivo con ese nombre. Elige otra ubicación."),
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    Carpeta.AsegurarExiste(ruta);
                    rutaActual = ruta;
                    lblRuta.Text = ruta;
                    lblEstado.Text = Localizacion.T("Carpeta activa actualizada.");
                    Process.Start("explorer.exe", "\"" + rutaActual + "\"");
                });
            }
        }

        bool ConfirmarBorrado(string aviso, string titulo)
        {
            return MessageBox.Show(this, aviso + "\r\n\r\n" + rutaActual + Localizacion.T("\r\n\r\n¿Continuar?"),
                titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel || e.CloseReason != CloseReason.UserClosing || !chkEliminarAlSalir.Checked
                || !Directory.Exists(rutaActual)) return;

            if (ConfirmarBorrado(Localizacion.T("Se borrará esta carpeta y todo su contenido. Si eliges No, se conservará."),
                Localizacion.T("Eliminar carpeta al cerrar")))
                e.Cancel = !EjecutarOperacion(delegate { Carpeta.Eliminar(rutaActual); });
        }

        bool EjecutarOperacion(Action operacion)
        {
            try
            {
                operacion();
                return true;
            }
            catch (Exception ex)
            {
                if (!(ex is IOException) && !(ex is UnauthorizedAccessException)
                    && !(ex is System.ComponentModel.Win32Exception)) throw;
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Carpeta temporal"),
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
                    Text = Localizacion.T("Carpeta temporal crea una carpeta para guardar archivos prescindibles.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Carpeta temporal"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }
    }

    public static class ProgramaCarpetaTemporal
    {
        [STAThread]
        public static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "/vaciar-silencioso")
            {
                // Lanzado desde el arranque de Windows: vaciar y salir sin mostrar ventana.
                try { Carpeta.Vaciar(Carpeta.Ruta); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                return;
            }

            Application.EnableVisualStyles();

            Estilo.Acento = Color.FromArgb(74, 111, 165);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
