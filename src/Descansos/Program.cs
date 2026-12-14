using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DescansosApp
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

    static class Config
    {
        static string Carpeta
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RecordatorioDescansos"); }
        }
        static string Ruta { get { return Path.Combine(Carpeta, "config.txt"); } }

        public const int MaxMinutos = int.MaxValue / 60000;
        public const int MaxMensaje = 240;
        public const string MensajePredeterminado = "Es buen momento para un descanso.\nMira lejos 20 segundos y estira la espalda.";

        public static void Leer(out int minutos, out string mensaje)
        {
            minutos = 20;
            mensaje = MensajePredeterminado;
            try
            {
                using (var lector = File.OpenText(Ruta))
                {
                    int valor;
                    if (int.TryParse(lector.ReadLine(), out valor) && valor >= 1 && valor <= MaxMinutos)
                        minutos = valor;
                    string guardado = lector.ReadToEnd().Trim();
                    if (guardado.Length > 0 && guardado.Length <= MaxMensaje) mensaje = guardado;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        public static void Guardar(int minutos, string mensaje)
        {
            Directory.CreateDirectory(Carpeta);
            string temporal = Path.Combine(Carpeta, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllText(temporal, minutos + Environment.NewLine + mensaje);
                if (File.Exists(Ruta)) File.Replace(temporal, Ruta, null);
                else File.Move(temporal, Ruta);
            }
            finally { File.Delete(temporal); }
        }
    }

    class AvisoForm : Form
    {
        public AvisoForm(string mensaje)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = false;
            Width = 340;
            Height = 110;
            BackColor = Estilo.Fondo;

            Rectangle area = Screen.PrimaryScreen.WorkingArea;


            // Tarjeta blanca con franja de color a la izquierda y fino borde gris.
            Paint += delegate (object s, PaintEventArgs e)
            {
                using (SolidBrush franja = new SolidBrush(Estilo.Acento))
                    e.Graphics.FillRectangle(franja, 0, 0, 6, Height);
                using (Pen borde = new Pen(Estilo.Borde))
                    e.Graphics.DrawRectangle(borde, 0, 0, Width - 1, Height - 1);
            };

            PictureBox icono = new PictureBox();
            icono.Image = Estilo.Icono(32).ToBitmap();
            icono.SizeMode = PictureBoxSizeMode.CenterImage;
            icono.Size = new Size(40, 40);
            Controls.Add(icono);

            var texto = new Label {
                Text = mensaje == Config.MensajePredeterminado ? Localizacion.T(mensaje) : mensaje,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Estilo.Texto,
                AutoSize = true,
                MaximumSize = new Size(220, 0)
            };
            if (mensaje != Config.MensajePredeterminado) Localizacion.NoTraducir(texto);
            int altoTexto = texto.GetPreferredSize(new Size(220, 0)).Height;
            Height = Math.Max(110, Math.Min(altoTexto + 34, Math.Min(280, area.Height - 48)));
            var cuerpo = new Panel {
                Location = new Point(68, 16),
                Size = new Size(242, Height - 32),
                AutoScroll = true
            };
            cuerpo.Controls.Add(texto);
            Controls.Add(cuerpo);
            icono.Location = new Point(18, (Height - 40) / 2);
            Location = new Point(area.Right - Width - 24, area.Bottom - Height - 24);

            Label cerrar = new Label();
            cerrar.Text = "✕";
            cerrar.Font = new Font("Segoe UI", 9F);
            cerrar.ForeColor = Estilo.TextoSuave;
            cerrar.AutoSize = false;
            cerrar.Size = new Size(22, 22);
            cerrar.Location = new Point(Width - 26, 4);
            cerrar.TextAlign = ContentAlignment.MiddleCenter;
            cerrar.Cursor = Cursors.Hand;
            cerrar.Click += delegate { Close(); };
            Controls.Add(cerrar);

            Click += delegate { Close(); };
            texto.Click += delegate { Close(); };
            icono.Click += delegate { Close(); };

            Timer t = new Timer();
            t.Interval = 8000;
            t.Tick += delegate { Close(); };
            FormClosed += delegate { t.Dispose(); };
            t.Start();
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

        // alArrancar = true: al cerrarla, un globo en la bandeja recuerda donde se ha quedado el programa.
        public static void Mostrar(string programa, string titulo, string explicacion, NotifyIcon bandeja, bool alArrancar)
        {
            if (abierta != null && !abierta.IsDisposed) { abierta.Activate(); return; }
            abierta = new Bienvenida(programa, titulo, explicacion, bandeja, alArrancar);
            abierta.Show();
            abierta.Activate();
        }

        Bienvenida(string programa, string titulo, string explicacion, NotifyIcon bandeja, bool alArrancar)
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
            chkNoMostrar.Location = new Point(20, y + 6);
            Controls.Add(chkNoMostrar);

            Button btnOk = new Button();
            btnOk.Text = Localizacion.T("Entendido");
            btnOk.Size = new Size(110, 34);
            btnOk.Location = new Point(280, y + 34);
            btnOk.Click += delegate { Close(); };
            Controls.Add(btnOk);
            AcceptButton = btnOk;

            var personalizar = new Button {
                Text = Localizacion.T("Personalizar aviso…"), Location = new Point(20, y + 34), Size = new Size(144, 34)
            };
            personalizar.Click += ProgramaDescansos.Configurar;
            Controls.Add(personalizar);

            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"), Location = new Point(174, y + 34), Size = new Size(96, 34)
            };
            acerca.Click += ProgramaDescansos.MostrarAcercaDe;
            Controls.Add(acerca);

            ClientSize = new Size(410, y + 86);
            Estilo.PonerCabecera(this, titulo, null);
            Estilo.Principal(btnOk);
            Estilo.Aplicar(this);
            FormClosed += delegate
            {
                Recordar(programa, chkNoMostrar.Checked);
                if (alArrancar && bandeja != null && bandeja.Visible)
                    bandeja.ShowBalloonTip(3000, titulo, Localizacion.T("Sigo aquí, en la bandeja junto al reloj."), ToolTipIcon.Info);
            };
        }
    }

    public static class ProgramaDescansos
    {
        static NotifyIcon trayIcon;
        static Timer temporizador;
        static int minutos;
        static string mensaje;
        static ToolStripMenuItem intervaloPersonalizado;
        static bool pausado = false;
        static ToolStripMenuItem[] itemsIntervalo;
        static readonly int[] OPCIONES = new int[] { 15, 20, 30, 45, 60 };

        static void ReiniciarTemporizador()
        {
            temporizador.Stop();
            temporizador.Interval = minutos * 60000;
            if (!pausado) temporizador.Start();
            ActualizarBandeja();
        }

        static void ActualizarBandeja()
        {
            if (trayIcon != null)
            {
                trayIcon.Text = pausado
                    ? Localizacion.T("Recordatorio de descansos (en pausa)")
                    : Localizacion.T("Recordatorio de descansos - cada ") + minutos + " min";
            }
        }

        static void MostrarAviso()
        {
            AvisoForm f = new AvisoForm(mensaje);
            f.Show();
            ReiniciarTemporizador();
        }

        [STAThread]
        public static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(46, 158, 91);

            Config.Leer(out minutos, out mensaje);

            temporizador = new Timer();
            temporizador.Tick += delegate { MostrarAviso(); };

            trayIcon = new NotifyIcon();
            trayIcon.Icon = Estilo.IconoBandeja;
            trayIcon.Visible = true;

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(Localizacion.T("¿Qué hace esto?"), null, delegate { MostrarBienvenida(false); });
            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem submenuIntervalo = new ToolStripMenuItem(Localizacion.T("Avisar cada..."));
            itemsIntervalo = new ToolStripMenuItem[OPCIONES.Length];
            for (int i = 0; i < OPCIONES.Length; i++)
            {
                int valor = OPCIONES[i];
                ToolStripMenuItem item = new ToolStripMenuItem(valor + Localizacion.T(" minutos"));
                item.Checked = (valor == minutos);
                item.Click += delegate
                {
                    if (GuardarConfiguracion(valor, mensaje)) ActualizarIntervalo();
                };
                itemsIntervalo[i] = item;
                submenuIntervalo.DropDownItems.Add(item);
            }
            intervaloPersonalizado = new ToolStripMenuItem(Localizacion.T("Personalizado…"), null, Configurar);
            submenuIntervalo.DropDownItems.Add(new ToolStripSeparator());
            submenuIntervalo.DropDownItems.Add(intervaloPersonalizado);
            menu.Items.Add(submenuIntervalo);
            menu.Items.Add(Localizacion.T("Personalizar aviso…"), null, Configurar);
            menu.Items.Add(Localizacion.T("Acerca de…"), null, MostrarAcercaDe);

            ToolStripMenuItem itemPausa = new ToolStripMenuItem(Localizacion.T("En pausa"));
            itemPausa.Click += delegate
            {
                pausado = !pausado;
                itemPausa.Checked = pausado;
                ReiniciarTemporizador();
            };
            menu.Items.Add(itemPausa);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Descansar ahora"), null, delegate { MostrarAviso(); });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Localizacion.T("Salir"), null, delegate
            {
                trayIcon.Visible = false;
                Application.Exit();
            });
            trayIcon.ContextMenuStrip = menu;
            Localizacion.RegistrarBandeja(trayIcon);
            Localizacion.CuandoCambie(trayIcon, ActualizarBandeja);

            ActualizarIntervalo();
            if (Bienvenida.DebeMostrarse(Localizacion.T("Descansos"))) MostrarBienvenida(true);
            Application.Run();
        }

        static void ActualizarIntervalo()
        {
            for (int i = 0; i < OPCIONES.Length; i++) itemsIntervalo[i].Checked = OPCIONES[i] == minutos;
            bool personalizado = Array.IndexOf(OPCIONES, minutos) < 0;
            intervaloPersonalizado.Checked = personalizado;
            intervaloPersonalizado.Text = personalizado ? Localizacion.T("Personalizado (") + minutos + Localizacion.T(" min)…") : Localizacion.T("Personalizado…");
            ReiniciarTemporizador();
        }

        static bool GuardarConfiguracion(int intervalo, string texto)
        {
            try { Config.Guardar(intervalo, texto); }
            catch (IOException ex)
            {
                MostrarErrorConfiguracion(ex);
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarErrorConfiguracion(ex);
                return false;
            }
            minutos = intervalo;
            mensaje = texto;
            return true;
        }

        static void MostrarErrorConfiguracion(Exception ex)
        {
            MessageBox.Show(Localizacion.T("No se pudieron guardar los cambios.\r\n") + ex.Message,
                Localizacion.T("Descansos"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        internal static void Configurar(object sender, EventArgs e)
        {
            using (var ventana = new Form {
                Text = Localizacion.T("Personalizar aviso"), Font = new Font("Segoe UI", 9.5F),
                StartPosition = FormStartPosition.CenterScreen, FormBorderStyle = FormBorderStyle.FixedDialog,
                ClientSize = new Size(390, 268), MinimizeBox = false, MaximizeBox = false
            })
            {
                ventana.Controls.Add(new Label {
                    Text = Localizacion.T("Intervalo en minutos"), Location = new Point(16, 18), AutoSize = true
                });
                var intervalo = new NumericUpDown {
                    Minimum = 1, Maximum = Config.MaxMinutos, Value = minutos,
                    Location = new Point(175, 14), Width = 100
                };
                ventana.Controls.Add(intervalo);
                ventana.Controls.Add(new Label {
                    Text = Localizacion.T("Mensaje del aviso"), Location = new Point(16, 53), AutoSize = true
                });
                var texto = new TextBox {
                    Text = (mensaje == Config.MensajePredeterminado ? Localizacion.T(mensaje) : mensaje).Replace("\r\n", "\n").Replace("\n", Environment.NewLine),
                    Multiline = true, MaxLength = Config.MaxMensaje, ScrollBars = ScrollBars.Vertical,
                    Location = new Point(16, 76), Size = new Size(358, 104)
                };
                ventana.Controls.Add(texto);
                var predeterminado = new Button {
                    Text = Localizacion.T("Usar mensaje original"), Location = new Point(16, 186), Size = new Size(160, 30)
                };
                predeterminado.Click += delegate { texto.Text = Localizacion.T(Config.MensajePredeterminado).Replace("\n", Environment.NewLine); };
                ventana.Controls.Add(predeterminado);
                var guardar = new Button {
                    Text = Localizacion.T("Guardar"), Location = new Point(176, 222), Size = new Size(94, 30)
                };
                guardar.Click += delegate {
                    string valor = texto.Text.Trim();
                    if (valor.Length == 0)
                    {
                        MessageBox.Show(ventana, Localizacion.T("Escribe un mensaje o recupera el original."),
                            ventana.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        texto.Focus();
                        return;
                    }
                    string mensajeBase = Localizacion.T(Config.MensajePredeterminado).Replace("\r\n", "\n");
                    if (valor.Replace("\r\n", "\n") == mensajeBase) valor = Config.MensajePredeterminado;
                    if (!GuardarConfiguracion((int)intervalo.Value, valor)) return;
                    ActualizarIntervalo();
                    ventana.Close();
                };
                ventana.Controls.Add(guardar);
                var cancelar = new Button {
                    Text = Localizacion.T("Cancelar"), Location = new Point(280, 222),
                    Size = new Size(94, 30), DialogResult = DialogResult.Cancel
                };
                ventana.Controls.Add(cancelar);
                ventana.AcceptButton = guardar;
                ventana.CancelButton = cancelar;
                Estilo.Aplicar(ventana);
                MostrarDialogo(ventana, sender);
            }
        }

        internal static void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Descansos"),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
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
                    Text = Localizacion.T("Recibe avisos para hacer una pausa.\r\n\r\n")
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
                MostrarDialogo(dialogo, sender);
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Descansos"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        static void MostrarDialogo(Form dialogo, object origen)
        {
            Control control = origen as Control;
            Form propietario = control == null ? null : control.FindForm();
            if (propietario == null) dialogo.ShowDialog();
            else
            {
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.ShowDialog(propietario);
            }
        }

        static void MostrarBienvenida(bool alArrancar)
        {
            Bienvenida.Mostrar(Localizacion.T("Descansos"), Localizacion.T("Descansos"),
                Localizacion.T("Descansos te recuerda que hagas una pausa para la vista o la espalda.\n\n") +
                Localizacion.T("En Personalizar aviso puedes cambiar el intervalo y el mensaje."),
                trayIcon, alArrancar);
        }
    }
}
