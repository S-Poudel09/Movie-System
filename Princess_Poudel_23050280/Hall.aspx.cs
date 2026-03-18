using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Hall : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBranches();
                LoadHalls();
            }
        }

        private void LoadBranches()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Fetch branches for the dropdown
                    string query = "SELECT BRANCH_ID, BRANCH_NAME FROM CINEMA_BRANCH ORDER BY BRANCH_NAME ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlBranch.DataSource = dt;
                    ddlBranch.DataTextField = "BRANCH_NAME";
                    ddlBranch.DataValueField = "BRANCH_ID";
                    ddlBranch.DataBind();
                    
                    ddlBranch.Items.Insert(0, new ListItem("-- Select Target Branch --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading branch registry: " + ex.Message, "alert-danger");
            }
        }

        private void LoadHalls()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Using Join for better visualization of branch names
                    string query = "SELECT H.*, B.BRANCH_NAME FROM HALL H LEFT JOIN CINEMA_BRANCH B ON H.CINEMA_BRANCH_BRANCH_ID = B.BRANCH_ID ORDER BY H.HALL_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvHalls.DataSource = dt;
                    gvHalls.DataBind();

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
                    ShowMessage("CRITICAL: Database Table 'HALL' does not exist.", "alert-danger");
                }
                else
                {
                    ShowMessage("Oracle System Error (" + ex.Number + "): " + ex.Message, "alert-danger");
                }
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
                    string query = "INSERT INTO HALL (HALL_ID, HALL_TYPE, HALL_NUMBER, HALL_CAPACITY, CINEMA_BRANCH_BRANCH_ID) " +
                                 "VALUES (:HID, :HType, :HNum, :HCap, :BranchID)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("HID", txtHallID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("HType", ddlHallType.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("HNum", txtHallNumber.Text.Trim()));
                    
                    decimal capacity;
                    cmd.Parameters.Add(new OracleParameter("HCap", decimal.TryParse(txtCapacity.Text, out capacity) ? (object)capacity : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("BranchID", ddlBranch.SelectedValue));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! New auditorium mapped: Hall " + txtHallNumber.Text, "alert-success");
                    ClearForm();
                    LoadHalls();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    ShowMessage("ValidationError: Hall ID '" + txtHallID.Text + "' already defined.", "alert-warning");
                }
                else
                {
                    ShowMessage("Database System Violation: " + ex.Message, "alert-danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Unexpected System Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtHallID.Text))
                {
                    ShowMessage("Notice: Select an auditorium record to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE HALL SET HALL_TYPE = :HType, HALL_NUMBER = :HNum, HALL_CAPACITY = :HCap, " +
                                 "CINEMA_BRANCH_BRANCH_ID = :BranchID WHERE HALL_ID = :HID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("HType", ddlHallType.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("HNum", txtHallNumber.Text.Trim()));
                    
                    decimal capacity;
                    cmd.Parameters.Add(new OracleParameter("HCap", decimal.TryParse(txtCapacity.Text, out capacity) ? (object)capacity : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("BranchID", ddlBranch.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("HID", txtHallID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 System Update successful for Hall: " + txtHallNumber.Text, "alert-success");
                        ClearForm();
                        LoadHalls();
                    }
                    else
                    {
                        ShowMessage("Identification Failure: Hall identity not found.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtHallID.Text))
                {
                    ShowMessage("Notice: Focus on an auditorium record to remove.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM HALL WHERE HALL_ID = :ID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("ID", txtHallID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Hall identity " + txtHallID.Text + " removed.", "alert-success");
                        ClearForm();
                        LoadHalls();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Auditorium identity not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                {
                    ShowMessage("Security Violation: Cannot remove this hall. Active seating arrangements or show schedules depend on this record.", "alert-warning");
                }
                else
                {
                    ShowMessage("Database System Error: " + ex.Message, "alert-danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Execution Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Visible = false;
        }

        protected void gvHalls_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvHalls.SelectedRow;
                txtHallID.Text = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtHallNumber.Text = Server.HtmlDecode(row.Cells[2].Text).Trim();
                ddlHallType.SelectedValue = Server.HtmlDecode(row.Cells[3].Text).Trim();
                txtCapacity.Text = Server.HtmlDecode(row.Cells[4].Text).Replace("&nbsp;", "").Trim();
                
                string branchId = Server.HtmlDecode(row.Cells[6].Text).Replace("&nbsp;", "").Trim();
                if (ddlBranch.Items.FindByValue(branchId) != null)
                    ddlBranch.SelectedValue = branchId;
                
                txtHallID.ReadOnly = true; 
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Focus Error: " + ex.Message, "alert-danger");
            }
        }

        private void ClearForm()
        {
            txtHallID.Text = "";
            txtHallNumber.Text = "";
            ddlHallType.SelectedIndex = 0;
            txtCapacity.Text = "";
            ddlBranch.SelectedIndex = 0;
            txtHallID.ReadOnly = false;
            gvHalls.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}