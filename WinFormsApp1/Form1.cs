namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGrabarcliente_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Cliente {textNombre.Text} grabado correctamente");
        }
    

    private bool validarcdatoscliente()
        {
            throw new NotImplementedException();
            if (textCedula.Text.Length!=10)
            {
                MessageBox.Show("Todos los campos son obligatorios");
                return false;
            }
        }


    }
}
