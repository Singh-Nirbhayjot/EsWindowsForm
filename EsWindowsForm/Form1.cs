namespace EsWindowsForm
{
    public partial class Form1 : Form
    {
        int i;
        string c;
        public Form1()
        {
            InitializeComponent();
            i = 0;
            c = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void btn_colore_Click(object sender, EventArgs e)
        {

            if (i == 0)
            {
                btn_colore.Text = "Blu";
                btn_colore.BackColor = Color.Blue;
                i++;
            }
            else if (i == 1)
            {
                btn_colore.Text = "Rosso";
                btn_colore.BackColor = Color.Red;
                i++;
            }
            else if (i == 2)
            {
                btn_colore.Text = "Verde";
                btn_colore.BackColor = Color.Green;
                i = i - 2;
            }
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            c = txtNome.Text;
        }

        private void lblNome_Click(object sender, EventArgs e)
        {

        }

        private void bnt_name_Click(object sender, EventArgs e)
        {
            if (c=="Blu")
            {
                bnt_name.Text = c;
                bnt_name.BackColor = Color.Blue;
            }
            else if (c=="Rosso")
            {
                bnt_name.Text = c;
                bnt_name.BackColor = Color.Red;
            }
            else if (c=="Verde")
            {
                bnt_name.Text = c;
                bnt_name.BackColor = Color.Green;
            }
        }
    }
}
