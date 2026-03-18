using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Movie : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        private void LoadMovies()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT MOVIE_ID, MOVIE_TITLE, MOVIE_GENRE, MOVIE_DURATION, MOVIE_LANGUAGE, MOVIERELEASEDATE, MOVIE_RATING FROM MOVIE ORDER BY MOVIE_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvMovies.DataSource = dt;
                    gvMovies.DataBind();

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
                    ShowMessage("CRITICAL: Database Table 'MOVIE' does not exist.", "alert-danger");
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
                    string query = "INSERT INTO MOVIE (MOVIE_ID, MOVIE_TITLE, MOVIE_GENRE, MOVIE_DURATION, MOVIE_LANGUAGE, MOVIERELEASEDATE, MOVIE_RATING) " +
                                 "VALUES (:MID, :Title, :Genre, :Duration, :Language, :ReleaseDate, :Rating)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("MID", txtMovieID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Title", txtTitle.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Genre", string.IsNullOrEmpty(txtGenre.Text) ? (object)DBNull.Value : txtGenre.Text.Trim()));
                    
                    decimal duration;
                    cmd.Parameters.Add(new OracleParameter("Duration", decimal.TryParse(txtDuration.Text, out duration) ? (object)duration : DBNull.Value));
                    cmd.Parameters.Add(new OracleParameter("Language", string.IsNullOrEmpty(txtLanguage.Text) ? (object)DBNull.Value : txtLanguage.Text.Trim()));
                    
                    DateTime releaseDate;
                    cmd.Parameters.Add(new OracleParameter("ReleaseDate", DateTime.TryParse(txtReleaseDate.Text, out releaseDate) ? (object)releaseDate : DBNull.Value));

                    // Use Status dropdown value as Rating for now if Rating field is not in UI, or assume a default
                    cmd.Parameters.Add(new OracleParameter("Rating", ddlStatus.SelectedValue));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! New movie added: " + txtTitle.Text, "alert-success");
                    ClearForm();
                    LoadMovies();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    ShowMessage("ValidationError: Movie ID '" + txtMovieID.Text + "' already exists.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtMovieID.Text))
                {
                    ShowMessage("Notice: Select a movie first to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE MOVIE SET MOVIE_TITLE = :Title, MOVIE_GENRE = :Genre, MOVIE_DURATION = :Duration, " +
                                 "MOVIE_LANGUAGE = :Language, MOVIERELEASEDATE = :ReleaseDate, MOVIE_RATING = :Rating WHERE MOVIE_ID = :MID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("Title", txtTitle.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Genre", txtGenre.Text.Trim()));
                    
                    decimal duration;
                    cmd.Parameters.Add(new OracleParameter("Duration", decimal.TryParse(txtDuration.Text, out duration) ? (object)duration : DBNull.Value));
                    cmd.Parameters.Add(new OracleParameter("Language", txtLanguage.Text.Trim()));
                    
                    DateTime releaseDate;
                    cmd.Parameters.Add(new OracleParameter("ReleaseDate", DateTime.TryParse(txtReleaseDate.Text, out releaseDate) ? (object)releaseDate : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("Rating", ddlStatus.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("MID", txtMovieID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 System Update successful for Movie: " + txtTitle.Text, "alert-success");
                        ClearForm();
                        LoadMovies();
                    }
                    else
                    {
                        ShowMessage("Identification Error: Movie ID not found.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtMovieID.Text) || txtMovieID.ReadOnly == false)
                {
                    ShowMessage("Notice: Focus on a record in the registry to remove it.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM MOVIE WHERE MOVIE_ID = :MID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("MID", txtMovieID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Movie " + txtMovieID.Text + " removed.", "alert-success");
                        ClearForm();
                        LoadMovies();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Movie not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                {
                    ShowMessage("Integrity Warning: Cannot remove movie. Active show schedules exist for this film.", "alert-warning");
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

        protected void gvMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvMovies.SelectedRow;
                txtMovieID.Text = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtTitle.Text = Server.HtmlDecode(row.Cells[2].Text).Trim();
                txtGenre.Text = Server.HtmlDecode(row.Cells[3].Text).Replace("&nbsp;", "").Trim();
                txtDuration.Text = Server.HtmlDecode(row.Cells[4].Text).Replace("&nbsp;", "").Trim();
                txtLanguage.Text = Server.HtmlDecode(row.Cells[5].Text).Replace("&nbsp;", "").Trim();
                
                DateTime releaseDate;
                if (DateTime.TryParse(row.Cells[6].Text, out releaseDate))
                {
                    txtReleaseDate.Text = releaseDate.ToString("yyyy-MM-dd");
                }
                
                ddlStatus.SelectedValue = Server.HtmlDecode(row.Cells[7].Text).Trim();
                txtMovieID.ReadOnly = true; 
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Focus Error: " + ex.Message, "alert-danger");
            }
        }

        private void ClearForm()
        {
            txtMovieID.Text = "";
            txtTitle.Text = "";
            txtGenre.Text = "";
            txtDuration.Text = "";
            txtLanguage.Text = "";
            txtReleaseDate.Text = "";
            ddlStatus.SelectedIndex = 0;
            txtMovieID.ReadOnly = false;
            gvMovies.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}
