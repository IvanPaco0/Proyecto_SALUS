using Security_and_Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _012IP_View.SubModulos
{
    public partial class FormCambiarIdioma : Form, IObserver
    {
        public FormCambiarIdioma()
        {
            InitializeComponent();
        }

        private void IniciarListaDeIdiomas()
        {
            var lista = new List<object>()
            {
                new {Idioma="Spanish", Codigo="es"},
                new {Idioma="English", Codigo="en"},
                new {Idioma="Japanese", Codigo="ja"}
            };

            cbIdiomas.DisplayMember = "Idioma";
            cbIdiomas.ValueMember = "Codigo";
            cbIdiomas.DataSource = lista;

            int ind = 0;
            foreach (object item in cbIdiomas.Items)
            {
                if (item.GetType().GetProperty("Idioma").GetValue(item) as string
                    == LanguageManager.Instance.GetCurrentLanguage().EnglishName)
                {
                    ind = cbIdiomas.Items.IndexOf(item);
                }
            }
            cbIdiomas.SelectedIndex = ind;
        }

        private void btnCambiar_Click(object sender, EventArgs e)
        {

            try
            {
                LanguageManager.Instance.CambiarIdiomaPredeterminado(cbIdiomas.SelectedValue as string);
                MessageBox.Show(LanguageManager.Instance.GetTraduction("MsjCambiarIdioma"), LanguageManager.Instance.GetTraduction("MsjConfirmacion"), MessageBoxButtons.OK);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            try
            {
                btnCambiar.Text = lenguaje.GetTraduction("btnCambiar");
                lblCambiarIdioma.Text = lenguaje.GetTraduction("lblCambiarIdioma");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FormCambiarIdioma_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            LanguageManager.Instance.NotificarObservadores();
            IniciarListaDeIdiomas();
        }

    }
}
