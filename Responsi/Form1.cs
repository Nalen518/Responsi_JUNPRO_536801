using System.Data;


namespace Responsi
{
    public partial class Form1 : Form
    {
        private readonly Database db = new Database();
        private int? selectedId;


        public Form1()
        {
            InitializeComponent();
            dg_display.CellClick += dg_display_CellClick;
        }


        private void Form1_Load(object? sender, EventArgs e)
        {
            cb_kontrak.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            Run(() =>
            {
                cb_project.DisplayMember = "project_name";
                cb_project.ValueMember = "id_project";
                cb_project.DataSource = db.GetProjects();
                RefreshData();
            });
        }


        private void RefreshData()
        {
            DataTable table = db.GetDevelopers();
            table.Columns.Add("score", typeof(decimal));
            table.Columns.Add("total_salary", typeof(decimal));
            foreach (DataRow row in table.Rows)
            {
                Developer d = FromRow(row);
                row["score"] = d.CalculateScore();          
                row["total_salary"] = d.CalculateSalary();  
            }
            dg_display.DataSource = table;
            dg_display.Columns["id_dev"]!.Visible = false;
            dg_display.Columns["id_project"]!.Visible = false;
            dg_display.Columns["dev_name"]!.HeaderText = "Developer Name";
            dg_display.Columns["contract_status"]!.HeaderText = "Contract Status";
            dg_display.Columns["project_name"]!.HeaderText = "Project";
            dg_display.Columns["features_completed"]!.HeaderText = "Features Done";
            dg_display.Columns["bug_count"]!.HeaderText = "Bug Count";
            dg_display.Columns["score"]!.HeaderText = "Score";
            dg_display.Columns["score"]!.DefaultCellStyle.Format = "N0";
            dg_display.Columns["total_salary"]!.HeaderText = "Total Salary";
            dg_display.Columns["total_salary"]!.DefaultCellStyle.Format = "N0";
            dg_display.ClearSelection();
            selectedId = null;
        }


        private static Developer FromRow(DataRow row) => Developer.Create(
            (string)row["contract_status"], (string)row["dev_name"],
            (int)row["features_completed"], (int)row["bug_count"]);


        // Total salary of one project must not be more than its budget
        private void CheckBudget(int projectId, Developer candidate, int? editingId)
        {
            decimal total = candidate.CalculateSalary();
            foreach (DataRow row in db.GetDevelopers().Rows)
            {
                if ((int)row["id_project"] != projectId) continue;
                if (editingId == (int)row["id_dev"]) continue; // do not count the old data twice
                total += FromRow(row).CalculateSalary();
            }


            decimal budget = (decimal)((DataRowView)cb_project.SelectedItem!)["budget"];
            if (total > budget)
                throw new InvalidOperationException(
                    $"Budget shortfall. Total salary would be Rp{total:N0}, budget is Rp{budget:N0}.");
        }


        private void Run(Action action)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }


        private Developer ReadDeveloper()
        {
            if (cb_kontrak.SelectedItem is not string status)
                throw new ArgumentException("Choose a contract status.");
            if (!int.TryParse(tb_feature.Text, out int features) || !int.TryParse(tb_bugs.Text, out int bugs))
                throw new ArgumentException("Features and bugs must be whole numbers.");


            return Developer.Create(status, tb_name.Text, features, bugs);
        }


        private int ReadProject() =>
            cb_project.SelectedValue is int id ? id : throw new ArgumentException("Choose a project.");


        private void ClearInputs()
        {
            tb_name.Clear();
            tb_feature.Clear();
            tb_bugs.Clear();
            cb_kontrak.SelectedIndex = -1;
        }


        private void dg_display_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dg_display.Rows[e.RowIndex];
            selectedId = (int)row.Cells["id_dev"].Value;
            tb_name.Text = (string)row.Cells["dev_name"].Value;
            cb_kontrak.SelectedItem = (string)row.Cells["contract_status"].Value;
            cb_project.SelectedValue = (int)row.Cells["id_project"].Value;
            tb_feature.Text = row.Cells["features_completed"].Value.ToString();
            tb_bugs.Text = row.Cells["bug_count"].Value.ToString();
        }


        private void bt_insert_Click(object? sender, EventArgs e) => Run(() =>
        {
            int project = ReadProject();
            Developer d = ReadDeveloper();
            CheckBudget(project, d, null);
            db.Insert(project, d);
            RefreshData();
            ClearInputs();
        });


        private void bt_update_Click(object? sender, EventArgs e) => Run(() =>
        {
            if (selectedId is not int id) throw new ArgumentException("Click a row first.");
            int project = ReadProject();
            Developer d = ReadDeveloper();
            CheckBudget(project, d, id);
            db.Update(id, project, d);
            RefreshData();
            ClearInputs();
        });


        private void bt_delete_Click(object? sender, EventArgs e) => Run(() =>
        {
            if (selectedId is not int id) throw new ArgumentException("Click a row first.");
            if (MessageBox.Show("Delete this developer?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            db.Delete(id);
            RefreshData();
            ClearInputs();
        });
    }
}
