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

        public TreeNode NodeToEdit;
     
        void AddNewNode()
        {

            TreeNode NewNode = new TreeNode(txtTask.Text);
            tvToDoList.Nodes.Add(NewNode);
            Reset();
            UpdateProgressBar();

        }
        void Reset()
        {
            txtTask.Text = "";
            txtTask.Focus();
        }

        
        int NumberOfCheckedItems()
        {
            if (tvToDoList.Nodes.Count == 0) return 0;

            int Number = 0;

            for(int i=0;i< tvToDoList.Nodes.Count;i++)
            {
                if (tvToDoList.Nodes[i].Checked) Number++;
            }

            return Number;
        }


        void UpdateProgressBar()
        {
            int CheckedItems = NumberOfCheckedItems();

            progressBar1.Maximum = tvToDoList.Nodes.Count;
            progressBar1.Value = CheckedItems;

            if (progressBar1.Maximum == 0) progressBar1.Maximum = 1;

            lblProgress.Text=(int)(((float) CheckedItems/ progressBar1.Maximum ) *100)+"%";
  
        }

    
        void Edit()
        {
            EditTask frmEditTask = new EditTask();
            frmEditTask.txtEditTask.Text = NodeToEdit.Text;
            if (frmEditTask.ShowDialog() == DialogResult.OK)
            {
                NodeToEdit.Text = frmEditTask.EditName;
              
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddNewNode();
         
        }

       
 
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtTask.Text.Trim()))
                btnAdd.Enabled = true;
           
  
            else
                btnAdd.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate
            {
                txtTask.Focus();
            });
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (tvToDoList.Nodes.Count == 0 ) return;

            if(tvToDoList.SelectedNode == null)
            {
                MessageBox.Show("Select an item to Delete");
                return;
            }

            tvToDoList.SelectedNode.Remove();
            UpdateProgressBar();
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            tvToDoList.Nodes.Clear();
            UpdateProgressBar();
            Reset();
        }

        private void ToDoList_AfterCheck(object sender, TreeViewEventArgs e)
        {
            UpdateProgressBar();
        }

       
        private void deleteTaskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tvToDoList.SelectedNode.Remove();
            UpdateProgressBar();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (tvToDoList.SelectedNode == null)
                e.Cancel=true;
            else
            {
                //check if selected node is already checked 
                if (tvToDoList.SelectedNode.Checked)
                    markAsDoneToolStripMenuItem.Enabled = false;
                else
                    markAsDoneToolStripMenuItem.Enabled = true;
            }
          
        }

        private void markAsDoneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tvToDoList.SelectedNode.Checked) return;

            tvToDoList.SelectedNode.Checked = true;
            UpdateProgressBar();
        }

        private void editTaskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tvToDoList.SelectedNode == null) return;

            NodeToEdit = tvToDoList.SelectedNode;

            Edit();
        }

       
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtTask.Text.Trim()) && e.KeyCode == Keys.Enter)
            {
                AddNewNode();
            }
        }
    }
}
