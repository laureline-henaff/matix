using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace matix
{
    public partial class Form1 : Form
    {
        // variables globales
        static OleDbConnection cnx;     // l'objet de connexion à la base de données

        // le constructeur de la class Form1 (on n'y touche pas !)
        public Form1()
        {
            InitializeComponent();
        }

        // cette fonction s'exécute lors de l'évènement Load du formulaire qui indique la fin du chargement en mémoire
        // c'est une des premières fonctions à s'exécuter, on y place donc des traitements d'initialisation
        // comme la connexion à une base de données
        private void Form1_Load(object sender, EventArgs e)
        {
            // chaîne de connexion à une base de données Access (Jet est le moteur d'Access)
            // Data Source ne précise pas de chemin
            // ce qui signifie que la base Lycée2012 accdb est placée dans le dossier d'exécution (bin/Debug)
            // ATTENTION : bien respecter la casse et ne pas ajouter ou retirer d'espace
            const String CHAINE_CNX = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Lycee2012.accdb;";
            String msg;

            // un bloc Try (essayer) sert à placer des instructions qui risquent de "planter"
            // (par exemple : tentative de connexion à une base de données absente ou défectueuse)
            // en cas d'erreur d'exécution, le programme se déroute automatiquement vers le bloc Catch
            try
            {
                // Connexion à la base données
                cnx = new OleDbConnection(CHAINE_CNX);
                cnx.Open();

                // affichage des données dans le contrôle listBoxMatieres
                afficherDonnees();
            }
            catch (Exception ex)
            {
                // un bloc Catch permet de "reprendre la main" lors d'une erreur d'exécution
                // l'objet ex (de la classe Exception) représente l'erreur
                // sa propriété ex.Message done le libellé de l'erreur
                msg = "Problème de connexion à la base de données \r\r" + ex.Message;
                MessageBox.Show(msg, "Problème", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        // cette fonction s'exécute lors de l'évènement FormClosing du formulaire qui précède la fermeture du formulaire
        // c'est une des dernières fonctions à s'exécuter, on y place donc des traitements terminaux
        // comme la déconnexion d'une base de données
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // fermeture de la connexion (si elle est ouverte)
            if (cnx.State == ConnectionState.Open)
            {
                cnx.Close();
            }

            // suppression de l'objet cnx
            cnx = null;
        }

        // cette fonction s'exécute lors d'un clic sur le bouton btnQuitter et ferme le formulaire
        // ce qui déclenche l'évènement FormClosing, et donc la déconnexion de la base
        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // cette procédure affiche les matières dans le contrôle listBoMatieres
        // elle utilise un objet de la classe DataTable pour stocker le jeu de données (jdd)
        // obtenu avec une requête SQL de type SELECT
        private void afficherDonnees()
        {
            // requête SQL de sélection des données
            // le ? est un paramètre : sa valeur est transmise à part et n'est jamais collée dans le texte de la requête,
            // ce qui empêche les injections SQL (et évite d'avoir à doubler les apostrophes)
            String req;
            req = "SELECT * FROM Matieres WHERE CodeMatiere LIKE ? ORDER BY CodeMatiere";
            OleDbDataAdapter cmd;                           // la source de données (correspond à la connexion et à la requête SELECT)
            DataTable jdd;                                  // les données résultant de la requête SELECT(jdd = Jeu De Données)
            String uneLigne;                                // une ligne de texte à ajouter à la collection listBoxMatieres.Items

            this.listBoxMatieres.Items.Clear();             // efface le contenu de la collection listBoxMatieres
            cmd = new OleDbDataAdapter(req, cnx);           // préparation de la source de données
            cmd.SelectCommand.Parameters.AddWithValue("@filtre", this.txtFiltreCode.Text + "%");    // valeur du paramètre ?
            jdd = new DataTable("Matières");                // on donne un nom significatif à l'objet DataTable
            cmd.Fill(jdd);                                  // exécution de la requête et récupération des données

            // boucle de remplissage de la collection listBoxMatieres.Items
            // la variable unEnreg représente l'enregistrement courant de jdd
            foreach (DataRow unEnreg in jdd.Rows)           // pour un enregistrement de l'objet DataTable
            {
                // traitement de l'enregistrement : ajout d'une ligne de texte dans la collection d'éléements de listBoxMatieres
                // unEnreg["CodeMatiere"] désigne la colonne CodeMatiere dans l'enregistrement courant du unEnreg
                // PadRight complète le code matière avec des espaces à droite pour le mettre à une longueur de 5 caractères
                // (la taille du champ CodeMatiere) : chaque ligne a ainsi la forme "CODE  - Libellé",
                // le code occupe les caractères 0 à 4 et le libellé commence au caractère 8
                uneLigne = Convert.ToString(unEnreg["CodeMatiere"]).PadRight(5, ' ');
                uneLigne = uneLigne + " - " + Convert.ToString(unEnreg["LibelleMatiere"]);
                this.listBoxMatieres.Items.Add(uneLigne);
            }

            // suppression du jeu de données
            jdd = null;
            cmd = null;

            // sélection automatique de la première ligne du contrôle listBox
            if(this.listBoxMatieres.Items.Count > 0)
            {
                this.listBoxMatieres.SelectedIndex = 0;
            }
        }

        // cette fonction s'exécute lors d'un clic sur le bouton btnAjouter
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            String msg;
            String req;             // requête SQL du type INSERT
            OleDbCommand cmd;       // la commande à exécuter
            if (this.txtAjoutCode.Text == "" || this.txtAjoutLibelle.Text == "")
            {
                msg = "Les données doivent être saisies";
                MessageBox.Show(msg, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                // construction de la requête d'insertion
                // avec OleDb, les paramètres ? sont remplis dans l'ordre où on les ajoute
                req = "INSERT INTO Matieres(CodeMatiere, LibelleMatiere) VALUES (?, ?)";

                try
                {
                    cmd = new OleDbCommand(req, cnx);               // prépare la requête
                    cmd.Parameters.AddWithValue("@code", this.txtAjoutCode.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@libelle", this.txtAjoutLibelle.Text);
                    cmd.ExecuteNonQuery();                          // exécute la requête
                    afficherDonnees();                              // affiche les données (avec une ligne en plus et un nouveau tri)
                }
                catch (Exception ex)
                {
                    // une erreur d'exécution s'est produite
                    msg = ex.Message + "\r" + req;
                    MessageBox.Show(msg, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        // cette fonction s'exécute lorsqu'on sélectionne une nouvelle ligne dans le contrôle listBoxMatieres
        private void listBoxMatieres_SelectedIndexChanged(object sender, EventArgs e)
        {
            String ligne;

            // aucune ligne sélectionnée (liste vide ou en cours de rechargement) : on vide la zone Modifier
            if (this.listBoxMatieres.SelectedIndex < 0)
            {
                this.txtModifCode.Text = "";
                this.txtModifLibelle.Text = "";
                return;
            }

            // la ligne a la forme "CODE  - Libellé" (voir afficherDonnees) :
            // le code est dans les 5 premiers caractères (Trim retire les espaces de complément)
            // et le libellé commence après "CODE  - ", soit au caractère 8
            ligne = this.listBoxMatieres.Text;
            this.txtModifCode.Text = ligne.Substring(0, 5).Trim();
            this.txtModifLibelle.Text = ligne.Substring(8);
        }

        // cette fonction s'exécute lors d'un clic sur le bouton btnModifier
        private void btnModifier_Click(object sender, EventArgs e)
        {
            String msg;
            String req;             // requête SQL du type UPDATE
            OleDbCommand cmd;       // la commande à exécuter

            if (this.txtModifCode.Text == "" || this.txtModifLibelle.Text == "")
            {
                msg = "Les données doivent être saisies";
                MessageBox.Show(msg, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                // construction de la requête de mise à jour
                // avec OleDb, les paramètres ? sont remplis dans l'ordre où on les ajoute
                req = "UPDATE Matieres SET LibelleMatiere = ? WHERE CodeMatiere = ?";
                try
                {
                    cmd = new OleDbCommand(req, cnx);           // prépare la requête
                    cmd.Parameters.AddWithValue("@libelle", this.txtModifLibelle.Text);
                    cmd.Parameters.AddWithValue("@code", this.txtModifCode.Text);
                    cmd.ExecuteNonQuery();                      // exécute la requête 
                    afficherDonnees();                          // affiche les données ( avec une ligne de plus et un nouveau tri)
                }
                catch (Exception ex)
                {
                    // une erreur d'exécution s'est produite
                    msg = ex.Message + "\r" + req;
                    MessageBox.Show(msg, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        // cette fonction s'exécute lors d'un clic sur le bouton btnSupprimer
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            String msg;
            String req;             // requête SQL du type DELETE
            OleDbCommand cmd;       // la commande à exécuter
            String code;            // code de la matière à supprimer
            String libelle;         // libellé de la matière à supprimer

            if (this.listBoxMatieres.SelectedIndex < 0)
            {
                msg = "Il faut sélectionner un enregistrement";
                MessageBox.Show(msg, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                // la ligne sélectionnée a la forme "CODE  - Libellé" (voir afficherDonnees)
                code = this.listBoxMatieres.Text.Substring(0, 5).Trim();
                libelle = this.listBoxMatieres.Text.Substring(8);

                // demande de confirmation : la suppression est définitive
                // le bouton par défaut est "Non" pour qu'un appui trop rapide sur Entrée ne supprime rien
                msg = "Voulez-vous vraiment supprimer la matière suivante ?\r\r" + code + " - " + libelle;
                if (MessageBox.Show(msg, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;     // suppression annulée
                }

                // construction de la requête de suppression
                req = "DELETE FROM Matieres WHERE CodeMatiere = ?";
                try
                {
                    cmd = new OleDbCommand(req, cnx);           // prépare la requête
                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.ExecuteNonQuery();                      // exécute la requête 
                    afficherDonnees();                          // affiche les données (avec une ligne en moins)
                }
                catch (Exception ex)
                {
                    // une erreur d'exécution s'est produite
                    msg = ex.Message + "\r" + req;
                    MessageBox.Show(msg, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        // cette fonction s'exécute à chaque changement du contenu de la zone de txtFiltreCode
        // elle réaffiche les données en tenant compte du nouveau filtre saisi
        private void txtFiltreCode_TextChanged(object sender, EventArgs e)
        {
            afficherDonnees();
        }

    }
}