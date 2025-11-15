using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace To_Do_List_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
     

        void AddNewNode()
        {
            TreeNode NewNode = new TreeNode(textBox1.Text);
            ToDoList.Nodes.Add(NewNode);

        }
        void Reset()
        {
            textBox1.Text = "";
            textBox1.Focus();
        }

        
        int NumberOfCheckedItems()
        {
            if (ToDoList.Nodes.Count == 0) return 0;

            int Number = 0;

            for(int i=0;i< ToDoList.Nodes.Count;i++)
            {
                if (ToDoList.Nodes[i].Checked) Number++;
            }

            return Number;
        }


        void UpdateProgressBar()
        {
            int CheckedItems = NumberOfCheckedItems();
            progressBar1.Maximum = ToDoList.Nodes.Count;


            Thread.Sleep(500);
            progressBar1.Value = CheckedItems;

            if (progressBar1.Maximum == 0) progressBar1.Maximum = 1;

            lblProgress.Text=(int)(((float) CheckedItems/ progressBar1.Maximum ) *100)+"%";

            progressBar1.Refresh();
            lblProgress.Refresh();
        }
    
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddNewNode();
            Reset();
            UpdateProgressBar();
        }

       
 
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
                btnAdd.Enabled = true;

            else
                btnAdd.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate
            {
                textBox1.Focus();
            });
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (ToDoList.Nodes.Count == 0 ) return;

            if(ToDoList.SelectedNode == null)
            {
                MessageBox.Show("Select an item to Delete");
                return;
            }

            ToDoList.SelectedNode.Remove();
            UpdateProgressBar();
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            ToDoList.Nodes.Clear();
            UpdateProgressBar();
            Reset();
        }

        private void ToDoList_AfterCheck(object sender, TreeViewEventArgs e)
        {
            UpdateProgressBar();
        }

       
    }
}
