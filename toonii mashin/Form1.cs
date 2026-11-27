using System.Globalization;

namespace toonii_mashin
{
    public partial class Form1 : Form
    {
        // Үйлдлийн тэмдэгтүүд (дэлгэцэнд харагдах хэлбэр)
        const char MUL = '\u00d7';   // ×
        const char DIV = '\u00f7';   // ÷
        const char SUB = '\u2212';   // −

        bool newEntry = false;       // "=" дарсны дараа хариу гарсан эсэх
        string src = "";             // бодох илэрхийлэл
        int pos = 0;                 // бодохдоо одоо хаана явж буй байрлал

        public Form1()
        {
            InitializeComponent();

            Button[] digits = { btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
            foreach (Button b in digits)
            {
                b.Click += Digit_Click;
            }

            btnDot.Click += Dot_Click;

            btnAdd.Click += Operator_Click;
            btnSub.Click += Operator_Click;
            btnMul.Click += Operator_Click;
            btnDiv.Click += Operator_Click;

            btnEq.Click += Equals_Click;
            btnClear.Click += Clear_Click;
            btnBack.Click += Back_Click;
        }

        // ---------- Туслах функцууд ----------

        // Дэлгэц дээрх илэрхийлэл
        string Expr
        {
            get { return txtDisplay.Text; }
            set
            {
                txtDisplay.Text = value;
                txtDisplay.SelectionStart = value.Length;
            }
        }

        bool IsOp(char c)
        {
            return c == '+' || c == SUB || c == MUL || c == DIV;
        }

        bool IsDigit(char c)
        {
            return "0123456789".IndexOf(c) != -1;
        }

        char Last(string s)
        {
            return s[s.Length - 1];
        }

        // Илэрхийллийн төгсгөлд байгаа тоо (жишээ нь "5+12.5" -> "12.5")
        string LastNumber(string s)
        {
            int i = s.Length;
            while (i != 0 ? (IsDigit(s[i - 1]) || s[i - 1] == '.') : false)
            {
                i--;
            }
            return s.Substring(i);
        }

        // "=" дарсны дараа шинэ тоо эхлэх
        void StartFresh()
        {
            if (newEntry)
            {
                Expr = "0";
                lblExpr.Text = "";
                newEntry = false;
            }
        }

        // "=" дарсны дараа гарсан хариуг үргэлжлүүлэн ашиглах
        void KeepResult()
        {
            if (newEntry)
            {
                lblExpr.Text = "";
                newEntry = false;
            }
        }

        // ---------- Тоо, цэг ----------
        private void Digit_Click(object sender, EventArgs e)
        {
            StartFresh();
            char d = ((Button)sender).Text[0];
            string s = Expr;
            string num = LastNumber(s);

            if (num == "0")
            {
                Expr = s.Substring(0, s.Length - 1) + d;         // 05 болохгүй
            }
            else if (num.Length != 16)
            {
                Expr = s + d;
            }
        }

        private void Dot_Click(object sender, EventArgs e)
        {
            StartFresh();
            string s = Expr;
            string num = LastNumber(s);

            if (num.Contains(".")) return;                       // нэг тоонд нэг цэг

            if (num == "") Expr = s + "0.";
            else Expr = s + ".";
        }

        // ---------- Нэмэх, хасах, үржих, хуваах ----------
        private void Operator_Click(object sender, EventArgs e)
        {
            KeepResult();
            char o = ((Button)sender).Text[0];
            string s = Expr;
            char last = Last(s);

            if (s == "0")
            {
                if (o == SUB) Expr = SUB.ToString();             // сөрөг тоо эхлүүлнэ
                else Expr = "0" + o;
                return;
            }

            if (IsOp(last))
            {
                if (o == SUB ? (last == MUL || last == DIV) : false)
                {
                    Expr = s + SUB;                              // 5x-3
                    return;
                }

                // өмнөх үйлдлийг шинээр солино
                while (s.Length != 0 ? IsOp(Last(s)) : false)
                {
                    s = s.Substring(0, s.Length - 1);
                }
                if (s.Length == 0)
                {
                    if (o == SUB) Expr = SUB.ToString();
                    return;
                }
                Expr = s + o;
                return;
            }

            if (last == '.') s = s + "0";
            Expr = s + o;
        }

        // ---------- = ----------
        private void Equals_Click(object sender, EventArgs e)
        {
            if (newEntry) return;

            string s = Expr;

            // Төгсгөлд үлдсэн үйлдэл, цэгийг цэвэрлэнэ
            while (s.Length != 0 ? (IsOp(Last(s)) || Last(s) == '.') : false)
            {
                s = s.Substring(0, s.Length - 1);
            }
            if (s.Length == 0)
            {
                Expr = "0";
                return;
            }

            try
            {
                double result = Evaluate(s);
                lblExpr.Text = s + " =";
                Expr = Show(result);
                newEntry = true;
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("0-д хувааж болохгүй.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Илэрхийлэл буруу байна.", "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        string Show(double value)
        {
            if (value == 0) return "0";                          // -0 гэж харуулахгүй
            if (Math.Abs(value) >= 1e15) return value.ToString("E6", CultureInfo.InvariantCulture);
            return value.ToString("0.##########", CultureInfo.InvariantCulture);
        }

        // ---------- Устгах ----------
        private void Clear_Click(object sender, EventArgs e)
        {
            Expr = "0";
            lblExpr.Text = "";
            newEntry = false;
        }

        // Сүүлийн тэмдэгтийг (тоо эсвэл үйлдэл) устгана
        private void Back_Click(object sender, EventArgs e)
        {
            KeepResult();
            string s = Expr;

            if (s.Length == 1) Expr = "0";
            else Expr = s.Substring(0, s.Length - 1);
        }

        // ---------- Илэрхийлэл бодох (үржих, хуваах нь нэмэх, хасахаас түрүүлнэ) ----------
        double Evaluate(string text)
        {
            src = text.Replace(MUL.ToString(), "*").Replace(DIV.ToString(), "/").Replace(SUB.ToString(), "-");
            pos = 0;

            double v = ParseExpr();
            if (pos != src.Length) throw new FormatException();
            return v;
        }

        // нэмэх, хасах
        double ParseExpr()
        {
            double v = ParseTerm();
            while (pos != src.Length)
            {
                char c = src[pos];
                if (c == '+') { pos++; v += ParseTerm(); }
                else if (c == '-') { pos++; v -= ParseTerm(); }
                else break;
            }
            return v;
        }

        // үржих, хуваах
        double ParseTerm()
        {
            double v = ParseFactor();
            while (pos != src.Length)
            {
                char c = src[pos];
                if (c == '*')
                {
                    pos++;
                    v *= ParseFactor();
                }
                else if (c == '/')
                {
                    pos++;
                    double d = ParseFactor();
                    if (d == 0) throw new DivideByZeroException();
                    v /= d;
                }
                else break;
            }
            return v;
        }

        // тоо, сөрөг тэмдэг
        double ParseFactor()
        {
            if (pos == src.Length) throw new FormatException();
            char c = src[pos];

            if (c == '-') { pos++; return -ParseFactor(); }

            int start = pos;
            while (pos != src.Length ? (IsDigit(src[pos]) || src[pos] == '.') : false)
            {
                pos++;
            }
            if (start == pos) throw new FormatException();

            return double.Parse(src.Substring(start, pos - start), CultureInfo.InvariantCulture);
        }

        // ---------- Гараар ажиллуулах ----------
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Button target = null;

            switch (keyData)
            {
                case Keys.D0: case Keys.NumPad0: target = btn0; break;
                case Keys.D1: case Keys.NumPad1: target = btn1; break;
                case Keys.D2: case Keys.NumPad2: target = btn2; break;
                case Keys.D3: case Keys.NumPad3: target = btn3; break;
                case Keys.D4: case Keys.NumPad4: target = btn4; break;
                case Keys.D5: case Keys.NumPad5: target = btn5; break;
                case Keys.D6: case Keys.NumPad6: target = btn6; break;
                case Keys.D7: case Keys.NumPad7: target = btn7; break;
                case Keys.D8: case Keys.NumPad8: target = btn8; break;
                case Keys.D9: case Keys.NumPad9: target = btn9; break;

                case Keys.OemPeriod: case Keys.Decimal: case Keys.Oemcomma: target = btnDot; break;

                case Keys.Add: case Keys.Oemplus | Keys.Shift: target = btnAdd; break;
                case Keys.Subtract: case Keys.OemMinus: target = btnSub; break;
                case Keys.Multiply: case Keys.D8 | Keys.Shift: target = btnMul; break;
                case Keys.Divide: case Keys.OemQuestion: target = btnDiv; break;

                case Keys.Enter: case Keys.Oemplus: target = btnEq; break;
                case Keys.Back: target = btnBack; break;
                case Keys.Delete: case Keys.Escape: target = btnClear; break;
            }

            if (target != null)
            {
                target.PerformClick();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}