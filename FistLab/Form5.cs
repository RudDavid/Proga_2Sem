using DocumentFormat.OpenXml.Drawing.Charts;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace FistLab {
  public partial class Form5 : Form {
    private class StepSnapshot {
      public int Number { get; set; }
      public double A { get; set; }
      public double B { get; set; }
      public double Mid { get; set; }
      public double FMid { get; set; }
      public double FA { get; set; }
      public double FB { get; set; }
    }

    private readonly List<StepSnapshot> _snapshots = new List<StepSnapshot>();
    private int _activeStep = -1;
    private bool _suppressListEvent = false;

    public Form5() {
      InitializeComponent();
    }

    private void BtnRun_Click(object sender, EventArgs e) {
      try {
        if (!ParseReal(tbLeft.Text, out double a))
          throw new Exception("Левая граница 'a' должна быть числом.");
        if (!ParseReal(tbRight.Text, out double b))
          throw new Exception("Правая граница 'b' должна быть числом.");
        if (!ParseReal(tbTol.Text, out double eps) || eps <= 0)
          throw new Exception("Точность 'e' должна быть положительным числом.");
        if (a >= b)
          throw new Exception("Должно выполняться условие a < b.");
        if (string.IsNullOrWhiteSpace(tbExpr.Text))
          throw new Exception("Введите формулу функции f(x).");

        string expr = tbExpr.Text;
        double Eval(double x) {
          double y = ExprParser.Compute(expr, x);
          if (double.IsNaN(y) || double.IsInfinity(y))
            throw new Exception($"Функция не определена в точке x = {x:F4}.");
          return y;
        }

        _snapshots.Clear();
        double phi = (1.0 + Math.Sqrt(5.0)) / 2.0;

        double left = a;
        double right = b;
        double x1 = right - (right - left) / phi;
        double x2 = left + (right - left) / phi;
        double y1 = Eval(x1);
        double y2 = Eval(x2);

        int step = 0;
        AddSnapshot(step, left, right, Eval);

        while (Math.Abs(right - left) > eps && step < 1000) {
          step++;
          if (y1 < y2) {
            right = x2;
            x2 = x1;
            y2 = y1;
            x1 = right - (right - left) / phi;
            y1 = Eval(x1);
          } else {
            left = x1;
            x1 = x2;
            y1 = y2;
            x2 = left + (right - left) / phi;
            y2 = Eval(x2);
          }
          AddSnapshot(step, left, right, Eval);
        }

        RenderCurve(expr, a, b);
        PopulateLog();
        SelectStep(_snapshots.Count - 1);
      } catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private void AddSnapshot(int num, double a, double b, Func<double, double> eval) {
      double mid = (a + b) / 2.0;
      _snapshots.Add(new StepSnapshot {
        Number = num,
        A = a,
        B = b,
        Mid = mid,
        FMid = eval(mid),
        FA = eval(a),
        FB = eval(b)
      });
    }

    private void RenderCurve(string expr, double a, double b) {
      Series curve = graphView.Series["Curve"];
      curve.Points.Clear();

      double pad = (b - a) * 0.12;
      double minX = a - pad;
      double maxX = b + pad;

      ChartArea area = graphView.ChartAreas["PlotArea"];
      area.AxisX.Minimum = Math.Round(minX, 3);
      area.AxisX.Maximum = Math.Round(maxX, 3);

      int count = 500;
      double dx = (maxX - minX) / count;
      for (int i = 0; i <= count; i++) {
        double x = minX + i * dx;
        try {
          double y = ExprParser.Compute(expr, x);
          if (!double.IsNaN(y) && !double.IsInfinity(y) && Math.Abs(y) < 1e5) {
            curve.Points.AddXY(x, y);
          }
        } catch { }
      }

      area.RecalculateAxesScale();
    }

    private void PopulateLog() {
      _suppressListEvent = true;
      lvLog.Items.Clear();
      foreach (var s in _snapshots) {
        ListViewItem item = new ListViewItem(s.Number.ToString());
        item.SubItems.Add(s.A.ToString("F5"));
        item.SubItems.Add(s.B.ToString("F5"));
        item.SubItems.Add(s.Mid.ToString("F5"));
        lvLog.Items.Add(item);
      }
      _suppressListEvent = false;
    }

    private void SelectStep(int idx) {
      if (idx < 0 || idx >= _snapshots.Count) return;

      _activeStep = idx;
      StepSnapshot s = _snapshots[idx];

      Series bounds = graphView.Series["IntervalBounds"];
      Series minPt = graphView.Series["MinMarker"];
      bounds.Points.Clear();
      minPt.Points.Clear();

      bounds.Points.AddXY(s.A, s.FA);
      bounds.Points.AddXY(s.B, s.FB);
      minPt.Points.AddXY(s.Mid, s.FMid);

      string done = idx == _snapshots.Count - 1 ? " (готово)" : "";
      lblOutput.Text =
        $"Минимум: x = {s.Mid:F6}\r\n" +
        $"f(x) = {s.FMid:F6}\r\n" +
        $"Отрезок: [{s.A:F4}; {s.B:F4}]\r\n" +
        $"Шаг {s.Number} из {_snapshots.Count - 1}{done}";

      _suppressListEvent = true;
      if (idx < lvLog.Items.Count) {
        lvLog.Items[idx].Selected = true;
        lvLog.Items[idx].EnsureVisible();
      }
      _suppressListEvent = false;

      btnBack.Enabled = _activeStep > 0;
      btnForward.Enabled = _activeStep < _snapshots.Count - 1;
    }

    private void BtnBack_Click(object sender, EventArgs e) {
      if (_activeStep > 0) SelectStep(_activeStep - 1);
    }

    private void BtnForward_Click(object sender, EventArgs e) {
      if (_activeStep < _snapshots.Count - 1) SelectStep(_activeStep + 1);
    }

    private void LvLog_SelectedIndexChanged(object sender, EventArgs e) {
      if (_suppressListEvent || lvLog.SelectedIndices.Count == 0) return;
      SelectStep(lvLog.SelectedIndices[0]);
    }

    private void BtnReset_Click(object sender, EventArgs e) {
      tbExpr.Clear();
      tbLeft.Clear();
      tbRight.Clear();
      tbTol.Clear();
      _snapshots.Clear();
      _activeStep = -1;
      lvLog.Items.Clear();
      graphView.Series["Curve"].Points.Clear();
      graphView.Series["IntervalBounds"].Points.Clear();
      graphView.Series["MinMarker"].Points.Clear();
      lblOutput.Text = "Минимум: —\r\nf(x) = —\r\nОтрезок: —";
      btnBack.Enabled = false;
      btnForward.Enabled = false;
    }

    private void BtnClose_Click(object sender, EventArgs e) {
      Close();
    }

    private static bool ParseReal(string input, out double result) {
      result = 0;
      if (string.IsNullOrWhiteSpace(input)) return false;
      string norm = input.Trim().Replace(',', '.');
      if (!double.TryParse(norm, NumberStyles.Float, CultureInfo.InvariantCulture, out result)) return false;
      return !double.IsNaN(result) && !double.IsInfinity(result);
    }
  }

  internal class ExprParser {
    private readonly string _src;
    private readonly double _x;
    private int _pos;

    private ExprParser(string src, double x) {
      _src = src.Replace(" ", "").ToLowerInvariant();
      _x = x;
      _pos = 0;
    }

    public static double Compute(string expression, double x) {
      ExprParser parser = new ExprParser(expression, x);
      double val = parser.ParseAddSub();
      if (parser._pos < parser._src.Length)
        throw new Exception($"Неожиданный символ '{parser._src[parser._pos]}' в формуле.");
      return val;
    }

    private double ParseAddSub() {
      double left = ParseMulDiv();
      while (_pos < _src.Length && (_src[_pos] == '+' || _src[_pos] == '-')) {
        char op = _src[_pos++];
        double right = ParseMulDiv();
        left = op == '+' ? left + right : left - right;
      }
      return left;
    }

    private double ParseMulDiv() {
      double left = ParseUnary();
      while (_pos < _src.Length && (_src[_pos] == '*' || _src[_pos] == '/')) {
        char op = _src[_pos++];
        double right = ParseUnary();
        left = op == '*' ? left * right : left / right;
      }
      return left;
    }

    private double ParseUnary() {
      if (_pos < _src.Length && _src[_pos] == '+') {
        _pos++;
        return ParseUnary();
      }
      if (_pos < _src.Length && _src[_pos] == '-') {
        _pos++;
        return -ParseUnary();
      }
      return ParsePower();
    }

    private double ParsePower() {
      double baseVal = ParsePrimary();
      if (_pos < _src.Length && _src[_pos] == '^') {
        _pos++;
        double expVal = ParseUnary();
        return Math.Pow(baseVal, expVal);
      }
      return baseVal;
    }

    private double ParsePrimary() {
      if (_pos >= _src.Length) throw new Exception("Неожиданный конец формулы.");

      if (_src[_pos] == '(') {
        _pos++;
        double inner = ParseAddSub();
        if (_pos >= _src.Length || _src[_pos] != ')')
          throw new Exception("Пропущена закрывающая скобка ')'.");
        _pos++;
        return inner;
      }

      if (char.IsDigit(_src[_pos]) || _src[_pos] == '.' || _src[_pos] == ',') {
        int start = _pos;
        while (_pos < _src.Length && (char.IsDigit(_src[_pos]) || _src[_pos] == '.' || _src[_pos] == ',')) _pos++;
        string numStr = _src.Substring(start, _pos - start).Replace(',', '.');
        if (!double.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double num))
          throw new Exception($"Некорректное число '{numStr}'.");
        return num;
      }

      if (char.IsLetter(_src[_pos])) {
        int start = _pos;
        while (_pos < _src.Length && char.IsLetter(_src[_pos])) _pos++;
        string name = _src.Substring(start, _pos - start);

        if (name == "x") return _x;
        if (name == "pi") return Math.PI;
        if (name == "e") return Math.E;

        if (_pos < _src.Length && _src[_pos] == '(') {
          _pos++;
          double arg = ParseAddSub();
          if (_pos >= _src.Length || _src[_pos] != ')')
            throw new Exception($"Пропущена ')' после функции {name}.");
          _pos++;
          return EvalFunc(name, arg);
        }

        throw new Exception($"Неизвестный идентификатор '{name}'.");
      }

      throw new Exception($"Недопустимый символ '{_src[_pos]}'.");
    }

    private static double EvalFunc(string name, double v) {
      switch (name) {
        case "sin": return Math.Sin(v);
        case "cos": return Math.Cos(v);
        case "tan":
        case "tg": return Math.Tan(v);
        case "ctg": return 1.0 / Math.Tan(v);
        case "asin": return Math.Asin(v);
        case "acos": return Math.Acos(v);
        case "atan": return Math.Atan(v);
        case "exp": return Math.Exp(v);
        case "ln": return Math.Log(v);
        case "log": return Math.Log10(v);
        case "sqrt": return Math.Sqrt(v);
        case "abs": return Math.Abs(v);
        default: throw new Exception($"Неизвестная функция '{name}'.");
      }
    }
  }
}

