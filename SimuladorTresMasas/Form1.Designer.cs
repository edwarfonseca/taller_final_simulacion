namespace SimuladorTresMasas
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitPrincipal = new System.Windows.Forms.SplitContainer();
            this.tlpIzquierdo = new System.Windows.Forms.TableLayoutPanel();
            this.lblNotaDecimal = new System.Windows.Forms.Label();
            this.grpParametrosFisicos = new System.Windows.Forms.GroupBox();
            this.tlpFisicos = new System.Windows.Forms.TableLayoutPanel();
            this.lblM1 = new System.Windows.Forms.Label();
            this.txtM1 = new System.Windows.Forms.TextBox();
            this.lblB1 = new System.Windows.Forms.Label();
            this.txtB1 = new System.Windows.Forms.TextBox();
            this.lblM2 = new System.Windows.Forms.Label();
            this.txtM2 = new System.Windows.Forms.TextBox();
            this.lblB2 = new System.Windows.Forms.Label();
            this.txtB2 = new System.Windows.Forms.TextBox();
            this.lblM3 = new System.Windows.Forms.Label();
            this.txtM3 = new System.Windows.Forms.TextBox();
            this.lblB3 = new System.Windows.Forms.Label();
            this.txtB3 = new System.Windows.Forms.TextBox();
            this.lblK1 = new System.Windows.Forms.Label();
            this.txtK1 = new System.Windows.Forms.TextBox();
            this.lblK2 = new System.Windows.Forms.Label();
            this.txtK2 = new System.Windows.Forms.TextBox();
            this.lblK3 = new System.Windows.Forms.Label();
            this.txtK3 = new System.Windows.Forms.TextBox();
            this.lblK4 = new System.Windows.Forms.Label();
            this.txtK4 = new System.Windows.Forms.TextBox();
            this.grpSimulacion = new System.Windows.Forms.GroupBox();
            this.tlpSimulacion = new System.Windows.Forms.TableLayoutPanel();
            this.lblAmplitud = new System.Windows.Forms.Label();
            this.txtAmplitud = new System.Windows.Forms.TextBox();
            this.lblDuracionFuerza = new System.Windows.Forms.Label();
            this.txtDuracionFuerza = new System.Windows.Forms.TextBox();
            this.lblTiempoTotal = new System.Windows.Forms.Label();
            this.txtTiempoTotal = new System.Windows.Forms.TextBox();
            this.lblNumeroMuestras = new System.Windows.Forms.Label();
            this.txtNumeroMuestras = new System.Windows.Forms.TextBox();
            this.lblFactorEscala = new System.Windows.Forms.Label();
            this.txtFactorEscala = new System.Windows.Forms.TextBox();
            this.tlpBotones = new System.Windows.Forms.TableLayoutPanel();
            this.btnSimular = new System.Windows.Forms.Button();
            this.btnAnimar = new System.Windows.Forms.Button();
            this.btnDetener = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.grpMaximos = new System.Windows.Forms.GroupBox();
            this.tlpMaximos = new System.Windows.Forms.TableLayoutPanel();
            this.lblColMasa = new System.Windows.Forms.Label();
            this.lblColMaxPos = new System.Windows.Forms.Label();
            this.lblColMinNeg = new System.Windows.Forms.Label();
            this.lblColMaxAbs = new System.Windows.Forms.Label();
            this.lblColTMaxAbs = new System.Windows.Forms.Label();
            this.lblFilaM1 = new System.Windows.Forms.Label();
            this.lblMaxPos1 = new System.Windows.Forms.Label();
            this.lblMinNeg1 = new System.Windows.Forms.Label();
            this.lblMaxAbs1 = new System.Windows.Forms.Label();
            this.lblTMaxAbs1 = new System.Windows.Forms.Label();
            this.lblFilaM2 = new System.Windows.Forms.Label();
            this.lblMaxPos2 = new System.Windows.Forms.Label();
            this.lblMinNeg2 = new System.Windows.Forms.Label();
            this.lblMaxAbs2 = new System.Windows.Forms.Label();
            this.lblTMaxAbs2 = new System.Windows.Forms.Label();
            this.lblFilaM3 = new System.Windows.Forms.Label();
            this.lblMaxPos3 = new System.Windows.Forms.Label();
            this.lblMinNeg3 = new System.Windows.Forms.Label();
            this.lblMaxAbs3 = new System.Windows.Forms.Label();
            this.lblTMaxAbs3 = new System.Windows.Forms.Label();
            this.grpEstado = new System.Windows.Forms.GroupBox();
            this.lblInfoModal = new System.Windows.Forms.Label();
            this.splitDerecho = new System.Windows.Forms.SplitContainer();
            this.formsPlot1 = new ScottPlot.FormsPlot();
            this.splitInferior = new System.Windows.Forms.SplitContainer();
            this.tlpAnimacion = new System.Windows.Forms.TableLayoutPanel();
            this.pnlAnimacion = new System.Windows.Forms.Panel();
            this.tlpBarraAnimacion = new System.Windows.Forms.TableLayoutPanel();
            this.trkMuestra = new System.Windows.Forms.TrackBar();
            this.lblPasoAnimacion = new System.Windows.Forms.Label();
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            this.colIndice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTiempo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFuerza = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colY1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colY2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colY3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tmrAnimacion = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).BeginInit();
            this.splitPrincipal.Panel1.SuspendLayout();
            this.splitPrincipal.Panel2.SuspendLayout();
            this.splitPrincipal.SuspendLayout();
            this.tlpIzquierdo.SuspendLayout();
            this.grpParametrosFisicos.SuspendLayout();
            this.tlpFisicos.SuspendLayout();
            this.grpSimulacion.SuspendLayout();
            this.tlpSimulacion.SuspendLayout();
            this.tlpBotones.SuspendLayout();
            this.grpMaximos.SuspendLayout();
            this.tlpMaximos.SuspendLayout();
            this.grpEstado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitDerecho)).BeginInit();
            this.splitDerecho.Panel1.SuspendLayout();
            this.splitDerecho.Panel2.SuspendLayout();
            this.splitDerecho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitInferior)).BeginInit();
            this.splitInferior.Panel1.SuspendLayout();
            this.splitInferior.Panel2.SuspendLayout();
            this.splitInferior.SuspendLayout();
            this.tlpAnimacion.SuspendLayout();
            this.tlpBarraAnimacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkMuestra)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.SuspendLayout();
            // 
            // splitPrincipal
            // 
            this.splitPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPrincipal.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitPrincipal.Location = new System.Drawing.Point(0, 0);
            this.splitPrincipal.Name = "splitPrincipal";
            this.splitPrincipal.Panel1.AutoScroll = true;
            this.splitPrincipal.Panel1.BackColor = System.Drawing.Color.FromArgb(246, 248, 250);
            this.splitPrincipal.Panel1.Controls.Add(this.tlpIzquierdo);
            this.splitPrincipal.Panel1MinSize = 370;
            this.splitPrincipal.Panel2.Controls.Add(this.splitDerecho);
            this.splitPrincipal.Panel2MinSize = 500;
            this.splitPrincipal.Size = new System.Drawing.Size(1340, 820);
            this.splitPrincipal.SplitterDistance = 425;
            this.splitPrincipal.TabIndex = 0;
            // 
            // tlpIzquierdo
            // 
            this.tlpIzquierdo.AutoSize = true;
            this.tlpIzquierdo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpIzquierdo.ColumnCount = 1;
            this.tlpIzquierdo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpIzquierdo.Controls.Add(this.lblNotaDecimal, 0, 0);
            this.tlpIzquierdo.Controls.Add(this.grpParametrosFisicos, 0, 1);
            this.tlpIzquierdo.Controls.Add(this.grpSimulacion, 0, 2);
            this.tlpIzquierdo.Controls.Add(this.tlpBotones, 0, 3);
            this.tlpIzquierdo.Controls.Add(this.grpMaximos, 0, 4);
            this.tlpIzquierdo.Controls.Add(this.grpEstado, 0, 5);
            this.tlpIzquierdo.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpIzquierdo.Location = new System.Drawing.Point(0, 0);
            this.tlpIzquierdo.Name = "tlpIzquierdo";
            this.tlpIzquierdo.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.tlpIzquierdo.RowCount = 6;
            this.tlpIzquierdo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpIzquierdo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 184F));
            this.tlpIzquierdo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpIzquierdo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpIzquierdo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this.tlpIzquierdo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpIzquierdo.Size = new System.Drawing.Size(425, 650);
            this.tlpIzquierdo.TabIndex = 0;
            // 
            // lblNotaDecimal
            // 
            this.lblNotaDecimal.AutoSize = true;
            this.lblNotaDecimal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotaDecimal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblNotaDecimal.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNotaDecimal.Location = new System.Drawing.Point(11, 8);
            this.lblNotaDecimal.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.lblNotaDecimal.Name = "lblNotaDecimal";
            this.lblNotaDecimal.Size = new System.Drawing.Size(403, 15);
            this.lblNotaDecimal.TabIndex = 0;
            this.lblNotaDecimal.Text = "Fuerza F(t) aplicada sobre m₁ · Use punto decimal (.)";
            // 
            // grpParametrosFisicos
            // 
            this.grpParametrosFisicos.Controls.Add(this.tlpFisicos);
            this.grpParametrosFisicos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpParametrosFisicos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpParametrosFisicos.Location = new System.Drawing.Point(11, 32);
            this.grpParametrosFisicos.Name = "grpParametrosFisicos";
            this.grpParametrosFisicos.Padding = new System.Windows.Forms.Padding(6, 4, 6, 6);
            this.grpParametrosFisicos.Size = new System.Drawing.Size(403, 178);
            this.grpParametrosFisicos.TabIndex = 1;
            this.grpParametrosFisicos.TabStop = false;
            this.grpParametrosFisicos.Text = "Parámetros físicos";
            // 
            // tlpFisicos
            // 
            this.tlpFisicos.ColumnCount = 4;
            this.tlpFisicos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tlpFisicos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlpFisicos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tlpFisicos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlpFisicos.Controls.Add(this.lblM1, 0, 0);
            this.tlpFisicos.Controls.Add(this.txtM1, 1, 0);
            this.tlpFisicos.Controls.Add(this.lblB1, 2, 0);
            this.tlpFisicos.Controls.Add(this.txtB1, 3, 0);
            this.tlpFisicos.Controls.Add(this.lblM2, 0, 1);
            this.tlpFisicos.Controls.Add(this.txtM2, 1, 1);
            this.tlpFisicos.Controls.Add(this.lblB2, 2, 1);
            this.tlpFisicos.Controls.Add(this.txtB2, 3, 1);
            this.tlpFisicos.Controls.Add(this.lblM3, 0, 2);
            this.tlpFisicos.Controls.Add(this.txtM3, 1, 2);
            this.tlpFisicos.Controls.Add(this.lblB3, 2, 2);
            this.tlpFisicos.Controls.Add(this.txtB3, 3, 2);
            this.tlpFisicos.Controls.Add(this.lblK1, 0, 3);
            this.tlpFisicos.Controls.Add(this.txtK1, 1, 3);
            this.tlpFisicos.Controls.Add(this.lblK2, 2, 3);
            this.tlpFisicos.Controls.Add(this.txtK2, 3, 3);
            this.tlpFisicos.Controls.Add(this.lblK3, 0, 4);
            this.tlpFisicos.Controls.Add(this.txtK3, 1, 4);
            this.tlpFisicos.Controls.Add(this.lblK4, 2, 4);
            this.tlpFisicos.Controls.Add(this.txtK4, 3, 4);
            this.tlpFisicos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFisicos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.tlpFisicos.Location = new System.Drawing.Point(6, 20);
            this.tlpFisicos.Name = "tlpFisicos";
            this.tlpFisicos.RowCount = 5;
            this.tlpFisicos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFisicos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFisicos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFisicos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFisicos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpFisicos.Size = new System.Drawing.Size(391, 152);
            this.tlpFisicos.TabIndex = 0;
            // 
            // lblM1
            // 
            this.lblM1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblM1.Location = new System.Drawing.Point(3, 0);
            this.lblM1.Name = "lblM1";
            this.lblM1.Size = new System.Drawing.Size(87, 30);
            this.lblM1.TabIndex = 0;
            this.lblM1.Text = "m₁ (kg):";
            this.lblM1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtM1
            // 
            this.txtM1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtM1.Location = new System.Drawing.Point(96, 3);
            this.txtM1.Name = "txtM1";
            this.txtM1.Size = new System.Drawing.Size(95, 23);
            this.txtM1.TabIndex = 1;
            this.txtM1.Text = "1.0";
            // 
            // lblB1
            // 
            this.lblB1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblB1.Location = new System.Drawing.Point(197, 0);
            this.lblB1.Name = "lblB1";
            this.lblB1.Size = new System.Drawing.Size(87, 30);
            this.lblB1.TabIndex = 2;
            this.lblB1.Text = "b₁ (N·s/m):";
            this.lblB1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtB1
            // 
            this.txtB1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtB1.Location = new System.Drawing.Point(290, 3);
            this.txtB1.Name = "txtB1";
            this.txtB1.Size = new System.Drawing.Size(98, 23);
            this.txtB1.TabIndex = 3;
            this.txtB1.Text = "2.0";
            // 
            // lblM2
            // 
            this.lblM2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblM2.Location = new System.Drawing.Point(3, 30);
            this.lblM2.Name = "lblM2";
            this.lblM2.Size = new System.Drawing.Size(87, 30);
            this.lblM2.TabIndex = 4;
            this.lblM2.Text = "m₂ (kg):";
            this.lblM2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtM2
            // 
            this.txtM2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtM2.Location = new System.Drawing.Point(96, 33);
            this.txtM2.Name = "txtM2";
            this.txtM2.Size = new System.Drawing.Size(95, 23);
            this.txtM2.TabIndex = 5;
            this.txtM2.Text = "1.5";
            // 
            // lblB2
            // 
            this.lblB2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblB2.Location = new System.Drawing.Point(197, 30);
            this.lblB2.Name = "lblB2";
            this.lblB2.Size = new System.Drawing.Size(87, 30);
            this.lblB2.TabIndex = 6;
            this.lblB2.Text = "b₂ (N·s/m):";
            this.lblB2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtB2
            // 
            this.txtB2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtB2.Location = new System.Drawing.Point(290, 33);
            this.txtB2.Name = "txtB2";
            this.txtB2.Size = new System.Drawing.Size(98, 23);
            this.txtB2.TabIndex = 7;
            this.txtB2.Text = "3.0";
            // 
            // lblM3
            // 
            this.lblM3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblM3.Location = new System.Drawing.Point(3, 60);
            this.lblM3.Name = "lblM3";
            this.lblM3.Size = new System.Drawing.Size(87, 30);
            this.lblM3.TabIndex = 8;
            this.lblM3.Text = "m₃ (kg):";
            this.lblM3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtM3
            // 
            this.txtM3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtM3.Location = new System.Drawing.Point(96, 63);
            this.txtM3.Name = "txtM3";
            this.txtM3.Size = new System.Drawing.Size(95, 23);
            this.txtM3.TabIndex = 9;
            this.txtM3.Text = "2.0";
            // 
            // lblB3
            // 
            this.lblB3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblB3.Location = new System.Drawing.Point(197, 60);
            this.lblB3.Name = "lblB3";
            this.lblB3.Size = new System.Drawing.Size(87, 30);
            this.lblB3.TabIndex = 10;
            this.lblB3.Text = "b₃ (N·s/m):";
            this.lblB3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtB3
            // 
            this.txtB3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtB3.Location = new System.Drawing.Point(290, 63);
            this.txtB3.Name = "txtB3";
            this.txtB3.Size = new System.Drawing.Size(98, 23);
            this.txtB3.TabIndex = 11;
            this.txtB3.Text = "4.0";
            // 
            // lblK1
            // 
            this.lblK1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblK1.Location = new System.Drawing.Point(3, 90);
            this.lblK1.Name = "lblK1";
            this.lblK1.Size = new System.Drawing.Size(87, 30);
            this.lblK1.TabIndex = 12;
            this.lblK1.Text = "k₁ (N/m):";
            this.lblK1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtK1
            // 
            this.txtK1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtK1.Location = new System.Drawing.Point(96, 93);
            this.txtK1.Name = "txtK1";
            this.txtK1.Size = new System.Drawing.Size(95, 23);
            this.txtK1.TabIndex = 13;
            this.txtK1.Text = "100";
            // 
            // lblK2
            // 
            this.lblK2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblK2.Location = new System.Drawing.Point(197, 90);
            this.lblK2.Name = "lblK2";
            this.lblK2.Size = new System.Drawing.Size(87, 30);
            this.lblK2.TabIndex = 14;
            this.lblK2.Text = "k₂ (N/m):";
            this.lblK2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtK2
            // 
            this.txtK2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtK2.Location = new System.Drawing.Point(290, 93);
            this.txtK2.Name = "txtK2";
            this.txtK2.Size = new System.Drawing.Size(98, 23);
            this.txtK2.TabIndex = 15;
            this.txtK2.Text = "150";
            // 
            // lblK3
            // 
            this.lblK3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblK3.Location = new System.Drawing.Point(3, 120);
            this.lblK3.Name = "lblK3";
            this.lblK3.Size = new System.Drawing.Size(87, 32);
            this.lblK3.TabIndex = 16;
            this.lblK3.Text = "k₃ (N/m):";
            this.lblK3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtK3
            // 
            this.txtK3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtK3.Location = new System.Drawing.Point(96, 124);
            this.txtK3.Name = "txtK3";
            this.txtK3.Size = new System.Drawing.Size(95, 23);
            this.txtK3.TabIndex = 17;
            this.txtK3.Text = "200";
            // 
            // lblK4
            // 
            this.lblK4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblK4.Location = new System.Drawing.Point(197, 120);
            this.lblK4.Name = "lblK4";
            this.lblK4.Size = new System.Drawing.Size(87, 32);
            this.lblK4.TabIndex = 18;
            this.lblK4.Text = "k₄ (N/m):";
            this.lblK4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtK4
            // 
            this.txtK4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtK4.Location = new System.Drawing.Point(290, 124);
            this.txtK4.Name = "txtK4";
            this.txtK4.Size = new System.Drawing.Size(98, 23);
            this.txtK4.TabIndex = 19;
            this.txtK4.Text = "120";
            // 
            // grpSimulacion
            // 
            this.grpSimulacion.Controls.Add(this.tlpSimulacion);
            this.grpSimulacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSimulacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpSimulacion.Location = new System.Drawing.Point(11, 216);
            this.grpSimulacion.Name = "grpSimulacion";
            this.grpSimulacion.Padding = new System.Windows.Forms.Padding(6, 4, 6, 6);
            this.grpSimulacion.Size = new System.Drawing.Size(403, 118);
            this.grpSimulacion.TabIndex = 2;
            this.grpSimulacion.TabStop = false;
            this.grpSimulacion.Text = "Fuerza y simulación";
            // 
            // tlpSimulacion
            // 
            this.tlpSimulacion.ColumnCount = 4;
            this.tlpSimulacion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpSimulacion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpSimulacion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpSimulacion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpSimulacion.Controls.Add(this.lblAmplitud, 0, 0);
            this.tlpSimulacion.Controls.Add(this.txtAmplitud, 1, 0);
            this.tlpSimulacion.Controls.Add(this.lblDuracionFuerza, 2, 0);
            this.tlpSimulacion.Controls.Add(this.txtDuracionFuerza, 3, 0);
            this.tlpSimulacion.Controls.Add(this.lblTiempoTotal, 0, 1);
            this.tlpSimulacion.Controls.Add(this.txtTiempoTotal, 1, 1);
            this.tlpSimulacion.Controls.Add(this.lblNumeroMuestras, 2, 1);
            this.tlpSimulacion.Controls.Add(this.txtNumeroMuestras, 3, 1);
            this.tlpSimulacion.Controls.Add(this.lblFactorEscala, 0, 2);
            this.tlpSimulacion.Controls.Add(this.txtFactorEscala, 1, 2);
            this.tlpSimulacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSimulacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.tlpSimulacion.Location = new System.Drawing.Point(6, 20);
            this.tlpSimulacion.Name = "tlpSimulacion";
            this.tlpSimulacion.RowCount = 3;
            this.tlpSimulacion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSimulacion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSimulacion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSimulacion.Size = new System.Drawing.Size(391, 92);
            this.tlpSimulacion.TabIndex = 0;
            // 
            // lblAmplitud
            // 
            this.lblAmplitud.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAmplitud.Location = new System.Drawing.Point(3, 0);
            this.lblAmplitud.Name = "lblAmplitud";
            this.lblAmplitud.Size = new System.Drawing.Size(103, 30);
            this.lblAmplitud.TabIndex = 0;
            this.lblAmplitud.Text = "Amplitud F (N):";
            this.lblAmplitud.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAmplitud
            // 
            this.txtAmplitud.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAmplitud.Location = new System.Drawing.Point(112, 3);
            this.txtAmplitud.Name = "txtAmplitud";
            this.txtAmplitud.Size = new System.Drawing.Size(80, 23);
            this.txtAmplitud.TabIndex = 1;
            this.txtAmplitud.Text = "10";
            // 
            // lblDuracionFuerza
            // 
            this.lblDuracionFuerza.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDuracionFuerza.Location = new System.Drawing.Point(198, 0);
            this.lblDuracionFuerza.Name = "lblDuracionFuerza";
            this.lblDuracionFuerza.Size = new System.Drawing.Size(103, 30);
            this.lblDuracionFuerza.TabIndex = 2;
            this.lblDuracionFuerza.Text = "Duración F (s):";
            this.lblDuracionFuerza.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDuracionFuerza
            // 
            this.txtDuracionFuerza.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDuracionFuerza.Location = new System.Drawing.Point(307, 3);
            this.txtDuracionFuerza.Name = "txtDuracionFuerza";
            this.txtDuracionFuerza.Size = new System.Drawing.Size(81, 23);
            this.txtDuracionFuerza.TabIndex = 3;
            this.txtDuracionFuerza.Text = "0.5";
            // 
            // lblTiempoTotal
            // 
            this.lblTiempoTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTiempoTotal.Location = new System.Drawing.Point(3, 30);
            this.lblTiempoTotal.Name = "lblTiempoTotal";
            this.lblTiempoTotal.Size = new System.Drawing.Size(103, 30);
            this.lblTiempoTotal.TabIndex = 4;
            this.lblTiempoTotal.Text = "Tiempo total (s):";
            this.lblTiempoTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTiempoTotal
            // 
            this.txtTiempoTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTiempoTotal.Location = new System.Drawing.Point(112, 33);
            this.txtTiempoTotal.Name = "txtTiempoTotal";
            this.txtTiempoTotal.Size = new System.Drawing.Size(80, 23);
            this.txtTiempoTotal.TabIndex = 5;
            this.txtTiempoTotal.Text = "5.0";
            // 
            // lblNumeroMuestras
            // 
            this.lblNumeroMuestras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNumeroMuestras.Location = new System.Drawing.Point(198, 30);
            this.lblNumeroMuestras.Name = "lblNumeroMuestras";
            this.lblNumeroMuestras.Size = new System.Drawing.Size(103, 30);
            this.lblNumeroMuestras.TabIndex = 6;
            this.lblNumeroMuestras.Text = "N° muestras:";
            this.lblNumeroMuestras.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNumeroMuestras
            // 
            this.txtNumeroMuestras.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNumeroMuestras.Location = new System.Drawing.Point(307, 33);
            this.txtNumeroMuestras.Name = "txtNumeroMuestras";
            this.txtNumeroMuestras.Size = new System.Drawing.Size(81, 23);
            this.txtNumeroMuestras.TabIndex = 7;
            this.txtNumeroMuestras.Text = "2001";
            // 
            // lblFactorEscala
            // 
            this.lblFactorEscala.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFactorEscala.Location = new System.Drawing.Point(3, 60);
            this.lblFactorEscala.Name = "lblFactorEscala";
            this.lblFactorEscala.Size = new System.Drawing.Size(103, 32);
            this.lblFactorEscala.TabIndex = 8;
            this.lblFactorEscala.Text = "Escala (px/m):";
            this.lblFactorEscala.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFactorEscala
            // 
            this.txtFactorEscala.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFactorEscala.Location = new System.Drawing.Point(112, 64);
            this.txtFactorEscala.Name = "txtFactorEscala";
            this.txtFactorEscala.Size = new System.Drawing.Size(80, 23);
            this.txtFactorEscala.TabIndex = 9;
            this.txtFactorEscala.Text = "500";
            // 
            // tlpBotones
            // 
            this.tlpBotones.ColumnCount = 2;
            this.tlpBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBotones.Controls.Add(this.btnSimular, 0, 0);
            this.tlpBotones.Controls.Add(this.btnAnimar, 1, 0);
            this.tlpBotones.Controls.Add(this.btnDetener, 0, 1);
            this.tlpBotones.Controls.Add(this.btnReiniciar, 1, 1);
            this.tlpBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBotones.Location = new System.Drawing.Point(11, 340);
            this.tlpBotones.Name = "tlpBotones";
            this.tlpBotones.RowCount = 2;
            this.tlpBotones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBotones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBotones.Size = new System.Drawing.Size(403, 70);
            this.tlpBotones.TabIndex = 3;
            // 
            // btnSimular
            // 
            this.btnSimular.BackColor = System.Drawing.Color.FromArgb(37, 125, 224);
            this.btnSimular.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSimular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSimular.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSimular.ForeColor = System.Drawing.Color.White;
            this.btnSimular.Location = new System.Drawing.Point(3, 3);
            this.btnSimular.Name = "btnSimular";
            this.btnSimular.Size = new System.Drawing.Size(195, 29);
            this.btnSimular.TabIndex = 0;
            this.btnSimular.Text = "Simular";
            this.btnSimular.UseVisualStyleBackColor = false;
            this.btnSimular.Click += new System.EventHandler(this.btnSimular_Click);
            // 
            // btnAnimar
            // 
            this.btnAnimar.BackColor = System.Drawing.Color.FromArgb(0, 168, 132);
            this.btnAnimar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAnimar.Enabled = false;
            this.btnAnimar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnimar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnimar.ForeColor = System.Drawing.Color.White;
            this.btnAnimar.Location = new System.Drawing.Point(204, 3);
            this.btnAnimar.Name = "btnAnimar";
            this.btnAnimar.Size = new System.Drawing.Size(196, 29);
            this.btnAnimar.TabIndex = 1;
            this.btnAnimar.Text = "Animar";
            this.btnAnimar.UseVisualStyleBackColor = false;
            this.btnAnimar.Click += new System.EventHandler(this.btnAnimar_Click);
            // 
            // btnDetener
            // 
            this.btnDetener.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnDetener.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDetener.Enabled = false;
            this.btnDetener.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetener.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDetener.ForeColor = System.Drawing.Color.White;
            this.btnDetener.Location = new System.Drawing.Point(3, 38);
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.Size = new System.Drawing.Size(195, 29);
            this.btnDetener.TabIndex = 2;
            this.btnDetener.Text = "Detener";
            this.btnDetener.UseVisualStyleBackColor = false;
            this.btnDetener.Click += new System.EventHandler(this.btnDetener_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnReiniciar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReiniciar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReiniciar.ForeColor = System.Drawing.Color.White;
            this.btnReiniciar.Location = new System.Drawing.Point(204, 38);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(196, 29);
            this.btnReiniciar.TabIndex = 3;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // grpMaximos
            // 
            this.grpMaximos.Controls.Add(this.tlpMaximos);
            this.grpMaximos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMaximos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpMaximos.Location = new System.Drawing.Point(11, 416);
            this.grpMaximos.Name = "grpMaximos";
            this.grpMaximos.Padding = new System.Windows.Forms.Padding(6, 4, 6, 6);
            this.grpMaximos.Size = new System.Drawing.Size(403, 140);
            this.grpMaximos.TabIndex = 4;
            this.grpMaximos.TabStop = false;
            this.grpMaximos.Text = "Desplazamientos máximos";
            // 
            // tlpMaximos
            // 
            this.tlpMaximos.BackColor = System.Drawing.Color.White;
            this.tlpMaximos.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tlpMaximos.ColumnCount = 5;
            this.tlpMaximos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.tlpMaximos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 21.5F));
            this.tlpMaximos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 21.5F));
            this.tlpMaximos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 21.5F));
            this.tlpMaximos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 21.5F));
            this.tlpMaximos.Controls.Add(this.lblColMasa, 0, 0);
            this.tlpMaximos.Controls.Add(this.lblColMaxPos, 1, 0);
            this.tlpMaximos.Controls.Add(this.lblColMinNeg, 2, 0);
            this.tlpMaximos.Controls.Add(this.lblColMaxAbs, 3, 0);
            this.tlpMaximos.Controls.Add(this.lblColTMaxAbs, 4, 0);
            this.tlpMaximos.Controls.Add(this.lblFilaM1, 0, 1);
            this.tlpMaximos.Controls.Add(this.lblMaxPos1, 1, 1);
            this.tlpMaximos.Controls.Add(this.lblMinNeg1, 2, 1);
            this.tlpMaximos.Controls.Add(this.lblMaxAbs1, 3, 1);
            this.tlpMaximos.Controls.Add(this.lblTMaxAbs1, 4, 1);
            this.tlpMaximos.Controls.Add(this.lblFilaM2, 0, 2);
            this.tlpMaximos.Controls.Add(this.lblMaxPos2, 1, 2);
            this.tlpMaximos.Controls.Add(this.lblMinNeg2, 2, 2);
            this.tlpMaximos.Controls.Add(this.lblMaxAbs2, 3, 2);
            this.tlpMaximos.Controls.Add(this.lblTMaxAbs2, 4, 2);
            this.tlpMaximos.Controls.Add(this.lblFilaM3, 0, 3);
            this.tlpMaximos.Controls.Add(this.lblMaxPos3, 1, 3);
            this.tlpMaximos.Controls.Add(this.lblMinNeg3, 2, 3);
            this.tlpMaximos.Controls.Add(this.lblMaxAbs3, 3, 3);
            this.tlpMaximos.Controls.Add(this.lblTMaxAbs3, 4, 3);
            this.tlpMaximos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMaximos.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular);
            this.tlpMaximos.Location = new System.Drawing.Point(6, 20);
            this.tlpMaximos.Name = "tlpMaximos";
            this.tlpMaximos.RowCount = 4;
            this.tlpMaximos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpMaximos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpMaximos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpMaximos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpMaximos.Size = new System.Drawing.Size(391, 114);
            this.tlpMaximos.TabIndex = 0;
            // 
            // lblColMasa
            // 
            this.lblColMasa.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblColMasa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblColMasa.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblColMasa.Location = new System.Drawing.Point(1, 1);
            this.lblColMasa.Margin = new System.Windows.Forms.Padding(0);
            this.lblColMasa.Name = "lblColMasa";
            this.lblColMasa.Size = new System.Drawing.Size(53, 27);
            this.lblColMasa.TabIndex = 0;
            this.lblColMasa.Text = "Señal";
            this.lblColMasa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblColMaxPos
            // 
            this.lblColMaxPos.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblColMaxPos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblColMaxPos.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblColMaxPos.Location = new System.Drawing.Point(55, 1);
            this.lblColMaxPos.Margin = new System.Windows.Forms.Padding(0);
            this.lblColMaxPos.Name = "lblColMaxPos";
            this.lblColMaxPos.Size = new System.Drawing.Size(83, 27);
            this.lblColMaxPos.TabIndex = 1;
            this.lblColMaxPos.Text = "Máx + (m)";
            this.lblColMaxPos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblColMinNeg
            // 
            this.lblColMinNeg.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblColMinNeg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblColMinNeg.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblColMinNeg.Location = new System.Drawing.Point(139, 1);
            this.lblColMinNeg.Margin = new System.Windows.Forms.Padding(0);
            this.lblColMinNeg.Name = "lblColMinNeg";
            this.lblColMinNeg.Size = new System.Drawing.Size(83, 27);
            this.lblColMinNeg.TabIndex = 2;
            this.lblColMinNeg.Text = "Mín − (m)";
            this.lblColMinNeg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblColMaxAbs
            // 
            this.lblColMaxAbs.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblColMaxAbs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblColMaxAbs.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblColMaxAbs.Location = new System.Drawing.Point(223, 1);
            this.lblColMaxAbs.Margin = new System.Windows.Forms.Padding(0);
            this.lblColMaxAbs.Name = "lblColMaxAbs";
            this.lblColMaxAbs.Size = new System.Drawing.Size(83, 27);
            this.lblColMaxAbs.TabIndex = 3;
            this.lblColMaxAbs.Text = "|Máx| (m)";
            this.lblColMaxAbs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblColTMaxAbs
            // 
            this.lblColTMaxAbs.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblColTMaxAbs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblColTMaxAbs.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblColTMaxAbs.Location = new System.Drawing.Point(307, 1);
            this.lblColTMaxAbs.Margin = new System.Windows.Forms.Padding(0);
            this.lblColTMaxAbs.Name = "lblColTMaxAbs";
            this.lblColTMaxAbs.Size = new System.Drawing.Size(83, 27);
            this.lblColTMaxAbs.TabIndex = 4;
            this.lblColTMaxAbs.Text = "t |Máx| (s)";
            this.lblColTMaxAbs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFilaM1
            // 
            this.lblFilaM1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilaM1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFilaM1.ForeColor = System.Drawing.Color.FromArgb(37, 125, 224);
            this.lblFilaM1.Location = new System.Drawing.Point(1, 29);
            this.lblFilaM1.Margin = new System.Windows.Forms.Padding(0);
            this.lblFilaM1.Name = "lblFilaM1";
            this.lblFilaM1.Size = new System.Drawing.Size(53, 27);
            this.lblFilaM1.TabIndex = 5;
            this.lblFilaM1.Text = "y₁ (m₁)";
            this.lblFilaM1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaxPos1
            // 
            this.lblMaxPos1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxPos1.Location = new System.Drawing.Point(55, 29);
            this.lblMaxPos1.Margin = new System.Windows.Forms.Padding(0);
            this.lblMaxPos1.Name = "lblMaxPos1";
            this.lblMaxPos1.Size = new System.Drawing.Size(83, 27);
            this.lblMaxPos1.TabIndex = 6;
            this.lblMaxPos1.Text = "—";
            this.lblMaxPos1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMinNeg1
            // 
            this.lblMinNeg1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMinNeg1.Location = new System.Drawing.Point(139, 29);
            this.lblMinNeg1.Margin = new System.Windows.Forms.Padding(0);
            this.lblMinNeg1.Name = "lblMinNeg1";
            this.lblMinNeg1.Size = new System.Drawing.Size(83, 27);
            this.lblMinNeg1.TabIndex = 7;
            this.lblMinNeg1.Text = "—";
            this.lblMinNeg1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaxAbs1
            // 
            this.lblMaxAbs1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxAbs1.Location = new System.Drawing.Point(223, 29);
            this.lblMaxAbs1.Margin = new System.Windows.Forms.Padding(0);
            this.lblMaxAbs1.Name = "lblMaxAbs1";
            this.lblMaxAbs1.Size = new System.Drawing.Size(83, 27);
            this.lblMaxAbs1.TabIndex = 8;
            this.lblMaxAbs1.Text = "—";
            this.lblMaxAbs1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTMaxAbs1
            // 
            this.lblTMaxAbs1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTMaxAbs1.Location = new System.Drawing.Point(307, 29);
            this.lblTMaxAbs1.Margin = new System.Windows.Forms.Padding(0);
            this.lblTMaxAbs1.Name = "lblTMaxAbs1";
            this.lblTMaxAbs1.Size = new System.Drawing.Size(83, 27);
            this.lblTMaxAbs1.TabIndex = 9;
            this.lblTMaxAbs1.Text = "—";
            this.lblTMaxAbs1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFilaM2
            // 
            this.lblFilaM2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilaM2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFilaM2.ForeColor = System.Drawing.Color.FromArgb(244, 114, 48);
            this.lblFilaM2.Location = new System.Drawing.Point(1, 57);
            this.lblFilaM2.Margin = new System.Windows.Forms.Padding(0);
            this.lblFilaM2.Name = "lblFilaM2";
            this.lblFilaM2.Size = new System.Drawing.Size(53, 27);
            this.lblFilaM2.TabIndex = 10;
            this.lblFilaM2.Text = "y₂ (m₂)";
            this.lblFilaM2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaxPos2
            // 
            this.lblMaxPos2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxPos2.Location = new System.Drawing.Point(55, 57);
            this.lblMaxPos2.Margin = new System.Windows.Forms.Padding(0);
            this.lblMaxPos2.Name = "lblMaxPos2";
            this.lblMaxPos2.Size = new System.Drawing.Size(83, 27);
            this.lblMaxPos2.TabIndex = 11;
            this.lblMaxPos2.Text = "—";
            this.lblMaxPos2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMinNeg2
            // 
            this.lblMinNeg2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMinNeg2.Location = new System.Drawing.Point(139, 57);
            this.lblMinNeg2.Margin = new System.Windows.Forms.Padding(0);
            this.lblMinNeg2.Name = "lblMinNeg2";
            this.lblMinNeg2.Size = new System.Drawing.Size(83, 27);
            this.lblMinNeg2.TabIndex = 12;
            this.lblMinNeg2.Text = "—";
            this.lblMinNeg2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaxAbs2
            // 
            this.lblMaxAbs2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxAbs2.Location = new System.Drawing.Point(223, 57);
            this.lblMaxAbs2.Margin = new System.Windows.Forms.Padding(0);
            this.lblMaxAbs2.Name = "lblMaxAbs2";
            this.lblMaxAbs2.Size = new System.Drawing.Size(83, 27);
            this.lblMaxAbs2.TabIndex = 13;
            this.lblMaxAbs2.Text = "—";
            this.lblMaxAbs2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTMaxAbs2
            // 
            this.lblTMaxAbs2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTMaxAbs2.Location = new System.Drawing.Point(307, 57);
            this.lblTMaxAbs2.Margin = new System.Windows.Forms.Padding(0);
            this.lblTMaxAbs2.Name = "lblTMaxAbs2";
            this.lblTMaxAbs2.Size = new System.Drawing.Size(83, 27);
            this.lblTMaxAbs2.TabIndex = 14;
            this.lblTMaxAbs2.Text = "—";
            this.lblTMaxAbs2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFilaM3
            // 
            this.lblFilaM3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilaM3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFilaM3.ForeColor = System.Drawing.Color.FromArgb(0, 168, 132);
            this.lblFilaM3.Location = new System.Drawing.Point(1, 85);
            this.lblFilaM3.Margin = new System.Windows.Forms.Padding(0);
            this.lblFilaM3.Name = "lblFilaM3";
            this.lblFilaM3.Size = new System.Drawing.Size(53, 28);
            this.lblFilaM3.TabIndex = 15;
            this.lblFilaM3.Text = "y₃ (m₃)";
            this.lblFilaM3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaxPos3
            // 
            this.lblMaxPos3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxPos3.Location = new System.Drawing.Point(55, 85);
            this.lblMaxPos3.Margin = new System.Windows.Forms.Padding(0);
            this.lblMaxPos3.Name = "lblMaxPos3";
            this.lblMaxPos3.Size = new System.Drawing.Size(83, 28);
            this.lblMaxPos3.TabIndex = 16;
            this.lblMaxPos3.Text = "—";
            this.lblMaxPos3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMinNeg3
            // 
            this.lblMinNeg3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMinNeg3.Location = new System.Drawing.Point(139, 85);
            this.lblMinNeg3.Margin = new System.Windows.Forms.Padding(0);
            this.lblMinNeg3.Name = "lblMinNeg3";
            this.lblMinNeg3.Size = new System.Drawing.Size(83, 28);
            this.lblMinNeg3.TabIndex = 17;
            this.lblMinNeg3.Text = "—";
            this.lblMinNeg3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaxAbs3
            // 
            this.lblMaxAbs3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxAbs3.Location = new System.Drawing.Point(223, 85);
            this.lblMaxAbs3.Margin = new System.Windows.Forms.Padding(0);
            this.lblMaxAbs3.Name = "lblMaxAbs3";
            this.lblMaxAbs3.Size = new System.Drawing.Size(83, 28);
            this.lblMaxAbs3.TabIndex = 18;
            this.lblMaxAbs3.Text = "—";
            this.lblMaxAbs3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTMaxAbs3
            // 
            this.lblTMaxAbs3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTMaxAbs3.Location = new System.Drawing.Point(307, 85);
            this.lblTMaxAbs3.Margin = new System.Windows.Forms.Padding(0);
            this.lblTMaxAbs3.Name = "lblTMaxAbs3";
            this.lblTMaxAbs3.Size = new System.Drawing.Size(83, 28);
            this.lblTMaxAbs3.TabIndex = 19;
            this.lblTMaxAbs3.Text = "—";
            this.lblTMaxAbs3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpEstado
            // 
            this.grpEstado.AutoSize = true;
            this.grpEstado.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.grpEstado.Controls.Add(this.lblInfoModal);
            this.grpEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEstado.Location = new System.Drawing.Point(11, 562);
            this.grpEstado.Name = "grpEstado";
            this.grpEstado.Padding = new System.Windows.Forms.Padding(8, 6, 8, 8);
            this.grpEstado.Size = new System.Drawing.Size(403, 77);
            this.grpEstado.TabIndex = 5;
            this.grpEstado.TabStop = false;
            this.grpEstado.Text = "Frecuencias naturales y avisos";
            // 
            // lblInfoModal
            // 
            this.lblInfoModal.AutoSize = true;
            this.lblInfoModal.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfoModal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lblInfoModal.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblInfoModal.Location = new System.Drawing.Point(8, 22);
            this.lblInfoModal.MaximumSize = new System.Drawing.Size(385, 0);
            this.lblInfoModal.Name = "lblInfoModal";
            this.lblInfoModal.Size = new System.Drawing.Size(265, 30);
            this.lblInfoModal.TabIndex = 0;
            this.lblInfoModal.Text = "Presione «Simular» para calcular la respuesta del sistema.";
            // 
            // splitDerecho
            // 
            this.splitDerecho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitDerecho.Location = new System.Drawing.Point(0, 0);
            this.splitDerecho.Name = "splitDerecho";
            this.splitDerecho.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitDerecho.Panel1.Controls.Add(this.formsPlot1);
            this.splitDerecho.Panel1MinSize = 160;
            this.splitDerecho.Panel2.Controls.Add(this.splitInferior);
            this.splitDerecho.Panel2MinSize = 250;
            this.splitDerecho.Size = new System.Drawing.Size(911, 820);
            this.splitDerecho.SplitterDistance = 285;
            this.splitDerecho.TabIndex = 0;
            // 
            // formsPlot1
            // 
            this.formsPlot1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formsPlot1.Location = new System.Drawing.Point(0, 0);
            this.formsPlot1.Name = "formsPlot1";
            this.formsPlot1.Size = new System.Drawing.Size(911, 285);
            this.formsPlot1.TabIndex = 0;
            // 
            // splitInferior
            // 
            this.splitInferior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitInferior.Location = new System.Drawing.Point(0, 0);
            this.splitInferior.Name = "splitInferior";
            this.splitInferior.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitInferior.Panel1.Controls.Add(this.tlpAnimacion);
            this.splitInferior.Panel1MinSize = 180;
            this.splitInferior.Panel2.Controls.Add(this.dgvResultados);
            this.splitInferior.Panel2MinSize = 110;
            this.splitInferior.Size = new System.Drawing.Size(911, 531);
            this.splitInferior.SplitterDistance = 335;
            this.splitInferior.TabIndex = 0;
            // 
            // tlpAnimacion
            // 
            this.tlpAnimacion.ColumnCount = 1;
            this.tlpAnimacion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAnimacion.Controls.Add(this.pnlAnimacion, 0, 0);
            this.tlpAnimacion.Controls.Add(this.tlpBarraAnimacion, 0, 1);
            this.tlpAnimacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAnimacion.Location = new System.Drawing.Point(0, 0);
            this.tlpAnimacion.Name = "tlpAnimacion";
            this.tlpAnimacion.RowCount = 2;
            this.tlpAnimacion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAnimacion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpAnimacion.Size = new System.Drawing.Size(911, 335);
            this.tlpAnimacion.TabIndex = 0;
            // 
            // pnlAnimacion
            // 
            this.pnlAnimacion.BackColor = System.Drawing.Color.White;
            this.pnlAnimacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAnimacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAnimacion.Location = new System.Drawing.Point(3, 3);
            this.pnlAnimacion.Name = "pnlAnimacion";
            this.pnlAnimacion.Size = new System.Drawing.Size(905, 293);
            this.pnlAnimacion.TabIndex = 0;
            this.pnlAnimacion.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAnimacion_Paint);
            // 
            // tlpBarraAnimacion
            // 
            this.tlpBarraAnimacion.BackColor = System.Drawing.Color.FromArgb(246, 248, 250);
            this.tlpBarraAnimacion.ColumnCount = 2;
            this.tlpBarraAnimacion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBarraAnimacion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlpBarraAnimacion.Controls.Add(this.trkMuestra, 0, 0);
            this.tlpBarraAnimacion.Controls.Add(this.lblPasoAnimacion, 1, 0);
            this.tlpBarraAnimacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBarraAnimacion.Location = new System.Drawing.Point(3, 299);
            this.tlpBarraAnimacion.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.tlpBarraAnimacion.Name = "tlpBarraAnimacion";
            this.tlpBarraAnimacion.RowCount = 1;
            this.tlpBarraAnimacion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBarraAnimacion.Size = new System.Drawing.Size(905, 33);
            this.tlpBarraAnimacion.TabIndex = 1;
            // 
            // trkMuestra
            // 
            this.trkMuestra.AutoSize = false;
            this.trkMuestra.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trkMuestra.Enabled = false;
            this.trkMuestra.Location = new System.Drawing.Point(3, 2);
            this.trkMuestra.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.trkMuestra.Maximum = 0;
            this.trkMuestra.Name = "trkMuestra";
            this.trkMuestra.Size = new System.Drawing.Size(649, 29);
            this.trkMuestra.TabIndex = 0;
            this.trkMuestra.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkMuestra.Scroll += new System.EventHandler(this.trkMuestra_Scroll);
            // 
            // lblPasoAnimacion
            // 
            this.lblPasoAnimacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPasoAnimacion.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lblPasoAnimacion.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPasoAnimacion.Location = new System.Drawing.Point(658, 0);
            this.lblPasoAnimacion.Name = "lblPasoAnimacion";
            this.lblPasoAnimacion.Size = new System.Drawing.Size(244, 33);
            this.lblPasoAnimacion.TabIndex = 1;
            this.lblPasoAnimacion.Text = "t = 0.0000 s  |  muestra 0 / 0";
            this.lblPasoAnimacion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvResultados
            // 
            this.dgvResultados.AllowUserToAddRows = false;
            this.dgvResultados.AllowUserToDeleteRows = false;
            this.dgvResultados.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvResultados.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvResultados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResultados.BackgroundColor = System.Drawing.Color.White;
            this.dgvResultados.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvResultados.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvResultados.ColumnHeadersHeight = 26;
            this.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvResultados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIndice,
            this.colTiempo,
            this.colFuerza,
            this.colY1,
            this.colY2,
            this.colY3});
            this.dgvResultados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvResultados.EnableHeadersVisualStyles = false;
            this.dgvResultados.Location = new System.Drawing.Point(0, 0);
            this.dgvResultados.MultiSelect = false;
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.ReadOnly = true;
            this.dgvResultados.RowHeadersVisible = false;
            this.dgvResultados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResultados.Size = new System.Drawing.Size(911, 192);
            this.dgvResultados.TabIndex = 0;
            // 
            // colIndice
            // 
            this.colIndice.FillWeight = 55F;
            this.colIndice.HeaderText = "i";
            this.colIndice.Name = "colIndice";
            this.colIndice.ReadOnly = true;
            this.colIndice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTiempo
            // 
            this.colTiempo.FillWeight = 90F;
            this.colTiempo.HeaderText = "t (s)";
            this.colTiempo.Name = "colTiempo";
            this.colTiempo.ReadOnly = true;
            this.colTiempo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colFuerza
            // 
            this.colFuerza.FillWeight = 90F;
            this.colFuerza.HeaderText = "F(t) (N)";
            this.colFuerza.Name = "colFuerza";
            this.colFuerza.ReadOnly = true;
            this.colFuerza.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colY1
            // 
            this.colY1.FillWeight = 115F;
            this.colY1.HeaderText = "y₁ (m)";
            this.colY1.Name = "colY1";
            this.colY1.ReadOnly = true;
            this.colY1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colY2
            // 
            this.colY2.FillWeight = 115F;
            this.colY2.HeaderText = "y₂ (m)";
            this.colY2.Name = "colY2";
            this.colY2.ReadOnly = true;
            this.colY2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colY3
            // 
            this.colY3.FillWeight = 115F;
            this.colY3.HeaderText = "y₃ (m)";
            this.colY3.Name = "colY3";
            this.colY3.ReadOnly = true;
            this.colY3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // tmrAnimacion
            // 
            this.tmrAnimacion.Interval = 20;
            this.tmrAnimacion.Tick += new System.EventHandler(this.tmrAnimacion_Tick);
            // 
            // Form1
            // 
            this.AcceptButton = this.btnSimular;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1340, 820);
            this.Controls.Add(this.splitPrincipal);
            this.DoubleBuffered = true;
            this.MinimumSize = new System.Drawing.Size(1024, 680);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Simulador de 3 Masas, 4 Resortes y 3 Amortiguadores (Fuerza en m₁)";
            this.splitPrincipal.Panel1.ResumeLayout(false);
            this.splitPrincipal.Panel1.PerformLayout();
            this.splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).EndInit();
            this.splitPrincipal.ResumeLayout(false);
            this.tlpIzquierdo.ResumeLayout(false);
            this.tlpIzquierdo.PerformLayout();
            this.grpParametrosFisicos.ResumeLayout(false);
            this.tlpFisicos.ResumeLayout(false);
            this.tlpFisicos.PerformLayout();
            this.grpSimulacion.ResumeLayout(false);
            this.tlpSimulacion.ResumeLayout(false);
            this.tlpSimulacion.PerformLayout();
            this.tlpBotones.ResumeLayout(false);
            this.grpMaximos.ResumeLayout(false);
            this.tlpMaximos.ResumeLayout(false);
            this.grpEstado.ResumeLayout(false);
            this.grpEstado.PerformLayout();
            this.splitDerecho.Panel1.ResumeLayout(false);
            this.splitDerecho.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitDerecho)).EndInit();
            this.splitDerecho.ResumeLayout(false);
            this.splitInferior.Panel1.ResumeLayout(false);
            this.splitInferior.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitInferior)).EndInit();
            this.splitInferior.ResumeLayout(false);
            this.tlpAnimacion.ResumeLayout(false);
            this.tlpBarraAnimacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.trkMuestra)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitPrincipal;
        private System.Windows.Forms.TableLayoutPanel tlpIzquierdo;
        private System.Windows.Forms.Label lblNotaDecimal;
        private System.Windows.Forms.GroupBox grpParametrosFisicos;
        private System.Windows.Forms.TableLayoutPanel tlpFisicos;
        private System.Windows.Forms.Label lblM1;
        private System.Windows.Forms.TextBox txtM1;
        private System.Windows.Forms.Label lblB1;
        private System.Windows.Forms.TextBox txtB1;
        private System.Windows.Forms.Label lblM2;
        private System.Windows.Forms.TextBox txtM2;
        private System.Windows.Forms.Label lblB2;
        private System.Windows.Forms.TextBox txtB2;
        private System.Windows.Forms.Label lblM3;
        private System.Windows.Forms.TextBox txtM3;
        private System.Windows.Forms.Label lblB3;
        private System.Windows.Forms.TextBox txtB3;
        private System.Windows.Forms.Label lblK1;
        private System.Windows.Forms.TextBox txtK1;
        private System.Windows.Forms.Label lblK2;
        private System.Windows.Forms.TextBox txtK2;
        private System.Windows.Forms.Label lblK3;
        private System.Windows.Forms.TextBox txtK3;
        private System.Windows.Forms.Label lblK4;
        private System.Windows.Forms.TextBox txtK4;
        private System.Windows.Forms.GroupBox grpSimulacion;
        private System.Windows.Forms.TableLayoutPanel tlpSimulacion;
        private System.Windows.Forms.Label lblAmplitud;
        private System.Windows.Forms.TextBox txtAmplitud;
        private System.Windows.Forms.Label lblDuracionFuerza;
        private System.Windows.Forms.TextBox txtDuracionFuerza;
        private System.Windows.Forms.Label lblTiempoTotal;
        private System.Windows.Forms.TextBox txtTiempoTotal;
        private System.Windows.Forms.Label lblNumeroMuestras;
        private System.Windows.Forms.TextBox txtNumeroMuestras;
        private System.Windows.Forms.Label lblFactorEscala;
        private System.Windows.Forms.TextBox txtFactorEscala;
        private System.Windows.Forms.TableLayoutPanel tlpBotones;
        private System.Windows.Forms.Button btnSimular;
        private System.Windows.Forms.Button btnAnimar;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.GroupBox grpMaximos;
        private System.Windows.Forms.TableLayoutPanel tlpMaximos;
        private System.Windows.Forms.Label lblColMasa;
        private System.Windows.Forms.Label lblColMaxPos;
        private System.Windows.Forms.Label lblColMinNeg;
        private System.Windows.Forms.Label lblColMaxAbs;
        private System.Windows.Forms.Label lblColTMaxAbs;
        private System.Windows.Forms.Label lblFilaM1;
        private System.Windows.Forms.Label lblMaxPos1;
        private System.Windows.Forms.Label lblMinNeg1;
        private System.Windows.Forms.Label lblMaxAbs1;
        private System.Windows.Forms.Label lblTMaxAbs1;
        private System.Windows.Forms.Label lblFilaM2;
        private System.Windows.Forms.Label lblMaxPos2;
        private System.Windows.Forms.Label lblMinNeg2;
        private System.Windows.Forms.Label lblMaxAbs2;
        private System.Windows.Forms.Label lblTMaxAbs2;
        private System.Windows.Forms.Label lblFilaM3;
        private System.Windows.Forms.Label lblMaxPos3;
        private System.Windows.Forms.Label lblMinNeg3;
        private System.Windows.Forms.Label lblMaxAbs3;
        private System.Windows.Forms.Label lblTMaxAbs3;
        private System.Windows.Forms.GroupBox grpEstado;
        private System.Windows.Forms.Label lblInfoModal;
        private System.Windows.Forms.SplitContainer splitDerecho;
        private ScottPlot.FormsPlot formsPlot1;
        private System.Windows.Forms.SplitContainer splitInferior;
        private System.Windows.Forms.TableLayoutPanel tlpAnimacion;
        private System.Windows.Forms.Panel pnlAnimacion;
        private System.Windows.Forms.TableLayoutPanel tlpBarraAnimacion;
        private System.Windows.Forms.TrackBar trkMuestra;
        private System.Windows.Forms.Label lblPasoAnimacion;
        private System.Windows.Forms.DataGridView dgvResultados;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIndice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTiempo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFuerza;
        private System.Windows.Forms.DataGridViewTextBoxColumn colY1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colY2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colY3;
        private System.Windows.Forms.Timer tmrAnimacion;
    }
}
