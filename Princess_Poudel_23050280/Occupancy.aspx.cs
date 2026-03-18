using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Occupancy : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMoviesDropdown();
                LoadOccupancy();
            }
        }

        private void LoadMoviesDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIE ORDER BY MOVIE_TITLE ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlMovie.DataSource = dt;
                    ddlMovie.DataTextField = "MOVIE_TITLE";
                    ddlMovie.DataValueField = "MOVIE_ID";
                    ddlMovie.DataBind();
                    
                    ddlMovie.Items.Insert(0, new ListItem("-- Select Movie Catalog --", ""));
                }
            }
            catch (Exception) { }
        }

        private void LoadOccupancy()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string movieFilter = string.IsNullOrEmpty(ddlMovie.SelectedValue) ? "" : "WHERE m.MOVIE_ID = :MovieID";
                    
                    string query = @"
                        SELECT * FROM (
                            SELECT 
                                m.MOVIE_TITLE,
                                cb.BRANCH_NAME,
                                l.CITY,
                                h.HALL_NUMBER,
                                h.HALL_TYPE,
                                h.HALL_CAPACITY,
                                COUNT(DISTINCT s.SHOW_ID) AS TOTAL_SHOWS,
                                COUNT(DISTINCT t.TICKET_ID) AS TICKETS_SOLD,
                                SUM(NVL(t.FINALPRICEAPPLIED, 0)) AS TOTAL_SALES,
                                ROUND(
                                    CASE WHEN h.HALL_CAPACITY > 0 THEN 
                                        (COUNT(DISTINCT t.TICKET_ID) * 1.0 / (h.HALL_CAPACITY * NULLIF(COUNT(DISTINCT s.SHOW_ID), 0))) * 100 
                                    ELSE 0 END, 2
                                ) AS OCCUPANCY_PERCENTAGE,
                                RANK() OVER (
                                    ORDER BY (COUNT(DISTINCT t.TICKET_ID) * 1.0 / (NULLIF(h.HALL_CAPACITY, 0) * NULLIF(COUNT(DISTINCT s.SHOW_ID), 0))) DESC NULLS LAST
                                ) AS RANK
                            FROM MOVIE m
                            JOIN SHOW s ON m.MOVIE_ID = s.MOVIE_MOVIE_ID
                            JOIN HALL h ON s.HALL_HALL_ID = h.HALL_ID
                            JOIN CINEMA_BRANCH cb ON h.CINEMA_BRANCH_BRANCH_ID = cb.BRANCH_ID
                            JOIN LOCATION l ON cb.LOCATION_LOCATION_ID = l.LOCATION_ID
                            LEFT JOIN BOOKING b ON s.SHOW_ID = b.SHOW_SHOW_ID
                            LEFT JOIN TICKET t ON b.BOOKING_ID = t.BOOKING_BOOKING_ID 
                                AND t.TICKET_STATUS = 'Confirmed'
                            " + movieFilter + @"
                            GROUP BY 
                                m.MOVIE_TITLE,
                                cb.BRANCH_NAME,
                                l.CITY,
                                h.HALL_NUMBER,
                                h.HALL_TYPE,
                                h.HALL_CAPACITY
                        )
                        WHERE RANK <= 10
                        ORDER BY RANK";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    if (!string.IsNullOrEmpty(ddlMovie.SelectedValue))
                    {
                        cmd.Parameters.Add(new OracleParameter("MovieID", ddlMovie.SelectedValue));
                    }

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvOccupancy.DataSource = dt;
                    gvOccupancy.DataBind();
                }
            }
            catch (Exception)
            {
                // Silent handle
            }
        }

        protected void ddlMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOccupancy();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOccupancy();
        }

        protected string GetProgressColor(double percentage)
        {
            if (percentage >= 80) return "bg-success";
            if (percentage >= 50) return "bg-info";
            if (percentage >= 25) return "bg-warning";
            return "bg-danger";
        }

        protected string GetRankClass(int rank)
        {
            if (rank == 1) return "rank-gold shadow-gold";
            if (rank == 2) return "rank-silver shadow-silver";
            if (rank == 3) return "rank-bronze shadow-bronze";
            return "bg-dark border-glass text-muted";
        }
    }
}