using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

internal static partial class Localizacion
{
    const string Preferencias = @"Software\eugenioms\Utilidades";
    const string Clave = "Idioma";
    static bool ingles = LeerPreferencia();
    static System.Windows.Forms.Timer sincronizador;
    static readonly List<NotifyIcon> iconos = new List<NotifyIcon>();
    static readonly ConditionalWeakTable<Control, object> protegidos = new ConditionalWeakTable<Control, object>();
    static readonly ConditionalWeakTable<ListView, int[]> columnas = new ConditionalWeakTable<ListView, int[]>();
    static readonly Dictionary<string, string> aIngles = new Dictionary<string, string>(StringComparer.Ordinal);
    static readonly Dictionary<string, string> aEspanol = new Dictionary<string, string>(StringComparer.Ordinal);
    static readonly List<KeyValuePair<string, string>> formatosIngles = new List<KeyValuePair<string, string>>();
    static readonly List<KeyValuePair<string, string>> formatosEspanol = new List<KeyValuePair<string, string>>();
    static readonly List<KeyValuePair<string, string>> fragmentosIngles = new List<KeyValuePair<string, string>>();
    static readonly List<KeyValuePair<string, string>> fragmentosEspanol = new List<KeyValuePair<string, string>>();
    static event Action IdiomaCambiado;

    static Localizacion()
    {
        for (int i = 0; i < Traducciones.GetLength(0); i++)
            Agregar(Traducciones[i, 0], Traducciones[i, 1]);
        AplicarCultura();
    }

    internal static bool Ingles { get { return ingles; } }

    internal static void Agregar(string espanol, string traduccion)
    {
        if (espanol == traduccion || aIngles.ContainsKey(espanol)) return;
        aIngles.Add(espanol, traduccion);
        if (!aEspanol.ContainsKey(traduccion)) aEspanol.Add(traduccion, espanol);
        if (Regex.IsMatch(espanol, @"\{\d+\}"))
        {
            formatosIngles.Add(new KeyValuePair<string, string>(espanol, traduccion));
            formatosEspanol.Add(new KeyValuePair<string, string>(traduccion, espanol));
        }
        else if (EsFragmento(espanol))
        {
            fragmentosIngles.Add(new KeyValuePair<string, string>(espanol, traduccion));
            fragmentosEspanol.Add(new KeyValuePair<string, string>(traduccion, espanol));
        }
    }

    static bool EsFragmento(string texto)
    {
        return texto.Length > 3 && (char.IsWhiteSpace(texto[0]) ||
            char.IsWhiteSpace(texto[texto.Length - 1]) || texto.StartsWith("Personalizado (", StringComparison.Ordinal));
    }

    internal static string T(string espanol)
    {
        string resultado;
        return ingles && espanol != null && aIngles.TryGetValue(espanol, out resultado) ? resultado : espanol;
    }

    internal static string Vista(string texto)
    {
        return Convertir(texto, ingles);
    }

    static string Convertir(string texto, bool haciaIngles)
    {
        if (string.IsNullOrEmpty(texto)) return texto;
        var diccionario = haciaIngles ? aIngles : aEspanol;
        string traducido;
        if (diccionario.TryGetValue(texto, out traducido)) return traducido;

        var formatos = haciaIngles ? formatosIngles : formatosEspanol;
        foreach (var formato in formatos)
        {
            int llave = formato.Key.IndexOf('{');
            if (llave > 0 && !texto.StartsWith(formato.Key.Substring(0, llave), StringComparison.Ordinal)) continue;
            string patron = Regex.Replace(Regex.Escape(formato.Key), @"\\\{(\d+)}", "(?<v$1>.*?)");
            Match coincidencia = Regex.Match(texto, "\\A" + patron + "\\z", RegexOptions.Singleline);
            if (coincidencia.Success)
                return Regex.Replace(formato.Value, @"\{(\d+)}", m => coincidencia.Groups["v" + m.Groups[1].Value].Value);
        }

        // Only compose built-in prefixes and suffixes. Treat any value in between as opaque.
        var fragmentos = haciaIngles ? fragmentosIngles : fragmentosEspanol;
        var prefijo = fragmentos.Where(f => texto.StartsWith(f.Key, StringComparison.Ordinal))
            .OrderByDescending(f => f.Key.Length).FirstOrDefault();
        string resto = prefijo.Key == null ? texto : texto.Substring(prefijo.Key.Length);
        var sufijo = fragmentos.Where(f => resto.EndsWith(f.Key, StringComparison.Ordinal))
            .OrderByDescending(f => f.Key.Length).FirstOrDefault();
        if (prefijo.Key == null && sufijo.Key == null) return texto;
        string medio = sufijo.Key == null ? resto : resto.Substring(0, resto.Length - sufijo.Key.Length);
        return (prefijo.Value ?? "") + medio + (sufijo.Value ?? "");
    }

