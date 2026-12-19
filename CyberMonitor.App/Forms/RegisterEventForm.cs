
using System;
using System.Drawing;
using System.Windows.Forms;
using CyberMonitor.App.Models;
using System.Net;

namespace CyberMonitor.App.Forms
{
    public class RegisterEventForm : Form
    {
        private TextBox descriptionInput = null!;
        private TextBox ipInput = null!;
        private TextBox usernameInput = null!;
        private ComboBox typeInput = null!;
        private ComboBox severityInput = null!;

        public SecurityEvent? CreatedEvent { get; private set; }

        public RegisterEventForm()
        {
            Text = "Register Security Event";
            Size = new Size(480, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            CreateForm();
        }

        private void CreateForm()
        {
            Label title = new Label
            {
                Text = "New Security Event",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                Location = new Point(25, 20),
                AutoSize = true
            };

            Controls.Add(title);

            typeInput = AddCombo(
                "Event Type", 75,
                "LOGIN_FAILED", "SUSPICIOUS_LOGIN",
                "UNAUTHORIZED_ACCESS", "OTHER");

            ipInput = AddTextBox("Source IP", 165);
            descriptionInput = AddTextBox("Description", 110);
            usernameInput = AddTextBox("Username", 225);
            severityInput = AddCombo(
                "Severity", 285,
                "LOW", "MEDIUM", "HIGH", "CRITICAL");

            Button saveButton = new Button
            {
                Text = "Register Event",
                Location = new Point(25, 365),
                Size = new Size(410, 40),
                BackColor = Color.FromArgb(35, 55, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            saveButton.Click += (sender, e) => SaveEvent();

            Controls.Add(saveButton);
        }

        private TextBox AddTextBox(string label, int top)
        {
            Controls.Add(new Label
            {
                Text = label,
                Location = new Point(25, top),
                AutoSize = true
            });

            TextBox input = new TextBox
            {
                Location = new Point(155, top - 4),
                Size = new Size(280, 25)
            };

            Controls.Add(input);
            return input;
        }

        private ComboBox AddCombo(
            string label, int top, params string[] options)
        {
            Controls.Add(new Label
            {
                Text = label,
                Location = new Point(25, top),
                AutoSize = true
            });

            ComboBox input = new ComboBox
            {
                Location = new Point(155, top - 4),
                Size = new Size(280, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            input.Items.AddRange(options);
            input.SelectedIndex = 0;

            Controls.Add(input);
            return input;
        }

        private void SaveEvent()
        {
            string description = descriptionInput.Text.Trim();
            string sourceIp = ipInput.Text.Trim();
            string username = usernameInput.Text.Trim();

            // 1. Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(sourceIp) ||
                string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show(
                    "Description and Source IP are required.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 2. Validar dirección IP
            if (!IPAddress.TryParse(sourceIp, out IPAddress? parsedIp))
            {
                MessageBox.Show(
                    "Enter a valid IP address.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 3. Validar longitud de descripción
            if (description.Length > 500)
            {
                MessageBox.Show(
                    "Description cannot exceed 500 characters.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 4. Validar longitud del username
            if (username.Length > 100)
            {
                MessageBox.Show(
                    "Username cannot exceed 100 characters.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 5. Crear evento
            CreatedEvent = new SecurityEvent
            {
                EventType = typeInput.Text,
                Description = description,
                SourceIp = parsedIp!.ToString(),
                Username = string.IsNullOrWhiteSpace(username)
                    ? null : username,
                Severity = severityInput.Text,
                Status = "OPEN",
                Timestamp = DateTime.UtcNow
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
