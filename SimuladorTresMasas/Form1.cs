using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using SimuladorTresMasas.Modelo;

namespace SimuladorTresMasas
{
    public partial class Form1 : Form
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private static readonly Color ColorY1 = Color.FromArgb(37, 125, 224);
        private static readonly Color ColorY2 = Color.FromArgb(244, 114, 48);
        private static readonly Color ColorY3 = Color.FromArgb(0, 168, 132);

        private ResultadoSimulacion _res;
        private double _escala = 500.0;
        private int _frameActual;
        private int _salto = 1;
        private bool _actualizandoTrackBar;

        private ScottPlot.Plottable.VLine _vline;
        private ScottPlot.Plottable.MarkerPlot _m1;
        private ScottPlot.Plottable.MarkerPlot _m2;
        private ScottPlot.Plottable.MarkerPlot _m3;

        public Form1()
        {
            InitializeComponent();
            ActivarDobleBuferPanel();
            CargarValoresPorDefecto();
            ConfigurarGraficaVacia();
            ActiveControl = btnSimular;
        }

        private void ActivarDobleBuferPanel()
        {
            PropertyInfo prop = typeof(Panel).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (prop != null)
            {
                prop.SetValue(pnlAnimacion, true, null);
            }
        }

        // ------------------------------------------------------------- Eventos UI

