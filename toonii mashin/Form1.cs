namespace toonii_mashin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // 0-9 товчнуудыг нэг handler-тэй холбоно
            Button[] digits = { btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
            foreach (Button b in digits)
            {
                b.Click += Digit_Click;
            }

            btnDot.Click += Dot_Click;
        }

        // Тоо товч дарахад
        private void Digit_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            if (txtDisplay.Text == "0")
            {
                txtDisplay.Text = b.Text;       // 0 дээр бичихэд солино
            }
            else if (txtDisplay.Text.Length != 16)
            {
                txtDisplay.Text += b.Text;      // 16 тэмдэгтээс илүү оруулахгүй
            }
        }

        // Цэг товч дарахад
        private void Dot_Click(object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }
    }
}