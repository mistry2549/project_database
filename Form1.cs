using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace event_management_app
{
    public partial class Form1 : Form
    {
        // ==========================================
        // ตัวแปรส่วนกลาง (Global Variables)
        // ==========================================
        Panel pnlWelcome = new Panel();
        Panel pnlRole = new Panel();
        Panel pnlClient = new Panel();
        Panel pnlLogin = new Panel();
        Panel pnlAdmin = new Panel();

        Panel pnlAdminOverview = new Panel();
        Panel pnlAdminStaff = new Panel();
        Panel pnlAdminVendors = new Panel();
        Panel pnlAdminSettings = new Panel();

        DataGridView dgvPending; 
        Label lblAdminHeaderTitle = new Label(); 

        Color bgBase = Color.FromArgb(30, 30, 46);     
        Color bgCard = Color.FromArgb(39, 41, 61);     
        Color bgSidebar = Color.FromArgb(20, 20, 32);  
        Color textWhite = Color.White;
        Color textMuted = Color.FromArgb(140, 140, 160); 
        Color accentBlue = Color.FromArgb(52, 114, 247); 
        Color successGreen = Color.FromArgb(40, 167, 69);
        Color dangerRed = Color.FromArgb(220, 53, 69);
        Color inputBg = Color.FromArgb(55, 55, 75); 
        Color gridLineColor = Color.FromArgb(55, 55, 70); 

        // ⚠️ อย่าลืมแก้รหัสผ่าน Database ให้ตรงกับเครื่องคุณนะครับ
        string connectionString = "server=localhost;user=root;database=event_management;port=3306;password=;";

        public Form1()
        {
            InitializeComponent();
            this.Text = "Event Management System (Modern Dark)";
            this.WindowState = FormWindowState.Maximized; 
            InitializeCustomUI();
        }

        private void InitializeCustomUI()
        {
            Panel[] mainPanels = { pnlWelcome, pnlRole, pnlClient, pnlLogin, pnlAdmin };
            foreach (var pnl in mainPanels)
            {
                pnl.Dock = DockStyle.Fill;
                pnl.BackColor = bgBase; 
                pnl.Visible = false;
                this.Controls.Add(pnl);
            }

            Action<Panel> ShowMainScreen = (targetPanel) => {
                foreach (var pnl in mainPanels) pnl.Visible = false;
                targetPanel.Visible = true;
                targetPanel.BringToFront();
            };

            SetupWelcomeScreen(ShowMainScreen);
            SetupRoleScreen(ShowMainScreen);
            SetupClientScreen(ShowMainScreen); 
            SetupLoginScreen(ShowMainScreen); 

            // ==========================================
            // Admin Dashboard Header & Sidebar
            // ==========================================
            Panel adminHeader = new Panel() { Height = 60, Dock = DockStyle.Top, BackColor = bgCard };
            pnlAdmin.Controls.Add(adminHeader);

            Button btnToggleMenu = new Button() { Text = "☰", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = textWhite, Dock = DockStyle.Left, Width = 60, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnToggleMenu.FlatAppearance.BorderSize = 0;
            adminHeader.Controls.Add(btnToggleMenu);

            lblAdminHeaderTitle.Text = "Admin Workspace"; 
            lblAdminHeaderTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold); 
            lblAdminHeaderTitle.ForeColor = textWhite; 
            lblAdminHeaderTitle.Location = new Point(70, 15); 
            lblAdminHeaderTitle.AutoSize = true;
            adminHeader.Controls.Add(lblAdminHeaderTitle);

            Panel adminSidebar = new Panel() { Width = 280, BackColor = bgSidebar, Visible = false };
            pnlAdmin.Controls.Add(adminSidebar);
            
            pnlAdmin.Resize += (s, e) => {
                adminSidebar.Location = new Point(0, adminHeader.Height);
                adminSidebar.Height = pnlAdmin.Height - adminHeader.Height;
            };

            btnToggleMenu.Click += (s, e) => {
                adminSidebar.Visible = !adminSidebar.Visible;
                if (adminSidebar.Visible) adminSidebar.BringToFront(); 
            };

            Panel adminContent = new Panel() { Dock = DockStyle.Fill, BackColor = bgBase };
            pnlAdmin.Controls.Add(adminContent);
            adminHeader.SendToBack(); adminContent.BringToFront(); 

            Panel[] adminSubPanels = { pnlAdminOverview, pnlAdminStaff, pnlAdminVendors, pnlAdminSettings };
            foreach (var subPnl in adminSubPanels)
            {
                subPnl.Dock = DockStyle.Fill;
                subPnl.BackColor = bgBase;
                subPnl.Visible = false;
                adminContent.Controls.Add(subPnl);
            }

            Action<Panel> ShowAdminMenu = (targetSubPanel) => {
                foreach (var subPnl in adminSubPanels) subPnl.Visible = false;
                targetSubPanel.Visible = true;
                targetSubPanel.BringToFront();
                adminSidebar.Visible = false; 
            };

            Button btnMenuOverview = CreateAdminMenuButton("📊 Overview & Approvals", 20);
            Button btnMenuStaff = CreateAdminMenuButton("👥 Staff & Assignments", 80);
            Button btnMenuVendors = CreateAdminMenuButton("🏢 Vendors & Expenses", 140);
            Button btnMenuSettings = CreateAdminMenuButton("⚙️ System Settings", 200);

            adminSidebar.Controls.Add(btnMenuOverview);
            adminSidebar.Controls.Add(btnMenuStaff);
            adminSidebar.Controls.Add(btnMenuVendors);
            adminSidebar.Controls.Add(btnMenuSettings);

            Button btnLogout = new Button() { Text = "⬅ LOGOUT", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = dangerRed, BackColor = bgSidebar, Dock = DockStyle.Bottom, Height = 60, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLogout.FlatAppearance.BorderSize = 0;
            adminSidebar.Controls.Add(btnLogout);

            btnMenuOverview.Click += (s, e) => ShowAdminMenu(pnlAdminOverview);
            btnMenuStaff.Click += (s, e) => ShowAdminMenu(pnlAdminStaff);
            btnMenuVendors.Click += (s, e) => ShowAdminMenu(pnlAdminVendors);
            btnMenuSettings.Click += (s, e) => ShowAdminMenu(pnlAdminSettings);
            btnLogout.Click += (s, e) => {
                lblAdminHeaderTitle.Text = "Admin Workspace"; 
                ShowMainScreen(pnlWelcome);
            };

            // ==========================================
            // 5.1 Overview (Pending Event Requests)
            // ==========================================
            // ==========================================
            // 5.1 Overview (จัดการคิวงานและสถานะ)
            // ==========================================
            pnlAdminOverview.Controls.Clear();
            Label lblOverviewTitle = new Label() { Text = "Event Requests Management", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = textWhite, Location = new Point(40, 30), AutoSize = true };
            pnlAdminOverview.Controls.Add(lblOverviewTitle);

            // 🌟 สร้าง Dropdown ตัวกรองสถานะ
            Label lblFilter = new Label() { Text = "Filter by Status:", ForeColor = textMuted, Font = new Font("Segoe UI", 12), Location = new Point(40, 95), AutoSize = true };
            pnlAdminOverview.Controls.Add(lblFilter);

            ComboBox cmbFilterStatus = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 12), Location = new Point(185, 95), Width = 200, BackColor = inputBg, ForeColor = textWhite, FlatStyle = FlatStyle.Flat };
            cmbFilterStatus.Items.AddRange(new string[] { "All", "Pitching", "Preparing", "Ongoing", "Completed", "Cancelled" });
            cmbFilterStatus.SelectedIndex = 0; // ตั้งค่าเริ่มต้นเป็นดูทั้งหมด (All)
            pnlAdminOverview.Controls.Add(cmbFilterStatus);

            Button btnRefresh = new Button() { Text = "🔄 Refresh Data", Size = new Size(180, 40), BackColor = accentBlue, ForeColor = textWhite, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnRefresh.FlatAppearance.BorderSize = 0; pnlAdminOverview.Controls.Add(btnRefresh);

            // 🌟 ตารางข้อมูล (จัดไว้ครึ่งบน)
            dgvPending = CreateStyledDataGrid();
            dgvPending.Location = new Point(40, 150);
            pnlAdminOverview.Controls.Add(dgvPending);

            // 🌟 แผงปุ่มเปลี่ยนสถานะ (จัดไว้ครึ่งล่าง)
            Label lblActionTitle = new Label() { Text = "Change Status For Selected Event:", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = accentBlue, AutoSize = true };
            pnlAdminOverview.Controls.Add(lblActionTitle);

            FlowLayoutPanel flpStatusButtons = new FlowLayoutPanel() { Width = 900, Height = 60 };
            pnlAdminOverview.Controls.Add(flpStatusButtons);

            Button CreateStatusBtn(string text, Color bg, string statusValue) {
                Button btn = new Button() { Text = text, Size = new Size(150, 45), BackColor = bg, ForeColor = textWhite, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 10, 0) };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => UpdateEventStatus(statusValue, cmbFilterStatus.SelectedItem.ToString());
                return btn;
            }

            flpStatusButtons.Controls.Add(CreateStatusBtn("📌 Pitching", Color.FromArgb(108, 117, 125), "Pitching"));
            flpStatusButtons.Controls.Add(CreateStatusBtn("⏳ Preparing", accentBlue, "Preparing"));
            flpStatusButtons.Controls.Add(CreateStatusBtn("🚀 Ongoing", Color.FromArgb(23, 162, 184), "Ongoing"));
            flpStatusButtons.Controls.Add(CreateStatusBtn("✅ Completed", successGreen, "Completed"));
            flpStatusButtons.Controls.Add(CreateStatusBtn("❌ Cancelled", dangerRed, "Cancelled"));

            // สั่งให้โหลดข้อมูลใหม่ทันทีที่เปลี่ยน Dropdown หรือกดปุ่ม Refresh
            cmbFilterStatus.SelectedIndexChanged += (s, e) => LoadEventsData(cmbFilterStatus.SelectedItem.ToString());
            btnRefresh.Click += (s, e) => LoadEventsData(cmbFilterStatus.SelectedItem.ToString());

            // 🌟 ระบบคำนวณขนาด (จัดตารางอยู่บน ปุ่มอยู่ล่าง อัตโนมัติเวลาขยายจอ)
            pnlAdminOverview.Resize += (s, e) => {
                btnRefresh.Location = new Point(pnlAdminOverview.Width - 220, 90);
                dgvPending.Width = pnlAdminOverview.Width - 80;
                dgvPending.Height = pnlAdminOverview.Height - 320; // เผื่อพื้นที่ 320px ด้านล่างไว้ให้ปุ่ม
                lblActionTitle.Location = new Point(40, dgvPending.Bottom + 20);
                flpStatusButtons.Location = new Point(40, lblActionTitle.Bottom + 10);
            };

            // เรียกสร้างหน้าย่อยอื่นๆ
            SetupAdminStaffAndVendors(); 
            SetupSystemSettings(ShowMainScreen); 

            ShowMainScreen(pnlWelcome);
        }

        // ==========================================
        // Database Load Data Functions
        // ==========================================
       // ฟังก์ชันใหม่ที่รองรับการกรองสถานะ
        private void LoadEventsData(string statusFilter = "All")
        {
            dgvPending.Columns.Clear();
            dgvPending.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Event ID", FillWeight = 10 });
            dgvPending.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Client Name", FillWeight = 20 });
            dgvPending.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Event Name", FillWeight = 25 });
            dgvPending.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Start Date", FillWeight = 15 });
            dgvPending.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Budget", FillWeight = 15 });
            dgvPending.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Status", FillWeight = 15 });
            dgvPending.Rows.Clear();

            using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                try {
                    conn.Open();
                    string sql = @"SELECT e.event_id, c.company_name, e.event_name, 
                                          DATE_FORMAT(e.start_date, '%d/%m/%Y') as s_date, e.budget, e.status 
                                   FROM events e JOIN clients c ON e.client_id = c.client_id ";
                    
                    // ถ้าระบุสถานะมา ให้เติมคำสั่ง WHERE เข้าไปกรองข้อมูล
                    if (statusFilter != "All") { sql += " WHERE e.status = @status "; }
                    sql += " ORDER BY e.event_id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn)) {
                        if (statusFilter != "All") { cmd.Parameters.AddWithValue("@status", statusFilter); }
                        using (MySqlDataReader reader = cmd.ExecuteReader()) {
                            while (reader.Read()) {
                                string budgetFormat = Convert.ToDecimal(reader["budget"]).ToString("N2");
                                dgvPending.Rows.Add(reader["event_id"], reader["company_name"], reader["event_name"], reader["s_date"], budgetFormat, reader["status"]);
                            }
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void LoadStaffData(DataGridView dgv)
        {
            dgv.Rows.Clear();
            using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                try {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM employees", conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader()) {
                        while (reader.Read()) { dgv.Rows.Add(reader["employee_id"], reader["first_name"], reader["last_name"], reader["department"], reader["role"]); }
                    }
                } catch { }
            }
        }

        private void LoadVendorsData(DataGridView dgv)
        {
            dgv.Rows.Clear();
            using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                try {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM vendors", conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader()) {
                        while (reader.Read()) { dgv.Rows.Add(reader["vendor_id"], reader["vendor_name"], reader["service_type"], reader["contact_info"]); }
                    }
                } catch { }
            }
        }

        private void LoadAdminsData()
        {
            if (pnlAdminSettings.Controls.Find("dgvAdmins", false).Length > 0)
            {
                DataGridView dgv = (DataGridView)pnlAdminSettings.Controls.Find("dgvAdmins", false)[0];
                dgv.Rows.Clear();
                using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                    try {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("SELECT admin_id, username, admin_name FROM admins", conn))
                        using (MySqlDataReader reader = cmd.ExecuteReader()) {
                            while (reader.Read()) { dgv.Rows.Add(reader["admin_id"], reader["username"], reader["admin_name"]); }
                        }
                    } catch { }
                }
            }
        }

        // ==========================================
        // Setup UI Sections
        // ==========================================
        private void SetupWelcomeScreen(Action<Panel> showScreen) {
            Label lblTitle = new Label() { Text = "Event Management", Font = new Font("Segoe UI", 36, FontStyle.Bold), ForeColor = textWhite, AutoSize = true };
            Button btnStart = new Button() { Text = "เริ่มใช้งานระบบ", Font = new Font("Segoe UI", 14, FontStyle.Bold), BackColor = accentBlue, ForeColor = textWhite, Size = new Size(250, 60), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnStart.FlatAppearance.BorderSize = 0; btnStart.Click += (s, e) => showScreen(pnlRole);
            pnlWelcome.Controls.Add(lblTitle); pnlWelcome.Controls.Add(btnStart);
            pnlWelcome.Resize += (s, e) => { lblTitle.Location = new Point((pnlWelcome.Width - lblTitle.Width) / 2, pnlWelcome.Height / 3 - 50); btnStart.Location = new Point((pnlWelcome.Width - btnStart.Width) / 2, lblTitle.Bottom + 60); };
        }

        private void SetupRoleScreen(Action<Panel> showScreen) {
            Label lblRoleTitle = new Label() { Text = "Select Your Role", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = textWhite, AutoSize = true };
            Panel roleContainer = new Panel() { Size = new Size(550, 200) };
            Button btnGoClient = new Button() { Text = "👤\nClient Area", Font = new Font("Segoe UI", 14), BackColor = bgCard, ForeColor = textWhite, Size = new Size(250, 150), Location = new Point(0, 0), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            Button btnGoAdmin = new Button() { Text = "⚙️\nDashboard", Font = new Font("Segoe UI", 14), BackColor = bgCard, ForeColor = textWhite, Size = new Size(250, 150), Location = new Point(300, 0), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnGoClient.FlatAppearance.BorderSize = 0; btnGoAdmin.FlatAppearance.BorderSize = 0;
            btnGoClient.Click += (s, e) => showScreen(pnlClient); btnGoAdmin.Click += (s, e) => showScreen(pnlLogin);
            roleContainer.Controls.Add(btnGoClient); roleContainer.Controls.Add(btnGoAdmin);
            pnlRole.Controls.Add(lblRoleTitle); pnlRole.Controls.Add(roleContainer);
            pnlRole.Resize += (s, e) => { lblRoleTitle.Location = new Point((pnlRole.Width - lblRoleTitle.Width) / 2, 100); roleContainer.Location = new Point((pnlRole.Width - roleContainer.Width) / 2, lblRoleTitle.Bottom + 50); };
        }

        private void SetupClientScreen(Action<Panel> showScreen) {
            Button btnBack = new Button() { Text = "← Back", ForeColor = textWhite, BackColor = bgCard, FlatStyle = FlatStyle.Flat, Size = new Size(100, 40), Location = new Point(30, 30), Cursor = Cursors.Hand };
            btnBack.FlatAppearance.BorderSize = 0; btnBack.Click += (s, e) => showScreen(pnlRole); pnlClient.Controls.Add(btnBack);
            Label lblTitle = new Label() { Text = "Submit New Event Request", Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = textWhite, AutoSize = true }; pnlClient.Controls.Add(lblTitle);
            Panel formContainer = new Panel() { Width = 850, Height = 620, BackColor = bgCard }; pnlClient.Controls.Add(formContainer);
            
            Label lblClientInfo = new Label() { Text = "1. Client Information", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = accentBlue, Location = new Point(20, 20), AutoSize = true }; formContainer.Controls.Add(lblClientInfo);
            TableLayoutPanel tlpClient = new TableLayoutPanel() { Location = new Point(10, 50), Width = 830, AutoSize = true, ColumnCount = 2, RowCount = 2 };
            tlpClient.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f)); tlpClient.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            
            TextBox txtCompany = new TextBox(); TextBox txtContact = new TextBox(); TextBox txtEmail = new TextBox(); TextBox txtPhone = new TextBox();
            AddCustomInput(tlpClient, "Company / Client Name", txtCompany, 0, 0); AddCustomInput(tlpClient, "Contact Person", txtContact, 1, 0); AddCustomInput(tlpClient, "Email", txtEmail, 0, 1); AddCustomInput(tlpClient, "Phone Number", txtPhone, 1, 1); formContainer.Controls.Add(tlpClient);

            Label lblEventInfo = new Label() { Text = "2. Event Details", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = accentBlue, AutoSize = true }; formContainer.Controls.Add(lblEventInfo);
            TableLayoutPanel tlpEvent = new TableLayoutPanel() { Width = 830, AutoSize = true, ColumnCount = 2, RowCount = 3 };
            tlpEvent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f)); tlpEvent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            
            TextBox txtEventName = new TextBox(); ComboBox cmbEventType = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Seminar", "Wedding", "Concert", "Exhibition", "Party", "Other" } }; DateTimePicker dtpStart = new DateTimePicker() { Format = DateTimePickerFormat.Short }; DateTimePicker dtpEnd = new DateTimePicker() { Format = DateTimePickerFormat.Short }; NumericUpDown numBudget = new NumericUpDown() { Maximum = 100000000, DecimalPlaces = 2, ThousandsSeparator = true };
            AddCustomInput(tlpEvent, "Event Name", txtEventName, 0, 0); AddCustomInput(tlpEvent, "Event Type", cmbEventType, 1, 0); AddCustomInput(tlpEvent, "Start Date", dtpStart, 0, 1); AddCustomInput(tlpEvent, "End Date", dtpEnd, 1, 1); AddCustomInput(tlpEvent, "Budget (THB)", numBudget, 0, 2); formContainer.Controls.Add(tlpEvent);

            Button btnSubmit = new Button() { Text = "Submit Request", Size = new Size(300, 50), BackColor = accentBlue, ForeColor = textWhite, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 14, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSubmit.FlatAppearance.BorderSize = 0; formContainer.Controls.Add(btnSubmit);
            
            pnlClient.Resize += (s, e) => { lblTitle.Location = new Point((pnlClient.Width - lblTitle.Width) / 2, 40); formContainer.Location = new Point((pnlClient.Width - formContainer.Width) / 2, lblTitle.Bottom + 30); lblEventInfo.Location = new Point(20, tlpClient.Bottom + 20); tlpEvent.Location = new Point(10, lblEventInfo.Bottom + 10); btnSubmit.Location = new Point((formContainer.Width - btnSubmit.Width) / 2, formContainer.Height - btnSubmit.Height - 30); };

           btnSubmit.Click += (s, e) => {
                // เช็คค่าว่าง
                if(string.IsNullOrWhiteSpace(txtCompany.Text) || string.IsNullOrWhiteSpace(txtEventName.Text) || cmbEventType.SelectedItem == null) { 
                    MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                    return; 
                }

                using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                    try {
                        conn.Open();
                        using (MySqlTransaction tr = conn.BeginTransaction()) {
                            
                            // 1. ยิงข้อมูลลูกค้า
                            string sqlClient = "INSERT INTO clients (company_name, contact_person, email, phone) VALUES (@company, @contact, @email, @phone)";
                            using (MySqlCommand cmd = new MySqlCommand(sqlClient, conn, tr)) {
                                cmd.Parameters.AddWithValue("@company", txtCompany.Text); 
                                cmd.Parameters.AddWithValue("@contact", txtContact.Text); 
                                cmd.Parameters.AddWithValue("@email", txtEmail.Text); 
                                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                                cmd.ExecuteNonQuery();
                            }
                            
                            // 2. ดึงรหัสลูกค้าล่าสุด
                            long generatedClientId = 0;
                            using (MySqlCommand cmdId = new MySqlCommand("SELECT LAST_INSERT_ID()", conn, tr)) { 
                                generatedClientId = Convert.ToInt64(cmdId.ExecuteScalar()); 
                            }
                            
                            // 3. ยิงข้อมูลอีเวนต์ (ตัด status ออก ให้ MySQL เจน Pitching ให้เอง)
                            string sqlEvent = "INSERT INTO events (client_id, event_name, event_type, start_date, end_date, budget) VALUES (@clientId, @eventName, @eventType, @startDate, @endDate, @budget)";
                            using (MySqlCommand cmdEvent = new MySqlCommand(sqlEvent, conn, tr)) {
                                cmdEvent.Parameters.AddWithValue("@clientId", generatedClientId); 
                                cmdEvent.Parameters.AddWithValue("@eventName", txtEventName.Text); 
                                cmdEvent.Parameters.AddWithValue("@eventType", cmbEventType.SelectedItem.ToString()); 
                                cmdEvent.Parameters.AddWithValue("@startDate", dtpStart.Value.ToString("yyyy-MM-dd")); 
                                cmdEvent.Parameters.AddWithValue("@endDate", dtpEnd.Value.ToString("yyyy-MM-dd")); 
                                cmdEvent.Parameters.AddWithValue("@budget", numBudget.Value);
                                cmdEvent.ExecuteNonQuery();
                            }
                            
                            tr.Commit();
                            MessageBox.Show($"ส่งคำขอจัดงานเรียบร้อยแล้ว!\nรหัสลูกค้าของคุณคือ: {generatedClientId}", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                            // เคลียร์ฟอร์ม
                            txtCompany.Clear(); txtContact.Clear(); txtEmail.Clear(); txtPhone.Clear(); txtEventName.Clear(); numBudget.Value = 0; cmbEventType.SelectedIndex = -1;
                        }
                    } catch (Exception ex) { 
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                    }
                }
            };
        }

        private void SetupLoginScreen(Action<Panel> showScreen) {
            Button btnBack = new Button() { Text = "← Back", ForeColor = textWhite, BackColor = bgCard, FlatStyle = FlatStyle.Flat, Size = new Size(100, 40), Location = new Point(30, 30), Cursor = Cursors.Hand };
            btnBack.FlatAppearance.BorderSize = 0; btnBack.Click += (s, e) => showScreen(pnlRole); pnlLogin.Controls.Add(btnBack);
            Panel loginContainer = new Panel() { Width = 400, Height = 450 }; pnlLogin.Controls.Add(loginContainer);
            loginContainer.Controls.Add(new Label() { Text = "System Login", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = textWhite, AutoSize = true, Location = new Point(70, 20) });
            loginContainer.Controls.Add(new Label() { Text = "Username", ForeColor = textMuted, Font = new Font("Segoe UI", 12), Location = new Point(40, 100), AutoSize = true });
            TextBox txtUser = new TextBox() { Location = new Point(40, 130), Size = new Size(320, 35), Font = new Font("Segoe UI", 14), BackColor = inputBg, ForeColor = textWhite, BorderStyle = BorderStyle.FixedSingle }; loginContainer.Controls.Add(txtUser);
            loginContainer.Controls.Add(new Label() { Text = "Password", ForeColor = textMuted, Font = new Font("Segoe UI", 12), Location = new Point(40, 200), AutoSize = true });
            TextBox txtPass = new TextBox() { Location = new Point(40, 230), Size = new Size(320, 35), Font = new Font("Segoe UI", 14), BackColor = inputBg, ForeColor = textWhite, BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true }; loginContainer.Controls.Add(txtPass);
            Button btnLogin = new Button() { Text = "Log In", Location = new Point(40, 320), Size = new Size(320, 50), BackColor = accentBlue, ForeColor = textWhite, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 14, FontStyle.Bold), Cursor = Cursors.Hand };
            btnLogin.FlatAppearance.BorderSize = 0; 
            
            btnLogin.Click += (s, e) => { 
                if(string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text)) return;
                using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                    try {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("SELECT admin_name FROM admins WHERE username = @u AND password = @p", conn)) {
                            cmd.Parameters.AddWithValue("@u", txtUser.Text); cmd.Parameters.AddWithValue("@p", txtPass.Text);
                            object result = cmd.ExecuteScalar();
                            if (result != null) {
                                lblAdminHeaderTitle.Text = $"Admin Workspace | Welcome, {result.ToString()}";
                                LoadEventsData(); 
                                LoadAdminsData();
                                pnlAdminStaff.Visible = false; pnlAdminVendors.Visible = false; pnlAdminSettings.Visible = false; pnlAdminOverview.Visible = true; pnlAdminOverview.BringToFront();
                                txtUser.Clear(); txtPass.Clear(); showScreen(pnlAdmin); 
                            } else { MessageBox.Show("Username หรือ Password ไม่ถูกต้อง!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                        }
                    } catch (Exception ex) { MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            };
            loginContainer.Controls.Add(btnLogin);
            pnlLogin.Resize += (s, e) => loginContainer.Location = new Point((pnlLogin.Width - loginContainer.Width) / 2, (pnlLogin.Height - loginContainer.Height) / 2);
        }

        private void SetupAdminStaffAndVendors() 
        {
            // ==========================================
            // 1. Staff Management Tab
            // ==========================================
            pnlAdminStaff.Controls.Clear(); 
            pnlAdminStaff.AutoScroll = true; 
            
            Label lblStaffTitle = new Label() { Text = "Staff Management", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = textWhite, Location = new Point(40, 30), AutoSize = true };
            pnlAdminStaff.Controls.Add(lblStaffTitle);
            
            DataGridView dgvStaff = CreateStyledDataGrid(); 
            dgvStaff.Location = new Point(40, 90); 
            dgvStaff.Height = 250; 
            dgvStaff.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "ID", FillWeight = 10 }); 
            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "First Name", FillWeight = 25 }); 
            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Last Name", FillWeight = 25 }); 
            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Department", FillWeight = 20 }); 
            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Role", FillWeight = 20 });
            pnlAdminStaff.Controls.Add(dgvStaff);

            // 🌟 กล่อง Add Staff (ปรับความสูงเป็น 260 เพื่อให้พอดีกับฟอร์ม 2 แถว)
            Panel addStaffPanel = new Panel() { Location = new Point(40, 360), Height = 260, BackColor = bgCard, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right }; 
            pnlAdminStaff.Controls.Add(addStaffPanel);
            
            TableLayoutPanel tlpStaff = new TableLayoutPanel() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, RowCount = 2 }; 
            tlpStaff.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f)); 
            tlpStaff.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f)); 
            addStaffPanel.Controls.Add(tlpStaff);

            TextBox txtFName = new TextBox(); 
            TextBox txtLName = new TextBox(); 
            ComboBox cmbDept = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Operation", "Technical", "Sales", "Management" } }; 
            TextBox txtRole = new TextBox();
            
            AddCustomInput(tlpStaff, "First Name", txtFName, 0, 0); 
            AddCustomInput(tlpStaff, "Last Name", txtLName, 1, 0); 
            AddCustomInput(tlpStaff, "Department", cmbDept, 0, 1); 
            AddCustomInput(tlpStaff, "Role", txtRole, 1, 1);
            
            Button btnAddStaff = new Button() { Text = "Save Staff", Size = new Size(150, 45), BackColor = accentBlue, ForeColor = textWhite, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand }; 
            btnAddStaff.FlatAppearance.BorderSize = 0; 
            addStaffPanel.Controls.Add(btnAddStaff);
            
            pnlAdminStaff.Resize += (s, e) => { 
                dgvStaff.Width = pnlAdminStaff.Width - 80; 
                addStaffPanel.Width = pnlAdminStaff.Width - 80; 
                btnAddStaff.Location = new Point(addStaffPanel.Width - btnAddStaff.Width - 20, addStaffPanel.Height - btnAddStaff.Height - 15); 
            };
            
            btnAddStaff.Click += (s, e) => {
                if(string.IsNullOrWhiteSpace(txtFName.Text) || string.IsNullOrWhiteSpace(txtLName.Text)) return;
                using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                    try {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("INSERT INTO employees (first_name, last_name, department, role) VALUES (@f, @l, @d, @r)", conn)) {
                            cmd.Parameters.AddWithValue("@f", txtFName.Text); 
                            cmd.Parameters.AddWithValue("@l", txtLName.Text); 
                            cmd.Parameters.AddWithValue("@d", cmbDept.SelectedItem?.ToString()); 
                            cmd.Parameters.AddWithValue("@r", txtRole.Text);
                            cmd.ExecuteNonQuery();
                        }
                    } catch {}
                }
                txtFName.Clear(); txtLName.Clear(); cmbDept.SelectedIndex = -1; txtRole.Clear(); 
                LoadStaffData(dgvStaff);
            };

            // ==========================================
            // 2. Vendors Management Tab
            // ==========================================
            pnlAdminVendors.Controls.Clear(); 
            pnlAdminVendors.AutoScroll = true;
            
            Label lblVendorTitle = new Label() { Text = "Vendors Management", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = textWhite, Location = new Point(40, 30), AutoSize = true };
            pnlAdminVendors.Controls.Add(lblVendorTitle);
            
            DataGridView dgvVendors = CreateStyledDataGrid(); 
            dgvVendors.Location = new Point(40, 90); 
            dgvVendors.Height = 250; 
            dgvVendors.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvVendors.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "ID", FillWeight = 10 }); 
            dgvVendors.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Vendor Name", FillWeight = 30 }); 
            dgvVendors.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Service Type", FillWeight = 30 }); 
            dgvVendors.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Contact Info", FillWeight = 30 }); 
            pnlAdminVendors.Controls.Add(dgvVendors);

            // 🌟 กล่อง Add Vendor (ปรับความสูงเป็น 200 เพื่อให้พอดีกับฟอร์ม 1 แถว)
            Panel addVendorPanel = new Panel() { Location = new Point(40, 360), Height = 200, BackColor = bgCard, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right }; 
            pnlAdminVendors.Controls.Add(addVendorPanel);
            
            TableLayoutPanel tlpVendor = new TableLayoutPanel() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 3, RowCount = 1 }; 
            tlpVendor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f)); 
            tlpVendor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f)); 
            tlpVendor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f)); 
            addVendorPanel.Controls.Add(tlpVendor);

            TextBox txtVName = new TextBox(); 
            ComboBox cmbVType = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Light & Sound", "Decoration", "Catering", "Location", "Other" } }; 
            TextBox txtVContact = new TextBox();
            
            AddCustomInput(tlpVendor, "Vendor Name", txtVName, 0, 0); 
            AddCustomInput(tlpVendor, "Service Type", cmbVType, 1, 0); 
            AddCustomInput(tlpVendor, "Contact Info", txtVContact, 2, 0);
            
            Button btnAddVendor = new Button() { Text = "Save Vendor", Size = new Size(150, 45), BackColor = accentBlue, ForeColor = textWhite, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand }; 
            btnAddVendor.FlatAppearance.BorderSize = 0; 
            addVendorPanel.Controls.Add(btnAddVendor);
            
            pnlAdminVendors.Resize += (s, e) => { 
                dgvVendors.Width = pnlAdminVendors.Width - 80; 
                addVendorPanel.Width = pnlAdminVendors.Width - 80; 
                btnAddVendor.Location = new Point(addVendorPanel.Width - btnAddVendor.Width - 20, addVendorPanel.Height - btnAddVendor.Height - 15); 
            };
            
            btnAddVendor.Click += (s, e) => {
                if(string.IsNullOrWhiteSpace(txtVName.Text)) return;
                using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                    try {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("INSERT INTO vendors (vendor_name, service_type, contact_info) VALUES (@n, @s, @c)", conn)) {
                            cmd.Parameters.AddWithValue("@n", txtVName.Text); 
                            cmd.Parameters.AddWithValue("@s", cmbVType.SelectedItem?.ToString()); 
                            cmd.Parameters.AddWithValue("@c", txtVContact.Text);
                            cmd.ExecuteNonQuery();
                        }
                    } catch {}
                }
                txtVName.Clear(); cmbVType.SelectedIndex = -1; txtVContact.Clear(); 
                LoadVendorsData(dgvVendors); 
            };

            // เรียกโหลดข้อมูลลงตาราง
            LoadStaffData(dgvStaff); 
            LoadVendorsData(dgvVendors);
        }
        private void SetupSystemSettings(Action<Panel> showScreen) {
            pnlAdminSettings.Controls.Clear(); pnlAdminSettings.AutoScroll = true;
            pnlAdminSettings.Controls.Add(new Label() { Text = "System Settings (Admin Management)", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = textWhite, Location = new Point(40, 30), AutoSize = true });
            pnlAdminSettings.Controls.Add(new Label() { Text = "Admin Users:", Font = new Font("Segoe UI", 14), ForeColor = textMuted, Location = new Point(40, 90), AutoSize = true });
            
            DataGridView dgvAdmins = CreateStyledDataGrid(); dgvAdmins.Name = "dgvAdmins"; dgvAdmins.Location = new Point(40, 130); dgvAdmins.Height = 200; dgvAdmins.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; 
            dgvAdmins.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Admin ID", FillWeight = 20 }); dgvAdmins.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Username", FillWeight = 30 }); dgvAdmins.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Display Name", FillWeight = 50 }); pnlAdminSettings.Controls.Add(dgvAdmins);

            pnlAdminSettings.Controls.Add(new Label() { Text = "➕ Add New Admin", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = accentBlue, Location = new Point(40, 360), AutoSize = true });
            Panel addAdminPanel = new Panel() { Location = new Point(40, 400), Height = 160, BackColor = bgCard, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right }; pnlAdminSettings.Controls.Add(addAdminPanel);
            TableLayoutPanel tlpAdmin = new TableLayoutPanel() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 3, RowCount = 1 }; tlpAdmin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f)); tlpAdmin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f)); tlpAdmin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f)); tlpAdmin.Padding = new Padding(10, 10, 10, 0); addAdminPanel.Controls.Add(tlpAdmin);

            TextBox txtNewUser = new TextBox(); TextBox txtNewPass = new TextBox() { UseSystemPasswordChar = true }; TextBox txtNewName = new TextBox();
            AddCustomInput(tlpAdmin, "Username", txtNewUser, 0, 0); AddCustomInput(tlpAdmin, "Password", txtNewPass, 1, 0); AddCustomInput(tlpAdmin, "Admin Name (Display Name)", txtNewName, 2, 0);
            Button btnAddAdmin = new Button() { Text = "Save Admin", Size = new Size(150, 45), BackColor = accentBlue, ForeColor = textWhite, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand }; btnAddAdmin.FlatAppearance.BorderSize = 0; addAdminPanel.Controls.Add(btnAddAdmin);
            
            pnlAdminSettings.Resize += (s, e) => { dgvAdmins.Width = pnlAdminSettings.Width - 80; addAdminPanel.Width = pnlAdminSettings.Width - 80; btnAddAdmin.Location = new Point(addAdminPanel.Width - btnAddAdmin.Width - 20, addAdminPanel.Height - btnAddAdmin.Height - 15); };

            btnAddAdmin.Click += (s, e) => {
                // เช็คว่ากรอกข้อมูลครบไหม
                if(string.IsNullOrWhiteSpace(txtNewUser.Text) || string.IsNullOrWhiteSpace(txtNewPass.Text) || string.IsNullOrWhiteSpace(txtNewName.Text)) {
                    MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน!", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                    try {
                        conn.Open();
                        
                        // =========================================================
                        // 🌟 ระบบ Auto Generate Running ID (AD001, AD002, ...)
                        // =========================================================
                        string newAdminId = "AD001"; // ค่าเริ่มต้นถ้าตารางยังว่างเปล่า
                        
                        // ดึง admin_id ล่าสุดมาจากฐานข้อมูล (เรียงจากมากไปน้อย แล้วเอามา 1 ตัว)
                        string sqlGetLastId = "SELECT admin_id FROM admins ORDER BY admin_id DESC LIMIT 1";
                        using (MySqlCommand cmdId = new MySqlCommand(sqlGetLastId, conn)) {
                            object result = cmdId.ExecuteScalar();
                            
                            // ถ้ามีข้อมูล และข้อมูลนั้นขึ้นต้นด้วย "AD"
                            if (result != null && result.ToString().StartsWith("AD")) {
                                string lastId = result.ToString(); // สมมติได้ "AD001"
                                string numberPart = lastId.Substring(2); // ตัด 2 ตัวแรก ("AD") ออก จะเหลือแค่ "001"
                                
                                // แปลง "001" เป็นตัวเลข (ได้ 1) แล้วบวกเพิ่มไปอีก 1
                                if (int.TryParse(numberPart, out int lastNumber)) {
                                    // แปลงกลับเป็นข้อความ พร้อมบังคับให้มี 3 หลัก (D3) แล้วเติม AD กลับเข้าไป
                                    newAdminId = "AD" + (lastNumber + 1).ToString("D3"); 
                                }
                            }
                        }
                        // =========================================================

                        // เอา newAdminId ที่ได้ ไป Insert ลง Database
                        using (MySqlCommand cmd = new MySqlCommand("INSERT INTO admins (admin_id, username, password, admin_name) VALUES (@id, @u, @p, @name)", conn)) {
                            cmd.Parameters.AddWithValue("@id", newAdminId); 
                            cmd.Parameters.AddWithValue("@u", txtNewUser.Text); 
                            cmd.Parameters.AddWithValue("@p", txtNewPass.Text); 
                            cmd.Parameters.AddWithValue("@name", txtNewName.Text);
                            cmd.ExecuteNonQuery();
                        }
                        
                        MessageBox.Show($"เพิ่มแอดมินสำเร็จ!\nรหัสประจำตัวคือ: {newAdminId}", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // ล้างช่องกรอกข้อมูลและโหลดตารางใหม่
                        txtNewUser.Clear(); txtNewPass.Clear(); txtNewName.Clear(); 
                        LoadAdminsData();
                        
                    } catch (MySqlException ex) when (ex.Number == 1062) { 
                        MessageBox.Show("Username นี้มีคนใช้ไปแล้ว โปรดตั้งชื่ออื่น", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    } catch (Exception ex) { 
                        MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                    }
                }
            };
            LoadAdminsData();
        }

        // ==========================================
        // UI Helpers
        // ==========================================
        private Button CreateAdminMenuButton(string text, int yPos) {
            Button btn = new Button() { Text = text, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = textWhite, BackColor = bgSidebar, Size = new Size(280, 60), Location = new Point(0, yPos), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0) };
            btn.FlatAppearance.BorderSize = 0; return btn;
        }

        private DataGridView CreateStyledDataGrid() {
            DataGridView dgv = new DataGridView();
            dgv.BackgroundColor = bgBase; dgv.BorderStyle = BorderStyle.None; dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = bgCard; dgv.ColumnHeadersDefaultCellStyle.ForeColor = textWhite; dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; dgv.ColumnHeadersHeight = 50; 
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single; dgv.GridColor = gridLineColor; 
            dgv.DefaultCellStyle.BackColor = bgBase; dgv.DefaultCellStyle.ForeColor = textWhite; dgv.DefaultCellStyle.Font = new Font("Segoe UI", 11);
            dgv.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgv.RowHeadersVisible = false; 
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgv.AllowUserToAddRows = false; dgv.AllowUserToResizeRows = false;
            dgv.RowTemplate.Height = 45; return dgv;
        }

        private void AddCustomInput(TableLayoutPanel tlp, string labelText, Control inputCtrl, int col, int row) {
            Panel pnl = new Panel() { Dock = DockStyle.Fill, Height = 65, Margin = new Padding(10) };
            Label lbl = new Label() { Text = labelText, ForeColor = textMuted, Font = new Font("Segoe UI", 10), Location = new Point(0, 0), AutoSize = true };
            inputCtrl.Location = new Point(0, 25); inputCtrl.Font = new Font("Segoe UI", 12); inputCtrl.BackColor = inputBg; inputCtrl.ForeColor = textWhite; 
            pnl.Resize += (s, e) => { inputCtrl.Width = pnl.Width - 10; };
            if (inputCtrl is TextBox txt) { txt.BorderStyle = BorderStyle.FixedSingle; } else if (inputCtrl is NumericUpDown num) { num.BorderStyle = BorderStyle.FixedSingle; } else if (inputCtrl is ComboBox cmb) { cmb.FlatStyle = FlatStyle.Flat; }
            pnl.Controls.Add(lbl); pnl.Controls.Add(inputCtrl); tlp.Controls.Add(pnl, col, row);
        }

        // ==========================================
        // ฟังก์ชันอัปเดตสถานะงาน (Approve / Reject)
        // ==========================================
        private void UpdateEventStatus(string newStatus, string currentFilter = "All")
        {
            if (dgvPending.SelectedRows.Count == 0) {
                MessageBox.Show("กรุณาคลิกเลือกรายการก่อนครับ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            string eventId = dgvPending.SelectedRows[0].Cells[0].Value.ToString();

            using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                try {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("UPDATE events SET status = @status WHERE event_id = @id", conn)) {
                        cmd.Parameters.AddWithValue("@status", newStatus); cmd.Parameters.AddWithValue("@id", eventId);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show($"เปลี่ยนสถานะงานรหัส {eventId} เป็น {newStatus} สำเร็จ!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEventsData(currentFilter); // รีเฟรชตารางโดยคงตัวกรองเดิมไว้
                } catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }

            }    
        }
    }
}