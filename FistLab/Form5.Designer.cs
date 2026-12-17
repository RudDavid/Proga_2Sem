namespace FistLab {
  partial class Form5 {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    private void InitializeComponent() {
      System.Windows.Forms.DataVisualization.Charting.ChartArea area = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
      System.Windows.Forms.DataVisualization.Charting.Legend legend = new System.Windows.Forms.DataVisualization.Charting.Legend();
      System.Windows.Forms.DataVisualization.Charting.Series sCurve = new System.Windows.Forms.DataVisualization.Charting.Series();
      System.Windows.Forms.DataVisualization.Charting.Series sBounds = new System.Windows.Forms.DataVisualization.Charting.Series();
      System.Windows.Forms.DataVisualization.Charting.Series sMin = new System.Windows.Forms.DataVisualization.Charting.Series();
      this.topMenu = new System.Windows.Forms.MenuStrip();
      this.btnRun = new System.Windows.Forms.ToolStripMenuItem();
      this.btnBack = new System.Windows.Forms.ToolStripMenuItem();
      this.btnForward = new System.Windows.Forms.ToolStripMenuItem();
      this.btnReset = new System.Windows.Forms.ToolStripMenuItem();
      this.btnClose = new System.Windows.Forms.ToolStripMenuItem();
      this.mainSplit = new System.Windows.Forms.SplitContainer();
      this.graphView = new System.Windows.Forms.DataVisualization.Charting.Chart();
      this.pnlParams = new System.Windows.Forms.Panel();
      this.tbTol = new System.Windows.Forms.TextBox();
      this.lblTol = new System.Windows.Forms.Label();
      this.tbRight = new System.Windows.Forms.TextBox();
      this.lblRight = new System.Windows.Forms.Label();
      this.tbLeft = new System.Windows.Forms.TextBox();
      this.lblLeft = new System.Windows.Forms.Label();
      this.tbExpr = new System.Windows.Forms.TextBox();
      this.lblExpr = new System.Windows.Forms.Label();
      this.lvLog = new System.Windows.Forms.ListView();
      this.chIter = new System.Windows.Forms.ColumnHeader();
      this.chA = new System.Windows.Forms.ColumnHeader();
      this.chB = new System.Windows.Forms.ColumnHeader();
      this.chMid = new System.Windows.Forms.ColumnHeader();
      this.lblOutput = new System.Windows.Forms.Label();
      this.topMenu.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).BeginInit();
      this.mainSplit.Panel1.SuspendLayout();
      this.mainSplit.Panel2.SuspendLayout();
      this.mainSplit.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.graphView)).BeginInit();
      this.pnlParams.SuspendLayout();
      this.SuspendLayout();

      this.topMenu.BackColor = System.Drawing.Color.WhiteSmoke;
      this.topMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnRun,
            this.btnBack,
            this.btnForward,
            this.btnReset,
            this.btnClose});
      this.topMenu.Location = new System.Drawing.Point(0, 0);
      this.topMenu.Name = "topMenu";
      this.topMenu.Size = new System.Drawing.Size(1040, 24);
      this.topMenu.TabIndex = 0;

      this.btnRun.Name = "btnRun";
      this.btnRun.Size = new System.Drawing.Size(80, 20);
      this.btnRun.Text = "Вычислить";
      this.btnRun.Click += new System.EventHandler(this.BtnRun_Click);

      this.btnBack.Enabled = false;
      this.btnBack.Name = "btnBack";
      this.btnBack.Size = new System.Drawing.Size(112, 20);
      this.btnBack.Text = "Предыдущий шаг";
      this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

      this.btnForward.Enabled = false;
      this.btnForward.Name = "btnForward";
      this.btnForward.Size = new System.Drawing.Size(108, 20);
      this.btnForward.Text = "Следующий шаг";
      this.btnForward.Click += new System.EventHandler(this.BtnForward_Click);

      this.btnReset.Name = "btnReset";
      this.btnReset.Size = new System.Drawing.Size(52, 20);
      this.btnReset.Text = "Сброс";
      this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);

      this.btnClose.Name = "btnClose";
      this.btnClose.Size = new System.Drawing.Size(64, 20);
      this.btnClose.Text = "Закрыть";
      this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);

      this.mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
      this.mainSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
      this.mainSplit.Location = new System.Drawing.Point(0, 24);
      this.mainSplit.Name = "mainSplit";
      this.mainSplit.Panel1.Controls.Add(this.graphView);
      this.mainSplit.Panel2.BackColor = System.Drawing.Color.FromArgb(250, 250, 252);
      this.mainSplit.Panel2.Controls.Add(this.lvLog);
      this.mainSplit.Panel2.Controls.Add(this.lblOutput);
      this.mainSplit.Panel2.Controls.Add(this.pnlParams);
      this.mainSplit.Panel2.Padding = new System.Windows.Forms.Padding(8);
      this.mainSplit.Size = new System.Drawing.Size(1040, 616);
      this.mainSplit.SplitterDistance = 700;
      this.mainSplit.TabIndex = 1;

      area.AxisX.Crossing = 0D;
      area.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
      area.AxisY.Crossing = 0D;
      area.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
      area.Name = "PlotArea";
      this.graphView.ChartAreas.Add(area);
      this.graphView.Dock = System.Windows.Forms.DockStyle.Fill;
      legend.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
      legend.Name = "PlotLegend";
      this.graphView.Legends.Add(legend);
      this.graphView.Location = new System.Drawing.Point(0, 0);
      this.graphView.Name = "graphView";

      sCurve.BorderWidth = 3;
      sCurve.ChartArea = "PlotArea";
      sCurve.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
      sCurve.Color = System.Drawing.Color.Indigo;
      sCurve.Legend = "PlotLegend";
      sCurve.LegendText = "f(x)";
      sCurve.Name = "Curve";

      sBounds.ChartArea = "PlotArea";
      sBounds.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
      sBounds.Color = System.Drawing.Color.SeaGreen;
      sBounds.Legend = "PlotLegend";
      sBounds.LegendText = "Границы [a, b]";
      sBounds.MarkerSize = 10;
      sBounds.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Square;
      sBounds.Name = "IntervalBounds";

      sMin.ChartArea = "PlotArea";
      sMin.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
      sMin.Color = System.Drawing.Color.Magenta;
      sMin.Legend = "PlotLegend";
      sMin.LegendText = "Точка минимума";
      sMin.MarkerSize = 12;
      sMin.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
      sMin.Name = "MinMarker";

      this.graphView.Series.Add(sCurve);
      this.graphView.Series.Add(sBounds);
      this.graphView.Series.Add(sMin);
      this.graphView.Size = new System.Drawing.Size(700, 616);
      this.graphView.TabIndex = 0;

      this.pnlParams.Controls.Add(this.tbTol);
      this.pnlParams.Controls.Add(this.lblTol);
      this.pnlParams.Controls.Add(this.tbRight);
      this.pnlParams.Controls.Add(this.lblRight);
      this.pnlParams.Controls.Add(this.tbLeft);
      this.pnlParams.Controls.Add(this.lblLeft);
      this.pnlParams.Controls.Add(this.tbExpr);
      this.pnlParams.Controls.Add(this.lblExpr);
      this.pnlParams.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlParams.Location = new System.Drawing.Point(8, 8);
      this.pnlParams.Name = "pnlParams";
      this.pnlParams.Size = new System.Drawing.Size(320, 140);
      this.pnlParams.TabIndex = 0;

      this.lblExpr.AutoSize = true;
      this.lblExpr.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblExpr.Location = new System.Drawing.Point(4, 6);
      this.lblExpr.Name = "lblExpr";
      this.lblExpr.Size = new System.Drawing.Size(80, 17);
      this.lblExpr.Text = "Формула f(x):";

      this.tbExpr.Font = new System.Drawing.Font("Consolas", 10F);
      this.tbExpr.Location = new System.Drawing.Point(4, 26);
      this.tbExpr.Name = "tbExpr";
      this.tbExpr.Size = new System.Drawing.Size(310, 23);
      this.tbExpr.Text = "x^2 - 6*x + 10";

      this.lblLeft.AutoSize = true;
      this.lblLeft.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblLeft.Location = new System.Drawing.Point(4, 62);
      this.lblLeft.Name = "lblLeft";
      this.lblLeft.Size = new System.Drawing.Size(76, 17);
      this.lblLeft.Text = "Левая гр. a:";

      this.tbLeft.Location = new System.Drawing.Point(88, 60);
      this.tbLeft.Name = "tbLeft";
      this.tbLeft.Size = new System.Drawing.Size(65, 20);
      this.tbLeft.Text = "0";

      this.lblRight.AutoSize = true;
      this.lblRight.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblRight.Location = new System.Drawing.Point(164, 62);
      this.lblRight.Name = "lblRight";
      this.lblRight.Size = new System.Drawing.Size(81, 17);
      this.lblRight.Text = "Правая гр. b:";

      this.tbRight.Location = new System.Drawing.Point(249, 60);
      this.tbRight.Name = "tbRight";
      this.tbRight.Size = new System.Drawing.Size(65, 20);
      this.tbRight.Text = "8";

      this.lblTol.AutoSize = true;
      this.lblTol.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblTol.Location = new System.Drawing.Point(4, 98);
      this.lblTol.Name = "lblTol";
      this.lblTol.Size = new System.Drawing.Size(78, 17);
      this.lblTol.Text = "Точность e:";

      this.tbTol.Location = new System.Drawing.Point(88, 96);
      this.tbTol.Name = "tbTol";
      this.tbTol.Size = new System.Drawing.Size(226, 20);
      this.tbTol.Text = "0,001";

      this.lblOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.lblOutput.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.lblOutput.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Bold);
      this.lblOutput.ForeColor = System.Drawing.Color.Indigo;
      this.lblOutput.Location = new System.Drawing.Point(8, 513);
      this.lblOutput.Name = "lblOutput";
      this.lblOutput.Padding = new System.Windows.Forms.Padding(6);
      this.lblOutput.Size = new System.Drawing.Size(320, 95);
      this.lblOutput.Text = "Минимум: —\r\nf(x) = —\r\nОтрезок: —";

      this.lvLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chIter,
            this.chA,
            this.chB,
            this.chMid});
      this.lvLog.Dock = System.Windows.Forms.DockStyle.Fill;
      this.lvLog.FullRowSelect = true;
      this.lvLog.GridLines = true;
      this.lvLog.HideSelection = false;
      this.lvLog.Location = new System.Drawing.Point(8, 148);
      this.lvLog.MultiSelect = false;
      this.lvLog.Name = "lvLog";
      this.lvLog.Size = new System.Drawing.Size(320, 365);
      this.lvLog.TabIndex = 1;
      this.lvLog.UseCompatibleStateImageBehavior = false;
      this.lvLog.View = System.Windows.Forms.View.Details;
      this.lvLog.SelectedIndexChanged += new System.EventHandler(this.LvLog_SelectedIndexChanged);

      this.chIter.Text = "Шаг";
      this.chIter.Width = 42;
      this.chA.Text = "a";
      this.chA.Width = 85;
      this.chB.Text = "b";
      this.chB.Width = 85;
      this.chMid.Text = "x_min";
      this.chMid.Width = 90;

      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(1040, 640);
      this.Controls.Add(this.mainSplit);
      this.Controls.Add(this.topMenu);
      this.MainMenuStrip = this.topMenu;
      this.MinimumSize = new System.Drawing.Size(820, 520);
      this.Name = "Form1";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Метод золотого сечения — Поиск минимума";
      this.topMenu.ResumeLayout(false);
      this.topMenu.PerformLayout();
      this.mainSplit.Panel1.ResumeLayout(false);
      this.mainSplit.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).EndInit();
      this.mainSplit.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.graphView)).EndInit();
      this.pnlParams.ResumeLayout(false);
      this.pnlParams.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip topMenu;
    private System.Windows.Forms.ToolStripMenuItem btnRun;
    private System.Windows.Forms.ToolStripMenuItem btnBack;
    private System.Windows.Forms.ToolStripMenuItem btnForward;
    private System.Windows.Forms.ToolStripMenuItem btnReset;
    private System.Windows.Forms.ToolStripMenuItem btnClose;
    private System.Windows.Forms.SplitContainer mainSplit;
    private System.Windows.Forms.DataVisualization.Charting.Chart graphView;
    private System.Windows.Forms.Panel pnlParams;
    private System.Windows.Forms.Label lblExpr;
    private System.Windows.Forms.TextBox tbExpr;
    private System.Windows.Forms.Label lblLeft;
    private System.Windows.Forms.TextBox tbLeft;
    private System.Windows.Forms.Label lblRight;
    private System.Windows.Forms.TextBox tbRight;
    private System.Windows.Forms.Label lblTol;
    private System.Windows.Forms.TextBox tbTol;
    private System.Windows.Forms.ListView lvLog;
    private System.Windows.Forms.ColumnHeader chIter;
    private System.Windows.Forms.ColumnHeader chA;
    private System.Windows.Forms.ColumnHeader chB;
    private System.Windows.Forms.ColumnHeader chMid;
    private System.Windows.Forms.Label lblOutput;
  }
}

