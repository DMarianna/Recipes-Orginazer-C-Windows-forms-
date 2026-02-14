using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Recipes
{
    public partial class Form2 : Form
    {
        BindingList<Ingredients> ingredientBinding;

        public Recipe CreatedRecipe { get; private set; }
        private Recipe editedRecipe;

        public Form2()
        {
            InitializeComponent();
            ingredientBinding = new BindingList<Ingredients>();
            dataGridView1.DataSource = ingredientBinding;
        }

        public Form2(Recipe recipeToEdit)
        {
            InitializeComponent();  
            ingredientBinding = new BindingList<Ingredients>();
            dataGridView1.DataSource = ingredientBinding;

            editedRecipe = recipeToEdit;

            textBox1.Text = editedRecipe.name;
            comboBox1.Text = editedRecipe.category;
            textBox2.Text = editedRecipe.instruction;
            dataGridView1.DataSource = editedRecipe.Ingredients.ToList();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ActiveForm.Visible = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (editedRecipe == null)
            {
                Recipe r = new Recipe();
                {
                    r.name = textBox1.Text;
                    r.category = comboBox1.Text;
                    r.instruction = textBox2.Text;
                    r.Ingredients = ingredientBinding.ToList();
                    CreatedRecipe = r;

                }
                ;

            }
            else
            {
                editedRecipe.name = textBox1.Text;
                editedRecipe.category = comboBox1.Text;
                editedRecipe.instruction = textBox2.Text;
                dataGridView1.DataSource = ingredientBinding;

            }

            DialogResult = DialogResult.OK;
            
            
            Close();
        }
    }
}