    static bool LeerPreferencia()
    {
        try { return "en".Equals(Registry.GetValue(@"HKEY_CURRENT_USER\" + Preferencias, Clave, "es")); }
        catch (System.Security.SecurityException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
        catch (System.IO.IOException) { return false; }
    }

    static void AplicarCultura()
    {
        Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(ingles ? "en-GB" : "es-ES");
    }

    internal static void Iniciar()
    {
        if (sincronizador != null) return;
        sincronizador = new System.Windows.Forms.Timer { Interval = 2000 };
        sincronizador.Tick += delegate {
            bool preferido = LeerPreferencia();
            if (preferido != ingles) Seleccionar(preferido, false);
        };
        sincronizador.Start();
        Application.ApplicationExit += delegate { sincronizador.Dispose(); };
    }

    internal static void Seleccionar(bool en, bool guardar)
    {
        if (en == ingles) return;
        if (guardar)
        {
            try { Registry.SetValue(@"HKEY_CURRENT_USER\" + Preferencias, Clave, en ? "en" : "es"); }
            catch (Exception ex)
            {
                if (!(ex is System.Security.SecurityException) && !(ex is UnauthorizedAccessException)
                    && !(ex is System.IO.IOException)) throw;
                MessageBox.Show(T("No se pudo guardar el idioma."), T("Idioma"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        ingles = en;
        AplicarCultura();
        foreach (Form f in Application.OpenForms.Cast<Form>().ToArray())
        {
            ActualizarControl(f);
            f.Invalidate(true);
        }

        foreach (NotifyIcon icono in iconos.ToArray())
        {
            if (icono.ContextMenuStrip != null) ActualizarMenu(icono.ContextMenuStrip.Items);
            string etiqueta = Vista(icono.Text);
            if (etiqueta.Length <= 63) icono.Text = etiqueta;
        }
        if (IdiomaCambiado != null) IdiomaCambiado();
    }

    internal static void CuandoCambie(Form ventana, Action actualizar)
    {
        IdiomaCambiado += actualizar;
        ventana.Disposed += delegate { IdiomaCambiado -= actualizar; };
    }

    internal static void CuandoCambie(NotifyIcon icono, Action actualizar)
    {
        IdiomaCambiado += actualizar;
        icono.Disposed += delegate { IdiomaCambiado -= actualizar; };
    }

    internal static void NoTraducir(Control control) { protegidos.GetValue(control, c => new object()); }

    internal static void TraducirColumnas(ListView lista, params int[] indices) { columnas.Add(lista, indices); }

    internal static void RegistrarBandeja(NotifyIcon icono)
    {
        Iniciar();
        iconos.Add(icono);
        icono.Disposed += delegate { iconos.Remove(icono); };
        if (icono.ContextMenuStrip == null) return;
        var menu = new ToolStripMenuItem();
        Action actualizar = delegate {
            if (menu.Image != null) menu.Image.Dispose();
            menu.Image = DibujarBandera(!ingles);
            menu.Text = ingles ? "Español" : "English";
        };
        actualizar();
        IdiomaCambiado += actualizar;
        menu.Disposed += delegate {
            IdiomaCambiado -= actualizar;
            if (menu.Image != null) menu.Image.Dispose();
        };
        menu.Click += delegate { Seleccionar(!ingles, true); };
        icono.ContextMenuStrip.Items.Insert(0, menu);
    }

    static void ActualizarControl(Control control)
    {
        if (control.IsDisposed) return;
        var bandera = control as BotonIdioma;
        if (bandera != null) { bandera.Actualizar(); return; }
        object ignorado;
        if (!(control is TextBoxBase) && !(control is NumericUpDown) && !protegidos.TryGetValue(control, out ignorado))
        {
            string texto = Vista(control.Text);
            if (texto != control.Text) control.Text = texto;
        }
        var tira = control as ToolStrip;
        if (tira != null) ActualizarMenu(tira.Items);
        if (control.ContextMenuStrip != null) ActualizarMenu(control.ContextMenuStrip.Items);

        var lista = control as ListView;
        if (lista != null)
        {
            foreach (ColumnHeader cabecera in lista.Columns) cabecera.Text = Vista(cabecera.Text);
            int[] indices;
            if (columnas.TryGetValue(lista, out indices))
                foreach (ListViewItem fila in lista.Items)
                    foreach (int x in indices)
                        if (x < fila.SubItems.Count) fila.SubItems[x].Text = Vista(fila.SubItems[x].Text);
        }
        foreach (Control hijo in control.Controls) ActualizarControl(hijo);
    }

    static void ActualizarMenu(ToolStripItemCollection items)
    {
        foreach (ToolStripItem item in items)
        {
            item.Text = Vista(item.Text);
            var submenu = item as ToolStripDropDownItem;
            if (submenu != null && submenu.HasDropDownItems) ActualizarMenu(submenu.DropDownItems);
        }
    }

    internal sealed class BotonIdioma : Button
    {
        readonly ToolTip ayuda = new ToolTip();
        internal BotonIdioma()
        {
            Iniciar();
            Size = new Size(34, 25);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderColor = Color.FromArgb(157, 134, 102);
            BackColor = Color.FromArgb(255, 246, 226);
            Cursor = Cursors.Hand;
            Tag = "estilo-hecho";
            Click += delegate { Seleccionar(!ingles, true); };
            Actualizar();
        }

        internal void Actualizar()
        {
            Image anterior = Image;
            Image = DibujarBandera(!ingles);
            if (anterior != null) anterior.Dispose();
            AccessibleName = ingles ? "Cambiar a español" : "Switch to English";
            ayuda.SetToolTip(this, AccessibleName);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (Image != null) Image.Dispose();
                ayuda.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    static Bitmap DibujarBandera(bool britanica)
    {
        var imagen = new Bitmap(22, 14);
        using (Graphics g = Graphics.FromImage(imagen))
        using (var rojo = new SolidBrush(Color.FromArgb(192, 23, 49)))
        {
            if (britanica)
            {
                g.Clear(Color.FromArgb(2, 33, 105));
                using (var blanco = new Pen(Color.White, 4))
                using (var diagonal = new Pen(rojo, 1.5f))
                {
                    g.DrawLine(blanco, 0, 0, 22, 14);
                    g.DrawLine(blanco, 22, 0, 0, 14);
                    g.DrawLine(diagonal, 0, 0, 22, 14);
                    g.DrawLine(diagonal, 22, 0, 0, 14);
                }
                g.FillRectangle(Brushes.White, 8, 0, 6, 14);
                g.FillRectangle(Brushes.White, 0, 4, 22, 6);
                g.FillRectangle(rojo, 9, 0, 4, 14);
                g.FillRectangle(rojo, 0, 5, 22, 4);
            }
            else
            {
                g.Clear(Color.FromArgb(255, 198, 44));
                g.FillRectangle(rojo, 0, 0, 22, 3);
                g.FillRectangle(rojo, 0, 11, 22, 3);
                g.FillRectangle(rojo, 6, 5, 2, 4);
            }
        }
        return imagen;
    }
}
