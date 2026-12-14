using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace PostItsApp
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

    // --- Truco estandar para mover/redimensionar una ventana sin bordes nativos ---
    static class ArrastreNativo
    {
        [DllImport("user32.dll")] public static extern bool ReleaseCapture();
        [DllImport("user32.dll")] public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        public const int WM_NCLBUTTONDOWN = 0x00A1;
        public const int HTCAPTION = 2;
        public const int HTBOTTOMRIGHT = 17;

        public static void Mover(IntPtr handle)
        {
            ReleaseCapture();
            SendMessage(handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }

        public static void Redimensionar(IntPtr handle)
        {
            ReleaseCapture();
            SendMessage(handle, WM_NCLBUTTONDOWN, HTBOTTOMRIGHT, 0);
        }
    }

    // --- Los 8 colores disponibles ---
    static class ColoresPostit
    {
        public static readonly Color[] Colores = new Color[]
        {
            Color.FromArgb(255, 250, 212), // Amarillo
            Color.FromArgb(255, 227, 234), // Rosa
            Color.FromArgb(225, 246, 230), // Verde
            Color.FromArgb(224, 239, 255), // Azul
            Color.FromArgb(255, 235, 213), // Naranja
            Color.FromArgb(240, 230, 255), // Morado
            Color.FromArgb(235, 238, 244), // Gris
            Color.FromArgb(255, 253, 246)  // Marfil
        };

        public static readonly string[] Nombres = new string[]
        {
            "Amarillo", "Rosa", "Verde", "Azul", "Naranja", "Morado", "Gris", "Marfil"
        };

        public static Color Franja(Color cuerpo)
        {
            return Estilo.Mezclar(cuerpo, Color.FromArgb(72, 63, 64), 0.045);
        }

        public static Bitmap IconoColor(Color c)
        {
            Bitmap b = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(b))
            {
                using (SolidBrush br = new SolidBrush(c)) g.FillRectangle(br, 0, 0, 16, 16);
                using (Pen p = new Pen(Color.FromArgb(120, 0, 0, 0))) g.DrawRectangle(p, 0, 0, 15, 15);
            }
            return b;
        }
    }

    // --- Datos de una nota, lo que se guarda/carga ---
    public class DatosNota
    {
        public int X, Y, W, H, ColorIndex;
        public string Texto = "";
    }

    // --- Guardar / cargar todas las notas en disco ---
    static class Almacen
    {
        public static string Carpeta
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PostIts"); }
        }

        public static string RutaArchivo { get { return Path.Combine(Carpeta, "notas.dat"); } }

        public static bool ExisteConfiguracionPrevia()
        {
            return File.Exists(RutaArchivo);
        }

        public static List<DatosNota> Cargar()
        {
            List<DatosNota> lista = new List<DatosNota>();
            if (!File.Exists(RutaArchivo)) return lista;

            string[] lineas = File.ReadAllLines(RutaArchivo, Encoding.UTF8);

            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                string[] partes = linea.Split('|');
                if (partes.Length < 6) throw new InvalidDataException(Localizacion.T("El archivo de notas contiene una entrada incompleta."));
                try
                {
                    DatosNota d = new DatosNota();
                    d.X = int.Parse(partes[0]);
                    d.Y = int.Parse(partes[1]);
                    d.W = int.Parse(partes[2]);
                    d.H = int.Parse(partes[3]);
                    d.ColorIndex = int.Parse(partes[4]);
                    byte[] bytes = Convert.FromBase64String(partes[5]);
                    d.Texto = Encoding.UTF8.GetString(bytes);
                    lista.Add(d);
                }
                catch (FormatException ex) { throw new InvalidDataException(Localizacion.T("El archivo de notas contiene una entrada inválida."), ex); }
                catch (OverflowException ex) { throw new InvalidDataException(Localizacion.T("El archivo de notas contiene un valor fuera de rango."), ex); }
            }
            return lista;
        }

        public static void Guardar(List<DatosNota> notas)
        {
            Directory.CreateDirectory(Carpeta);
            var sb = new StringBuilder();
            foreach (DatosNota d in notas)
            {
                string texto64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(d.Texto ?? ""));
                sb.AppendLine(d.X + "|" + d.Y + "|" + d.W + "|" + d.H + "|" + d.ColorIndex + "|" + texto64);
            }

            string temporal = Path.Combine(Carpeta, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllText(temporal, sb.ToString(), Encoding.UTF8);
                if (File.Exists(RutaArchivo)) File.Replace(temporal, RutaArchivo, null);
                else File.Move(temporal, RutaArchivo);
            }
            finally { File.Delete(temporal); }
        }
    }

    // --- Arranque con Windows (clave de Registro estandar) ---
    static class InicioAutomatico
    {
        const string Ruta = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        const string Nombre = "PostIts";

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
                    if (k != null) k.SetValue(Nombre, "\"" + Application.ExecutablePath + "\"");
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

    // --- El gestor central: lleva la lista de notas abiertas y coordina guardado ---
    static class GestorNotas
    {
        static readonly List<NotaForm> Abiertas = new List<NotaForm>();
        static int siguienteColor;
        static bool guardadasParaApagar;

        public static bool GuardarTodo(NotaForm excluir = null, IWin32Window propietario = null, bool informarError = false)
        {
            try
            {
                var datos = new List<DatosNota>();
                foreach (NotaForm nota in Abiertas)
                    if (!nota.IsDisposed && nota != excluir) datos.Add(nota.ObtenerDatos());
                Almacen.Guardar(datos);
                return true;
            }
            catch (Exception ex)
            {
                if (!(ex is IOException) && !(ex is UnauthorizedAccessException)) throw;
                if (informarError)
                    MessageBox.Show(propietario, Localizacion.T("No se pudieron guardar las notas.\r\n") + ex.Message,
                        Localizacion.T("Post-its"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static void GuardarAlApagar()
        {
            if (!guardadasParaApagar) guardadasParaApagar = GuardarTodo();
        }

        public static void CrearNota(DatosNota datos)
        {
            var nota = new NotaForm(datos);
            Abiertas.Add(nota);
            siguienteColor = (nota.ColorActual + 1) % ColoresPostit.Colores.Length;
            nota.Show();
        }

        public static void QuitarNota(NotaForm nota)
        {
            Abiertas.Remove(nota);
        }

        public static void NuevaNota()
        {
            int n = Abiertas.Count;
            int total = ColoresPostit.Colores.Length;
            var usados = new bool[total];
            foreach (NotaForm nota in Abiertas) usados[nota.ColorActual] = true;
            int color = siguienteColor;
            for (int i = 0; i < total; i++)
            {
                int candidato = (siguienteColor + i) % total;
                if (!usados[candidato])
                {
                    color = candidato;
                    break;
                }
            }

            CrearNota(new DatosNota {
                X = 80 + (n % 8) * 30, Y = 80 + (n % 8) * 30,
                W = 260, H = 240, ColorIndex = color
            });
            GuardarTodo(informarError: true);
        }

        public static void MostrarTodas()
        {
            foreach (NotaForm f in Abiertas)
            {
                if (f.IsDisposed) continue;
                if (f.WindowState == FormWindowState.Minimized) f.WindowState = FormWindowState.Normal;
                f.Show();
                f.Activate();
                f.BringToFront();
            }
        }
    }

    // --- Una nota individual ---
    public class NotaForm : Form
    {
        Panel franja;
        Label lblColor;
        Label lblCerrar;
        Localizacion.BotonIdioma btnIdioma;
        TextBox caja;
        Panel grip;
        ContextMenuStrip menuColores;
        ContextMenuStrip menuNota;
        MenuStrip barraMenu;
        Timer temporizadorGuardado;

        int colorIndex;
        internal int ColorActual { get { return colorIndex; } }
        const int ALTO_FRANJA = 24;
        const int TAM_GRIP = 24;

        public NotaForm(DatosNota datos)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            MinimumSize = new Size(220, 140);
            Bounds = new Rectangle(datos.X, datos.Y, Math.Max(datos.W, 220), Math.Max(datos.H, 140));
            colorIndex = (datos.ColorIndex >= 0 && datos.ColorIndex < ColoresPostit.Colores.Length) ? datos.ColorIndex : 0;

            franja = new Panel();
            franja.Dock = DockStyle.Top;
            franja.Height = ALTO_FRANJA;
            franja.MouseDown += Franja_MouseDown;
            Controls.Add(franja);

            lblColor = new Label();
            lblColor.Text = "●";
            lblColor.Font = new Font("Segoe UI", 11F);
            lblColor.AutoSize = false;
            lblColor.Size = new Size(26, ALTO_FRANJA);
            lblColor.TextAlign = ContentAlignment.MiddleCenter;
            lblColor.Location = new Point(2, 0);
            lblColor.Cursor = Cursors.Hand;
            lblColor.Click += LblColor_Click;
            franja.Controls.Add(lblColor);

            lblCerrar = new Label();
            lblCerrar.Text = "×";
            lblCerrar.AccessibleName = Localizacion.T("Cerrar nota");
            lblCerrar.Font = new Font("Segoe UI", 9.5F);
            lblCerrar.AutoSize = false;
            lblCerrar.Size = new Size(26, ALTO_FRANJA);
            lblCerrar.TextAlign = ContentAlignment.MiddleCenter;
            lblCerrar.Cursor = Cursors.Hand;
            lblCerrar.Click += delegate { Close(); };
            franja.Controls.Add(lblCerrar);
            btnIdioma = new Localizacion.BotonIdioma { Size = new Size(32, 22) };
            franja.Controls.Add(btnIdioma);

            caja = new TextBox();
            caja.Multiline = true;
            caja.BorderStyle = BorderStyle.None;
            caja.Font = new Font("Segoe UI", 10.5F);
            caja.Text = datos.Texto;
            caja.SelectionStart = caja.TextLength;
            caja.SelectionLength = 0;
            caja.AcceptsReturn = true;
            caja.AcceptsTab = false;
            caja.ScrollBars = ScrollBars.Vertical;
            caja.TextChanged += delegate { ProgramarGuardado(); };
            Controls.Add(caja);

            grip = new Panel();
            grip.Size = new Size(TAM_GRIP, TAM_GRIP);
            grip.Cursor = Cursors.SizeNWSE;
            grip.Paint += Grip_Paint;
            grip.MouseDown += delegate (object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left) ArrastreNativo.Redimensionar(Handle);
            };
            Controls.Add(grip);
            grip.BringToFront();

            menuColores = new ContextMenuStrip();
            menuColores.Items.AddRange(CrearColores());
            Localizacion.CuandoCambie(this, delegate {
                foreach (ToolStripItem opcionColor in menuColores.Items)
                    opcionColor.Text = Localizacion.Vista(opcionColor.Text);
            });

            var archivo = new ToolStripMenuItem(Localizacion.T("&Archivo"));
            archivo.DropDownItems.Add(Comando(Localizacion.T("&Nueva nota"), GestorNotas.NuevaNota, Keys.Control | Keys.N));
            archivo.DropDownItems.Add(Comando(Localizacion.T("&Guardar"), GuardarNota, Keys.Control | Keys.S));
            archivo.DropDownItems.Add(new ToolStripSeparator());
            archivo.DropDownItems.Add(Comando(Localizacion.T("&Cerrar nota"), Close, Keys.Control | Keys.W));

            var edicion = new ToolStripMenuItem(Localizacion.T("&Edición"));
            edicion.DropDownItems.Add(Comando(Localizacion.T("&Deshacer"), caja.Undo, Keys.Control | Keys.Z));
            edicion.DropDownItems.Add(new ToolStripSeparator());
            edicion.DropDownItems.Add(Comando(Localizacion.T("Cor&tar"), caja.Cut, Keys.Control | Keys.X));
            edicion.DropDownItems.Add(Comando(Localizacion.T("&Copiar"), caja.Copy, Keys.Control | Keys.C));
            edicion.DropDownItems.Add(Comando(Localizacion.T("&Pegar"), caja.Paste, Keys.Control | Keys.V));
            edicion.DropDownItems.Add(Comando(Localizacion.T("&Eliminar selección"), delegate { caja.SelectedText = ""; }));
            edicion.DropDownItems.Add(new ToolStripSeparator());
            edicion.DropDownItems.Add(Comando(Localizacion.T("Seleccionar &todo"), caja.SelectAll, Keys.Control | Keys.A));

            var ayuda = new ToolStripMenuItem(Localizacion.T("A&yuda"));
            ayuda.DropDownItems.Add(Comando(Localizacion.T("Acerca de…"), delegate { ProgramaPostIts.MostrarAcercaDe(this); }));

            barraMenu = new MenuStrip { Dock = DockStyle.None, AutoSize = false, GripStyle = ToolStripGripStyle.Hidden };
            barraMenu.Items.AddRange(new ToolStripItem[] { archivo, edicion, ayuda });
            MainMenuStrip = barraMenu;
            Controls.Add(barraMenu);
            barraMenu.BringToFront();

            menuNota = new ContextMenuStrip();
            menuNota.Items.Add(Comando(Localizacion.T("Guardar"), GuardarNota));
            var color = new ToolStripMenuItem(Localizacion.T("Cambiar de color"));
            color.DropDownItems.AddRange(CrearColores());
            menuNota.Items.Add(color);
            menuNota.Items.Add(Comando(Localizacion.T("Cerrar nota"), Close));
            menuNota.Items.Add(new ToolStripSeparator());
            menuNota.Items.Add(Comando(Localizacion.T("Cortar"), caja.Cut));
            menuNota.Items.Add(Comando(Localizacion.T("Copiar"), caja.Copy));
            menuNota.Items.Add(Comando(Localizacion.T("Pegar"), caja.Paste));
            menuNota.Items.Add(Comando(Localizacion.T("Seleccionar todo"), caja.SelectAll));
            ContextMenuStrip = menuNota;
            franja.ContextMenuStrip = menuNota;
            lblColor.ContextMenuStrip = menuNota;
            lblCerrar.ContextMenuStrip = menuNota;
            caja.ContextMenuStrip = menuNota;
            grip.ContextMenuStrip = menuNota;

            temporizadorGuardado = new Timer();
            temporizadorGuardado.Interval = 700;
            temporizadorGuardado.Tick += delegate { temporizadorGuardado.Stop(); GestorNotas.GuardarTodo(); };

            AplicarColor();
            PosicionarControles();

            Resize += delegate { PosicionarControles(); ProgramarGuardado(); };
            LocationChanged += delegate { ProgramarGuardado(); };
        }

        static ToolStripMenuItem Comando(string texto, Action ejecutar, Keys atajo = Keys.None)
        {
            var item = new ToolStripMenuItem(texto);
            item.ShortcutKeys = atajo;
            item.Click += delegate { ejecutar(); };
            return item;
        }

        ToolStripItem[] CrearColores()
        {
            var items = new ToolStripItem[ColoresPostit.Colores.Length];
            for (int i = 0; i < items.Length; i++)
            {
                int indice = i;
                var item = Comando(Localizacion.T(ColoresPostit.Nombres[i]), delegate { CambiarColor(indice); });
                item.Image = ColoresPostit.IconoColor(ColoresPostit.Colores[i]);
                items[i] = item;
            }
            return items;
        }

        void GuardarNota()
        {
            if (GestorNotas.GuardarTodo(propietario: this, informarError: true))
                temporizadorGuardado.Stop();
        }

        void Franja_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) ArrastreNativo.Mover(Handle);
        }

        void LblColor_Click(object sender, EventArgs e)
        {
            menuColores.Show(lblColor, new Point(0, lblColor.Height));
        }

        void Grip_Paint(object sender, PaintEventArgs e)
        {
            var pliegue = new Point[] {
                new Point(0, 0), new Point(TAM_GRIP - 1, 0), new Point(0, TAM_GRIP - 1)
            };
            Color papel = ColoresPostit.Colores[colorIndex];
            using (var reverso = new SolidBrush(Estilo.Mezclar(papel, Color.FromArgb(108, 86, 74), 0.17)))
                e.Graphics.FillPolygon(reverso, pliegue);
            using (var linea = new Pen(Estilo.Mezclar(papel, Color.FromArgb(108, 86, 74), 0.25)))
                e.Graphics.DrawLines(linea, new Point[] { pliegue[2], pliegue[0], pliegue[1] });
        }

        void CambiarColor(int indice)
        {
            colorIndex = indice;
            AplicarColor();
            GestorNotas.GuardarTodo();
        }

        void AplicarColor()
        {
            Color cuerpo = ColoresPostit.Colores[colorIndex];
            Color franjaColor = ColoresPostit.Franja(cuerpo);
            BackColor = franjaColor;
            franja.BackColor = franjaColor;
            lblColor.BackColor = franjaColor;
            lblColor.ForeColor = cuerpo;
            lblCerrar.BackColor = franjaColor;
            lblCerrar.ForeColor = Color.FromArgb(40, 40, 40);
            barraMenu.BackColor = franjaColor;
            caja.BackColor = cuerpo;
            caja.ForeColor = Color.FromArgb(40, 40, 40);
            grip.BackColor = cuerpo;
            grip.Invalidate();
        }

        void PosicionarControles()
        {
            barraMenu.SetBounds(0, ALTO_FRANJA, ClientSize.Width, 24);
            int inicioTexto = barraMenu.Bottom;
            caja.SetBounds(6, inicioTexto + 4, Math.Max(0, ClientSize.Width - 12),
                Math.Max(0, ClientSize.Height - inicioTexto - TAM_GRIP - 4));
            grip.Location = new Point(ClientSize.Width - TAM_GRIP, ClientSize.Height - TAM_GRIP);
            lblCerrar.Location = new Point(franja.Width - 26, 0);
            btnIdioma.Location = new Point(franja.Width - 61, 1);

            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;
            using (var contorno = new System.Drawing.Drawing2D.GraphicsPath())
            {
                contorno.AddPolygon(new Point[] {
                    new Point(0, 0), new Point(ancho, 0), new Point(ancho, alto - TAM_GRIP),
                    new Point(ancho - TAM_GRIP, alto), new Point(0, alto)
                });
                Region = new Region(contorno);
            }
        }

        void ProgramarGuardado()
        {
            temporizadorGuardado.Stop();
            temporizadorGuardado.Start();
        }

        public DatosNota ObtenerDatos()
        {
            DatosNota d = new DatosNota();
            d.X = Left; d.Y = Top; d.W = Width; d.H = Height;
            d.ColorIndex = colorIndex;
            d.Texto = caja.Text;
            return d;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel) return;
            if (e.CloseReason == CloseReason.WindowsShutDown)
            {
                GestorNotas.GuardarAlApagar();
                return;
            }
            if (e.CloseReason != CloseReason.UserClosing) return;

            if (string.IsNullOrWhiteSpace(caja.Text))
            {
                e.Cancel = !GestorNotas.GuardarTodo(this, this, true);
                return;
            }

            var confirmar = MessageBox.Show(this, Localizacion.T("¿Cerrar y borrar esta nota?"),
                Localizacion.T("Post-its"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            e.Cancel = confirmar != DialogResult.Yes || !GestorNotas.GuardarTodo(this, this, true);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            temporizadorGuardado.Dispose();
            menuColores.Dispose();
            menuNota.Dispose();
            GestorNotas.QuitarNota(this);
            base.OnFormClosed(e);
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

        public static void Mostrar(string programa, string titulo, string explicacion)
        {
            if (abierta != null && !abierta.IsDisposed) { abierta.Activate(); return; }
            abierta = new Bienvenida(programa, titulo, explicacion);
            abierta.Show();
            abierta.Activate();
        }

        Bienvenida(string programa, string titulo, string explicacion)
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
            chkNoMostrar.CheckedChanged += delegate { Recordar(programa, chkNoMostrar.Checked); };
            chkNoMostrar.Location = new Point(20, y + 6);
            Controls.Add(chkNoMostrar);

            Button btnOk = new Button();
            btnOk.Text = Localizacion.T("Entendido");
            btnOk.Size = new Size(110, 34);
            btnOk.Location = new Point(280, y);
            btnOk.Click += delegate { Close(); };
            Controls.Add(btnOk);
            AcceptButton = btnOk;

            ClientSize = new Size(410, y + 52);
            Estilo.PonerCabecera(this, titulo, null);
            Estilo.Principal(btnOk);
            Estilo.Aplicar(this);
        }
    }

    public static class ProgramaPostIts
    {
        static NotifyIcon trayIcon;
        static ToolStripMenuItem itemInicio;

        internal static void MostrarAcercaDe(Form propietario)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Post-its"),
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
                    Text = Localizacion.T("Pega notas de colores en el escritorio.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Post-its"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        [STAThread]
        public static void Main()
        {
            bool primeraInstancia;
            using (var instancia = new System.Threading.Mutex(true, @"Local\Utilidades.PostIts", out primeraInstancia))
            {
                if (!primeraInstancia) return;
                try { Ejecutar(); }
                finally { instancia.ReleaseMutex(); }
            }
        }

        static void Ejecutar()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(183, 121, 31);
            Application.SetCompatibleTextRenderingDefault(false);

            bool primeraVez = !Almacen.ExisteConfiguracionPrevia();

            List<DatosNota> guardadas;
            try { guardadas = Almacen.Cargar(); }
            catch (Exception ex)
            {
                if (!(ex is IOException) && !(ex is UnauthorizedAccessException) && !(ex is InvalidDataException)) throw;
                MessageBox.Show(Localizacion.T("No se pudieron cargar tus notas. Se conserva el archivo de notas.\r\n") + ex.Message,
                    Localizacion.T("Post-its"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (guardadas.Count == 0) GestorNotas.NuevaNota();
            else foreach (DatosNota nota in guardadas) GestorNotas.CrearNota(nota);

            if (primeraVez)
            {
                InicioAutomatico.Activar();
            }

            trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Text = Localizacion.T("Post-its");
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { GestorNotas.MostrarTodas(); };

            string explicacion = Localizacion.T("Notas adhesivas en el escritorio que recuerdan su texto, color y posición.\n\n") +
                Localizacion.T("Crea notas nuevas desde su icono de la bandeja (clic derecho). Arrastra la franja de arriba para moverlas.");

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("¿Qué hace esto?"), null, delegate { Bienvenida.Mostrar("PostIts", Localizacion.T("Post-its"), explicacion); });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Nueva nota"), null, delegate { GestorNotas.NuevaNota(); });
            menu.Items.Add(Localizacion.T("Mostrar todas"), null, delegate { GestorNotas.MostrarTodas(); });
            menu.Items.Add(new ToolStripSeparator());

            itemInicio = new ToolStripMenuItem(Localizacion.T("Iniciar con Windows"));
            itemInicio.CheckOnClick = false;
            itemInicio.Checked = InicioAutomatico.EstaActivado();
            itemInicio.Click += delegate
            {
                if (InicioAutomatico.EstaActivado()) InicioAutomatico.Desactivar();
                else InicioAutomatico.Activar();
                itemInicio.Checked = InicioAutomatico.EstaActivado();
            };
            menu.Items.Add(itemInicio);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Acerca de…"), null, delegate { MostrarAcercaDe(null); });
            menu.Items.Add(Localizacion.T("Salir"), null, delegate
            {
                if (!GestorNotas.GuardarTodo(informarError: true)) return;
                trayIcon.Visible = false;
                Application.Exit();
            });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);

            if (Bienvenida.DebeMostrarse("PostIts")) Bienvenida.Mostrar("PostIts", Localizacion.T("Post-its"), explicacion);
            Application.Run();
        }
    }
}
