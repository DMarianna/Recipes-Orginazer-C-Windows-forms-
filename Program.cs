using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;


namespace Recipes
{

    public class Recipe
    {
        public int index { get; set; }
        public string name { get; set; }
        public string category { get; set; }
        public string instruction { get; set; }
        public List<Ingredients> Ingredients { get; set; } = new();


        public override string ToString()
        {
            return name;
        }
    }

    public class Ingredients
    {
        public int index;
        public int seq_no;
        public string name { get; set; }
        public double qty { get; set; }
        public string uom { get; set; }
    }


    public class HandleRecipes
    {
        public List<Recipe> rec = new List<Recipe>();
        public List<Ingredients> ing = new List<Ingredients>();


        public int countR = 0;
        public int countI = 0;

        

        int i,j = 0;


  
        public void LoadXML(string filename)
        {
            i = 0;
            j = 0;
            
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(filename);
            XmlNodeList recipeNodes = xmlDoc.SelectNodes("//RECIPE");

            foreach (XmlNode recipeNode in recipeNodes)
            {
                Recipe r = new Recipe();
                r.index = Convert.ToInt32(recipeNode.SelectSingleNode("INDEX").InnerText);
                r.name = recipeNode.SelectSingleNode("NAME").InnerText;
                r.category = recipeNode.SelectSingleNode("CATEGORY").InnerText;
                r.instruction = recipeNode.SelectSingleNode("INSTRUCTION").InnerText;
                i = 0;
                XmlNodeList ingredientNodes = recipeNode.SelectNodes("INGREDIENTS");
                foreach (XmlNode ingNode in ingredientNodes)
                {
                    i++;
                    Ingredients ing = new Ingredients();
                    ing.index = int.Parse(ingNode["INDEX"].InnerText);
                    ing.seq_no = i;
                    ing.name = ingNode["NAME"].InnerText;
                    ing.qty = double.Parse(ingNode["QUANTITY"].InnerText);
                    ing.uom = ingNode["UOM"].InnerText;
                   
                    r.Ingredients.Add(ing);
                }
                rec.Add(r);  
            }
        } // LoadXML


        public void SaveXML(string fileName, IEnumerable<Recipe> recipes)
        {
            XmlDocument doc = new XmlDocument();

            XmlElement root = doc.CreateElement("RECIPES");
            doc.AppendChild(root);

            foreach (Recipe r in recipes)
            {
                XmlElement recipeNode = doc.CreateElement("RECIPE");
                root.AppendChild(recipeNode);

                XmlElement index = doc.CreateElement("INDEX");
                index.InnerText = r.index.ToString();
                recipeNode.AppendChild(index);

                XmlElement name = doc.CreateElement("NAME");
                name.InnerText = r.name;
                recipeNode.AppendChild(name);

                XmlElement category = doc.CreateElement("CATEGORY");
                category.InnerText = r.category;
                recipeNode.AppendChild(category);

                XmlElement instruction = doc.CreateElement("INSTRUCTION");
                instruction.InnerText = r.instruction;
                recipeNode.AppendChild(instruction);

                foreach (Ingredients ing in r.Ingredients)
                {
                    XmlElement ingNode = doc.CreateElement("INGREDIENTS");
                    recipeNode.AppendChild(ingNode);

                    XmlElement ingIndex = doc.CreateElement("INDEX");
                    ingIndex.InnerText = ing.seq_no.ToString();
                    ingNode.AppendChild(ingIndex);

                    XmlElement ingName = doc.CreateElement("NAME");
                    ingName.InnerText = ing.name;
                    ingNode.AppendChild(ingName);

                    XmlElement qty = doc.CreateElement("QUANTITY");
                    qty.InnerText = ing.qty.ToString();
                    ingNode.AppendChild(qty);

                    XmlElement uom = doc.CreateElement("UOM");
                    uom.InnerText = ing.uom;
                    ingNode.AppendChild(uom);
                }
            }

            doc.Save(fileName);
        }

    } // Handle Recipes





    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form3());
        }
    }
}
