namespace ContadorDeVocales
{
    public partial class FrmCountVowels : Form
    {
        public FrmCountVowels()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void BtnCountVowels_Click(object sender, EventArgs e)
        {
            // Obtener el texto que el usuario escribió en el cuadro de texto
            string frase = TxtPhrase.Text;

            // Verificar que el usuario haya escrito algo
            if (string.IsNullOrWhiteSpace(frase))
            {
                MessageBox.Show(
                    "Por favor, ingrese una frase para contar las vocales.",
                    "Campo vacío",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Convertir la frase a minúsculas para contar vocales sin importar mayúsculas
            string fraseMinusculas = frase.ToLower();

            // Variable para almacenar la cantidad de vocales encontradas
            int contador = 0;

            // Recorrer cada carácter de la frase uno por uno
            foreach (char letra in fraseMinusculas)
            {
                // Verificar si el carácter es una vocal (incluyendo acentuadas)
                if (letra == 'a' || letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u'
                    || letra == 'á' || letra == 'é' || letra == 'í' || letra == 'ó' || letra == 'ú')
                {
                    contador++;
                }
            }

            // Mostrar el resultado en el label de resultados
            LblResultado.Text = $"La frase contiene {contador} vocales";
            LblResultado.Visible = true;
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            // Limpiar el campo de texto donde se escribe la frase
            TxtPhrase.Clear();

            // Ocultar el label del resultado
            LblResultado.Visible = false;
            LblResultado.Text = "Resultado";

            // Colocar el cursor dentro del cuadro de texto para escribir de nuevo
            TxtPhrase.Focus();
        }
    }
}