using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Payment : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTickets();
                LoadPayments();
            }
        }

        private void LoadTickets()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Fetch tickets that require payment
                    string query = "SELECT TICKET_ID FROM TICKET WHERE TICKET_STATUS = 'Pending' ORDER BY TICKET_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlTicket.DataSource = dt;
                    ddlTicket.DataTextField = "TICKET_ID";
                    ddlTicket.DataValueField = "TICKET_ID";
                    ddlTicket.DataBind();
                    
                    ddlTicket.Items.Insert(0, new ListItem("-- Select Pending Ticket --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading ticket registry: " + ex.Message, "alert-danger");
            }
        }

        private void LoadPayments()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT * FROM PAYMENT ORDER BY PAYMENTDATETIME DESC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvPayments.DataSource = dt;
                    gvPayments.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 942)
                    ShowMessage("CRITICAL: Database Table 'PAYMENT' does not exist.", "alert-danger");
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
                    string query = "INSERT INTO PAYMENT (PAYMENT_ID, PAID_AMOUNT, PAYMENT_METHOD, PAYMENT_STATUS, PAYMENTDATETIME, TRANSACTIONREF, TICKET_TICKET_ID) " +
                                 "VALUES (:PID, :Amount, :Method, :Status, SYSDATE, :Ref, :TicketID)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("PID", txtPaymentID.Text.Trim()));
                    
                    decimal amount;
                    cmd.Parameters.Add(new OracleParameter("Amount", decimal.TryParse(txtAmount.Text, out amount) ? (object)amount : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("Method", ddlMethod.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("Ref", string.IsNullOrEmpty(txtRef.Text) ? (object)DBNull.Value : txtRef.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("TicketID", ddlTicket.SelectedValue));

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Optional: Update ticket status to issued/active upon payment
                    UpdateTicketStatus(ddlTicket.SelectedValue, "Active");
                    
                    ShowMessage("✨ Success! Revenue capture complete for Payment: " + txtPaymentID.Text, "alert-success");
                    ClearForm();
                    LoadPayments();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                    ShowMessage("ValidationError: Payment ID '" + txtPaymentID.Text + "' already exists in the ledger.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtPaymentID.Text))
                {
                    ShowMessage("Notice: Focus on a payment record to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE PAYMENT SET PAID_AMOUNT = :Amount, PAYMENT_METHOD = :Method, PAYMENT_STATUS = :Status, " +
                                 "TRANSACTIONREF = :Ref, TICKET_TICKET_ID = :TicketID WHERE PAYMENT_ID = :PID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    decimal amount;
                    cmd.Parameters.Add(new OracleParameter("Amount", decimal.TryParse(txtAmount.Text, out amount) ? (object)amount : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("Method", ddlMethod.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("Ref", txtRef.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("TicketID", ddlTicket.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("PID", txtPaymentID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 Ledger Updated successful for Payment: " + txtPaymentID.Text, "alert-success");
                        ClearForm();
                        LoadPayments();
                    }
                    else
                    {
                        ShowMessage("Identification Failure: Payment identity not found.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtPaymentID.Text))
                {
                    ShowMessage("Notice: Focus on a payment record to remove.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM PAYMENT WHERE PAYMENT_ID = :PID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("PID", txtPaymentID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Payment audit trail " + txtPaymentID.Text + " removed.", "alert-success");
                        ClearForm();
                        LoadPayments();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Payment record not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                    ShowMessage("Security Violation: Cannot remove this record. Dependent audit segments exist.", "alert-warning");
                else
                    ShowMessage("Database System Error: " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Execution Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void gvPayments_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvPayments.SelectedRow;
                string paymentId = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtPaymentID.Text = paymentId;
                
                PopulateForm(paymentId);
                txtPaymentID.ReadOnly = true; 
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
                    string query = "SELECT * FROM PAYMENT WHERE PAYMENT_ID = :PID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("PID", id));
                    conn.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtAmount.Text = dr["PAID_AMOUNT"].ToString();
                            ddlMethod.SelectedValue = dr["PAYMENT_METHOD"].ToString();
                            ddlStatus.SelectedValue = dr["PAYMENT_STATUS"].ToString();
                            txtRef.Text = dr["TRANSACTIONREF"].ToString();
                            ddlTicket.SelectedValue = dr["TICKET_TICKET_ID"].ToString();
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
            txtPaymentID.Text = "";
            txtAmount.Text = "";
            ddlMethod.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtRef.Text = "";
            ddlTicket.SelectedIndex = 0;
            txtPaymentID.ReadOnly = false;
            gvPayments.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}