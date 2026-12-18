using System;
using System.Data;
using System.Windows.Forms;

namespace Paldogs
{
    public partial class PALDOGS : Form
    {
        DataTable table = new DataTable();
        int idx = -1;

        public PALDOGS()
        {
            InitializeComponent();
            this.Load -= Form1_Load;
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            table.Columns.Clear();
            table.Columns.Add("Venue");
            table.Columns.Add("Event Code");
            table.Columns.Add("Event Date");
            table.Columns.Add("Organizer");
            table.Columns.Add("Title");
            table.Columns.Add("Status");
            table.Columns.Add("Capacity");
            table.Columns.Add("Registered");

            dataGridView1.AutoGenerateColumns = false;
            ResultTable();
            dataGridView1.DataSource = table;

            dataGridView1.CellClick -= dataGrid;
            dataGridView1.CellClick += dataGrid;

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Planned");
            comboBox1.Items.Add("Open");
            comboBox1.Items.Add("Full");
            comboBox1.Items.Add("Completed");
            comboBox1.Items.Add("Cancelled");
        }

        void ResultTable()
        {
            if (dataGridView1.Columns.Count == 0) return;

            string[] fields =
            {
                "Venue", "Event Code", "Event Date", "Organizer",
                "Title", "Status", "Capacity", "Registered"
            };

            for (int i = 0; i < dataGridView1.Columns.Count && i < fields.Length; i++)
            {
                dataGridView1.Columns[i].DataPropertyName = fields[i];
                if (string.IsNullOrEmpty(dataGridView1.Columns[i].Name))
                    dataGridView1.Columns[i].Name = fields[i];
            }
        }

       
        private void addButton(object sender, EventArgs e)
        {
            if (textBox2.Text.Trim() == "" || textBox4.Text.Trim() == "")
            {
                MessageBox.Show("Enter Event Code and Event Main.");
                return;
            }

            if (numericUpDown1.Value > 0 && numericUpDown2.Value > numericUpDown1.Value)
            {
                MessageBox.Show("Registered is more than capacity.");
                return;
            }

            DataRow r = table.NewRow();
            r["Venue"] = textBox3.Text.Trim();
            r["Event Code"] = textBox2.Text.Trim();
            r["Event Date"] = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            r["Organizer"] = textBox5.Text.Trim();
            r["Title"] = textBox4.Text.Trim();
            r["Status"] = comboBox1.Text;
            r["Capacity"] = numericUpDown1.Value;
            r["Registered"] = numericUpDown2.Value;
            table.Rows.Add(r);

            resetInputs();
        }
        private void updateButton(object sender, EventArgs e)
        {
            if (idx < 0 || idx >= table.Rows.Count)
            {
                MessageBox.Show("Select a row first.");
                return;
            }

            table.Rows[idx]["Venue"] = textBox3.Text.Trim();
            table.Rows[idx]["Event Code"] = textBox2.Text.Trim();
            table.Rows[idx]["Event Date"] = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            table.Rows[idx]["Organizer"] = textBox5.Text.Trim();
            table.Rows[idx]["Title"] = textBox4.Text.Trim();
            table.Rows[idx]["Status"] = comboBox1.Text;
            table.Rows[idx]["Capacity"] = numericUpDown1.Value;
            table.Rows[idx]["Registered"] = numericUpDown2.Value;

            resetInputs();
        }

        private void deleteButton(object sender, EventArgs e)
        {
            if (idx < 0 || idx >= table.Rows.Count)
            {
                MessageBox.Show("Select a row to delete.");
                return;
            }

            if (MessageBox.Show("Delete this?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                table.Rows.RemoveAt(idx);
                resetInputs();
            }
        }

        private void clearButton(object sender, EventArgs e)
        {
            resetInputs();
        }

        private void searchButton(object sender, EventArgs e)
        {
            string s = textBox1.Text.Trim().Replace("'", "''");
            if (s == "")
                table.DefaultView.RowFilter = "";
            else
                table.DefaultView.RowFilter =
                    "[Event Code] LIKE '%" + s + "%' OR Title LIKE '%" + s + "%' OR Venue LIKE '%" + s + "%' OR Organizer LIKE '%" + s + "%'";
        }

        private void dataGrid(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row.DataBoundItem is DataRowView drv)
                idx = table.Rows.IndexOf(drv.Row);
            else
                idx = e.RowIndex;

            textBox3.Text = row.Cells[0].Value?.ToString() ?? "";
            textBox2.Text = row.Cells[1].Value?.ToString() ?? "";
            textBox5.Text = row.Cells[3].Value?.ToString() ?? "";
            textBox4.Text = row.Cells[4].Value?.ToString() ?? "";
            comboBox1.Text = row.Cells[5].Value?.ToString() ?? "";

            DateTime d;
            if (DateTime.TryParse(row.Cells[2].Value?.ToString(), out d))
                dateTimePicker1.Value = d;

            decimal n;
            if (decimal.TryParse(row.Cells[6].Value?.ToString(), out n))
                numericUpDown1.Value = n;
            if (decimal.TryParse(row.Cells[7].Value?.ToString(), out n))
                numericUpDown2.Value = n;
        }

        void resetInputs()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            idx = -1;
            table.DefaultView.RowFilter = "";
        }


        private void eventName(object sender, EventArgs e) { } 
        private void registered(object sender, EventArgs e) { } 
        private void searchEvent(object sender, EventArgs e) { } 
        private void eventCodeTxt(object sender, EventArgs e) { } 
        private void date(object sender, EventArgs e) { } 
        private void eventNameTxt(object sender, EventArgs e) { } 
        private void venueTxt(object sender, EventArgs e) { } 
        private void orgTxt(object sender, EventArgs e) { } 
        private void dateTxt(object sender, EventArgs e) { }  
        private void statusTxt(object sender, EventArgs e) { } 
        private void status(object sender, EventArgs e) { } 
        private void reg(object sender, EventArgs e) { } 
        private void search(object sender, EventArgs e) { } 
        private void status1(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox2_Enter_1(object sender, EventArgs e) { }
    }
}



