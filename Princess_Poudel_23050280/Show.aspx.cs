using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Show : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
                LoadHalls();
                LoadShows();
            }
        }

        private void LoadMovies()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Use MOVIE_TITLE from the actual schema
                    string query = "SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIE ORDER BY MOVIE_TITLE ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlMovie.DataSource = dt;
                    ddlMovie.DataTextField = "MOVIE_TITLE";
                    ddlMovie.DataValueField = "MOVIE_ID";
                    ddlMovie.DataBind();
                    
                    ddlMovie.Items.Insert(0, new ListItem("-- Select Catalog Film --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading movie catalog: " + ex.Message, "alert-danger");
            }
        }

        private void LoadHalls()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT H.HALL_ID, 'Hall ' || H.HALL_NUMBER || ' - ' || B.BRANCH_NAME AS HALL_DISPLAY " +
                                 "FROM HALL H JOIN CINEMA_BRANCH B ON H.CINEMA_BRANCH_BRANCH_ID = B.BRANCH_ID ORDER BY H.HALL_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlHall.DataSource = dt;
                    ddlHall.DataTextField = "HALL_DISPLAY";
                    ddlHall.DataValueField = "HALL_ID";
                    ddlHall.DataBind();
                    
                    ddlHall.Items.Insert(0, new ListItem("-- Select Target Auditorium --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading auditorium registry: " + ex.Message, "alert-danger");
            }
        }

        private void LoadShows()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Corrected: Join with MOVIE using MOVIE_TITLE and MOVIE_MOVIE_ID
                    string query = @"SELECT S.*, M.MOVIE_TITLE AS TITLE, H.HALL_NUMBER 
                                    FROM SHOW S 
                                    JOIN MOVIE M ON S.MOVIE_MOVIE_ID = M.MOVIE_ID 
                                    JOIN HALL H ON S.HALL_HALL_ID = H.HALL_ID 
                                    ORDER BY S.SHOW_DATE DESC, S.SHOWSTARTTIME ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvShows.DataSource = dt;
                    gvShows.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 942)
                    ShowMessage("CRITICAL: Database Table 'SHOW' does not exist.", "alert-danger");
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
                    string query = "INSERT INTO SHOW (SHOW_ID, SHOW_DATE, SHOWSTARTTIME, SHOWENDTIME, SHOWBASEPRICE, SHOW_STATUS, HALL_HALL_ID, MOVIE_MOVIE_ID) " +
                                 "VALUES (:SHID, :SDate, :STime, :ETime, :Price, :Status, :HallID, :MovieID)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("SHID", txtShowID.Text.Trim()));
                    
                    DateTime showDate = DateTime.Parse(txtShowDate.Text);
                    cmd.Parameters.Add(new OracleParameter("SDate", showDate));
                    
                    // Combine date and time for timestamps
                    DateTime startTime = DateTime.Parse(txtShowDate.Text + " " + txtStartTime.Text);
                    DateTime endTime = DateTime.Parse(txtShowDate.Text + " " + txtEndTime.Text);
                    
                    cmd.Parameters.Add(new OracleParameter("STime", startTime));
                    cmd.Parameters.Add(new OracleParameter("ETime", endTime));
                    
                    decimal price;
                    cmd.Parameters.Add(new OracleParameter("Price", decimal.TryParse(txtPrice.Text, out price) ? (object)price : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("HallID", ddlHall.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("MovieID", ddlMovie.SelectedValue));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! Show schedule synchronized: " + txtShowID.Text, "alert-success");
                    ClearForm();
                    LoadShows();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                    ShowMessage("ValidationError: Show Identity '" + txtShowID.Text + "' already allocated.", "alert-warning");
                else
                    ShowMessage("Database Violation: " + ex.Message, "alert-danger");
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
                if (string.IsNullOrEmpty(txtShowID.Text))
                {
                    ShowMessage("Notice: Focus on a show record to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE SHOW SET SHOW_DATE = :SDate, SHOWSTARTTIME = :STime, SHOWENDTIME = :ETime, " +
                                 "SHOWBASEPRICE = :Price, SHOW_STATUS = :Status, HALL_HALL_ID = :HallID, MOVIE_MOVIE_ID = :MovieID " +
                                 "WHERE SHOW_ID = :SHID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    
                    cmd.Parameters.Add(new OracleParameter("SDate", DateTime.Parse(txtShowDate.Text)));
                    cmd.Parameters.Add(new OracleParameter("STime", DateTime.Parse(txtShowDate.Text + " " + txtStartTime.Text)));
                    cmd.Parameters.Add(new OracleParameter("ETime", DateTime.Parse(txtShowDate.Text + " " + txtEndTime.Text)));
                    
                    decimal price;
                    cmd.Parameters.Add(new OracleParameter("Price", decimal.TryParse(txtPrice.Text, out price) ? (object)price : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("HallID", ddlHall.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("MovieID", ddlMovie.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("SHID", txtShowID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 System Update successful for Show: " + txtShowID.Text, "alert-success");
                        ClearForm();
                        LoadShows();
                    }
                    else
                    {
                        ShowMessage("Identification Failure: Show identity not found.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtShowID.Text))
                {
                    ShowMessage("Notice: Focus on a show identity to remove.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM SHOW WHERE SHOW_ID = :SHID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("SHID", txtShowID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Show identity " + txtShowID.Text + " removed.", "alert-success");
                        ClearForm();
                        LoadShows();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Show identity not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                    ShowMessage("Security Violation: Cannot remove show. Active bookings have already been registered for this session.", "alert-warning");
                else
                    ShowMessage("Database System Error: " + ex.Message, "alert-danger");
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

        protected void gvShows_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvShows.SelectedRow;
                string showId = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtShowID.Text = showId;
                
                PopulateForm(showId);
                txtShowID.ReadOnly = true; 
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
                    string query = "SELECT * FROM SHOW WHERE SHOW_ID = :SHID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("SHID", id));
                    conn.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtShowDate.Text = Convert.ToDateTime(dr["SHOW_DATE"]).ToString("yyyy-MM-dd");
                            txtStartTime.Text = Convert.ToDateTime(dr["SHOWSTARTTIME"]).ToString("HH:mm");
                            txtEndTime.Text = Convert.ToDateTime(dr["SHOWENDTIME"]).ToString("HH:mm");
                            txtPrice.Text = dr["SHOWBASEPRICE"].ToString();
                            ddlStatus.SelectedValue = dr["SHOW_STATUS"].ToString();
                            ddlHall.SelectedValue = dr["HALL_HALL_ID"].ToString();
                            ddlMovie.SelectedValue = dr["MOVIE_MOVIE_ID"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Retrieval Error: " + ex.Message, "alert-danger");
            }
        }

        private void ClearForm()
        {
            txtShowID.Text = "";
            txtShowDate.Text = "";
            txtStartTime.Text = "";
            txtEndTime.Text = "";
            txtPrice.Text = "";
            ddlStatus.SelectedIndex = 0;
            ddlHall.SelectedIndex = 0;
            ddlMovie.SelectedIndex = 0;
            txtShowID.ReadOnly = false;
            gvShows.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}