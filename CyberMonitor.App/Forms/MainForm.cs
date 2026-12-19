
using CyberMonitor.App.Data;
using CyberMonitor.App.Services;
using System.Drawing;
using System.Windows.Forms;


namespace CyberMonitor.App.Forms
{
    public partial class MainForm : Form
    {
        private Panel sidebar = null!;
        private Panel contentPanel = null!;
        private Label titleLabel = null!;
        private MongoDbContext? mongoContext;
        private StatisticsService? statisticsService;
        //private Label statsLabel = null!;
        private Label totalValue = null!;
        private Label highValue = null!;
        private Label criticalValue = null!;
        private Label openValue = null!;
        private DataGridView eventsGrid = null!;

        public MainForm()
        {
            ConfigureWindow();
            CreateInterface();

            try
            {
                mongoContext = new MongoDbContext();
                statisticsService = new StatisticsService(mongoContext);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al conectar con MongoDB:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            ShowDashboard();
        }

        private void ConfigureWindow()
        {
            Text = "CyberMonitor - Security Monitoring System";
            Size = new Size(1200, 750);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 243, 248);
        }

        private void CreateInterface()
        {
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Color.FromArgb(23, 38, 58)
            };

            Label logo = new Label
            {
                Text = "CYBERMONITOR",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 25),
                Size = new Size(200, 40)
            };

            sidebar.Controls.Add(logo);

