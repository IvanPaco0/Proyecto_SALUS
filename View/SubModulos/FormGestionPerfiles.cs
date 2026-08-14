using _012IP_BE;
using _012IP_BLL;
using Microsoft.VisualBasic;
using Security_and_Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _012IP_View.SubModulos
{
    public partial class FormGestionPerfiles : Form, IObserver
    {
        public FormGestionPerfiles()
        {
            InitializeComponent();
            familiabll = new FamiliaBLL();
            patentebll = new PatenteBLL();
            perfilbll = new PerfilBLL();
        }
        private readonly FamiliaBLL familiabll;
        private readonly PatenteBLL patentebll;
        private readonly PerfilBLL perfilbll;
        private UserActionPerfil userAction;

        private void btnCrearPerfil_Click(object sender, EventArgs e)
        {
            try
            {
                userAction = UserActionPerfil.CrearPerfil;
                string nombre = Interaction.InputBox(LanguageManager.Instance.GetTraduction("Ingresar nombre del perfil"), LanguageManager.Instance.GetTraduction("CrearPerfilGP"));
                if (nombre != string.Empty)
                {
                    DesHabilitarControl(btnAgregarPermisosFam, btnCrearFam, btnQuitar2, flowLayoutPanel1, btnAplicarGP, btnCancelarGP, lblPerfiles, pbFlechaDerecha, pbFlechaIzquierda);

                    treeViewPerfiles.Nodes.Clear();
                    treeViewPerfiles.Nodes.Add(nombre);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void DesHabilitarControl(params Control[] controls)
        {
            foreach (Control control in controls)
            {

                control.Visible = !control.Visible;
                control.Enabled = !control.Enabled;
            }
        }
        private void CargarPerfilRecursivo(TreeNode treenode, List<IPermisoCompuesto> permisos_compuestos)
        {
            foreach (IPermisoCompuesto item in permisos_compuestos)
            {
                if (item is Patente)
                {
                    treenode.Nodes.Add(item.Codigo, item.Nombre);
                }
                else
                {

                    TreeNode node = treenode.Nodes.Add(item.Codigo, item.Nombre);
                    CargarPerfilRecursivo(node, item.ListarTodoPermisosSimples());

                }
            }

        }



        private void CargarListaPerfiles(TreeView treeview)
        {
            treeview.Nodes.Clear();
            foreach (PerfilBE item in perfilbll.ListarTodo() as List<PerfilBE>)
            {
                TreeNode noderaiz = treeview.Nodes.Add(item.PerfilID.ToString(), item.Nombre);
                CargarPerfilRecursivo(noderaiz, perfilbll.ObtenerPermisosPerfil(item.PerfilID.ToString()));
            }
        }

        private void CargarFamilias(TreeView treeview)
        {

            treeview.Nodes.Clear();

            foreach (Familia item in familiabll.ListarTodo() as List<Familia>)
            {
                TreeNode node = treeview.Nodes.Add(item.Codigo, item.Nombre);
                node.Tag = item;

                CargarFamiliaRecursivo(node, item.ListarTodo());

            }

        }
        private void CargarFamiliaRecursivo(TreeNode node, List<IPermisoCompuesto> permisos_compuestos)
        {

            foreach (IPermisoCompuesto item in permisos_compuestos)
            {
                if (item is Patente)
                {
                    node.Nodes.Add(item.Codigo, item.Nombre);

                }
                else
                {

                    TreeNode node2 = node.Nodes.Add(item.Codigo, item.Nombre);
                    CargarFamiliaRecursivo(node2, item.ListarTodo());

                }
            }

        }


        private void CargarPermisosSimples()
        {
            foreach (Patente item in patentebll.ListarTodo() as List<Patente>)
            {
                checkedListBoxPermisos.Items.Add(item);
            }
        }

        private void pbFlechaDerecha_Click(object sender, EventArgs e)
        {
            try
            {
                switch (userAction)
                {
                    case UserActionPerfil.CrearPerfil:

                        if (!(checkedListBoxPermisos.CheckedItems.Count > 0)) throw new Exception(LanguageManager.Instance.GetTraduction("SeleccioneAlMenosUnPermisoGP"));
                        //if (treeViewPerfiles.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("NoHayPerfilSeleccionadaGP"));

                        TreeNode seleccionado = treeViewPerfiles.Nodes[0];

                        if (seleccionado != null && seleccionado.Parent == null) // es un perfil (raíz)
                        {
                            foreach (Patente item in checkedListBoxPermisos.CheckedItems)
                            {

                                if (seleccionado.Nodes.ContainsKey(item.Codigo))
                                {
                                    throw new Exception($"{LanguageManager.Instance.GetTraduction("ElPermisoGP")} '{item.Nombre}' {LanguageManager.Instance.GetTraduction("YaEstaIncluidoGP")}");
                                }

                                seleccionado.Nodes.Add(item.Codigo, item.Nombre);
                            }
                        }
                        if (!treeViewPerfiles.Nodes[0].IsExpanded) treeViewPerfiles.Nodes[0].Expand();

                        break;

                    case UserActionPerfil.CrearFamilia:

                        if (!(checkedListBoxPermisos.CheckedItems.Count > 0)) throw new Exception(LanguageManager.Instance.GetTraduction("SeleccioneAlMenosUnPermisoGP"));

                        foreach (Patente item in checkedListBoxPermisos.CheckedItems)
                        {
                            if (treeViewPerfiles.Nodes[0].Nodes.ContainsKey(item.Codigo)) throw new Exception($"{LanguageManager.Instance.GetTraduction("ElPermisoGP")} {item.Nombre} {LanguageManager.Instance.GetTraduction("YaEstaIncluidoGP")}");
                        }
                        foreach (Patente item in checkedListBoxPermisos.CheckedItems)
                        {
                            //TreeNode node = treeViewPerfiles.SelectedNode.Nodes.Add(item.Codigo, item.Nombre);
                            TreeNode node = null;
                            seleccionado = treeViewPerfiles.Nodes[0];
                            if (seleccionado != null && seleccionado.Parent == null)
                            {
                                node = seleccionado.Nodes.Add(item.Codigo, item.Nombre);
                            }
                            node.Tag = "Agregar";
                        }
                        if (!treeViewPerfiles.Nodes[0].IsExpanded) treeViewPerfiles.Nodes[0].Expand();

                        break;
                    case UserActionPerfil.ModificarPerfil:

                        if (!(checkedListBoxPermisos.CheckedItems.Count > 0)) throw new Exception(LanguageManager.Instance.GetTraduction("SeleccioneAlMenosUnPermisoGP"));
                        //if (treeViewPerfiles.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("NoHayPerfilSeleccionadaGP"));

                        foreach (Patente item in checkedListBoxPermisos.CheckedItems)
                        {
                            if (treeViewPerfiles.Nodes[0].Nodes.ContainsKey(item.Codigo)) throw new Exception($"{LanguageManager.Instance.GetTraduction("ElPermisoGP")} {item.Nombre} {LanguageManager.Instance.GetTraduction("YaEstaIncluidoGP")}");
                        }
                        foreach (Patente item in checkedListBoxPermisos.CheckedItems)
                        {
                            TreeNode node = null;
                            seleccionado = treeViewPerfiles.Nodes[0];
                            if (seleccionado != null && seleccionado.Parent == null)
                            {
                                if (seleccionado.Nodes.ContainsKey(item.Codigo))
                                {
                                    throw new Exception($"{LanguageManager.Instance.GetTraduction("ElPermisoGP")} '{item.Nombre}' {LanguageManager.Instance.GetTraduction("YaEstaIncluidoGP")}");
                                }
                                node = seleccionado.Nodes.Add(item.Codigo, item.Nombre);
                            }
                            node.Tag = "Agregar";
                        }

                        if (!treeViewPerfiles.Nodes[0].IsExpanded) treeViewPerfiles.Nodes[0].Expand();



                        break;
                    case UserActionPerfil.ModificarFamilia:

                        if (checkedListBoxPermisos.CheckedItems.Count > 0)
                        {


                            foreach (Patente item in checkedListBoxPermisos.CheckedItems.Cast<Patente>())
                            {
                                if (treeViewPerfiles.Nodes[0].Nodes.ContainsKey(item.Codigo)) throw new Exception($"{LanguageManager.Instance.GetTraduction("YaExisteEstePermisoGP")} '{item.Nombre}' {LanguageManager.Instance.GetTraduction("EnGP")} '{treeViewFamilias.SelectedNode.Text}'");

                            }

                            foreach (Patente item in checkedListBoxPermisos.CheckedItems)
                            {

                                TreeNode node = treeViewPerfiles.Nodes[0].Nodes.Add(item.Codigo, item.Nombre);
                                node.Tag = "Agregar";
                            }
                            if (!treeViewPerfiles.Nodes[0].IsExpanded) treeViewPerfiles.Nodes[0].Expand();

                        }
                        else
                        {
                            MessageBox.Show(LanguageManager.Instance.GetTraduction("DebeSeleccionarUnPermisoYUnaFamiliaAAsignarGP"));
                        }
                        
                        break;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void pbFlechaIzquierda_Click(object sender, EventArgs e)
        {
            try
            {
                switch (userAction)
                {
                    case UserActionPerfil.CrearPerfil:


                        if (treeViewFamilias.SelectedNode == null)
                            throw new Exception(LanguageManager.Instance.GetTraduction("SeleccioneUnaFamiliaGP"));

                        // Solo permitir seleccionar perfiles raíz
                        if (treeViewPerfiles.SelectedNode == null || treeViewPerfiles.SelectedNode.Level != 0)
                            throw new Exception(LanguageManager.Instance.GetTraduction("SeleccioneUnPerfilPrincipalGP"));

                        if (treeViewFamilias.SelectedNode.Parent == null)
                        {
                            Familia familia = treeViewFamilias.SelectedNode.Tag as Familia;

                            if (treeViewPerfiles.SelectedNode.Nodes.ContainsKey(familia.Codigo))
                                throw new Exception($"{LanguageManager.Instance.GetTraduction("LaFamiliaGP")} {familia.Nombre} {LanguageManager.Instance.GetTraduction("YaEstaIncluidoGP")}");

                            TreeNode node = treeViewPerfiles.SelectedNode.Nodes.Add(familia.Codigo, familia.Nombre);

                            CargarFamiliaRecursivo(node, familia.ListarTodo());

                            if (!treeViewPerfiles.SelectedNode.IsExpanded) treeViewPerfiles.SelectedNode.Expand();
                        }
                        break;

                    case UserActionPerfil.ModificarPerfil:


                        if (treeViewFamilias.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("SeleccioneUnaFamiliaGP"));

                        if (treeViewFamilias.SelectedNode.Parent == null)
                        {
                            Familia familia = treeViewFamilias.SelectedNode.Tag as Familia;
                            if (BuscarPermisoRecursivo(treeViewPerfiles.Nodes[0], familia.Codigo)) throw new Exception($"{LanguageManager.Instance.GetTraduction("LaFamiliaGP")} {familia.Nombre} {LanguageManager.Instance.GetTraduction("YaEstaIncluidoGP")}");
                            TreeNode node_familia = treeViewPerfiles.Nodes[0].Nodes.Add(familia.Codigo, familia.Nombre);
                            node_familia.Tag = "Agregar";

                            //AL NODO "NODE" LE CARGAR TODO EL SUB ARBOL QUE CONLLEVA REUTILIZO LA FUNCION RECURSIVA
                            CargarFamiliaRecursivo(node_familia, familia.ListarTodo());
                            if (!treeViewPerfiles.Nodes[0].IsExpanded) treeViewPerfiles.Nodes[0].Expand();

                        }
                        break;

                    case UserActionPerfil.CrearFamilia:

                        if (treeViewFamilias.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("NoHayFamiliaSeleccionadaGP"));


                        if (treeViewFamilias.SelectedNode.Parent == null)
                        {
                            Familia familia = treeViewFamilias.SelectedNode.Tag as Familia;
                            if (BuscarPermisoRecursivo(treeViewPerfiles.Nodes[0], familia.Codigo)) throw new Exception(LanguageManager.Instance.GetTraduction("EstaFamiliaYaEstaAgregadaGP"));
                            TreeNode subnode = treeViewPerfiles.Nodes[0].Nodes.Add(familia.Codigo, familia.Nombre);
                            CargarFamiliaRecursivo(subnode, familia.ListarTodo());
                            if (!treeViewPerfiles.Nodes[0].IsExpanded) treeViewPerfiles.Nodes[0].Expand();

                        }
                        break;

                    
                    case UserActionPerfil.ModificarFamilia:

                        if (treeViewFamilias.SelectedNode == null)
                            throw new Exception(LanguageManager.Instance.GetTraduction("SeleccioneUnaFamiliaGP"));

                        if (treeViewPerfiles.Nodes[0] == null || treeViewPerfiles.Nodes[0].Parent != null)
                            throw new Exception(LanguageManager.Instance.GetTraduction("SeleccioneUnPerfilPrincipalGP"));

                        if (treeViewFamilias.SelectedNode.Name == treeViewPerfiles.Nodes[0].Name)
                            throw new Exception(LanguageManager.Instance.GetTraduction("NosePudoAgregarLaMismaFamiliaGP"));

                        if (treeViewFamilias.SelectedNode.Parent == null)
                        {
                            Familia familia = treeViewFamilias.SelectedNode.Tag as Familia;

                            // Validar que no esté ya en este perfil
                            if (BuscarPermisoRecursivo(treeViewPerfiles.Nodes[0], familia.Codigo))
                                throw new Exception($"{LanguageManager.Instance.GetTraduction("LaFamiliaGP")} {familia.Nombre} {LanguageManager.Instance.GetTraduction("YaEstaIncluidoGP")}");

                            // Agregar la familia al perfil seleccionado
                            TreeNode familia_nodo = treeViewPerfiles.Nodes[0].Nodes.Add(familia.Codigo, familia.Nombre);
                            familia_nodo.Tag = "Agregar";

                            // Cargar recursivamente los permisos/hijos de la familia
                            CargarFamiliaRecursivo(familia_nodo, familia.ListarTodo());

                            // Expandir el perfil seleccionado
                            if (!treeViewPerfiles.Nodes[0].IsExpanded)
                                treeViewPerfiles.Nodes[0].Expand();
                        }
                        break;



                }




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool BuscarPermisoRecursivo(TreeNode treeNode, string codigo)
        {
            bool indicador = false;
            foreach (TreeNode node in treeNode.Nodes)
            {
                if (node.Name == codigo)
                {
                    return true;
                }
                if (node.Name.StartsWith("C"))
                {
                    indicador = BuscarPermisoRecursivo(node, codigo);
                }


            }
            return indicador;
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                switch (userAction)
                {
                    case UserActionPerfil.CrearPerfil:

                        if (!(treeViewPerfiles.Nodes[0].Nodes.Count > 0)) throw new Exception(LanguageManager.Instance.GetTraduction("DebeHaberAlMenosUnPermisoOFamiliaEnElPerfilGP"));
                        var lista_permisos = new List<IPermisoCompuesto>();
                        foreach (TreeNode item in treeViewPerfiles.Nodes[0].Nodes)
                        {
                            if (item.Name.StartsWith("PS"))
                            {
                                lista_permisos.Add(new Patente(item.Name, item.Text));
                            }
                            else
                            {
                                lista_permisos.Add(new Familia(item.Name, item.Text));
                            }

                        }


                        //REGISTRAR PERFIL Y DESPUES LOS PERMISOS
                        perfilbll.Registrar(new PerfilBE() { Nombre = treeViewPerfiles.Nodes[0].Text });
                        perfilbll.AgregarPermisosEnPerfil(perfilbll.ObtenerPerfilPorNombre(treeViewPerfiles.Nodes[0].Text).PerfilID.ToString(), lista_permisos);

                        MessageBox.Show($"{LanguageManager.Instance.GetTraduction("ElPerfilGP")} '{treeViewPerfiles.Nodes[0].Text}' {LanguageManager.Instance.GetTraduction("SeHaRegistradoCorrectramenteGP")}", LanguageManager.Instance.GetTraduction("ConfirmacionGP"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarListaPerfiles(treeViewPerfiles);


                        //Habilitar
                        DesHabilitarControl(btnAgregarPermisosFam, btnCrearFam, btnQuitar2, flowLayoutPanel1, lblPerfiles, pbFlechaDerecha, pbFlechaIzquierda);
                        DesHabilitarControl(btnAplicarGP, btnCancelarGP);

                        
                        break;

                    case UserActionPerfil.CrearFamilia:

                        if (!(treeViewPerfiles.Nodes[0].Nodes.Count > 0)) throw new Exception(LanguageManager.Instance.GetTraduction("DebeHaberAlMenosUnPermisoUFamiliaAgregadosGP"));

                        int cantidad_familias = familiabll.CantidadDeFamilias();
                        string codigo_familia = cantidad_familias >= 9 ? "C" + (cantidad_familias + 1).ToString() : "C0" + (cantidad_familias + 1).ToString();

                        familiabll.Registrar(new Familia(codigo_familia, treeViewPerfiles.Nodes[0].Text));


                        foreach (TreeNode item in treeViewPerfiles.Nodes[0].Nodes)
                        {
                            familiabll.AgregarPermisoEnFamilia(codigo_familia, item.Name);
                        }



                        MessageBox.Show($"{LanguageManager.Instance.GetTraduction("LaFamiliaDePermisosGP")} {treeViewPerfiles.Nodes[0].Text} {LanguageManager.Instance.GetTraduction("SeHaRegistradoCorrectramenteGP")}", LanguageManager.Instance.GetTraduction("ConfirmacionGP"), MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarFamilias(treeViewFamilias);
                        CargarListaPerfiles(treeViewPerfiles);

                        //Deshabilitar
                        DesHabilitarControl(btnAgregarPermisosFam, btnCrearFam, btnQuitar2, flowLayoutPanel1, lblPerfiles, pbFlechaDerecha, pbFlechaIzquierda);
                        //Habilitar
                        DesHabilitarControl(btnAplicarGP, btnCancelarGP);
                        userAction = UserActionPerfil.CrearPerfil;
                        break;
                    case UserActionPerfil.ModificarPerfil:

                        var lista_permisos_agregados = new List<IPermisoCompuesto>();

                        foreach (TreeNode node in treeViewPerfiles.Nodes[0].Nodes)
                        {
                            if (node.Tag != null && node.Name.StartsWith("C") && node.Tag as string == "Agregar")
                            {

                                var familia = new Familia(node.Name, node.Text);

                                lista_permisos_agregados.Add(familia);

                            }
                            else if (node.Tag != null && node.Name.StartsWith("PS") && node.Tag as string == "Agregar")
                            {
                                lista_permisos_agregados.Add(new Patente(node.Name, node.Text));

                            }
                        }
                        perfilbll.AgregarPermisosEnPerfil(treeViewPerfiles.Nodes[0].Name, lista_permisos_agregados);

                        CargarListaPerfiles(treeViewPerfiles);
                        DesHabilitarControl(btnAgregarPermisosFam, btnCrearFam, btnQuitar2, flowLayoutPanel1, lblPerfiles, btnAplicarGP, btnCancelarGP, pbFlechaDerecha, pbFlechaIzquierda);
                        break;

                    case UserActionPerfil.ModificarFamilia:
                        var permisos_agregados = new List<IPermisoCompuesto>();

                        foreach (TreeNode node in treeViewPerfiles.Nodes[0].Nodes)
                        {
                            if (node.Tag != null && node.Name.StartsWith("C") && node.Tag as string == "Agregar")
                            {

                                var familia = new Familia(node.Name, node.Text);

                                permisos_agregados.Add(familia);

                            }
                            else if (node.Tag != null && node.Name.StartsWith("PS") && node.Tag as string == "Agregar")
                            {
                                permisos_agregados.Add(new Patente(node.Name, node.Text));

                            }
                        }
                        familiabll.AgregarPermisoEnFamilia(treeViewPerfiles.Nodes[0].Name, permisos_agregados);

                        CargarFamilias(treeViewFamilias);
                        CargarListaPerfiles(treeViewPerfiles);
                        //Habilitar
                        DesHabilitarControl(btnAgregarPermisosFam, btnCrearFam, btnQuitar2, flowLayoutPanel1, lblPerfiles, pbFlechaDerecha, pbFlechaIzquierda);
                        //Deshabilitar
                        DesHabilitarControl(btnAplicarGP, btnCancelarGP);
                        break;
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                DesHabilitarControl(btnAgregarPermisosFam, btnCrearFam, btnQuitar2, flowLayoutPanel1, lblPerfiles, btnAplicarGP, btnCancelarGP, pbFlechaDerecha, pbFlechaIzquierda);
                treeViewPerfiles.Nodes.Clear();
                CargarListaPerfiles(treeViewPerfiles);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnQuitar1_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewPerfiles.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("NoHayPermisoOFamiliaSeleccionadaGP"));

                if (treeViewPerfiles.SelectedNode.Name.StartsWith("C") || treeViewPerfiles.SelectedNode.Name.StartsWith("PS"))
                {
                    if (MessageBox.Show($"{LanguageManager.Instance.GetTraduction("SeguroEliminarPermisoOFamiliaGP")}: {treeViewPerfiles.SelectedNode.Text}", LanguageManager.Instance.GetTraduction("LaFamiPreguntaGPliaGP"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
                    {

                        if (treeViewPerfiles.SelectedNode.Parent.Parent == null)
                        {
                            string ind = treeViewPerfiles.SelectedNode.Parent.Name;
                            perfilbll.QuitarPermiso(treeViewPerfiles.SelectedNode.Parent.Name, treeViewPerfiles.SelectedNode.Name);
                            CargarListaPerfiles(treeViewPerfiles);

                            treeViewPerfiles.Nodes[ind].Expand();
                        }
                    }

                }



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCrearFam_Click(object sender, EventArgs e)
        {
            try
            {
                userAction = UserActionPerfil.CrearFamilia;
                string nombre = Interaction.InputBox(LanguageManager.Instance.GetTraduction("LaFamiliaGP"), LanguageManager.Instance.GetTraduction("CrearFamiliaGP"));

                if (nombre != string.Empty)
                {
                    //Deshabilitar
                    DesHabilitarControl(btnAgregarPermisosFam, btnCrearFam, btnQuitar2, flowLayoutPanel1, lblPerfiles);
                    //Habilitar
                    DesHabilitarControl(btnAplicarGP, btnCancelarGP, pbFlechaDerecha, pbFlechaIzquierda);

                    treeViewPerfiles.Nodes.Clear();

                    treeViewPerfiles.Nodes.Add(nombre);
                   
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnQuitar2_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewFamilias.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("NoHayPermisoOFamiliaSeleccionadaGP"));

                if (MessageBox.Show("Desea quitar: "+treeViewFamilias.SelectedNode.Text +"?", LanguageManager.Instance.GetTraduction("PreguntaGP"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
                {

                    if (treeViewFamilias.SelectedNode.Name.StartsWith("C"))
                    {
                        int count1 = familiabll.CantidadPerfilesAsociados(treeViewFamilias.SelectedNode.Name);
                        int count2 = familiabll.CantidadPerfilesAsociados(treeViewFamilias.SelectedNode.Name);
                        //Si un perfil usa la familia seleccionada, advierte, pero si no elimina la familia.
                        if ((count1 + count2) > 0 && MessageBox.Show($"{LanguageManager.Instance.GetTraduction("LaFamiliaGP")} '{treeViewFamilias.SelectedNode.Text}' {LanguageManager.Instance.GetTraduction("EstaSiendoUtilizadoEnPerfilesUOtrasFamiliasGP")}", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.Cancel)
                        {
                            //Crear otro metodo para quitar  y este para eliminar familia.
                            //familiabll.EliminarFamDeFam(treeViewFamilias.SelectedNode.Name);
                            //Elimina solo familia de familia
                            familiabll.Eliminar(treeViewFamilias.SelectedNode.Name);
                            CargarFamilias(treeViewFamilias);
                            CargarListaPerfiles(treeViewPerfiles);

                        }
                    }
                    else if (treeViewFamilias.SelectedNode.Name.StartsWith("PS"))
                    {
                        familiabll.EliminarPermisoDeFamilia(treeViewFamilias.SelectedNode.Parent.Name, treeViewFamilias.SelectedNode.Name);

                        int index = treeViewFamilias.SelectedNode.Parent.Index;

                        CargarFamilias(treeViewFamilias);
                        treeViewFamilias.Nodes[index].Expand();
                        CargarListaPerfiles(treeViewPerfiles);
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminarPer_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {

                    if (treeViewPerfiles.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("NoHayPerfilSeleccionadaGP"));

                    if (treeViewPerfiles.SelectedNode.Parent == null)
                    {
                        if (MessageBox.Show(LanguageManager.Instance.GetTraduction("SeguroEliminarPerfilGP"), LanguageManager.Instance.GetTraduction("PreguntaGP"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
                        {


                            if (perfilbll.ContarUsuariosAsociados(treeViewPerfiles.SelectedNode.Name) > 0) throw new Exception(LanguageManager.Instance.GetTraduction("NoEsPosibleEliminarPerfilPorqueEstaSiendoUtilizadoGP"));


                            perfilbll.Eliminar(treeViewPerfiles.SelectedNode.Name);
                            CargarListaPerfiles(treeViewPerfiles);
                        }

                    }

                }
                catch (Exception)
                {

                    throw;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAgregarPerPerfil_Click(object sender, EventArgs e)
        {
            try
            {
                //if (treeViewPerfiles.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("NoHayPerfilSeleccionadaGP"));
                //userAction = UserActionPerfil.ModificarPerfil;


                //if (treeViewPerfiles.SelectedNode.Parent == null)
                //{
                //    DesHabilitarControl(btnAgregarPermisosFam, pbFlechaDerecha, pbFlechaIzquierda, btnCrearFam, btnQuitar2, flowLayoutPanel1, lblPerfiles, btnAplicarGP, btnCancelarGP);

                //    TreeNode node_perfil = treeViewPerfiles.SelectedNode;

                //    treeViewPerfiles.Nodes.Clear();
                //    treeViewPerfiles.Nodes.Add(node_perfil);
                //    node_perfil.Expand();
                //}
                if (treeViewPerfiles.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("NoHayPerfilSeleccionadaGP"));
                userAction = UserActionPerfil.ModificarPerfil;


                if (treeViewPerfiles.SelectedNode.Parent == null)
                {
                    DesHabilitarControl(btnAgregarPermisosFam, btnCrearFam, btnQuitar2, flowLayoutPanel1, lblPerfiles, btnAplicarGP, btnCancelarGP,pbFlechaDerecha,pbFlechaIzquierda);

                    TreeNode node_perfil = treeViewPerfiles.SelectedNode;

                    treeViewPerfiles.Nodes.Clear();
                    treeViewPerfiles.Nodes.Add(node_perfil);
                    node_perfil.Expand();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAgregarPermisosFam_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeViewFamilias.SelectedNode == null) throw new Exception(LanguageManager.Instance.GetTraduction("NoHayFamiliaSeleccionadaGP"));
                userAction = UserActionPerfil.ModificarFamilia;

                if (treeViewFamilias.SelectedNode.Parent == null)
                {
                    DesHabilitarControl(btnAgregarPermisosFam, btnCrearFam, btnQuitar2, flowLayoutPanel1, lblPerfiles, btnAplicarGP, btnCancelarGP, pbFlechaDerecha, pbFlechaIzquierda);

                    treeViewPerfiles.Nodes.Clear();
                    Familia familia = treeViewFamilias.SelectedNode.Tag as Familia;
                    TreeNode familia_nodo = treeViewPerfiles.Nodes.Add(familia.Codigo, familia.Nombre);
                    CargarFamiliaRecursivo(familia_nodo, familia.ListarTodo());
                    familia_nodo.Expand();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, LanguageManager.Instance.GetTraduction("ErrorGP"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormGestionPerfiles_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            LanguageManager.Instance.NotificarObservadores();

            CargarFamilias(treeViewFamilias);
            CargarPermisosSimples();
            CargarListaPerfiles(treeViewPerfiles);
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            lblPermisos.Text = lenguaje.GetTraduction("lblPermisos");
            lblFamilias.Text = lenguaje.GetTraduction("lblFamilias");
            lblPerfiles.Text = lenguaje.GetTraduction("lblPerfiles");
            btnAgregarPerPerfil.Text = lenguaje.GetTraduction("btnAgregarPerPerfil");
            btnQuitar1.Text = lenguaje.GetTraduction("btnQuitar1");
            btnEliminarPer.Text = lenguaje.GetTraduction("btnEliminarPer");
            btnCrearPerfil.Text = lenguaje.GetTraduction("btnCrearPerfil");
            btnAgregarPermisosFam.Text = lenguaje.GetTraduction("btnAgregarPermisosFam");
            btnQuitar2.Text = lenguaje.GetTraduction("btnQuitar2");
            btnCrearFam.Text = lenguaje.GetTraduction("btnCrearFam");
            btnAplicarGP.Text = lenguaje.GetTraduction("btnAplicarGP");
            btnAplicarGP.Text = lenguaje.GetTraduction("btnAplicarGP");
        }

    }
}
    
