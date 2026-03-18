using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Booking : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
                LoadShows();
                LoadBookings();
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Selecting users. USER is a reserved word in Oracle, often requires "USER"
                    string query = "SELECT USER_ID, USER_NAME FROM \"USER\" ORDER BY USER_NAME ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlUser.DataSource = dt;
                    ddlUser.DataTextField = "USER_NAME";
                    ddlUser.DataValueField = "USER_ID";
                    ddlUser.DataBind();
                    
                    ddlUser.Items.Insert(0, new ListItem("-- Select Patron --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading user registry: " + ex.Message, "alert-danger");
            }
        }

        private void LoadShows()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = @"SELECT S.SHOW_ID, M.MOVIE_TITLE || ' (' || TO_CHAR(S.SHOW_DATE, 'Mon DD') || ' @ ' || TO_CHAR(S.SHOWSTARTTIME, 'HH24:MI') || ')' AS SHOW_DETAILS 
                                    FROM SHOW S JOIN MOVIE M ON S.MOVIE_MOVIE_ID = M.MOVIE_ID 
                                    WHERE S.SHOW_STATUS = 'Scheduled' ORDER BY S.SHOW_DATE ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlShow.DataSource = dt;
                    ddlShow.DataTextField = "SHOW_DETAILS";
                    ddlShow.DataValueField = "SHOW_ID";
                    ddlShow.DataBind();
                    
                    ddlShow.Items.Insert(0, new ListItem("-- Select Show Session --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading show schedules: " + ex.Message, "alert-danger");
            }
        }

        private void LoadBookings()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = @"SELECT B.*, U.USER_NAME, M.MOVIE_TITLE, S.SHOW_DATE 
                                    FROM BOOKING B 
                                    JOIN ""USER"" U ON B.USER_USER_ID = U.USER_ID 
                                    JOIN SHOW S ON B.SHOW_SHOW_ID = S.SHOW_ID 
                                    JOIN MOVIE M ON S.MOVIE_MOVIE_ID = M.MOVIE_ID 
                                    ORDER BY B.BOOKINGDATETIME DESC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvBookings.DataSource = dt;
                    gvBookings.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 942)
                    ShowMessage("CRITICAL: Database Table 'BOOKING' does not exist.", "alert-danger");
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
                    // Auto-calculating expiry as SYSDATE + 30 mins (1/48 of a day)
                    string query = "INSERT INTO BOOKING (BOOKING_ID, BOOKINGDATETIME, BOOKING_STATUS, BOOKINGEXPIRYDATETIME, USER_USER_ID, SHOW_SHOW_ID) " +
                                 "VALUES (:BID, SYSDATE, :Status, SYSDATE + (1/48), :UserID, :ShowID)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("BID", txtBookingID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("UserID", ddlUser.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("ShowID", ddlShow.SelectedValue));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! New reservation locked: " + txtBookingID.Text, "alert-success");
                    ClearForm();
                    LoadBookings();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                    ShowMessage("ValidationError: Booking ID '" + txtBookingID.Text + "' already in use.", "alert-warning");
                else
                    ShowMessage("Database System Violation: " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Operational Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtBookingID.Text))
                {
                    ShowMessage("Notice: Focus on a booking record to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE BOOKING SET BOOKING_STATUS = :Status, USER_USER_ID = :UserID, SHOW_SHOW_ID = :ShowID WHERE BOOKING_ID = :BID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("UserID", ddlUser.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("ShowID", ddlShow.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("BID", txtBookingID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 System Update successful for Booking: " + txtBookingID.Text, "alert-success");
                        ClearForm();
                        LoadBookings();
                    }
                    else
                    {
                        ShowMessage("Identification Failure: Booking identity not found.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtBookingID.Text))
                {
                    ShowMessage("Notice: Focus on a booking identity to remove.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM BOOKING WHERE BOOKING_ID = :BID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("BID", txtBookingID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Booking " + txtBookingID.Text + " removed.", "alert-success");
                        ClearForm();
                        LoadBookings();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Booking identity not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                    ShowMessage("Security Violation: Cannot remove this booking. Active tickets or payment receipts are linked to this record.", "alert-warning");
                else
                    ShowMessage("Database System Error: " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Execution Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void gvBookings_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvBookings.SelectedRow;
                string bookingId = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtBookingID.Text = bookingId;
                
                PopulateForm(bookingId);
                txtBookingID.ReadOnly = true; 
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
                    string query = "SELECT * FROM BOOKING WHERE BOOKING_ID = :BID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("BID", id));
                    conn.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            ddlUser.SelectedValue = dr["USER_USER_ID"].ToString();
                            ddlShow.SelectedValue = dr["SHOW_SHOW_ID"].ToString();
                            ddlStatus.SelectedValue = dr["BOOKING_STATUS"].ToString();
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
            txtBookingID.Text = "";
            ddlUser.SelectedIndex = 0;
            ddlShow.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtBookingID.ReadOnly = false;
            gvBookings.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}