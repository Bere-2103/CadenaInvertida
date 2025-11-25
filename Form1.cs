using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadenaInvertida
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInvertir_Click(object sender, EventArgs e)
        {
            // Obtiene la palabra del usuario
            string palabra = txtEntrada.Text;

            // Crea la pila
            Stack<char> pila = new Stack<char>();

            // Apila cada carácter de la palabra
            foreach (char c in palabra)
            {
                pila.Push(c);
            }

            // Desapila para formar la palabra invertida
            string invertida = "";
            while (pila.Count > 0)
            {
                invertida += pila.Pop();
            }

            // Muestra el resultado
            lblResultado.Text = "Invertida: " + invertida;
        }
    }
}
