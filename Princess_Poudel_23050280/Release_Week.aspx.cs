using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Release_Week : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
                LoadReleaseWeeks();
            }
        }

        private void LoadMovies()
        {
            try {
                using (OracleConnection conn = new OracleConnection(connStr)) {
                    string query = "SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIE ORDER BY MOVIE_TITLE ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlMovie.DataSource = dt;
                    ddlMovie.DataTextField = "MOVIE_TITLE";
                    ddlMovie.DataValueField = "MOVIE_ID";
                    ddlMovie.DataBind();
                    ddlMovie.Items.Insert(0, new ListItem("-- Select Movie --", ""));
                }
            } catch { }
        }

        private void LoadReleaseWeeks()
        {
            try {
                using (OracleConnection conn = new OracleConnection(connStr)) {
                    string query = @"SELECT rw.RELEASEWEEK_ID, m.MOVIE_TITLE, rw.RELEASEWEEKSTARTDATE, rw.RELEASEWEEKENDDATE, rw.MOVIE_MOVIE_ID 
                                   FROM RELEASE_WEEK rw 
                                   JOIN MOVIE m ON rw.MOVIE_MOVIE_ID = m.MOVIE_ID 
                                   ORDER BY rw.RELEASEWEEKSTARTDATE DESC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvReleaseWeeks.DataSource = dt;
                    gvReleaseWeeks.DataBind();
                }
            } catch (Exception ex) { ShowMessage("Sync Error: " + ex.Message, "alert-danger"); }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try {
                using (OracleConnection conn = new OracleConnection(connStr)) {
                    string query = "INSERT INTO RELEASE_WEEK (RELEASEWEEK_ID, RELEASEWEEKSTARTDATE, RELEASEWEEKENDDATE, MOVIE_MOVIE_ID) VALUES (:RWID, :SD, :ED, :MID)";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add("RWID", txtReleaseWeekID.Text.Trim());
                    cmd.Parameters.Add("SD", DateTime.Parse(txtStartDate.Text));
                    cmd.Parameters.Add("ED", DateTime.Parse(txtEndDate.Text));
                    cmd.Parameters.Add("MID", ddlMovie.SelectedValue);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    ShowMessage("✨ Success! Screening window recorded.", "alert-success");
                    ClearForm(); LoadReleaseWeeks();
                }
            } catch (Exception ex) { ShowMessage("Error establishing strategy: " + ex.Message, "alert-danger"); }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try {
                using (OracleConnection conn = new OracleConnection(connStr)) {
                    string query = "UPDATE RELEASE_WEEK SET RELEASEWEEKSTARTDATE = :SD, RELEASEWEEKENDDATE = :ED, MOVIE_MOVIE_ID = :MID WHERE RELEASEWEEK_ID = :RWID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add("SD", DateTime.Parse(txtStartDate.Text));
                    cmd.Parameters.Add("ED", DateTime.Parse(txtEndDate.Text));
                    cmd.Parameters.Add("MID", ddlMovie.SelectedValue);
                    cmd.Parameters.Add("RWID", txtReleaseWeekID.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    ShowMessage("🔄 Strategy Update Successful.", "alert-success");
                    ClearForm(); LoadReleaseWeeks();
                }
            } catch (Exception ex) { ShowMessage("Strategy Update Failure: " + ex.Message, "alert-danger"); }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try {
                using (OracleConnection conn = new OracleConnection(connStr)) {
                    string query = "DELETE FROM RELEASE_WEEK WHERE RELEASEWEEK_ID = :RWID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add("RWID", txtReleaseWeekID.Text.Trim());
                    conn.Open(); cmd.ExecuteNonQuery();
                    ShowMessage("🗑️ Record Purged: Screening window retired.", "alert-success");
                    ClearForm(); LoadReleaseWeeks();
                }
            } catch (Exception ex) { ShowMessage("Retirement Failed: " + ex.Message, "alert-danger"); }
        }

        protected void gvReleaseWeeks_SelectedIndexChanged(object sender, EventArgs e)
        {
            try {
                GridViewRow row = gvReleaseWeeks.SelectedRow;
                txtReleaseWeekID.Text = row.Cells[1].Text;
                ddlMovie.SelectedValue = gvReleaseWeeks.DataKeys[row.RowIndex].Values["MOVIE_MOVIE_ID"]?.ToString() ?? "";
                txtStartDate.Text = DateTime.Parse(row.Cells[3].Text).ToString("yyyy-MM-dd");
                txtEndDate.Text = DateTime.Parse(row.Cells[4].Text).ToString("yyyy-MM-dd");
                txtReleaseWeekID.ReadOnly = true;
            } catch { }
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearForm(); }

        private void ClearForm() {
            txtReleaseWeekID.Text = ""; txtStartDate.Text = ""; txtEndDate.Text = "";
            ddlMovie.SelectedIndex = 0; txtReleaseWeekID.ReadOnly = false;
        }

        private void ShowMessage(string message, string cssClass) {
            lblMessage.Text = message; lblMessage.CssClass = "alert " + cssClass + " d-block"; lblMessage.Visible = true;
        }
    }
}