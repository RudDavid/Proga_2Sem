using NCalc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace FistLab {
  public class MathSolver {
    // Словарь синонимов для функций. 
    // Ключ - то, что вводит пользователь. Значение - то, что понимает NCalc.
    private readonly Dictionary<string, string> _functionSynonyms = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
      { "pow", "Pow" },
      { "ln", "Log" },      // Натуральный логарифм в NCalc - это Log
      { "log", "Log10" },   // Десятичный логарифм (если нужно)
      { "sqrt", "Sqrt" },
      { "abs", "Abs" },
      { "sin", "Sin" },
      { "cos", "Cos" },
      { "tan", "Tan" },
      { "tg", "Tan" },
      { "exp", "Exp" }
    };

    private string NormalizeFormula(string formula) {
      if (string.IsNullOrWhiteSpace(formula)) return formula;

      // 1. Замена слов по словарю
      foreach (var pair in _functionSynonyms) {
        // \b означает "граница слова", чтобы не заменить "log" внутри слова "catalog"
        // IgnoreCase позволяет писать "Pow", "POW", "pow"
        formula = Regex.Replace(formula, $@"\b{pair.Key}\b", pair.Value, RegexOptions.IgnoreCase);
      }

      // 2. Замена оператора ^
      // В NCalc ^ - это XOR, поэтому мы превращаем a^b в Pow(a, b)
      // Простая регулярка для (a)^(b) или a^b. 
      // Если выражение сложное (x+1)^2, регулярка чуть усложняется:
      string pattern = @"([a-zA-Z0-9_\(\)\.]+)\^([a-zA-Z0-9_\(\)\.]+)";
      while (Regex.IsMatch(formula, pattern)) {
        formula = Regex.Replace(formula, pattern, "Pow($1, $2)");
      }

      // 3. Замена x на [x] (для NCalc)
      formula = Regex.Replace(formula, @"(?<![a-zA-Z_])x(?![a-zA-Z_])", "[x]", RegexOptions.IgnoreCase);

      return formula;
    }

    /// <summary>
    /// Вычисляет значение функции f(x) для заданного x через NCalc
    /// </summary>
    public double CalculateFunction(string expression, double x) {
      try {
        // NCalc использует квадратные скобки для параметров: [x]
        // Заменяем одиночный 'x' (не входящий в состав слов типа "exp") на "[x]"
        string normalized = NormalizeFormula(expression);

        // Создаем выражение (InvariantCulture — точка как разделитель)
        var expr = new Expression(normalized, CultureInfo.InvariantCulture);
        expr.Parameters["x"] = x;

        // Проверка на синтаксические ошибки
        if (expr.HasErrors()) {
          throw new Exception(expr.Error.Message);
        }

        object result = expr.Evaluate();

        // Приводим результат к double (NCalc может вернуть int, long и т.д.)
        return Convert.ToDouble(result, CultureInfo.InvariantCulture);
      } catch (Exception ex) {
        throw new Exception($"Ошибка в формуле: {ex.Message}");
      }
    }

    /// <summary>
    /// Метод половинного деления (дихотомия)
    /// </summary>
    public (double Root, double RootValue, int Iterations) FindRoot(
        string funcStr, double a, double b, double eps) {
      // Проверка условия смены знака
      double fa = CalculateFunction(funcStr, a);
      double fb = CalculateFunction(funcStr, b);

      if (fa * fb > 0) {
        throw new Exception(
            $"На концах интервала функция имеет одинаковые знаки.\n" +
            $"f({a}) = {fa:F5}\n" +
            $"f({b}) = {fb:F5}\n" +
            $"Метод дихотомии не гарантирует нахождение корня.");
      }

      double c = 0;
      int iterations = 0;
      const int maxIter = 10000;

      while ((b - a) / 2 > eps && iterations < maxIter) {
        iterations++;
        c = (a + b) / 2;
        double fc = CalculateFunction(funcStr, c);

        if (Math.Abs(fc) < eps) break;

        if (fa * fc < 0) {
          b = c;
          fb = fc;
        } else {
          a = c;
          fa = fc;
        }
      }

      double root = (a + b) / 2;
      double rootValue = CalculateFunction(funcStr, root);

      return (root, rootValue, iterations);
    }
  }
}