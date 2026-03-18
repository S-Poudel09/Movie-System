using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class UserTicket : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPatronDropdown();
                LoadTickets();
            }
        }

        private void LoadPatronDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT USER_ID, USER_NAME FROM \"USER\" WHERE USER_STATUS = 'Active' ORDER BY USER_NAME ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlUser.DataSource = dt;
                    ddlUser.DataTextField = "USER_NAME";
                    ddlUser.DataValueField = "USER_ID";
                    ddlUser.DataBind();
                    
                    ddlUser.Items.Insert(0, new ListItem("-- Select Active Patron --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Ledger Error: Failed to synchronize patron directory. " + ex.Message, "alert-danger");
            }
        }

        private void LoadTickets()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string filter = string.IsNullOrEmpty(ddlUser.SelectedValue) ? "" : "AND u.USER_ID = :UserID";
                    
                    string query = @"
                        SELECT 
                            b.BOOKING_ID,
                            b.BOOKING_STATUS,
                            t.TICKET_ID,
                            t.TICKET_STATUS,
                            t.FINALPRICEAPPLIED,
                            s.SHOW_DATE,
                            m.MOVIE_TITLE,
                            h.HALL_NUMBER,
                            seat.ROW_LABEL || '-' || seat.SEAT_NUMBER AS SEAT_DETAILS,
                            p.PAYMENT_METHOD
                        FROM ""USER"" u
                        JOIN BOOKING b ON u.USER_ID = b.USER_USER_ID
                        JOIN TICKET t ON b.BOOKING_ID = t.BOOKING_BOOKING_ID
                        JOIN SHOW s ON b.SHOW_SHOW_ID = s.SHOW_ID
                        JOIN MOVIE m ON s.MOVIE_MOVIE_ID = m.MOVIE_ID
                        JOIN HALL h ON s.HALL_HALL_ID = h.HALL_ID
                        JOIN SEAT seat ON t.SEAT_SEAT_ID = seat.SEAT_ID
                        LEFT JOIN PAYMENT p ON t.TICKET_ID = p.TICKET_TICKET_ID
                        WHERE 1=1 " + filter + @"
                        ORDER BY b.BOOKINGDATETIME DESC";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    if (!string.IsNullOrEmpty(ddlUser.SelectedValue))
                    {
                        cmd.Parameters.Add(new OracleParameter("UserID", ddlUser.SelectedValue));
                    }

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvUserTickets.DataSource = dt;
                    gvUserTickets.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Operational Failure: Could not retrieve ticketing ledger. " + ex.Message, "alert-danger");
            }
        }

        protected void ddlUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTickets();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTickets();
        }

        protected string GetStatusClass(string status)
        {
            switch (status)
            {
                case "Confirmed":
                case "Active": return "bg-success";
                case "Pending": return "bg-warning text-dark";
                case "Cancelled":
                case "Refunded": return "bg-danger";
                default: return "bg-secondary";
            }
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}