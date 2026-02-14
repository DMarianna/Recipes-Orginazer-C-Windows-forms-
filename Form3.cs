using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Recipes
{
    public partial class Form3 : Form
    {
        HandleRecipes hrec = new HandleRecipes();
        BindingList<Recipe> recipesBinding = new BindingList<Recipe>();
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            recipesBinding.Clear();
            hrec.LoadXML("c:/!/recipes.xml");

            foreach (Recipe r in hrec.rec)
            {
                recipesBinding.Add(r);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (Form2 f = new Form2())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    recipesBinding.Add(f.CreatedRecipe);

                }
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            listBox1.DataSource = recipesBinding;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Recipe selectedRecipe = listBox1.SelectedItem as Recipe;
            if (selectedRecipe == null) return;

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = selectedRecipe.Ingredients;


            textBox2.Text = selectedRecipe.name;
            comboBox1.Text = selectedRecipe.category;
            textBox1.Text = selectedRecipe.instruction;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            hrec.SaveXML("c:/!/recipes.xml", recipesBinding);
            MessageBox.Show("Data saved to XML file");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Recipe selected = listBox1.SelectedItem as Recipe;
            if (selected == null) return;

            using (Form2 f = new Form2(selected))
            {
                f.ShowDialog();

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Recipe selected = listBox1.SelectedItem as Recipe;
            if (selected == null) return;

            var result = MessageBox.Show("Do you really wish to delete " + selected.name + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                recipesBinding.Remove(selected);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string search = textBox3.Text.ToLower();

            var filtered = recipesBinding
                .Where(r => r.name.ToLower().Contains(search))
                .ToList();

            listBox1.DataSource = null;
            listBox1.DataSource = filtered;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
    

