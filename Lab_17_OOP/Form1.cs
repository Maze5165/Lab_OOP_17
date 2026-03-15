using System;
using System.Windows.Forms;

namespace Lab_17_OOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnCalcFuzzy.Click += BtnCalcFuzzy_Click;
            btnCalcFrac.Click += BtnCalcFrac_Click;
        }

        private void BtnCalcFuzzy_Click(object sender, EventArgs e)
        {
            try
            {
                double v1 = Convert.ToDouble(txtF1Val.Text);
                double e1 = Convert.ToDouble(txtF1Err.Text);
                Fazzynumber f1 = new Fazzynumber(v1, e1);

                double v2 = Convert.ToDouble(txtF2Val.Text);
                double e2 = Convert.ToDouble(txtF2Err.Text);
                Fazzynumber f2 = new Fazzynumber(v2, e2);

                string result = $"Число 1: {f1}\n" +
                                $"Число 2: {f2}\n\n" +
                                $"Додавання: {f1.Add(f2)}\n" +
                                $"Віднімання: {f1.Subtract(f2)}\n" +
                                $"Множення: {f1.Multiply(f2)}\n" +
                                $"Ділення: {f1.Divide(f2)}";

                lblResultFuzzy.Text = result;
            }
            catch (FormatException)
            {
                MessageBox.Show("Помилка: Ви ввели недопустимий символ у поля нечітких чисел!", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Помилка: Ділення на нуль неможливе!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCalcFrac_Click(object sender, EventArgs e)
        {
            try
            {
                int i1 = Convert.ToInt32(txtFr1Int.Text);
                uint fr1_part = Convert.ToUInt32(txtFr1Frac.Text);
                Fraction fr1 = new Fraction(i1, fr1_part);

                int i2 = Convert.ToInt32(txtFr2Int.Text);
                uint fr2_part = Convert.ToUInt32(txtFr2Frac.Text);
                Fraction fr2 = new Fraction(i2, fr2_part);

                string result = $"Дріб 1: {fr1}\n" +
                                $"Дріб 2: {fr2}\n\n" +
                                $"Додавання: {fr1.Add(fr2)}\n" +
                                $"Віднімання: {fr1.Subtract(fr2)}\n" +
                                $"Множення: {fr1.Multiply(fr2)}\n" +
                                $"Ділення: {fr1.Divide(fr2)}";

                lblResultFrac.Text = result;
            }
            catch (FormatException)
            {
                MessageBox.Show("Помилка: Ви ввели недопустимий символ у поля дробів!", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Помилка: Ділення на нуль неможливе!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblResultFuzzy_Click(object sender, EventArgs e)
        {

        }
    }


    public abstract class Pair
    {
        public abstract Pair Add(Pair other);
        public abstract Pair Subtract(Pair other);
        public abstract Pair Multiply(Pair other);
        public abstract Pair Divide(Pair other);
    }

    public class Fazzynumber : Pair
    {
        public double Value { get; set; }
        public double Error { get; set; }

        public Fazzynumber(double value, double error)
        {
            Value = value;
            Error = error;
        }

        public override Pair Add(Pair other)
        {
            if (other is Fazzynumber f)
                return new Fazzynumber(Value + f.Value, Error + f.Error);
            throw new ArgumentException();
        }

        public override Pair Subtract(Pair other)
        {
            if (other is Fazzynumber f)
                return new Fazzynumber(Value - f.Value, Error + f.Error);
            throw new ArgumentException();
        }

        public override Pair Multiply(Pair other)
        {
            if (other is Fazzynumber f)
                return new Fazzynumber(Value * f.Value, Math.Abs(Value * f.Error) + Math.Abs(f.Value * Error));
            throw new ArgumentException();
        }

        public override Pair Divide(Pair other)
        {
            if (other is Fazzynumber f)
                return new Fazzynumber(Value / f.Value, Math.Abs(Value * f.Error) + Math.Abs(f.Value * Error));
            throw new ArgumentException();
        }

        public override string ToString() => $"{Value} ± {Math.Round(Error, 4)}";
    }

    public class Fraction : Pair
    {
        public int IntegerPart { get; set; }
        public uint FractionalPart { get; set; }

        public Fraction(int integerPart, uint fractionalPart)
        {
            IntegerPart = integerPart;
            FractionalPart = fractionalPart;
        }

        private decimal ToDecimal()
        {
            string s = $"{Math.Abs(IntegerPart)}.{FractionalPart}";
            decimal val = decimal.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
            return IntegerPart < 0 ? -val : val;
        }

        private static Fraction FromDecimal(decimal val)
        {
            int iPart = (int)Math.Truncate(val);
            decimal fPart = Math.Abs(val - iPart);

            string fStr = fPart.ToString(System.Globalization.CultureInfo.InvariantCulture);

            if (fStr.Contains("."))
            {
                fStr = fStr.Split('.')[1];
                if (fStr.Length > 9)
                {
                    fStr = fStr.Substring(0, 9);
                }
                uint fracPart = uint.Parse(fStr);
                return new Fraction(iPart, fracPart);
            }

            return new Fraction(iPart, 0);
        }

        public override Pair Add(Pair other)
        {
            if (other is Fraction f)
                return FromDecimal(ToDecimal() + f.ToDecimal());
            throw new ArgumentException();
        }

        public override Pair Subtract(Pair other)
        {
            if (other is Fraction f)
                return FromDecimal(ToDecimal() - f.ToDecimal());
            throw new ArgumentException();
        }

        public override Pair Multiply(Pair other)
        {
            if (other is Fraction f)
                return FromDecimal(ToDecimal() * f.ToDecimal());
            throw new ArgumentException();
        }

        public override Pair Divide(Pair other)
        {
            if (other is Fraction f)
                return FromDecimal(ToDecimal() / f.ToDecimal());
            throw new ArgumentException();
        }

        public override string ToString() => $"{IntegerPart}.{FractionalPart}";
    }
}