namespace modestov14_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string primer = textBox1.Text;
            int openscob = 0;
            if (!primer.Contains('(') || !primer.Contains(')'))
            {
                MessageBox.Show("В примере нет скобок");
                return;
            }
            
            if (!string.IsNullOrWhiteSpace(primer))
            {
                File.WriteAllText("primer1.txt", primer);
                bool estOshibka = false;
                for (int i = 0; i < primer.Length; i++)
                {
                    char c = primer[i];

                    if (c == '(')
                    {
                        openscob++; 
                    }
                    else if (c == ')')
                    {
                        openscob--; 
                    }

                    
                    if (openscob < 0)
                    {
                        MessageBox.Show($"Ошибка! Лишняя закрывающая скобка ) на позиции {i + 1}");
                        estOshibka = true;
                        break; 
                    }
                }

              
                if (!estOshibka)
                {
                    if (openscob > 0)
                    {
                        MessageBox.Show($"Ошибка! Не хватает {openscob} закрывающих скобок )");
                    }
                    else if (openscob == 0)
                    {
                        MessageBox.Show("Скобки сбалансированы правильно!");
                    }
                }
            }
           
            else { MessageBox.Show("введите пример!"); }
   
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
