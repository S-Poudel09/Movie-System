using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Location : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLocations();
            }
        }

        private void LoadLocations()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // By setting User Id=DAWD in Web.config, this table will resolve locally.
                    // If connecting via another user (e.g. system), use 'DAWD.LOCATION'.
                    string query = "SELECT LOCATION_ID, CITY, AREANAME, ADDRESSLINE, LANDMARK FROM LOCATION ORDER BY LOCATION_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    
                    conn.Open(); // Explicitly open connection before fetching
                    da.Fill(dt);

                    // Debugging count (will print to Visual Studio Output console)
                    System.Diagnostics.Debug.WriteLine($"KumariCinemas DB Debug: Loaded {dt.Rows.Count} locations.");

                    gvLocations.DataSource = dt;
                    gvLocations.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                    else
                    {
                        ShowMessage("Notice: The LOCATION table is empty.", "alert-info");
                    }
                }
            }
            catch (OracleException ex)
            {
                // Print REAL Oracle error to UI so we don't mask true issues like ORA-00942 or missing permissions
                ShowMessage("Oracle System Error (ORA-" + ex.Number + "): " + ex.Message, "alert-danger");
                System.Diagnostics.Debug.WriteLine("Oracle DB Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                ShowMessage("System Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "INSERT INTO LOCATION (LOCATION_ID, CITY, AREANAME, ADDRESSLINE, LANDMARK) " +
                                 "VALUES (:LID, :City, :Area, :Address, :Landmark)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("LID", txtLocationID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("City", txtCity.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Area", string.IsNullOrEmpty(txtAreaName.Text) ? (object)DBNull.Value : txtAreaName.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Address", string.IsNullOrEmpty(txtAddressLine.Text) ? (object)DBNull.Value : txtAddressLine.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Landmark", string.IsNullOrEmpty(txtLandmark.Text) ? (object)DBNull.Value : txtLandmark.Text.Trim()));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! New location identity defined: " + txtLocationID.Text, "alert-success");
                    ClearForm();
                    LoadLocations();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) // Unique constraint violation
                {
                    ShowMessage("ValidationError: Location ID '" + txtLocationID.Text + "' already exists in the system.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtLocationID.Text))
                {
                    ShowMessage("Notice: Select a record first to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE LOCATION SET CITY = :City, AREANAME = :Area, ADDRESSLINE = :Address, LANDMARK = :Landmark " +
                                 "WHERE LOCATION_ID = :LID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("City", txtCity.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Area", txtAreaName.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Address", txtAddressLine.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Landmark", txtLandmark.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("LID", txtLocationID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 System Update successful for Location: " + txtLocationID.Text, "alert-success");
                        ClearForm();
                        LoadLocations();
                    }
                    else
                    {
                        ShowMessage("Identification Error: Location ID not found in database.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtLocationID.Text))
                {
                    ShowMessage("Notice: Focus on a record to remove it.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM LOCATION WHERE LOCATION_ID = :LID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("LID", txtLocationID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Location " + txtLocationID.Text + " has been removed.", "alert-success");
                        ClearForm();
                        LoadLocations();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Location was not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292) // Child record found
                {
                    ShowMessage("Integrity Warning: Cannot remove this site. Cinema Branches are currently established at this location.", "alert-warning");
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

        protected void gvLocations_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvLocations.SelectedRow;
                txtLocationID.Text = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtCity.Text = Server.HtmlDecode(row.Cells[2].Text).Trim();
                txtAreaName.Text = Server.HtmlDecode(row.Cells[3].Text).Replace("&nbsp;", "").Trim();
                txtAddressLine.Text = Server.HtmlDecode(row.Cells[4].Text).Replace("&nbsp;", "").Trim();
                txtLandmark.Text = Server.HtmlDecode(row.Cells[5].Text).Replace("&nbsp;", "").Trim();
                
                txtLocationID.ReadOnly = true; 
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Focus Error: " + ex.Message, "alert-danger");
            }
        }

        private void ClearForm()
        {
            txtLocationID.Text = "";
            txtCity.Text = "";
            txtAreaName.Text = "";
            txtAddressLine.Text = "";
            txtLandmark.Text = "";
            txtLocationID.ReadOnly = false;
            gvLocations.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}