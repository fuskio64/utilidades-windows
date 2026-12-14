using System;
using System.Diagnostics;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace TemporizadorApp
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

    enum Estado { Detenido, Corriendo, Pausado, Terminado }

    public class MainForm : Form
    {
        // --- Temporizador (cuenta atras) ---
        Stopwatch swTemporizador = new Stopwatch();
        TimeSpan duracionTemporizador = TimeSpan.FromMinutes(5);
        Estado estadoTemporizador = Estado.Detenido;
        Label lblTiempoRestante;
        Button btnPausarReanudarTemp;
        Button btnReiniciarTemp;
        NumericUpDown nudH, nudM, nudS;

        // --- Cronometro (cuenta adelante) ---
        Stopwatch swCronometro = new Stopwatch();
        Estado estadoCrono = Estado.Detenido;
        Label lblTiempoTranscurrido;
        Button btnIniciarPararCrono;
        Button btnVuelta;
        ListBox listaVueltas;
        int numeroVuelta = 0;

        Timer timerUI;
        Timer timerAlarma;
        int beepsRestantes = 0;

        public MainForm()
        {
            Text = Localizacion.T("Temporizador");
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Font = new Font("Segoe UI", 9F);
            Width = 300;
            Height = 397;

            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(area.Right - Width - 24, area.Top + 40);

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            Controls.Add(tabs);

            TabPage tabTemp = new TabPage(Localizacion.T("Temporizador"));
            TabPage tabCrono = new TabPage(Localizacion.T("Cronómetro"));
            tabs.TabPages.Add(tabTemp);
            tabs.TabPages.Add(tabCrono);

            ConstruirTabTemporizador(tabTemp);
            ConstruirTabCronometro(tabCrono);

            var pie = new Panel { Width = ClientSize.Width, Height = 43, Dock = DockStyle.Bottom };
            var acerca = new Button {
                Text = Localizacion.T("Acerca de…"), Location = new Point(ClientSize.Width - 105, 6),
                Size = new Size(94, 27), Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            acerca.Click += MostrarAcercaDe;
            pie.Controls.Add(acerca);
            Controls.Add(pie);
            pie.SendToBack();

            Estilo.PonerCabecera(this, Localizacion.T("Temporizador"), null);
            Estilo.Aplicar(this);
            timerUI = new Timer();
            timerUI.Interval = 100;
            timerUI.Tick += TimerUI_Tick;
            timerUI.Start();

            timerAlarma = new Timer();
            timerAlarma.Interval = 450;
            timerAlarma.Tick += TimerAlarma_Tick;

            ActualizarEtiquetaTemporizador();
        }

        // =================== TEMPORIZADOR ===================

        void ConstruirTabTemporizador(TabPage tab)
        {
            Label lblPresets = new Label();
            lblPresets.Text = Localizacion.T("Tiempos rapidos:");
            lblPresets.AutoSize = true;
            lblPresets.Location = new Point(10, 10);
            tab.Controls.Add(lblPresets);

            FlowLayoutPanel presets = new FlowLayoutPanel();
            presets.Location = new Point(8, 30);
            presets.Size = new Size(270, 60);
            presets.FlowDirection = FlowDirection.LeftToRight;
            presets.WrapContents = true;
            int[] minutos = new int[] { 1, 5, 10, 15, 20, 30, 45, 60 };
            foreach (int m in minutos)
            {
                int valor = m;
                Button b = new Button();
                b.Text = valor + " m";
                b.Size = new Size(55, 26);
                b.Margin = new Padding(2);
                b.Click += delegate { IniciarTemporizador(TimeSpan.FromMinutes(valor)); };
                presets.Controls.Add(b);
            }
            tab.Controls.Add(presets);

            Label lblPersonalizado = new Label();
            lblPersonalizado.Text = Localizacion.T("Personalizado (h / m / s):");
            lblPersonalizado.AutoSize = true;
            lblPersonalizado.Location = new Point(10, 96);
            tab.Controls.Add(lblPersonalizado);

            nudH = new NumericUpDown();
            nudH.Minimum = 0; nudH.Maximum = 23; nudH.Value = 0;
            nudH.Location = new Point(10, 118);
            nudH.Width = 50;
            tab.Controls.Add(nudH);

            nudM = new NumericUpDown();
            nudM.Minimum = 0; nudM.Maximum = 59; nudM.Value = 5;
            nudM.Location = new Point(68, 118);
            nudM.Width = 50;
            tab.Controls.Add(nudM);

            nudS = new NumericUpDown();
            nudS.Minimum = 0; nudS.Maximum = 59; nudS.Value = 0;
            nudS.Location = new Point(126, 118);
            nudS.Width = 50;
            tab.Controls.Add(nudS);

            Button btnIniciarPersonalizado = new Button();
            btnIniciarPersonalizado.Text = Localizacion.T("Iniciar");
            Estilo.Principal(btnIniciarPersonalizado);
            btnIniciarPersonalizado.Location = new Point(184, 116);
            btnIniciarPersonalizado.Size = new Size(90, 26);
            btnIniciarPersonalizado.Click += delegate
            {
                TimeSpan t = new TimeSpan((int)nudH.Value, (int)nudM.Value, (int)nudS.Value);
                if (t.TotalSeconds < 1) return;
                IniciarTemporizador(t);
            };
            tab.Controls.Add(btnIniciarPersonalizado);

            lblTiempoRestante = new Label();
            lblTiempoRestante.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            lblTiempoRestante.TextAlign = ContentAlignment.MiddleCenter;
            lblTiempoRestante.Location = new Point(10, 155);
            lblTiempoRestante.Size = new Size(264, 60);
            tab.Controls.Add(lblTiempoRestante);

            btnPausarReanudarTemp = new Button();
            btnPausarReanudarTemp.Text = Localizacion.T("Pausar");
            btnPausarReanudarTemp.Location = new Point(10, 225);
            btnPausarReanudarTemp.Size = new Size(126, 32);
            btnPausarReanudarTemp.Click += delegate { PausarReanudarTemporizador(); };
            tab.Controls.Add(btnPausarReanudarTemp);

            btnReiniciarTemp = new Button();
            btnReiniciarTemp.Text = Localizacion.T("Reiniciar");
            btnReiniciarTemp.Location = new Point(148, 225);
            btnReiniciarTemp.Size = new Size(126, 32);
            btnReiniciarTemp.Click += delegate { ReiniciarTemporizador(); };
            tab.Controls.Add(btnReiniciarTemp);
        }

        void IniciarTemporizador(TimeSpan duracion)
        {
            timerAlarma.Stop();
            beepsRestantes = 0;
            duracionTemporizador = duracion;
            lblTiempoRestante.ForeColor = Color.Black;
            swTemporizador.Reset();
            swTemporizador.Start();
            estadoTemporizador = Estado.Corriendo;
            btnPausarReanudarTemp.Text = Localizacion.T("Pausar");
            ActualizarEtiquetaTemporizador();
        }

        void PausarReanudarTemporizador()
        {
            if (estadoTemporizador == Estado.Corriendo)
            {
                swTemporizador.Stop();
                estadoTemporizador = Estado.Pausado;
                btnPausarReanudarTemp.Text = Localizacion.T("Reanudar");
            }
            else if (estadoTemporizador == Estado.Pausado)
            {
                swTemporizador.Start();
                estadoTemporizador = Estado.Corriendo;
                btnPausarReanudarTemp.Text = Localizacion.T("Pausar");
            }
        }

        void ReiniciarTemporizador()
        {
            timerAlarma.Stop();
            swTemporizador.Reset();
            estadoTemporizador = Estado.Detenido;
            btnPausarReanudarTemp.Text = Localizacion.T("Pausar");
            lblTiempoRestante.ForeColor = Color.Black;
            ActualizarEtiquetaTemporizador();
        }

        void ActualizarEtiquetaTemporizador()
        {
            TimeSpan restante = duracionTemporizador;
            if (estadoTemporizador == Estado.Corriendo || estadoTemporizador == Estado.Pausado)
            {
                restante = duracionTemporizador - swTemporizador.Elapsed;
                if (restante < TimeSpan.Zero) restante = TimeSpan.Zero;
            }
            else if (estadoTemporizador == Estado.Terminado)
            {
                lblTiempoRestante.Text = Localizacion.T("¡Tiempo!");
                return;
            }
            lblTiempoRestante.Text = FormatoTiempo(restante);
        }

        static string FormatoTiempo(TimeSpan t)
        {
            if (t.TotalHours >= 1)
                return string.Format("{0}:{1:D2}:{2:D2}", (int)t.TotalHours, t.Minutes, t.Seconds);
            return string.Format("{0:D2}:{1:D2}", t.Minutes, t.Seconds);
        }

        // =================== CRONOMETRO ===================

        void ConstruirTabCronometro(TabPage tab)
        {
            lblTiempoTranscurrido = new Label();
            lblTiempoTranscurrido.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTiempoTranscurrido.TextAlign = ContentAlignment.MiddleCenter;
            lblTiempoTranscurrido.Location = new Point(10, 12);
            lblTiempoTranscurrido.Size = new Size(264, 55);
            lblTiempoTranscurrido.Text = "00:00.0";
            tab.Controls.Add(lblTiempoTranscurrido);

            btnIniciarPararCrono = new Button();
            Estilo.Principal(btnIniciarPararCrono);
            btnIniciarPararCrono.Text = Localizacion.T("Iniciar");
            btnIniciarPararCrono.Location = new Point(10, 74);
            btnIniciarPararCrono.Size = new Size(84, 30);
            btnIniciarPararCrono.Click += delegate { IniciarPararCronometro(); };
            tab.Controls.Add(btnIniciarPararCrono);

            btnVuelta = new Button();
            btnVuelta.Text = Localizacion.T("Vuelta");
            btnVuelta.Location = new Point(98, 74);
            btnVuelta.Size = new Size(84, 30);
            btnVuelta.Enabled = false;
            btnVuelta.Click += delegate { RegistrarVuelta(); };
            tab.Controls.Add(btnVuelta);

            Button btnReiniciarCrono = new Button();
            btnReiniciarCrono.Text = Localizacion.T("Reiniciar");
            btnReiniciarCrono.Location = new Point(186, 74);
            btnReiniciarCrono.Size = new Size(88, 30);
            btnReiniciarCrono.Click += delegate { ReiniciarCronometro(); };
            tab.Controls.Add(btnReiniciarCrono);

            listaVueltas = new ListBox();
            Localizacion.CuandoCambie(this, delegate {
                for (int i = 0; i < listaVueltas.Items.Count; i++)
                    listaVueltas.Items[i] = Localizacion.Vista(listaVueltas.Items[i].ToString());
            });
            listaVueltas.Location = new Point(10, 114);
            listaVueltas.Size = new Size(264, 150);
            listaVueltas.Font = new Font("Consolas", 9.5F);
            tab.Controls.Add(listaVueltas);
        }

        void IniciarPararCronometro()
        {
            if (estadoCrono != Estado.Corriendo)
            {
                swCronometro.Start();
                estadoCrono = Estado.Corriendo;
                btnIniciarPararCrono.Text = Localizacion.T("Pausar");
                btnVuelta.Enabled = true;
            }
            else
            {
                swCronometro.Stop();
                estadoCrono = Estado.Pausado;
                btnIniciarPararCrono.Text = Localizacion.T("Reanudar");
                btnVuelta.Enabled = false;
            }
        }

        void RegistrarVuelta()
        {
            numeroVuelta++;
            listaVueltas.Items.Insert(0, Localizacion.T("Vuelta ") + numeroVuelta + "   " + FormatoCrono(swCronometro.Elapsed));
        }

        void ReiniciarCronometro()
        {
            swCronometro.Reset();
            estadoCrono = Estado.Detenido;
            numeroVuelta = 0;
            listaVueltas.Items.Clear();
            btnIniciarPararCrono.Text = Localizacion.T("Iniciar");
            btnVuelta.Enabled = false;
            lblTiempoTranscurrido.Text = "00:00.0";
        }

        static string FormatoCrono(TimeSpan t)
        {
            if (t.TotalHours >= 1)
                return string.Format("{0}:{1:D2}:{2:D2}.{3:D1}", (int)t.TotalHours, t.Minutes, t.Seconds, t.Milliseconds / 100);
            return string.Format("{0:D2}:{1:D2}.{2:D1}", t.Minutes, t.Seconds, t.Milliseconds / 100);
        }

        // =================== COMUN ===================

        void TimerUI_Tick(object sender, EventArgs e)
        {
            if (estadoTemporizador == Estado.Corriendo)
            {
                TimeSpan restante = duracionTemporizador - swTemporizador.Elapsed;
                if (restante <= TimeSpan.Zero)
                {
                    restante = TimeSpan.Zero;
                    swTemporizador.Stop();
                    estadoTemporizador = Estado.Terminado;
                    btnPausarReanudarTemp.Text = Localizacion.T("Pausar");
                    DispararAlarma();
                }
                lblTiempoRestante.Text = estadoTemporizador == Estado.Terminado ? Localizacion.T("¡Tiempo!") : FormatoTiempo(restante);
            }

            if (estadoCrono == Estado.Corriendo)
            {
                lblTiempoTranscurrido.Text = FormatoCrono(swCronometro.Elapsed);
            }
        }

        void DispararAlarma()
        {
            lblTiempoRestante.ForeColor = Color.Red;
            TopMost = true;
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate();
            beepsRestantes = 4;
            timerAlarma.Start();
        }

        void TimerAlarma_Tick(object sender, EventArgs e)
        {
            SystemSounds.Exclamation.Play();
            beepsRestantes--;
            if (beepsRestantes <= 0) timerAlarma.Stop();
        }

        void MostrarAcercaDe(object sender, EventArgs e)
        {
            using (Form dialogo = new Form {
                Text = Localizacion.T("Acerca de Temporizador"),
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
                    Text = Localizacion.T("Incluye una cuenta atrás y un cronómetro con vueltas.\r\n\r\n")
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
                    MessageBox.Show(contenedor, Localizacion.T("No se pudo abrir el enlace:\n") + url, Localizacion.T("Temporizador"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            contenedor.Controls.Add(enlace);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Estilo.Acento = Color.FromArgb(232, 89, 12);
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
