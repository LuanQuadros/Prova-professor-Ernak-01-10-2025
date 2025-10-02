namespace Finanças_01_10
{
    public partial class Form1 : Form
    {
        StreamWriter swe = new StreamWriter("C:\\Users\\Aluno\\Downloads\\extrato.csv");
        double saldo = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            try
            {
                double valorCredito;
                if (double.TryParse(txbValor.Text, out valorCredito))
                {
                    saldo = valorCredito + double.Parse(lblSaldo.Text);

                    swe.WriteLine("Credito - Descricao: " + txbMotivo.Text + "\n" + "Valor: " + txbValor.Text + "\n" + "Data: " + txbData.Text + "\n");
                    MessageBox.Show("Valor creditado com sucesso!");

                    txbMotivo.Text = "";
                    txbValor.Text = "";
                    txbData.Text = "";

                    lblSaldo.Text = saldo.ToString();
                }
                else
                {
                    MessageBox.Show("Por favor, insira um valor numérico válido.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDebito_Click(object sender, EventArgs e)
        {
            try
            {
                double valorDebito;
                if (double.TryParse(txbValor.Text, out valorDebito))
                {
                    saldo = double.Parse(lblSaldo.Text) - valorDebito;

                    swe.WriteLine("Debito - Descricao: " + txbMotivo.Text + "\n" + "Valor: " + txbValor.Text + "\n" + "Data: " + txbData.Text + "\n");
                    MessageBox.Show("Valor debitado com sucesso!");

                    lblSaldo.Text = saldo.ToString();

                    txbMotivo.Text = "";
                    txbValor.Text = "";
                    txbData.Text = "";
                }
                else
                {
                    MessageBox.Show("Por favor, insira um valor numérico válido.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExtrato_Click(object sender, EventArgs e)
        {
            swe.Close();
            MessageBox.Show("Extrato criado!");
        }
    }
}

