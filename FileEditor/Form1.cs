using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FileEditor
{
    public partial class Form1 : Form
    {
        StreamWriter fileWriter;

        public Form1()
        {
            InitializeComponent();
        }

        private void selectFileBtn_Click(object sender, EventArgs e)
        {
            DialogResult result;
            string fileName;

            var filePicked = new SaveFileDialog();

            filePicked.CheckFileExists = false;
            result = filePicked.ShowDialog();
            fileName = filePicked.FileName;

            selectedFileLbl.Text = fileName;

            if (result == DialogResult.OK)
            {
                if (string.IsNullOrEmpty(fileName))
                {
                    MessageBox.Show("Invalid File Name or Path", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    try
                    {
                        FileStream stream = new FileStream(fileName, FileMode.Append, FileAccess.Write);
                        fileWriter = new StreamWriter(stream);

                        addBtn.Enabled = true;
                        selectFileBtn.Enabled = false;
                        saveBtn.Enabled = true;
                        loadBtn.Enabled = true;

                    }
                    catch (IOException)
                    {
                        MessageBox.Show("Error opening the specified file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        fileWriter.Close();

                        addBtn.Enabled = false;
                        selectFileBtn.Enabled = true;
                        saveBtn.Enabled = false;
                        loadBtn.Enabled = false;
                    }
                }
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string firstName = firstNameTB.Text;
                string lastName = lastNameTB.Text;

                fileWriter.WriteLine($"{lastName}, {firstName}");

                firstNameTB.Text = "";
                lastNameTB.Text = "";

                firstNameTB.Focus();
            }
            catch (Exception)
            {
                MessageBox.Show("Error writing to specified file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                fileWriter.Close();

                addBtn.Enabled=false;
                selectFileBtn.Enabled=true;
                saveBtn.Enabled=false;
                loadBtn.Enabled=false;
            }
            catch(Exception)
            {
                MessageBox.Show("Cannot close file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void loadBtn_Click(object sender, EventArgs e)
        {
            string filePath = selectedFileLbl.Text;
            peopleListBox.Items.Clear();
            fileWriter.Close();

            try
            {
                StreamReader reader = new StreamReader(filePath);
                string currentLine = "";

                while((currentLine =  reader.ReadLine()) != null)
                {
                    int indexOfComma = currentLine.IndexOf(',');
                    string output = currentLine.Substring(indexOfComma+1) +" "+ currentLine.Substring(0, indexOfComma);
                    peopleListBox.Items.Add(output);
                }
                reader.Close();

                addBtn.Enabled = false;
                selectFileBtn.Enabled = true;
                saveBtn.Enabled = false;
                loadBtn.Enabled = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Cannot read file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
