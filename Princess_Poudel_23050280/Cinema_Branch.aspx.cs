using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Cinema_Branch : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLocations();
                LoadBranches();
            }
        }

        private void LoadLocations()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Fetch locations for the dropdown
                    string query = "SELECT LOCATION_ID, CITY || ' - ' || AREANAME AS LOCATION_DISPLAY FROM LOCATION ORDER BY CITY ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlLocation.DataSource = dt;
                    ddlLocation.DataTextField = "LOCATION_DISPLAY";
                    ddlLocation.DataValueField = "LOCATION_ID";
                    ddlLocation.DataBind();
                    
                    ddlLocation.Items.Insert(0, new ListItem("-- Select Location Target --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading geographic data: " + ex.Message, "alert-danger");
            }
        }

        private void LoadBranches()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT B.*, L.CITY FROM CINEMA_BRANCH B LEFT JOIN LOCATION L ON B.LOCATION_LOCATION_ID = L.LOCATION_ID ORDER BY B.BRANCH_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvBranches.DataSource = dt;
                    gvBranches.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 942)
                {
                    ShowMessage("CRITICAL: Database Table 'CINEMA_BRANCH' does not exist.", "alert-danger");
                }
                else
                {
                    ShowMessage("Oracle System Error (" + ex.Number + "): " + ex.Message, "alert-danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Operational Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "INSERT INTO CINEMA_BRANCH (BRANCH_ID, BRANCH_NAME, BRANCH_CONTACT, BRANCH_EMAIL, BRANCH_STATUS, LOCATION_LOCATION_ID) " +
                                 "VALUES (:BID, :Name, :Contact, :Email, :Status, :LocID)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("BID", txtBranchID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Name", txtBranchName.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Contact", string.IsNullOrEmpty(txtContact.Text) ? (object)DBNull.Value : txtContact.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("LocID", ddlLocation.SelectedValue));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! New branch identity mapped: " + txtBranchName.Text, "alert-success");
                    ClearForm();
                    LoadBranches();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) // Unique constraint
                {
                    ShowMessage("ValidationError: Branch ID '" + txtBranchID.Text + "' already exists in the system.", "alert-warning");
                }
                else
                {
                    ShowMessage("Database Violation: " + ex.Message, "alert-danger");
                }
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
                if (string.IsNullOrEmpty(txtBranchID.Text))
                {
                    ShowMessage("Notice: Select a branch first to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE CINEMA_BRANCH SET BRANCH_NAME = :Name, BRANCH_CONTACT = :Contact, BRANCH_EMAIL = :Email, " +
                                 "BRANCH_STATUS = :Status, LOCATION_LOCATION_ID = :LocID WHERE BRANCH_ID = :BID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("Name", txtBranchName.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Contact", txtContact.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Email", txtEmail.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("LocID", ddlLocation.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("BID", txtBranchID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 System Update successful for Branch: " + txtBranchName.Text, "alert-success");
                        ClearForm();
                        LoadBranches();
                    }
                    else
                    {
                        ShowMessage("Identification Error: Branch ID not found in database.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtBranchID.Text))
                {
                    ShowMessage("Notice: Focus on a record to remove it.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM CINEMA_BRANCH WHERE BRANCH_ID = :BID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("BID", txtBranchID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Branch " + txtBranchID.Text + " has been removed.", "alert-success");
                        ClearForm();
                        LoadBranches();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Branch was not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292) // Integrity constraint
                {
                    ShowMessage("Integrity Warning: Cannot remove this branch. Active screening halls are currently assigned to this site.", "alert-warning");
                }
                else
                {
                    ShowMessage("Database System Error: " + ex.Message, "alert-danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Execution Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Visible = false;
        }

        protected void gvBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvBranches.SelectedRow;
                txtBranchID.Text = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtBranchName.Text = Server.HtmlDecode(row.Cells[2].Text).Trim();
                txtContact.Text = Server.HtmlDecode(row.Cells[3].Text).Replace("&nbsp;", "").Trim();
                txtEmail.Text = Server.HtmlDecode(row.Cells[4].Text).Replace("&nbsp;", "").Trim();
                ddlStatus.SelectedValue = Server.HtmlDecode(row.Cells[5].Text).Trim();
                ddlLocation.SelectedValue = Server.HtmlDecode(row.Cells[7].Text).Trim();
                
                txtBranchID.ReadOnly = true; 
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Focus Error: " + ex.Message, "alert-danger");
            }
        }

        private void ClearForm()
        {
            txtBranchID.Text = "";
            txtBranchName.Text = "";
            txtContact.Text = "";
            txtEmail.Text = "";
            ddlStatus.SelectedIndex = 0;
            ddlLocation.SelectedIndex = 0;
            txtBranchID.ReadOnly = false;
            gvBranches.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}