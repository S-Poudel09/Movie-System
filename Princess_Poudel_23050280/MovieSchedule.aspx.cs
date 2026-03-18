using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class MovieSchedule : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCityDropdown();
                LoadSchedule();
            }
        }

        private void LoadCityDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT DISTINCT CITY FROM LOCATION ORDER BY CITY ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlCity.DataSource = dt;
                    ddlCity.DataTextField = "CITY";
                    ddlCity.DataValueField = "CITY";
                    ddlCity.DataBind();
                    
                    ddlCity.Items.Insert(0, new ListItem("-- Select Regional Sector --", ""));
                }
            }
            catch (Exception) { }
        }

        private void LoadSchedule()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string cityFilter = string.IsNullOrEmpty(ddlCity.SelectedValue) ? "" : "AND l.CITY = :CityName";
                    
                    string query = @"
                        SELECT 
                            cb.BRANCH_NAME AS THEATER_NAME,
                            m.MOVIE_TITLE,
                            s.SHOW_DATE,
                            TO_CHAR(s.SHOWSTARTTIME, 'HH:MI AM') AS STIME,
                            TO_CHAR(s.SHOWENDTIME, 'HH:MI AM') AS ETE_TIME,
                            h.HALL_NUMBER,
                            s.SHOWBASEPRICE AS TICKET_PRICE,
                            (SELECT COUNT(*) FROM HALL_SEAT hs WHERE hs.HALL_HALL_ID = h.HALL_ID) AS TOTAL_SEATS,
                            (SELECT COUNT(*) FROM TICKET t JOIN BOOKING b ON t.BOOKING_BOOKING_ID = b.BOOKING_ID WHERE b.SHOW_SHOW_ID = s.SHOW_ID AND t.TICKET_STATUS = 'Confirmed') AS BOOKED_SEATS
                        FROM CINEMA_BRANCH cb
                        JOIN LOCATION l ON cb.LOCATION_LOCATION_ID = l.LOCATION_ID
                        JOIN HALL h ON cb.BRANCH_ID = h.CINEMA_BRANCH_BRANCH_ID
                        JOIN SHOW s ON h.HALL_ID = s.HALL_HALL_ID
                        JOIN MOVIE m ON s.MOVIE_MOVIE_ID = m.MOVIE_ID
                        WHERE s.SHOW_STATUS = 'Scheduled' " + cityFilter + @"
                        ORDER BY cb.BRANCH_NAME, s.SHOW_DATE, s.SHOWSTARTTIME";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue))
                    {
                        cmd.Parameters.Add(new OracleParameter("CityName", ddlCity.SelectedValue));
                    }

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvSchedule.DataSource = dt;
                    gvSchedule.DataBind();
                }
            }
            catch (Exception)
            {
                // Silent handle
            }
        }

        protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        protected double CalculatePercentage(object booked, object total)
        {
            try
            {
                double b = Convert.ToDouble(booked);
                double t = Convert.ToDouble(total);
                if (t == 0) return 0;
                return (b / t) * 100;
            }
            catch { return 0; }
        }
    }
}