        private void btnSimular_Click(object sender, EventArgs e)
        {
            DetenerAnimacion();

            ParametrosSimulacion p;
            if (!IntentarLeerParametros(out p))
            {
                return;
            }

            List<string> errores = Validador.Validar(p);
            if (errores.Count > 0)
            {
                MessageBox.Show(
                    string.Join("\n", errores),
                    "Parámetros inválidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _res = Simulador.Ejecutar(p);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error en la simulación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            _escala = p.FactorEscala;
            _frameActual = 0;

            double pasosTimer = Math.Max(1.0, p.TiempoTotal * 1000.0 / tmrAnimacion.Interval);
            double saltoCalc = _res.T.Length / pasosTimer;
            _salto = (saltoCalc >= int.MaxValue) ? int.MaxValue : Math.Max(1, (int)saltoCalc);

            GraficarScottPlot(_res);
            LlenarTabla(_res);
            MostrarMaximos(_res);
            MostrarInfoModalYAdvertencias(p);

            ConfigurarTrackBar(_res.T.Length);
            ActualizarEtiquetaPaso(0);
            btnAnimar.Enabled = true;
            btnDetener.Enabled = false;
            pnlAnimacion.Invalidate();
        }

        private void btnAnimar_Click(object sender, EventArgs e)
        {
            if (_res == null)
            {
                btnSimular_Click(sender, e);
                if (_res == null) return;
            }

            if (_frameActual >= _res.T.Length - 1)
            {
                _frameActual = 0;
                MostrarFrame(0);
            }

            btnAnimar.Enabled = false;
            btnDetener.Enabled = true;
            tmrAnimacion.Start();
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            DetenerAnimacion();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            DetenerAnimacion();
            CargarValoresPorDefecto();

            _res = null;
            _escala = 500.0;
            _frameActual = 0;
            _salto = 1;
            _vline = null;
            _m1 = null;
            _m2 = null;
            _m3 = null;

            ConfigurarGraficaVacia();

            dgvResultados.SuspendLayout();
            dgvResultados.Rows.Clear();
            dgvResultados.ResumeLayout();

            LimpiarMaximos();
            lblInfoModal.ForeColor = Color.FromArgb(51, 65, 85);
            lblInfoModal.Text = "Presione «Simular» para calcular la respuesta del sistema.";

            _actualizandoTrackBar = true;
            trkMuestra.Maximum = 0;
            trkMuestra.Value = 0;
            trkMuestra.Enabled = false;
            _actualizandoTrackBar = false;

            lblPasoAnimacion.Text = "t = 0.0000 s  |  muestra 0 / 0";
            btnAnimar.Enabled = false;
            btnDetener.Enabled = false;
            pnlAnimacion.Invalidate();
        }

        private void tmrAnimacion_Tick(object sender, EventArgs e)
        {
            if (_res == null || _res.T.Length == 0)
            {
                DetenerAnimacion();
                return;
            }

            int ultimo = _res.T.Length - 1;
            int paso = Math.Max(1, _salto);
            long siguiente = (long)Math.Max(0, _frameActual) + paso;
            _frameActual = (siguiente >= ultimo) ? ultimo : (int)siguiente;

            MostrarFrame(_frameActual);

            if (_frameActual >= ultimo)
            {
                DetenerAnimacion();
            }
        }

        private void trkMuestra_Scroll(object sender, EventArgs e)
        {
            if (_res == null || _actualizandoTrackBar) return;

            if (tmrAnimacion.Enabled)
            {
                DetenerAnimacion();
            }

            int idx = trkMuestra.Value;
            if (idx >= 0 && idx < _res.T.Length)
            {
                _frameActual = idx;
                MostrarFrame(idx);
            }
        }

        private void DetenerAnimacion()
        {
            tmrAnimacion.Stop();
            btnDetener.Enabled = false;
            btnAnimar.Enabled = (_res != null);
        }

        private void MostrarFrame(int idx)
        {
            ActualizarMarcadoresScottPlot(idx);
            ActualizarEtiquetaPaso(idx);

            _actualizandoTrackBar = true;
            if (idx >= trkMuestra.Minimum && idx <= trkMuestra.Maximum)
            {
                trkMuestra.Value = idx;
            }
            _actualizandoTrackBar = false;

            pnlAnimacion.Invalidate();
        }

        // ----------------------------------------------------- Lectura de entradas

        private void CargarValoresPorDefecto()
        {
            ParametrosSimulacion d = ParametrosSimulacion.PorDefecto();
            txtM1.Text = d.M1.ToString("0.0", Inv);
            txtM2.Text = d.M2.ToString("0.0", Inv);
            txtM3.Text = d.M3.ToString("0.0", Inv);
            txtK1.Text = d.K1.ToString("0.###", Inv);
            txtK2.Text = d.K2.ToString("0.###", Inv);
            txtK3.Text = d.K3.ToString("0.###", Inv);
            txtK4.Text = d.K4.ToString("0.###", Inv);
            txtB1.Text = d.B1.ToString("0.0", Inv);
            txtB2.Text = d.B2.ToString("0.0", Inv);
            txtB3.Text = d.B3.ToString("0.0", Inv);
            txtAmplitud.Text = d.Amplitud.ToString("0.###", Inv);
            txtDuracionFuerza.Text = d.DuracionFuerza.ToString("0.###", Inv);
            txtTiempoTotal.Text = d.TiempoTotal.ToString("0.0", Inv);
            txtNumeroMuestras.Text = d.NumeroMuestras.ToString(Inv);
            txtFactorEscala.Text = d.FactorEscala.ToString("0.###", Inv);
        }

        private bool IntentarLeerParametros(out ParametrosSimulacion p)
        {
            p = new ParametrosSimulacion();
            List<string> errores = new List<string>();

            LeerDouble(txtM1, "Masa m₁", errores, out p.M1);
            LeerDouble(txtM2, "Masa m₂", errores, out p.M2);
            LeerDouble(txtM3, "Masa m₃", errores, out p.M3);
            LeerDouble(txtK1, "Rigidez k₁", errores, out p.K1);
            LeerDouble(txtK2, "Rigidez k₂", errores, out p.K2);
            LeerDouble(txtK3, "Rigidez k₃", errores, out p.K3);
            LeerDouble(txtK4, "Rigidez k₄", errores, out p.K4);
            LeerDouble(txtB1, "Amortiguamiento b₁", errores, out p.B1);
            LeerDouble(txtB2, "Amortiguamiento b₂", errores, out p.B2);
            LeerDouble(txtB3, "Amortiguamiento b₃", errores, out p.B3);
            LeerDouble(txtAmplitud, "Amplitud de la fuerza", errores, out p.Amplitud);
            LeerDouble(txtDuracionFuerza, "Duración de la fuerza", errores, out p.DuracionFuerza);
            LeerDouble(txtTiempoTotal, "Tiempo total", errores, out p.TiempoTotal);
            LeerInt(txtNumeroMuestras, "Número de muestras", errores, out p.NumeroMuestras);
            LeerDouble(txtFactorEscala, "Factor de escala", errores, out p.FactorEscala);

            if (errores.Count > 0)
            {
                MessageBox.Show(
                    string.Join("\n", errores),
                    "Datos numéricos inválidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private static void LeerDouble(TextBox campo, string nombre, List<string> errores, out double valor)
        {
            string texto = (campo.Text ?? string.Empty).Trim();
            if (!double.TryParse(texto, NumberStyles.Float, Inv, out valor) ||
                double.IsNaN(valor) || double.IsInfinity(valor))
            {
                string pista = texto.IndexOf(',') >= 0 ? " Use punto decimal (.) en lugar de coma (,)." : string.Empty;
                errores.Add(nombre + ": ingrese un número real válido." + pista);
            }
        }

        private static void LeerInt(TextBox campo, string nombre, List<string> errores, out int valor)
        {
            string texto = (campo.Text ?? string.Empty).Trim();
            if (!int.TryParse(texto, NumberStyles.Integer, Inv, out valor))
            {
                errores.Add(nombre + ": ingrese un número entero válido.");
            }
        }

        // ------------------------------------------------------------- ScottPlot

        private void ConfigurarGraficaVacia()
        {
            formsPlot1.Plot.Clear();
            formsPlot1.Plot.Title("Respuesta temporal del sistema de tres masas");
            formsPlot1.Plot.XLabel("Tiempo (s)");
            formsPlot1.Plot.YLabel("Desplazamiento (m)");
            formsPlot1.Plot.AxisAuto();
            formsPlot1.Refresh();
        }

        private void GraficarScottPlot(ResultadoSimulacion r)
        {
            formsPlot1.Plot.Clear();

            ScottPlot.Plottable.ScatterPlot s1 = formsPlot1.Plot.AddScatter(
                r.T,
                r.Y1,
                color: ColorY1,
                lineWidth: 2f,
                markerSize: 0f,
                lineStyle: ScottPlot.LineStyle.Solid,
                label: "y₁(t) — m₁");
            s1.MarkerSize = 0f;

            ScottPlot.Plottable.ScatterPlot s2 = formsPlot1.Plot.AddScatter(
                r.T,
                r.Y2,
                color: ColorY2,
                lineWidth: 2f,
                markerSize: 0f,
                lineStyle: ScottPlot.LineStyle.Dash,
                label: "y₂(t) — m₂");
            s2.MarkerSize = 0f;

            ScottPlot.Plottable.ScatterPlot s3 = formsPlot1.Plot.AddScatter(
                r.T,
                r.Y3,
                color: ColorY3,
                lineWidth: 2f,
                markerSize: 0f,
                lineStyle: ScottPlot.LineStyle.DashDot,
                label: "y₃(t) — m₃");
            s3.MarkerSize = 0f;

            _vline = formsPlot1.Plot.AddVerticalLine(
                r.T[0],
                Color.FromArgb(90, 90, 90),
                1.5f,
                ScottPlot.LineStyle.Dash);

            _m1 = formsPlot1.Plot.AddMarker(
                r.T[0],
                r.Y1[0],
                ScottPlot.MarkerShape.filledCircle,
                9,
                Color.FromArgb(20, 90, 180));

            _m2 = formsPlot1.Plot.AddMarker(
                r.T[0],
                r.Y2[0],
                ScottPlot.MarkerShape.filledSquare,
                9,
                Color.FromArgb(205, 80, 20));

            _m3 = formsPlot1.Plot.AddMarker(
                r.T[0],
                r.Y3[0],
                ScottPlot.MarkerShape.filledDiamond,
                10,
                Color.FromArgb(0, 130, 100));

            formsPlot1.Plot.Title("Respuesta temporal del sistema de tres masas");
            formsPlot1.Plot.XLabel("Tiempo (s)");
            formsPlot1.Plot.YLabel("Desplazamiento (m)");
            formsPlot1.Plot.Legend(true, ScottPlot.Alignment.UpperRight);
            formsPlot1.Plot.AxisAuto();
            formsPlot1.Refresh();
        }

        private void ActualizarMarcadoresScottPlot(int i)
        {
            if (_res == null || _vline == null || _m1 == null || _m2 == null || _m3 == null) return;

            double t = _res.T[i];
            _vline.X = t;
            _m1.X = t;
            _m1.Y = _res.Y1[i];
            _m2.X = t;
            _m2.Y = _res.Y2[i];
            _m3.X = t;
            _m3.Y = _res.Y3[i];
            formsPlot1.Refresh();
        }

        // ----------------------------------------------------- Tabla y máximos

        private void LlenarTabla(ResultadoSimulacion r)
        {
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.SuspendLayout();
            dgvResultados.Rows.Clear();

            for (int i = 0; i < r.T.Length; i++)
            {
                dgvResultados.Rows.Add(
                    i,
                    r.T[i].ToString("F4", Inv),
                    r.F[i].ToString("F3", Inv),
                    r.Y1[i].ToString("E4", Inv),
                    r.Y2[i].ToString("E4", Inv),
                    r.Y3[i].ToString("E4", Inv));
            }

            dgvResultados.ResumeLayout();
        }

        private void MostrarMaximos(ResultadoSimulacion r)
        {
            AsignarFilaMaximos(r.Est1, lblMaxPos1, lblMinNeg1, lblMaxAbs1, lblTMaxAbs1);
            AsignarFilaMaximos(r.Est2, lblMaxPos2, lblMinNeg2, lblMaxAbs2, lblTMaxAbs2);
            AsignarFilaMaximos(r.Est3, lblMaxPos3, lblMinNeg3, lblMaxAbs3, lblTMaxAbs3);
        }

        private static void AsignarFilaMaximos(
            EstadisticaMasa est,
            Label lblPos,
            Label lblNeg,
            Label lblAbs,
            Label lblTiempo)
        {
            lblPos.Text = est.MaxPositivo.ToString("E3", Inv);
            lblNeg.Text = est.MinNegativo.ToString("E3", Inv);
            lblAbs.Text = est.MaxAbsoluto.ToString("E3", Inv);
            lblTiempo.Text = est.TiempoMaxAbsoluto.ToString("F4", Inv);
        }

        private void LimpiarMaximos()
        {
            lblMaxPos1.Text = "—"; lblMinNeg1.Text = "—"; lblMaxAbs1.Text = "—"; lblTMaxAbs1.Text = "—";
            lblMaxPos2.Text = "—"; lblMinNeg2.Text = "—"; lblMaxAbs2.Text = "—"; lblTMaxAbs2.Text = "—";
            lblMaxPos3.Text = "—"; lblMinNeg3.Text = "—"; lblMaxAbs3.Text = "—"; lblTMaxAbs3.Text = "—";
        }

        private void MostrarInfoModalYAdvertencias(ParametrosSimulacion p)
        {
            double[] w = AnalisisModal.FrecuenciasNaturales(p);
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(
                Inv,
                "ω = [{0:F2}, {1:F2}, {2:F2}] rad/s   (f = [{3:F2}, {4:F2}, {5:F2}] Hz)",
                w[0], w[1], w[2],
                w[0] / (2.0 * Math.PI), w[1] / (2.0 * Math.PI), w[2] / (2.0 * Math.PI));

            List<string> advertencias = Validador.Advertencias(p);
            if (advertencias.Count > 0)
            {
                lblInfoModal.ForeColor = Color.FromArgb(180, 83, 9);
                for (int i = 0; i < advertencias.Count; i++)
                {
                    sb.Append("\n• ");
                    sb.Append(advertencias[i]);
                }
            }
            else
            {
                lblInfoModal.ForeColor = Color.FromArgb(30, 64, 175);
            }

            lblInfoModal.Text = sb.ToString();
        }

        private void ConfigurarTrackBar(int cantidadMuestras)
        {
            _actualizandoTrackBar = true;
            trkMuestra.Minimum = 0;
            trkMuestra.Maximum = Math.Max(0, cantidadMuestras - 1);
            trkMuestra.TickFrequency = Math.Max(1, cantidadMuestras / 20);
            trkMuestra.Value = 0;
            trkMuestra.Enabled = cantidadMuestras > 1;
            _actualizandoTrackBar = false;
        }

        private void ActualizarEtiquetaPaso(int idx)
        {
            if (_res == null)
            {
                lblPasoAnimacion.Text = "t = 0.0000 s  |  muestra 0 / 0";
                return;
            }

            lblPasoAnimacion.Text = string.Format(
                Inv,
                "t = {0:F4} s  |  muestra {1} / {2}",
                _res.T[idx],
                idx,
                _res.T.Length - 1);
        }

        // ----------------------------------------------------- Animación GDI+

        private void pnlAnimacion_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = pnlAnimacion.ClientSize.Width;
            int h = pnlAnimacion.ClientSize.Height;
            if (w < 140 || h < 120) return;

            double tActual = 0.0;
            double fActual = 0.0;
            double y1Fis = 0.0;
            double y2Fis = 0.0;
            double y3Fis = 0.0;

            if (_res != null && _res.T.Length > 0)
            {
                int idx = Math.Max(0, Math.Min(_frameActual, _res.T.Length - 1));
                tActual = _res.T[idx];
                fActual = _res.F[idx];
                y1Fis = _res.Y1[idx];
                y2Fis = _res.Y2[idx];
                y3Fis = _res.Y3[idx];
            }

            // Área horizontal para el mecanismo y panel lateral de telemetría
            bool mostrarHudLateral = w >= 620;
            float anchoZonaMecanismo = mostrarHudLateral ? (w - 225f) : w;
            float cx = anchoZonaMecanismo * 0.5f;
            float mechW = Math.Max(180f, Math.Min(460f, anchoZonaMecanismo - 70f));

            float xLeft = cx - mechW * 0.45f;
            float xRight = cx + mechW * 0.45f;
            float wTopMass = mechW * 0.36f;
            float xM1 = xLeft;
            float xM2 = xRight - wTopMass;
            float wM3 = xRight - xLeft;

            // Puntos de anclaje según topología en Y invertida (§0.2)
            float xK1 = xM1 + wTopMass * 0.34f;
            float xB1 = xM1 + wTopMass * 0.72f;
            float xF = xM1 + wTopMass * 0.13f;
            float xK4 = xM2 + wTopMass * 0.30f;
            float xB2 = xM2 + wTopMass * 0.68f;
            float xK2 = xM1 + wTopMass * 0.50f;
            float xB3 = xM2 + wTopMass * 0.50f;
            float xK3 = cx;

            // Posiciones verticales de reposo (y positivo hacia abajo)
            float yTecho = Math.Max(18f, h * 0.07f);
            float yPiso = Math.Min(h - 18f, h * 0.93f);
            float span = yPiso - yTecho;
            float altoM = Math.Max(20f, Math.Min(34f, span * 0.105f));
            float margenMin = Math.Max(18f, span * 0.075f);

            float y1ReposoTop = yTecho + span * 0.27f;
            float y2ReposoTop = y1ReposoTop;
            float y3ReposoTop = yTecho + span * 0.63f;

            float largoReposoSup = y1ReposoTop - yTecho;
            float largoReposoMed = y3ReposoTop - (y1ReposoTop + altoM);

            // Escala visual aplicada ÚNICAMENTE al dibujo + Clamp visual en píxeles
            float y3TopDeseado = y3ReposoTop + (float)(y3Fis * _escala);
            float y3TopMin = yTecho + margenMin + altoM + margenMin;
            float y3TopMax = yPiso - margenMin - altoM;
            float y3Top = Clamp(y3TopDeseado, y3TopMin, y3TopMax);

            float yTopMassMin = yTecho + margenMin;
            float yTopMassMax = y3Top - margenMin - altoM;
            float y1TopDeseado = y1ReposoTop + (float)(y1Fis * _escala);
            float y2TopDeseado = y2ReposoTop + (float)(y2Fis * _escala);
            float y1Top = Clamp(y1TopDeseado, yTopMassMin, yTopMassMax);
            float y2Top = Clamp(y2TopDeseado, yTopMassMin, yTopMassMax);

            bool limitadoVisual =
                Math.Abs(y1Top - y1TopDeseado) > 0.5f ||
                Math.Abs(y2Top - y2TopDeseado) > 0.5f ||
                Math.Abs(y3Top - y3TopDeseado) > 0.5f;

            float y1Bot = y1Top + altoM;
            float y2Bot = y2Top + altoM;
            float y3Bot = y3Top + altoM;

            using (Font fntEtiqueta = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (Font fntMasa = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font fntSoporte = new Font("Segoe UI", 8f, FontStyle.Regular))
            using (Font fntHud = new Font("Consolas", 8.5f, FontStyle.Regular))
            using (Font fntHudTit = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (Pen penElemento = new Pen(Color.FromArgb(40, 44, 52), 1.4f))
            using (Pen penCilindro = new Pen(Color.FromArgb(40, 44, 52), 1.6f))
            using (Pen penPiston = new Pen(Color.FromArgb(30, 34, 40), 2.6f))
            using (Pen penBordeMasa = new Pen(Color.FromArgb(27, 79, 138), 1.8f))
            using (Pen penRef = new Pen(Color.FromArgb(212, 218, 226), 1f))
            using (Pen penSoporte = new Pen(Color.FromArgb(34, 34, 34), 2.4f))
            using (Pen penHachura = new Pen(Color.FromArgb(120, 128, 138), 1.1f))
            using (SolidBrush brTexto = new SolidBrush(Color.FromArgb(30, 41, 59)))
            using (SolidBrush brGris = new SolidBrush(Color.FromArgb(100, 116, 139)))
            {
                penElemento.LineJoin = LineJoin.Bevel;
                penRef.DashStyle = DashStyle.Dash;

                // Líneas de referencia del equilibrio estático
                g.DrawLine(penRef, xM1 - 12f, y1ReposoTop + altoM * 0.5f, xM1 + wTopMass + 16f, y1ReposoTop + altoM * 0.5f);
                g.DrawLine(penRef, xM2 - 12f, y2ReposoTop + altoM * 0.5f, xM2 + wTopMass + 16f, y2ReposoTop + altoM * 0.5f);
                g.DrawLine(penRef, xLeft - 12f, y3ReposoTop + altoM * 0.5f, xRight + 16f, y3ReposoTop + altoM * 0.5f);

                // Soportes superior e inferior fijos con hachurado
                float xSop0 = xLeft - 24f;
                float xSop1 = xRight + 24f;
                DibujarSoporte(g, penSoporte, penHachura, xSop0, xSop1, yTecho, true, fntSoporte, brGris, "Techo");
                DibujarSoporte(g, penSoporte, penHachura, xSop0, xSop1, yPiso, false, fntSoporte, brGris, "Piso");

                // Resortes (k1, k4 arriba; k2 entre m1 y m3; k3 entre m3 y piso)
                float anchoEspira = Math.Min(11f, Math.Max(7f, wTopMass * 0.09f));
                DibujarResorte(g, penElemento, xK1, yTecho, y1Top, 6, anchoEspira, "k₁", fntEtiqueta, brTexto, true);
                DibujarResorte(g, penElemento, xK4, yTecho, y2Top, 6, anchoEspira, "k₄", fntEtiqueta, brTexto, true);
                DibujarResorte(g, penElemento, xK2, y1Bot, y3Top, 5, anchoEspira, "k₂", fntEtiqueta, brTexto, true);
                DibujarResorte(g, penElemento, xK3, y3Bot, yPiso, 4, anchoEspira, "k₃", fntEtiqueta, brTexto, true);

                // Amortiguadores (b1, b2 arriba; b3 entre m2 y m3)
                float anchoAmort = Math.Min(10f, Math.Max(6.5f, wTopMass * 0.085f));
                DibujarAmortiguador(g, penElemento, penCilindro, penPiston, xB1, yTecho, y1Top, largoReposoSup, anchoAmort, "b₁", fntEtiqueta, brTexto, true);
                DibujarAmortiguador(g, penElemento, penCilindro, penPiston, xB2, yTecho, y2Top, largoReposoSup, anchoAmort, "b₂", fntEtiqueta, brTexto, true);
                DibujarAmortiguador(g, penElemento, penCilindro, penPiston, xB3, y2Bot, y3Top, largoReposoMed, anchoAmort, "b₃", fntEtiqueta, brTexto, false);

                // Flecha de fuerza externa F(t) únicamente sobre m1
                if (Math.Abs(fActual) > 1e-9)
                {
                    DibujarFlechaFuerza(g, xF, y1Top, fActual, fntEtiqueta);
                }

                // Bloques de masas m1, m2, m3
                DibujarMasa(g, penBordeMasa, fntMasa, brTexto, xM1, y1Top, wTopMass, altoM, "m₁", ColorY1);
                DibujarMasa(g, penBordeMasa, fntMasa, brTexto, xM2, y2Top, wTopMass, altoM, "m₂", ColorY2);
                DibujarMasa(g, penBordeMasa, fntMasa, brTexto, xLeft, y3Top, wM3, altoM, "m₃", ColorY3);

                // Panel HUD de telemetría física en tiempo real
                if (mostrarHudLateral)
                {
                    DibujarHud(
                        g,
                        w - 216f,
                        14f,
                        202f,
                        fntHudTit,
                        fntHud,
                        tActual,
                        fActual,
                        y1Fis,
                        y2Fis,
                        y3Fis,
                        limitadoVisual);
                }
            }
        }

        private static float Clamp(float valor, float min, float max)
        {
            if (max < min) return min;
            if (valor < min) return min;
            if (valor > max) return max;
            return valor;
        }

        private static void DibujarSoporte(
            Graphics g,
            Pen penBarra,
            Pen penHachura,
            float x0,
            float x1,
            float y,
            bool arriba,
            Font fnt,
            Brush brTexto,
            string etiqueta)
        {
            g.DrawLine(penBarra, x0, y, x1, y);

            float paso = 12f;
            float dy = arriba ? -9f : 9f;
            float dx = 7f;
            for (float xi = x0 + 4f; xi <= x1 - 4f; xi += paso)
            {
                g.DrawLine(penHachura, xi, y, xi + dx, y + dy);
            }

            using (StringFormat sf = new StringFormat())
            {
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(etiqueta, fnt, brTexto, x1 + 6f, y, sf);
            }
        }

        private static void DibujarResorte(
            Graphics g,
            Pen pen,
            float x,
            float y0,
            float y1,
            int espiras,
            float ancho,
            string etiqueta,
            Font fnt,
            Brush brTexto,
            bool etiquetaDerecha)
        {
            float largo = y1 - y0;
            if (largo <= 4f)
            {
                g.DrawLine(pen, x, y0, x, y1);
                return;
            }

            float guia = Math.Min(8f, Math.Max(2f, largo * 0.12f));
            float a = y0 + guia;
            float b = y1 - guia;
            float tramo = b - a;
            int segs = espiras * 2;

            PointF[] pts = new PointF[segs + 4];
            pts[0] = new PointF(x, y0);
            pts[1] = new PointF(x, a);
            for (int i = 0; i < segs; i++)
            {
                float xi = x + ((i % 2 == 0) ? ancho : -ancho);
                float yi = a + tramo * (i + 0.5f) / segs;
                pts[i + 2] = new PointF(xi, yi);
            }
            pts[segs + 2] = new PointF(x, b);
            pts[segs + 3] = new PointF(x, y1);

            g.DrawLines(pen, pts);

            using (StringFormat sf = new StringFormat())
            {
                sf.LineAlignment = StringAlignment.Center;
                sf.Alignment = etiquetaDerecha ? StringAlignment.Near : StringAlignment.Far;
                float tx = etiquetaDerecha ? (x + ancho + 4f) : (x - ancho - 4f);
                g.DrawString(etiqueta, fnt, brTexto, tx, (y0 + y1) * 0.5f, sf);
            }
        }

        private static void DibujarAmortiguador(
            Graphics g,
            Pen penVastago,
            Pen penCilindro,
            Pen penPiston,
            float x,
            float y0,
            float y1,
            float largoReposo,
            float ancho,
            string etiqueta,
            Font fnt,
            Brush brTexto,
            bool etiquetaDerecha)
        {
            float largo = y1 - y0;
            if (largo <= 6f)
            {
                g.DrawLine(penVastago, x, y0, x, y1);
                return;
            }

            // Tamaño constante del cilindro basado en la geometría de reposo
            float refLargo = Math.Max(24f, largoReposo);
            float cilH = Math.Min(largo * 0.72f, Math.Max(14f, refLargo * 0.36f));
            float stemInf = Math.Min(largo * 0.22f, Math.Max(6f, refLargo * 0.16f));

            float yCilInf = y1 - stemInf;
            float yCilSup = yCilInf - cilH;

            // El vástago entra desde y0; al comprimirse/estirarse cambia su penetración
            float yPistonDeseado = y0 + refLargo * 0.52f;
            float yPiston = Clamp(yPistonDeseado, yCilSup + 2.5f, yCilInf - 2.5f);

            // Vástago superior + cabeza de pistón
            g.DrawLine(penVastago, x, y0, x, yPiston);
            g.DrawLine(penPiston, x - ancho * 0.72f, yPiston, x + ancho * 0.72f, yPiston);

            // Cilindro en U abierto arriba + vástago inferior
            g.DrawLine(penCilindro, x - ancho, yCilSup, x - ancho, yCilInf);
            g.DrawLine(penCilindro, x - ancho, yCilInf, x + ancho, yCilInf);
            g.DrawLine(penCilindro, x + ancho, yCilInf, x + ancho, yCilSup);
            g.DrawLine(penVastago, x, yCilInf, x, y1);

            using (StringFormat sf = new StringFormat())
            {
                sf.LineAlignment = StringAlignment.Center;
                sf.Alignment = etiquetaDerecha ? StringAlignment.Near : StringAlignment.Far;
                float tx = etiquetaDerecha ? (x + ancho + 4f) : (x - ancho - 4f);
                g.DrawString(etiqueta, fnt, brTexto, tx, (y0 + y1) * 0.5f, sf);
            }
        }

        private static void DibujarFlechaFuerza(Graphics g, float x, float yMasaTop, double fActual, Font fnt)
        {
            Color colorF = Color.FromArgb(192, 57, 43);
            using (Pen penF = new Pen(colorF, 2.2f))
            using (SolidBrush brF = new SolidBrush(colorF))
            using (StringFormat sf = new StringFormat())
            {
                float yInicio = yMasaTop - 26f;
                float yFin = yMasaTop - 2f;
                if (fActual >= 0)
                {
                    g.DrawLine(penF, x, yInicio, x, yFin);
                    PointF[] punta = new PointF[]
                    {
                        new PointF(x, yFin),
                        new PointF(x - 4.5f, yFin - 7f),
                        new PointF(x + 4.5f, yFin - 7f)
                    };
                    g.FillPolygon(brF, punta);
                }
                else
                {
                    g.DrawLine(penF, x, yFin, x, yInicio);
                    PointF[] punta = new PointF[]
                    {
                        new PointF(x, yInicio),
                        new PointF(x - 4.5f, yInicio + 7f),
                        new PointF(x + 4.5f, yInicio + 7f)
                    };
                    g.FillPolygon(brF, punta);
                }

                sf.Alignment = StringAlignment.Far;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("F(t)", fnt, brF, x - 5f, (yInicio + yFin) * 0.5f, sf);
            }
        }

        private static void DibujarMasa(
            Graphics g,
            Pen penBorde,
            Font fnt,
            Brush brTexto,
            float x,
            float y,
            float ancho,
            float alto,
            string etiqueta,
            Color acento)
        {
            if (ancho < 2f || alto < 2f) return;

            RectangleF rect = new RectangleF(x, y, ancho, alto);
            Color c1 = Color.FromArgb(228, 240, 253);
            Color c2 = Color.FromArgb(192, 217, 246);

            using (LinearGradientBrush br = new LinearGradientBrush(rect, c1, c2, LinearGradientMode.Vertical))
            using (Pen penAcento = new Pen(acento, 2.5f))
            using (StringFormat sf = new StringFormat())
            {
                g.FillRectangle(br, rect);
                g.DrawRectangle(penBorde, x, y, ancho, alto);
                g.DrawLine(penAcento, x + 2f, y + 2f, x + 2f, y + alto - 2f);

                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(etiqueta, fnt, brTexto, rect, sf);
            }
        }

        private void DibujarHud(
            Graphics g,
            float x,
            float y,
            float ancho,
            Font fntTit,
            Font fntHud,
            double t,
            double f,
            double y1,
            double y2,
            double y3,
            bool limitadoVisual)
        {
            float alto = limitadoVisual ? 154f : 136f;
            RectangleF caja = new RectangleF(x, y, ancho, alto);

            using (SolidBrush brFondo = new SolidBrush(Color.FromArgb(248, 250, 252)))
            using (Pen penBorde = new Pen(Color.FromArgb(203, 213, 225), 1f))
            using (SolidBrush brTit = new SolidBrush(Color.FromArgb(30, 41, 59)))
            using (SolidBrush brText = new SolidBrush(Color.FromArgb(51, 65, 85)))
            using (SolidBrush brAviso = new SolidBrush(Color.FromArgb(180, 83, 9)))
            {
                g.FillRectangle(brFondo, caja);
                g.DrawRectangle(penBorde, x, y, ancho, alto);

                float px = x + 10f;
                float py = y + 8f;
                g.DrawString("Estado instantáneo", fntTit, brTit, px, py);
                py += 20f;
                g.DrawString(string.Format(Inv, "t   = {0,10:F4} s", t), fntHud, brText, px, py);
                py += 16f;
                g.DrawString(string.Format(Inv, "F   = {0,10:F3} N", f), fntHud, brText, px, py);
                py += 18f;
                g.DrawString(string.Format(Inv, "y₁  = {0,10:E3} m", y1), fntHud, brText, px, py);
                py += 16f;
                g.DrawString(string.Format(Inv, "y₂  = {0,10:E3} m", y2), fntHud, brText, px, py);
                py += 16f;
                g.DrawString(string.Format(Inv, "y₃  = {0,10:E3} m", y3), fntHud, brText, px, py);
                py += 18f;
                g.DrawString(string.Format(Inv, "Esc = {0,10:0.##} px/m", _escala), fntHud, brText, px, py);

                if (limitadoVisual)
                {
                    py += 17f;
                    g.DrawString("* Despl. limitado al panel", fntHud, brAviso, px, py);
                }
            }
        }
    }
}
