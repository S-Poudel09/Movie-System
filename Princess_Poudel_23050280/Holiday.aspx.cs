using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Holiday : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHolidays();
            }
        }

        private void LoadHolidays()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT HOLIDAY_ID, HOLIDAY_NAME, HOLIDAY_DATE FROM HOLIDAY ORDER BY HOLIDAY_DATE ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvHolidays.DataSource = dt;
                    gvHolidays.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 942)
                    ShowMessage("CRITICAL: Database Table 'HOLIDAY' does not exist.", "alert-danger");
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
                    string query = "INSERT INTO HOLIDAY (HOLIDAY_ID, HOLIDAY_NAME, HOLIDAY_DATE) " +
                                 "VALUES (:HID, :Name, :HDate)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("HID", txtHolidayID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Name", txtHolidayName.Text.Trim()));
                    
                    DateTime holidayDate;
                    if (DateTime.TryParse(txtHolidayDate.Text, out holidayDate))
                        cmd.Parameters.Add(new OracleParameter("HDate", holidayDate));
                    else
                        cmd.Parameters.Add(new OracleParameter("HDate", DBNull.Value));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! New holiday milestone registered: " + txtHolidayName.Text, "alert-success");
                    ClearForm();
                    LoadHolidays();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                    ShowMessage("ValidationError: Holiday ID '" + txtHolidayID.Text + "' already exists.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtHolidayID.Text))
                {
                    ShowMessage("Notice: Select a holiday milestone first to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE HOLIDAY SET HOLIDAY_NAME = :Name, HOLIDAY_DATE = :HDate WHERE HOLIDAY_ID = :HID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("Name", txtHolidayName.Text.Trim()));
                    
                    DateTime holidayDate;
                    cmd.Parameters.Add(new OracleParameter("HDate", DateTime.TryParse(txtHolidayDate.Text, out holidayDate) ? (object)holidayDate : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("HID", txtHolidayID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 System Update successful for Holiday: " + txtHolidayName.Text, "alert-success");
                        ClearForm();
                        LoadHolidays();
                    }
                    else
                    {
                        ShowMessage("Identification Failure: Holiday identity not found.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtHolidayID.Text))
                {
                    ShowMessage("Notice: Focus on a holiday record to remove.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM HOLIDAY WHERE HOLIDAY_ID = :HID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("HID", txtHolidayID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Holiday " + txtHolidayID.Text + " removed from calendar.", "alert-success");
                        ClearForm();
                        LoadHolidays();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Holiday identity not found.", "alert-warning");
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

        protected void gvHolidays_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvHolidays.SelectedRow;
                txtHolidayID.Text = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtHolidayName.Text = Server.HtmlDecode(row.Cells[2].Text).Trim();
                
                DateTime hDate;
                if (DateTime.TryParse(row.Cells[3].Text, out hDate))
                    txtHolidayDate.Text = hDate.ToString("yyyy-MM-dd");
                
                txtHolidayID.ReadOnly = true; 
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
            txtHolidayID.Text = "";
            txtHolidayName.Text = "";
            txtHolidayDate.Text = "";
            txtHolidayID.ReadOnly = false;
            gvHolidays.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}