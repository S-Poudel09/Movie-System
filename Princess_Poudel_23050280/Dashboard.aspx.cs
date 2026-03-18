using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;

namespace Princess_Poudel_23050280
{
    public partial class Dashboard : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStats();
            }
        }

        private void LoadStats()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();

                    lblLocationCount.Text = GetCount(conn, "SELECT COUNT(*) FROM LOCATION");
                    lblBranchCount.Text = GetCount(conn, "SELECT COUNT(*) FROM CINEMA_BRANCH");
                    lblHallCount.Text = GetCount(conn, "SELECT COUNT(*) FROM HALL");
                    lblSeatCount.Text = GetCount(conn, "SELECT COUNT(*) FROM SEAT");
                    lblMovieCount.Text = GetCount(conn, "SELECT COUNT(*) FROM MOVIE");
                    lblShowCount.Text = GetCount(conn, "SELECT COUNT(*) FROM SHOW");
                    lblBookingCount.Text = GetCount(conn, "SELECT COUNT(*) FROM BOOKING");
                    lblTicketCount.Text = GetCount(conn, "SELECT COUNT(*) FROM TICKET");
                    
                    lblTotalRevenue.Text = GetTotal(conn, "SELECT SUM(FINALPRICEAPPLIED) FROM TICKET");
                    lblActiveUsers.Text = GetCount(conn, "SELECT COUNT(*) FROM \"USER\" WHERE USER_STATUS = 'Active'");

                    LoadBarChartData(conn);
                    LoadPieChartData(conn);
                }
            }
            catch (Exception)
            {
                SetDefaults();
            }
        }

        private void SetDefaults()
        {
            lblLocationCount.Text = "0"; lblBranchCount.Text = "0"; lblHallCount.Text = "0";
            lblSeatCount.Text = "0"; lblMovieCount.Text = "0"; lblShowCount.Text = "0";
            lblBookingCount.Text = "0"; lblTicketCount.Text = "0"; lblTotalRevenue.Text = "0.00";
            lblActiveUsers.Text = "0";
        }

        private void LoadBarChartData(OracleConnection conn)
        {
            try
            {
                string query = @"SELECT m.MOVIE_TITLE, COUNT(t.TICKET_ID) as TICKET_COUNT
                                FROM MOVIE m
                                LEFT JOIN SHOW s ON m.MOVIE_ID = s.MOVIE_MOVIE_ID
                                LEFT JOIN BOOKING b ON s.SHOW_ID = b.SHOW_SHOW_ID
                                LEFT JOIN TICKET t ON b.BOOKING_ID = t.BOOKING_BOOKING_ID
                                GROUP BY m.MOVIE_TITLE ORDER BY TICKET_COUNT DESC";
                
                using (OracleCommand cmd = new OracleCommand(query, conn))
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    List<string> labels = new List<string>();
                    List<string> data = new List<string>();
                    while (dr.Read()) {
                        labels.Add(dr["MOVIE_TITLE"].ToString().Replace("|", ""));
                        data.Add(dr["TICKET_COUNT"].ToString());
                    }
                    if (labels.Count > 0) {
                        hdnChartLabels.Value = string.Join("|", labels);
                        hdnChartData.Value = string.Join("|", data);
                    }
                }
            } catch { }
        }

        private void LoadPieChartData(OracleConnection conn)
        {
            try
            {
                string query = @"SELECT m.MOVIE_GENRE, COUNT(t.TICKET_ID) as GENRE_COUNT
                                FROM MOVIE m
                                JOIN SHOW s ON m.MOVIE_ID = s.MOVIE_MOVIE_ID
                                JOIN BOOKING b ON s.SHOW_ID = b.SHOW_SHOW_ID
                                JOIN TICKET t ON b.BOOKING_ID = t.BOOKING_BOOKING_ID
                                GROUP BY m.MOVIE_GENRE ORDER BY GENRE_COUNT DESC";
                
                using (OracleCommand cmd = new OracleCommand(query, conn))
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    List<string> labels = new List<string>();
                    List<string> data = new List<string>();
                    while (dr.Read()) {
                        labels.Add(dr["MOVIE_GENRE"].ToString().Replace("|", ""));
                        data.Add(dr["GENRE_COUNT"].ToString());
                    }
                    if (labels.Count > 0) {
                        hdnPieLabels.Value = string.Join("|", labels);
                        hdnPieData.Value = string.Join("|", data);
                    }
                }
            } catch { }
        }

        private string GetCount(OracleConnection conn, string query)
        {
            try {
                using (OracleCommand cmd = new OracleCommand(query, conn)) {
                    object res = cmd.ExecuteScalar();
                    return res != null ? res.ToString() : "0";
                }
            } catch { return "0"; }
        }

        private string GetTotal(OracleConnection conn, string query)
        {
            try {
                using (OracleCommand cmd = new OracleCommand(query, conn)) {
                    object res = cmd.ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToDecimal(res).ToString("N2") : "0.00";
                }
            } catch { return "0.00"; }
        }
    }
}