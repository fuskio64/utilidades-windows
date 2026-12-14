using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SmartFolderApp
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

    // Representa un movimiento realizado, para poder deshacerlo.
    struct Move
    {
        public string Origen;
        public string Destino;
        public Move(string origen, string destino) { Origen = origen; Destino = destino; }
    }

    static class Categorias
    {
        // Mapa extension -> categoria. Todo en minusculas, sin el punto.
        public static readonly Dictionary<string, string> Mapa = Construir();

        static Dictionary<string, string> Construir()
        {
            Dictionary<string, string> m = new Dictionary<string, string>();

            string[] imagenes = { "jpg", "jpeg", "png", "gif", "bmp", "tiff", "tif", "webp", "heic", "svg", "ico" };
            string[] videos = { "mp4", "mkv", "avi", "mov", "wmv", "flv", "webm", "m4v", "mpg", "mpeg" };
            string[] documentos = { "pdf", "doc", "docx", "xls", "xlsx", "ppt", "pptx", "txt", "rtf", "odt", "ods", "odp", "csv", "md" };
            string[] audio = { "mp3", "wav", "flac", "aac", "ogg", "wma", "m4a" };
            string[] comprimidos = { "zip", "rar", "7z", "tar", "gz", "bz2", "xz" };
            string[] instaladores = { "exe", "msi", "msix", "bat", "cmd" };
            string[] codigo = { "js", "ts", "py", "java", "c", "cpp", "h", "hpp", "cs", "html", "htm", "css", "json", "xml", "php", "rb", "go", "rs", "sh", "ps1", "sql" };
            string[] diseno = { "psd", "ai", "xd", "fig", "sketch", "indd", "eps" };
            string[] fuentes = { "ttf", "otf", "woff", "woff2" };
            string[] modelos3d = { "obj", "fbx", "stl", "glb", "gltf", "blend", "3ds" };

            Asignar(m, imagenes, "Imagenes");
            Asignar(m, videos, "Videos");
            Asignar(m, documentos, "Documentos");
            Asignar(m, audio, "Audio");
            Asignar(m, comprimidos, "Comprimidos");
            Asignar(m, instaladores, "Instaladores");
            Asignar(m, codigo, "Codigo");
            Asignar(m, diseno, "Diseno");
            Asignar(m, fuentes, "Fuentes");
            Asignar(m, modelos3d, "Modelos3D");

            return m;
        }

        static void Asignar(Dictionary<string, string> m, string[] exts, string categoria)
        {
            foreach (string e in exts) m[e] = categoria;
        }

        public static string CategoriaDe(string extensionSinPunto)
        {
            string ext = extensionSinPunto.ToLowerInvariant();
            string cat;
            if (Mapa.TryGetValue(ext, out cat)) return cat;
            return "Otros";
        }
    }

    class PlanItem
    {
        public string RutaOrigen;
        public string NombreArchivo;
        public string Categoria;
        public string RutaDestino;
    }

    public class MainForm : Form
    {
        TextBox txtCarpeta;
        Button btnElegir;
        Button btnVistaPrevia;
        Button btnOrganizar;
        Button btnDeshacer;
        ListView lista;
        Label lblResumen;
        Label lblEstado;

        string carpetaActual = "";
        List<PlanItem> plan = new List<PlanItem>();
        List<Move> ultimaOperacion = null;

        public MainForm()
        {
            Text = Localizacion.T("Ordenar archivos");
            Width = 720;
            Height = 560;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(620, 420);
            Font = new Font("Segoe UI", 9F);

            Label lblTitulo = new Label();
            lblTitulo.Text = Localizacion.T("Ordenar archivos — agrupa archivos por tipo");
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(16, 14);
            Controls.Add(lblTitulo);

            txtCarpeta = new TextBox();
            txtCarpeta.Location = new Point(16, 50);
            txtCarpeta.Width = 480;
            txtCarpeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCarpeta.ReadOnly = true;
            Controls.Add(txtCarpeta);

            btnElegir = new Button();
            btnElegir.Text = Localizacion.T("Elegir carpeta...");
            btnElegir.Location = new Point(504, 48);
            btnElegir.Width = 130;
            btnElegir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnElegir.Click += BtnElegir_Click;
            Controls.Add(btnElegir);

            btnVistaPrevia = new Button();
            btnVistaPrevia.Text = Localizacion.T("1. Ver vista previa");
            btnVistaPrevia.Location = new Point(16, 86);
            btnVistaPrevia.Width = 160;
            btnVistaPrevia.Height = 32;
            btnVistaPrevia.Enabled = false;
            btnVistaPrevia.Click += BtnVistaPrevia_Click;
            Controls.Add(btnVistaPrevia);

            btnOrganizar = new Button();
            btnOrganizar.Text = Localizacion.T("2. Organizar archivos");
            btnOrganizar.Location = new Point(184, 86);
            btnOrganizar.Width = 160;
            btnOrganizar.Height = 32;
            btnOrganizar.Enabled = false;
            btnOrganizar.BackColor = Color.FromArgb(70, 140, 90);
            btnOrganizar.ForeColor = Color.White;
            btnOrganizar.Click += BtnOrganizar_Click;
            Controls.Add(btnOrganizar);

            btnDeshacer = new Button();
            btnDeshacer.Text = Localizacion.T("Deshacer ultimo cambio");
            btnDeshacer.Location = new Point(352, 86);
            btnDeshacer.Width = 170;
            btnDeshacer.Height = 32;
            btnDeshacer.Enabled = false;
            btnDeshacer.Click += BtnDeshacer_Click;
            Controls.Add(btnDeshacer);

            lista = new ListView();
            Localizacion.TraducirColumnas(lista, 1);
            lista.View = View.Details;
            lista.FullRowSelect = true;
            lista.GridLines = true;
            lista.Location = new Point(16, 130);
            lista.Size = new Size(680, 340);
            lista.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lista.Columns.Add(Localizacion.T("Archivo"), 320);
            lista.Columns.Add(Localizacion.T("Categoria"), 150);
            lista.Columns.Add(Localizacion.T("Ira a carpeta"), 190);
            Controls.Add(lista);

            lblResumen = new Label();
            lblResumen.Location = new Point(16, 480);
            lblResumen.AutoSize = true;
            lblResumen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(lblResumen);

            lblEstado = new Label();
            lblEstado.Location = new Point(16, 500);
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = Color.DimGray;
            lblEstado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(lblEstado);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"),
                Location = new Point(ClientSize.Width - 110, ClientSize.Height - 39),
                Size = new Size(94, 27),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            Controls.Add(acerca);

            Estilo.PonerCabecera(this, Localizacion.T("Ordenar archivos"), Localizacion.T("Agrupa los archivos en subcarpetas según su tipo"), lblTitulo);
            MinimumSize = new Size(MinimumSize.Width, MinimumSize.Height + 60);
            Estilo.Principal(btnOrganizar);
            Estilo.Aplicar(this);        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Ordenar archivos"),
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
                    Text = Localizacion.T("Ordenar archivos agrupa los archivos en subcarpetas según su tipo.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Ordenar archivos"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        void BtnElegir_Click(object sender, EventArgs e)
        {
            using (Form selector = new Form())
            {
                selector.Text = Localizacion.T("Elegir carpeta");
                selector.StartPosition = FormStartPosition.CenterParent;
                selector.FormBorderStyle = FormBorderStyle.FixedDialog;
                selector.ShowInTaskbar = false;
                selector.MaximizeBox = false;
                selector.MinimizeBox = false;
                selector.Font = Font;
                selector.ClientSize = new Size(570, 128);

                Label indicacion = new Label {
                    Text = Localizacion.T("Pega o escribe la ruta de la carpeta, o pulsa Examinar."),
                    AutoSize = true, Location = new Point(14, 14)
                };
                TextBox ruta = new TextBox {
                    Text = carpetaActual ?? "", Location = new Point(14, 40), Width = 428,
                    AccessibleName = Localizacion.T("Ruta de la carpeta")
                };
                Button examinar = new Button {
                    Text = Localizacion.T("Examinar…"), Location = new Point(452, 38), Size = new Size(104, 27)
                };
                Button aceptar = new Button {
                    Text = Localizacion.T("Aceptar"), Location = new Point(360, 84), Size = new Size(92, 30)
                };
                Button cancelar = new Button {
                    Text = Localizacion.T("Cancelar"), Location = new Point(464, 84), Size = new Size(92, 30),
                    DialogResult = DialogResult.Cancel
                };
                examinar.Click += delegate {
                    using (FolderBrowserDialog dlg = new FolderBrowserDialog())
                    {
                        dlg.Description = Localizacion.T("Elige la carpeta que quieres organizar");
                        string candidata = ruta.Text.Trim().Trim('"');
                        if (Directory.Exists(candidata)) dlg.SelectedPath = candidata;
                        if (dlg.ShowDialog(selector) == DialogResult.OK) ruta.Text = dlg.SelectedPath;
                    }
                };
                string seleccion = null;
                aceptar.Click += delegate {
                    string candidata = ruta.Text.Trim().Trim('"');
                    if (!Directory.Exists(candidata))
                    {
                        MessageBox.Show(selector, Localizacion.T("Escribe o pega la ruta de una carpeta que exista."),
                            Localizacion.T("Ordenar archivos"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ruta.Focus();
                        ruta.SelectAll();
                        return;
                    }
                    seleccion = Path.GetFullPath(candidata);
                    selector.DialogResult = DialogResult.OK;
                };

                selector.Controls.AddRange(new Control[] { indicacion, ruta, examinar, aceptar, cancelar });
                selector.AcceptButton = aceptar;
                selector.CancelButton = cancelar;
                selector.ActiveControl = ruta;
                ruta.SelectAll();
                Estilo.Aplicar(selector);
                if (selector.ShowDialog(this) != DialogResult.OK) return;

                carpetaActual = seleccion;
                txtCarpeta.Text = carpetaActual;
                btnVistaPrevia.Enabled = true;
                btnOrganizar.Enabled = false;
                plan.Clear();
                lista.Items.Clear();
                lblResumen.Text = "";
                lblEstado.Text = Localizacion.T("Pulsa \"Ver vista previa\" para ver qué archivos se moverán.");
            }
        }

        void BtnVistaPrevia_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(carpetaActual) || !Directory.Exists(carpetaActual))
            {
                MessageBox.Show(this, Localizacion.T("Elige primero una carpeta valida."), Localizacion.T("Ordenar archivos"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            plan.Clear();
            lista.Items.Clear();

            string[] archivos;
            try
            {
                archivos = Directory.GetFiles(carpetaActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Localizacion.T("No se pudo leer la carpeta:\n") + ex.Message, Localizacion.T("Ordenar archivos"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string exeActual = Application.ExecutablePath;

            foreach (string ruta in archivos)
            {
                // No nos movemos a nosotros mismos si el .exe esta dentro de la carpeta elegida.
                if (string.Equals(Path.GetFullPath(ruta), Path.GetFullPath(exeActual), StringComparison.OrdinalIgnoreCase))
                    continue;

                FileAttributes attrs = File.GetAttributes(ruta);
                if ((attrs & FileAttributes.Hidden) == FileAttributes.Hidden) continue;
                if ((attrs & FileAttributes.System) == FileAttributes.System) continue;

                string nombre = Path.GetFileName(ruta);
                string ext = Path.GetExtension(ruta);
                string extSinPunto = ext.Length > 0 ? ext.Substring(1) : "";
                string categoria = Categorias.CategoriaDe(extSinPunto);
                string carpetaDestino = Path.Combine(carpetaActual, categoria);

                PlanItem item = new PlanItem();
                item.RutaOrigen = ruta;
                item.NombreArchivo = nombre;
                item.Categoria = categoria;
                item.RutaDestino = carpetaDestino;
                plan.Add(item);

                ListViewItem lvi = new ListViewItem(nombre);
                lvi.SubItems.Add(Localizacion.T(categoria));
                lvi.SubItems.Add(categoria + "\\" + nombre);
                lista.Items.Add(lvi);
            }

            lblResumen.Text = string.Format(Localizacion.T("{0} archivo(s) encontrados. Revisalos y pulsa \"Organizar archivos\" para moverlos."), plan.Count);
            lblEstado.Text = Localizacion.T("Vista previa generada. Nada se ha movido todavia.");
            btnOrganizar.Enabled = plan.Count > 0;
        }

        void BtnOrganizar_Click(object sender, EventArgs e)
        {
            if (plan.Count == 0) return;

            DialogResult r = MessageBox.Show(this,
                string.Format(Localizacion.T("Se van a mover {0} archivo(s) a subcarpetas dentro de:\n{1}\n\nEsto se puede deshacer despues con el boton \"Deshacer\". ¿Continuar?"), plan.Count, carpetaActual),
                Localizacion.T("Confirmar organizacion"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            List<Move> movimientos = new List<Move>();
            int ok = 0, fallos = 0;

            foreach (PlanItem item in plan)
            {
                try
                {
                    if (!Directory.Exists(item.RutaDestino))
                        Directory.CreateDirectory(item.RutaDestino);

                    string destinoFinal = Path.Combine(item.RutaDestino, item.NombreArchivo);
                    destinoFinal = ResolverColision(destinoFinal);

                    File.Move(item.RutaOrigen, destinoFinal);
                    movimientos.Add(new Move(item.RutaOrigen, destinoFinal));
                    ok++;
                }
                catch
                {
                    fallos++;
                }
            }

            ultimaOperacion = movimientos;
            btnDeshacer.Enabled = movimientos.Count > 0;
            btnOrganizar.Enabled = false;
            plan.Clear();

            lblEstado.Text = string.Format(Localizacion.T("Hecho: {0} movidos, {1} con error."), ok, fallos);
            MessageBox.Show(this, string.Format(Localizacion.T("Organizacion completada.\n\nMovidos correctamente: {0}\nCon error: {1}"), ok, fallos),
                Localizacion.T("Ordenar archivos"), MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Refrescar vista previa (ya deberia quedar vacia de archivos sueltos).
            BtnVistaPrevia_Click(sender, e);
        }

        static string ResolverColision(string rutaDeseada)
        {
            if (!File.Exists(rutaDeseada)) return rutaDeseada;

            string carpeta = Path.GetDirectoryName(rutaDeseada);
            string nombreBase = Path.GetFileNameWithoutExtension(rutaDeseada);
            string ext = Path.GetExtension(rutaDeseada);
            int n = 1;
            string candidato;
            do
            {
                candidato = Path.Combine(carpeta, string.Format("{0} ({1}){2}", nombreBase, n, ext));
                n++;
            } while (File.Exists(candidato));
            return candidato;
        }

        void BtnDeshacer_Click(object sender, EventArgs e)
        {
            if (ultimaOperacion == null || ultimaOperacion.Count == 0) return;

            int ok = 0, fallos = 0;
            HashSet<string> carpetasTocadas = new HashSet<string>();

            for (int i = ultimaOperacion.Count - 1; i >= 0; i--)
            {
                Move mv = ultimaOperacion[i];
                try
                {
                    carpetasTocadas.Add(Path.GetDirectoryName(mv.Destino));
                    string origenFinal = mv.Origen;
                    if (File.Exists(origenFinal))
                        origenFinal = ResolverColision(origenFinal);
                    File.Move(mv.Destino, origenFinal);
                    ok++;
                }
                catch
                {
                    fallos++;
                }
            }

            // Borrar subcarpetas de categoria si quedaron vacias.
            foreach (string carp in carpetasTocadas)
            {
                try
                {
                    if (Directory.Exists(carp) && Directory.GetFileSystemEntries(carp).Length == 0)
                        Directory.Delete(carp);
                }
                catch { }
            }

            ultimaOperacion = null;
            btnDeshacer.Enabled = false;
            lblEstado.Text = string.Format(Localizacion.T("Deshecho: {0} archivos devueltos a su sitio, {1} con error."), ok, fallos);
            MessageBox.Show(this, Localizacion.T("Se ha deshecho la ultima organizacion."), Localizacion.T("Ordenar archivos"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(180, 83, 9);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
