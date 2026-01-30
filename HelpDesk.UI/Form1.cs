using HelpDesk.BLL;
using HelpDesk.DAL;
using HelpDesk.Model;
using HelpDesk.DTO;

namespace HelpDesk.UI
{
    public partial class Form1 : Form
    {
        private readonly ITicketService _ticketService;
        private readonly ITicketCategoryRepository _ticketCategoryRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public Form1(
            ITicketService ticketService,
            ITicketCategoryRepository ticketCategoryRepository,
            IEmployeeRepository employeeRepository)
        {
            InitializeComponent();
            _ticketService = ticketService;
            _ticketCategoryRepository = ticketCategoryRepository;
            _employeeRepository = employeeRepository;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDefaultValues();
            LoadTickets();
        }

        private void LoadDefaultValues()
        {
            cmbCategory.DataSource = _ticketCategoryRepository.GetAll();
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";

            cmbAssignedTo.DataSource = _employeeRepository.GetAll();
            cmbAssignedTo.DisplayMember = "FullName";
            cmbAssignedTo.ValueMember = "Id";

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "New", "In Progress", "Resolved", "Closed" });
            cmbStatus.SelectedIndex = 0;
        }

        private void LoadTickets()
        {
            dgTickets.AutoGenerateColumns = true;
            dgTickets.DataSource = _ticketService.GetAll(null, null, null).ToList();
            dgTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgTickets.ReadOnly = true;
            dgTickets.AllowUserToAddRows = false;
        }

        private void btnCreateTicket_Click(object sender, EventArgs e)
        {
            var ticket = new Model.Ticket
            {
                IssueTitle = txtIssueTitle.Text.Trim(),
                Description = txtDescription.Text,
                CategoryId = (int)cmbCategory.SelectedValue,
                AssignedEmployeeId = Convert.ToInt32(cmbAssignedTo.SelectedValue),
                Status = cmbStatus.Text
            };

            var result = _ticketService.Add(ticket);
            MessageBox.Show(result.message);

            if (result.isOk)
                LoadTickets();
        }


        private void btnDeleleteTicket_Click(object sender, EventArgs e)
        {
            if (dgTickets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a ticket to delete.");
                return;
            }

            if (chkConfirmDelete.Checked)
            {
                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this ticket?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (confirm != DialogResult.Yes)
                    return;
            }

            var ticket = (DTO.Ticket)dgTickets.SelectedRows[0].DataBoundItem;
            var result = _ticketService.Delete(ticket.Id);

            MessageBox.Show(result.message);

            if (result.isOk)
                LoadTickets();
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (dgTickets.Rows.Count == 0)
                return;

            var confirm = MessageBox.Show(
                "Delete ALL tickets?",
                "Confirm",
                MessageBoxButtons.YesNo);

            if (confirm != DialogResult.Yes)
                return;

            var result = _ticketService.DeleteAll();
            MessageBox.Show(result.message);
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            string? status = cmbFilterStatus.Text == "All" ? null : cmbFilterStatus.Text;
            int? category = cmbFilterCategory.Text == "All"
                ? null
                : (int?)cmbFilterCategory.SelectedValue;

            string? keyword = txtResolution.Text.Trim();
            if (keyword.Length > 100)
            {
                MessageBox.Show("Keyword too long.");
                return;
            }

            dgTickets.DataSource = _ticketService.GetAll(status, category, keyword);
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            LoadTickets();
        }
        private void btnUpdateTicket_Click_1(object sender, EventArgs e)
        {
            if (dgTickets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a ticket to update.");
                return;
            }

            var selected = (DTO.Ticket)dgTickets.SelectedRows[0].DataBoundItem;

            var ticket = new Model.Ticket
            {
                Id = selected.Id,
                IssueTitle = txtIssueTitle.Text.Trim(),
                Description = txtDescription.Text,
                CategoryId = (int)cmbCategory.SelectedValue,
                AssignedEmployeeId = Convert.ToInt32(cmbAssignedTo.SelectedValue),
                Status = cmbStatus.Text
            };

            var result = _ticketService.Update(ticket);
            MessageBox.Show(result.message);

            if (result.isOk)
                LoadTickets();
        }
        private void dgTickets_SelectionChanged(object sender, EventArgs e)
        {
            if (dgTickets.SelectedRows.Count == 0)
                return;

            var selected = (DTO.Ticket)dgTickets.SelectedRows[0].DataBoundItem;

            txtIssueTitle.Text = selected.IssueTitle;
            txtDescription.Text = selected.Description;

            cmbCategory.SelectedIndex =
                cmbCategory.FindStringExact(selected.Category);

            cmbAssignedTo.SelectedIndex =
                cmbAssignedTo.FindStringExact(selected.AssignedEmployee);

            cmbStatus.SelectedItem = selected.Status;
        }
    }
}
