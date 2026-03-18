using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Price_Rule : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPriceRules();
            }
        }

        private void LoadPriceRules()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT PRICE_RULE_ID, PRICE_RULE_NAME, PRICE_RULE_VALUE FROM PRICE_RULE ORDER BY PRICE_RULE_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvPriceRules.DataSource = dt;
                    gvPriceRules.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 942)
                    ShowMessage("CRITICAL: Database Table 'PRICE_RULE' does not exist.", "alert-danger");
                else
                    ShowMessage("Oracle System Error (" + ex.Number + "): " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Operational Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "INSERT INTO PRICE_RULE (PRICE_RULE_ID, PRICE_RULE_NAME, PRICE_RULE_VALUE) " +
                                 "VALUES (:PRID, :Name, :ValValue)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("PRID", txtRuleID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Name", txtRuleName.Text.Trim()));
                    
                    decimal ruleValue;
                    if (decimal.TryParse(txtRuleValue.Text, out ruleValue))
                        cmd.Parameters.Add(new OracleParameter("ValValue", ruleValue));
                    else
                        cmd.Parameters.Add(new OracleParameter("ValValue", DBNull.Value));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! New pricing logic committed: " + txtRuleName.Text, "alert-success");
                    ClearForm();
                    LoadPriceRules();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                    ShowMessage("ValidationError: Rule ID '" + txtRuleID.Text + "' already exists.", "alert-warning");
                else
                    ShowMessage("Database Violation: " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Unexpected Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtRuleID.Text))
                {
                    ShowMessage("Notice: Select a logic definition first to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE PRICE_RULE SET PRICE_RULE_NAME = :Name, PRICE_RULE_VALUE = :ValValue WHERE PRICE_RULE_ID = :PRID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("Name", txtRuleName.Text.Trim()));
                    
                    decimal ruleValue;
                    cmd.Parameters.Add(new OracleParameter("ValValue", decimal.TryParse(txtRuleValue.Text, out ruleValue) ? (object)ruleValue : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("PRID", txtRuleID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 Strategy Updated successful for Rule: " + txtRuleName.Text, "alert-success");
                        ClearForm();
                        LoadPriceRules();
                    }
                    else
                    {
                        ShowMessage("Identification Failure: Rule identity not found.", "alert-warning");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Operational Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtRuleID.Text))
                {
                    ShowMessage("Notice: Focus on a rule definition to remove.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM PRICE_RULE WHERE PRICE_RULE_ID = :PRID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("PRID", txtRuleID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Rule " + txtRuleID.Text + " removed from registry.", "alert-success");
                        ClearForm();
                        LoadPriceRules();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Rule identity not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                    ShowMessage("Integrity Warning: Cannot remove this rule. Active ticket calculations depend on this logic.", "alert-warning");
                else
                    ShowMessage("Database System Error: " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Execution Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void gvPriceRules_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvPriceRules.SelectedRow;
                txtRuleID.Text = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtRuleName.Text = Server.HtmlDecode(row.Cells[2].Text).Trim();
                txtRuleValue.Text = Server.HtmlDecode(row.Cells[3].Text).Trim();
                
                txtRuleID.ReadOnly = true; 
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Focus Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Visible = false;
        }

        private void ClearForm()
        {
            txtRuleID.Text = "";
            txtRuleName.Text = "";
            txtRuleValue.Text = "";
            txtRuleID.ReadOnly = false;
            gvPriceRules.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}