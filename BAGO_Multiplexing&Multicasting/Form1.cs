using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BAGO_Multiplexing_Multicasting
{
    public partial class Form1 : Form
    {

        // Simple delegate
        delegate void SendAction(string text);

        SendAction sendActions;

        public Form1()
        {
            InitializeComponent();

            cmbRecipient.SelectedIndex = 0;

            // Add methods to delegate (multicasting)
            sendActions += ShowMessage;
            sendActions += UpdateStatus;
            sendActions += AddLog;
        }

        private void btnSend_Click_1(object sender, EventArgs e)
        {
            string message = txtMessage.Text;
            string recipient = cmbRecipient.Text;

            // Multiplexing (simple if)
            if (recipient == "Student")
                sendActions("Student: " + message);

            else if (recipient == "Teacher")
                sendActions("Teacher: " + message);

            else if (recipient == "Admin")
                sendActions("Admin: " + message);

            txtMessage.Clear();
        }
        // Multicast methods
        void ShowMessage(string message)
        {
            lstMessages.Items.Add(message);
        }

        void UpdateStatus(string message)
        {
            lblStatus.Text = "Status: Announcement sent at " + DateTime.Now.ToLongTimeString();
        }

        void AddLog(string message)
        {
            lstLog.Items.Add("Sent: " + message);
        }


    }
}
