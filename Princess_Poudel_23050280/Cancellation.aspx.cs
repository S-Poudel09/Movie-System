using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Cancellation : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTickets();
                LoadCancellations();
            }
        }

        private void LoadTickets()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Fetch tickets that are Valid and can be cancelled
                    string query = "SELECT TICKET_ID FROM TICKET WHERE TICKET_STATUS = 'Valid' ORDER BY TICKET_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlTicket.DataSource = dt;
                    ddlTicket.DataTextField = "TICKET_ID";
                    ddlTicket.DataValueField = "TICKET_ID";
                    ddlTicket.DataBind();
                    
                    ddlTicket.Items.Insert(0, new ListItem("-- Select Active Token --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading ticket registry: " + ex.Message, "alert-danger");
            }
        }

        private void LoadCancellations()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT C.*, T.TICKET_ID FROM CANCELLATION C " +
                                 "LEFT JOIN TICKET T ON C.TICKET_TICKET_ID = T.TICKET_ID ORDER BY C.CANCELLATION_DATE DESC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvCancellations.DataSource = dt;
                    gvCancellations.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 942)
                    ShowMessage("CRITICAL: Database Table 'CANCELLATION' does not exist.", "alert-danger");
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
                    string query = "INSERT INTO CANCELLATION (CANCELLATION_ID, CANCELLATION_REASON, CANCELLATION_DATE, CANCELLATION_STATUS, TICKET_TICKET_ID) " +
                                 "VALUES (:CID, :Reason, SYSDATE, :Status, :TicketID)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("CID", txtCancellationID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Reason", string.IsNullOrEmpty(txtReason.Text) ? (object)DBNull.Value : txtReason.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("TicketID", ddlTicket.SelectedValue));

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Update ticket status to Void when cancelled
                    UpdateTicketStatus(ddlTicket.SelectedValue, "Void");
                    
                    ShowMessage("✨ Success! Revocation audit trail logged for Token: " + txtCancellationID.Text, "alert-success");
                    ClearForm();
                    LoadCancellations();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                    ShowMessage("ValidationError: Cancellation ID '" + txtCancellationID.Text + "' already exists in the audit trail.", "alert-warning");
                else
                    ShowMessage("Database Violation: " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Unexpected Failure: " + ex.Message, "alert-danger");
            }
        }

        private void UpdateTicketStatus(string ticketId, string status)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE TICKET SET TICKET_STATUS = :Status WHERE TICKET_ID = :ID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(new OracleParameter("Status", status));
                    cmd.Parameters.Add(new OracleParameter("ID", ticketId));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { /* Silent fail for side-effect */ }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtCancellationID.Text))
                {
                    ShowMessage("Notice: Focus on a revocation record to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE CANCELLATION SET CANCELLATION_REASON = :Reason, CANCELLATION_STATUS = :Status, " +
                                 "TICKET_TICKET_ID = :TicketID WHERE CANCELLATION_ID = :CID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("Reason", txtReason.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("TicketID", ddlTicket.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("CID", txtCancellationID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 Audit Updated successful for Revocation: " + txtCancellationID.Text, "alert-success");
                        ClearForm();
                        LoadCancellations();
                    }
                    else
                    {
                        ShowMessage("Identification Failure: Revocation record not found.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtCancellationID.Text))
                {
                    ShowMessage("Notice: Focus on a revocation record to remove.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM CANCELLATION WHERE CANCELLATION_ID = :CID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("CID", txtCancellationID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Revocation audit entry " + txtCancellationID.Text + " removed.", "alert-success");
                        ClearForm();
                        LoadCancellations();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Revocation record not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                 ShowMessage("Database System Error: " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Execution Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void gvCancellations_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvCancellations.SelectedRow;
                string cancellationId = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtCancellationID.Text = cancellationId;
                
                PopulateForm(cancellationId);
                txtCancellationID.ReadOnly = true; 
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Focus Error: " + ex.Message, "alert-danger");
            }
        }

        private void PopulateForm(string id)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT * FROM CANCELLATION WHERE CANCELLATION_ID = :CID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("CID", id));
                    conn.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtReason.Text = dr["CANCELLATION_REASON"].ToString();
                            ddlStatus.SelectedValue = dr["CANCELLATION_STATUS"].ToString();
                            
                            string ticketId = dr["TICKET_TICKET_ID"].ToString();
                            if (ddlTicket.Items.FindByValue(ticketId) == null)
                            {
                                // If ticket is not in 'Active' list (because it's already cancelled), add it temporarily
                                ddlTicket.Items.Add(new ListItem(ticketId, ticketId));
                            }
                            ddlTicket.SelectedValue = ticketId;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Retrieval Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Visible = false;
        }

        private void ClearForm()
        {
            txtCancellationID.Text = "";
            txtReason.Text = "";
            ddlStatus.SelectedIndex = 0;
            ddlTicket.SelectedIndex = 0;
            txtCancellationID.ReadOnly = false;
            gvCancellations.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}