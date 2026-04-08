using System.Text.RegularExpressions;
using static System.Windows.Forms.AxHost;

namespace TicketTerminal
{
    public partial class Form1 : Form
    {
        private TicketTerminal _ticketTerminal = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void submit_Click(object sender, EventArgs e)
        {
            var ticket = this.ticket.Text.Trim();
            var passport = this.passport.Text.Trim();

            if (ticket.Length == 0 || passport.Length == 0)
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            var isNumberPattern = "^[0-9]{10}$";

            if (!Regex.IsMatch(ticket, isNumberPattern))
            {
                MessageBox.Show("Номер билета должен содержать ровно 10 цифр.");
                return;
            }

            if (!Regex.IsMatch(passport, isNumberPattern))
            {
                MessageBox.Show("Номер паспорта должен содержать ровно 10 цифр.");
                return;
            }

            // S1 -> S2
            var (code, message) = _ticketTerminal.Step(null);
            status.Text = message;

            // S2 -> S3
            (code, message) = _ticketTerminal.Step(ticket);

            status.Text = message;
            if (code == 0)
            {
                // S3 -> S1
                (code, message) = _ticketTerminal.Step(passport);
                status.Text = message;
            }
        }
    }
}