            AddMenuButton("Dashboard", 110, ShowDashboard);
            AddMenuButton("Security Events", 165, ShowEvents);
            AddMenuButton("Audit Logs", 220, ShowAudit);

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 243, 248),
                Padding = new Padding(25)
            };

            titleLabel = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 60),
                Dock = DockStyle.Top,
                Height = 65
            };

            contentPanel.Controls.Add(titleLabel);

            Controls.Add(contentPanel);
            Controls.Add(sidebar);
        }

        private void AddMenuButton(
            string text, int top, Action action)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(15, top),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(35, 55, 80),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.Click += (sender, e) => action();

            sidebar.Controls.Add(button);
        }

        private void ClearContent()
        {
            foreach (Control control in contentPanel.Controls)
            {
                if (control != titleLabel)
                    control.Dispose();
            }

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(titleLabel);
        }

        private async void ShowDashboard()
        {
            ClearContent();
            titleLabel.Text = "Dashboard";

            totalValue = AddStatCard("Total Events", "Loading...", 30, 110);
            highValue = AddStatCard("High Events", "Loading...", 260, 110);
            criticalValue = AddStatCard("Critical Events", "Loading...", 490, 110);
            openValue = AddStatCard("Open Events", "Loading...", 720, 110);

            try
            {
                if (mongoContext == null || statisticsService == null)
                {
                    totalValue.Text = "Offline";
                    highValue.Text = "Offline";
                    criticalValue.Text = "Offline";
                    openValue.Text = "Offline";

                    MessageBox.Show(
                        "MongoDB connection is not configured.",
                        "Connection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var stats = await statisticsService.GetGeneralStatisticsAsync();

                totalValue.Text = stats["totalEvents"].ToString();
                highValue.Text = stats["highEvents"].ToString();
                criticalValue.Text = stats["criticalEvents"].ToString();
                openValue.Text = stats["openEvents"].ToString();
            }
            catch (Exception ex)
            {
                totalValue.Text = "Error";
                highValue.Text = "Error";
                criticalValue.Text = "Error";
                openValue.Text = "Error";

                MessageBox.Show(
                    "Could not load dashboard data.\n" +
                    "Check your MongoDB connection.\n\n" +
                    ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        private async Task<bool> ReconnectMongoDBAsync()
        {
            try
            {
                mongoContext = new MongoDbContext();

                bool connected = await mongoContext.TestConnectionAsync();

                if (connected)
                {
                    statisticsService = new StatisticsService(mongoContext);
                    return true;
                }

                mongoContext = null;
                statisticsService = null;

                return false;
            }
            catch
            {
                mongoContext = null;
                statisticsService = null;

                return false;
            }
        }
        private Label AddStatCard(string title, string value, int left, int top)
        {
            Panel card = new Panel
            {
                Location = new Point(left, top),
                Size = new Size(205, 125),
                BackColor = Color.White
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(15, 15),
                Size = new Size(175, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray
            };

            Label valueLabel = new Label
            {
                Text = value,
                Location = new Point(15, 55),
                Size = new Size(175, 45),
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 80)
            };

            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);
            contentPanel.Controls.Add(card);

            return valueLabel;
        }

        private async void ShowEvents()
        {
            ClearContent();
            titleLabel.Text = "Security Events";

            var eventService = new EventService(
                mongoContext!,
                new AuditService(mongoContext!));

            TextBox ipFilter = new TextBox
            {
                Location = new Point(30, 100),
                Size = new Size(190, 30),
                PlaceholderText = "Search by IP..."
            };

            ComboBox severityFilter = new ComboBox
            {
                Location = new Point(235,100),
                Size = new Size(140, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            severityFilter.Items.AddRange(new object[]
            {
        "ALL", "LOW", "MEDIUM", "HIGH", "CRITICAL"
            });
            severityFilter.SelectedIndex = 0;

            Button searchButton = new Button
            {
                Text = "Search",
                Location = new Point(555, 98),
                Size = new Size(100, 35)
            };

            ComboBox statusFilter = new ComboBox
            {
                Location = new Point(390, 100),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            statusFilter.Items.AddRange(new object[]
            {
             "INVESTIGATING", "RESOLVED", "OPEN"
            });
            statusFilter.SelectedIndex = 0;

            Button updateButton = new Button
            {
                Text = "Update Status",
                Location = new Point(670, 98),
                Size = new Size(150, 35)
            };
            Button registerButton = new Button
            {
                Text = "+ New Event",
                Location = new Point(30, 150),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(35, 55, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            Button detectButton = new Button
            {
                Text = "Detect Threats",
                Location = new Point(190, 140),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(180, 70, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            Button deleteButton = new Button
            {
                Text = "Delete Event",
                Location = new Point(360, 150),
                Size = new Size(140, 35),
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            Button reconnectButton = new Button
            {
                Text = "Reconnect to MongoDB",
                Location = new Point(30, 210),
                Size = new Size(190, 40),
                BackColor = Color.FromArgb(35, 55, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            reconnectButton.Click += async (sender, e) =>
            {
                reconnectButton.Enabled = false;
                reconnectButton.Text = "Connecting...";

                bool connected = await ReconnectMongoDBAsync();

                reconnectButton.Enabled = true;
                reconnectButton.Text = "Reconnect to MongoDB";

                if (connected)
                {
                    MessageBox.Show("MongoDB connection restored!");

                    await RefreshDashboardAsync();
                }
                else
                {
                    MessageBox.Show(
                        "Could not connect to MongoDB Atlas.",
                        "Connection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            };

            contentPanel.Controls.Add(reconnectButton);
            deleteButton.Click += async (sender, e) =>
            {
                if (eventsGrid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select an event first.");
                    return;
                }

                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this event?",
                    "Confirm deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                try
                {
                    string id = eventsGrid.SelectedRows[0]
                        .Cells["Id"].Value?.ToString() ?? "";

                    if (string.IsNullOrWhiteSpace(id))
                    {
                        MessageBox.Show("Invalid event ID.");
                        return;
                    }

                    var auditService = new AuditService(mongoContext!);
                    var eventService = new EventService(mongoContext!, auditService);

                    await eventService.DeleteEventAsync(id);

                    MessageBox.Show("Event deleted successfully.");

                    await LoadEvents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete error: " + ex.Message);
                }
            };

            detectButton.Click += async (sender, e) =>
            {
                try
                {
                    var detectionService = new DetectionService(
                        mongoContext!,
                        new AuditService(mongoContext!));

                    int alertsCreated =
                        await detectionService.DetectBruteForceAsync();

                    if (alertsCreated > 0)
                    {
                        MessageBox.Show(
                            $"Detection completed!\n\n" +
                            $"New alerts created: {alertsCreated}",
                            "CyberMonitor");
                    }
                    else
                    {
                        MessageBox.Show(
                            "Detection completed.\n\n" +
                            "No new alerts were created. " +
                            "There may be fewer than five recent failed attempts, " +
                            "or the alert may already exist.",
                            "CyberMonitor");
                    }

                    await LoadEvents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Detection error: " + ex.Message);
                }
            };
            registerButton.Click += async (sender, e) =>
            {
                using RegisterEventForm form = new RegisterEventForm();

                if (form.ShowDialog(this) == DialogResult.OK &&
                    form.CreatedEvent != null)
                {
                    try
                    {
                        await eventService.CreateEventAsync(form.CreatedEvent);
                        MessageBox.Show("Event registered successfully!");
                        await LoadEvents();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error registering event: " + ex.Message);
                    }
                }
            };
            eventsGrid = new DataGridView
            {
                Location = new Point(30, 155),
                Size = new Size(850, 400),
                BackgroundColor = Color.White,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false
            };

            contentPanel.Controls.Add(registerButton);
            contentPanel.Controls.Add(ipFilter);
            contentPanel.Controls.Add(severityFilter);
            contentPanel.Controls.Add(searchButton);
            contentPanel.Controls.Add(statusFilter);
            contentPanel.Controls.Add(updateButton);
            contentPanel.Controls.Add(eventsGrid);
            contentPanel.Controls.Add(detectButton);
            contentPanel.Controls.Add(deleteButton);

            async Task LoadEvents()
            {
                try
                {
                    string ip = ipFilter.Text.Trim();
                    string severity = severityFilter.SelectedItem?.ToString() ?? "ALL";

                    var events = await eventService.GetAllEventsAsync();

                    if (!string.IsNullOrWhiteSpace(ip))
                    {
                        events = events
                            .Where(e => e.SourceIp.Contains(
                                ip, StringComparison.OrdinalIgnoreCase))
                            .ToList();
                    }

                    if (severity != "ALL")
                    {
                        events = events
                            .Where(e => e.Severity == severity)
                            .ToList();
                    }

                    eventsGrid.DataSource = events.Select(e => new
                    {
                        ID = e.Id,
                        Type = e.EventType,
                        Description = e.Description,
                        SourceIP = e.SourceIp,
                        Username = e.Username,
                        Severity = e.Severity,
                        Status = e.Status,
                        Timestamp = e.Timestamp
                    }).ToList();

                    eventsGrid.Columns["ID"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading events: " + ex.Message);
                }
            }

            searchButton.Click += async (sender, e) => await LoadEvents();

            updateButton.Click += async (sender, e) =>
            {
                if (eventsGrid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select an event first.");
                    return;
                }

                string? id = eventsGrid.SelectedRows[0]
                    .Cells["ID"].Value?.ToString();

                string newStatus = statusFilter.SelectedItem?.ToString() ?? "OPEN";

                if (string.IsNullOrWhiteSpace(id))
                    return;

                try
                {
                    await eventService.UpdateStatusAsync(id, newStatus);

                    MessageBox.Show("Event status updated successfully.");

                    await LoadEvents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating event: " + ex.Message);
                }
            };

            await LoadEvents();
        }
        private async Task RefreshDashboardAsync()
        {
            if (statisticsService == null)
                return;

            var stats = await statisticsService.GetGeneralStatisticsAsync();

            totalValue.Text = stats["totalEvents"].ToString();
            highValue.Text = stats["highEvents"].ToString();
            criticalValue.Text = stats["criticalEvents"].ToString();
            openValue.Text = stats["openEvents"].ToString();
        }
        private async void ShowAudit()
        {
            ClearContent();
            titleLabel.Text = "Audit Logs";

            DataGridView auditGrid = new DataGridView
            {
                Location = new Point(30, 110),
                Size = new Size(850, 450),
                BackgroundColor = Color.White,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };

            contentPanel.Controls.Add(auditGrid);

            if (mongoContext == null)
            {
                MessageBox.Show("MongoDB is not connected.");
                return;
            }

            try
            {
                var auditService = new AuditService(mongoContext);

                var logs = await auditService.GetAllLogsAsync();

                auditGrid.DataSource = logs.Select(log => new
                {
                    Actor = log.Actor,
                    Action = log.Action,
                    Entity = log.Entity,
                    EntityID = log.EntityId,
                    Details = log.Details,
                    Timestamp = log.Timestamp
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading audit logs:\n" + ex.Message,
                    "Audit Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
