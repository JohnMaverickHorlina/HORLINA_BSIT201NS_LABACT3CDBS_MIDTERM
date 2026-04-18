using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HORLINA_BSIT201NS_LABACT3CDBS_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private bool IsEmpty(string input) => string.IsNullOrWhiteSpace(input);
        private bool IsNumeric(string input) => double.TryParse(input, out _);

        private string CheckAffordability(double budget, double cost)
        {
            if (budget >= cost * 1.2) return "Affordable";
            if (budget >= cost) return "Critical";
            return "Not Affordable";
        }

        private int ComputePriority(int importance, string urgency)
        {
            int weight = (urgency == "High") ? 3 : (urgency == "Medium") ? 2 : 1;
            return importance * weight;
        }

        private string EvaluateRisk(string riskLevel) => riskLevel + " Risk";

        private string GenerateDecision(string afford, int priority, string risk)
        {
            if (afford == "Affordable" && priority > 15 && risk != "High Risk") return "Proceed Immediately";
            if (afford == "Not Affordable") return "Not Recommended";
            return "Proceed with Caution";
        }

        private string GenerateExplanation(string decision)
        {
            if (decision == "Proceed Immediately") return "Financials and priority are aligned.";
            if (decision == "Not Recommended") return "Budget constraints make this risky.";
            return "Watch your budget or risks closely.";
        }

        private void DisplayResult(string afford, int score, string risk, string decision, string note)
        {
            lblResult.Text = $"Affordability: {afford}\n" +
                             $"Priority Score: {score}\n" +
                             $"Risk Level: {risk}\n" +
                             $"--- DECISION: {decision} ---\n" +
                             $"Note: {note}";
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || !IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text))
            {
                MessageBox.Show("Please enter valid numbers for Budget and Cost.");
                return;
            }

            double budget = double.Parse(txtBudget.Text);
            double cost = double.Parse(txtCost.Text);
            int importance = int.Parse(txtImportance.Text);
            string urgency = cmbUrgency.Text;
            string riskInput = cmbRisk.Text;

            string affordStatus = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority(importance, urgency);
            string riskStatus = EvaluateRisk(riskInput);
            string finalDecision = GenerateDecision(affordStatus, priorityScore, riskStatus);
            string explanation = GenerateExplanation(finalDecision);

            DisplayResult(affordStatus, priorityScore, riskStatus, finalDecision, explanation);
    }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtImportance.Clear();

            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;

            lblResult.Text = "Results will appear here...";
        }
    }
}