using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Ticket : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBookings();
                LoadSeats();
                LoadTickets();
            }
        }

        private void LoadBookings()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Fetch active bookings for ticket generation
                    string query = "SELECT BOOKING_ID FROM BOOKING WHERE BOOKING_STATUS IN ('Confirmed', 'Pending') ORDER BY BOOKING_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlBooking.DataSource = dt;
                    ddlBooking.DataTextField = "BOOKING_ID";
                    ddlBooking.DataValueField = "BOOKING_ID";
                    ddlBooking.DataBind();
                    
                    ddlBooking.Items.Insert(0, new ListItem("-- Select Active Booking --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading booking registry: " + ex.Message, "alert-danger");
            }
        }

        private void LoadSeats()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Corrected: Join via HALL_SEAT bridge table
                    string query = @"SELECT S.SEAT_ID, 'Hall ' || H.HALL_NUMBER || ': Row ' || S.ROW_LABEL || ' Seat ' || S.SEAT_NUMBER AS SEAT_DISPLAY 
                                    FROM SEAT S 
                                    JOIN HALL_SEAT HS ON S.SEAT_ID = HS.SEAT_SEAT_ID 
                                    JOIN HALL H ON HS.HALL_HALL_ID = H.HALL_ID 
                                    WHERE S.SEATISACTIVE = 'Y' 
                                    ORDER BY S.SEAT_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    ddlSeat.DataSource = dt;
                    ddlSeat.DataTextField = "SEAT_DISPLAY";
                    ddlSeat.DataValueField = "SEAT_ID";
                    ddlSeat.DataBind();
                    
                    ddlSeat.Items.Insert(0, new ListItem("-- Select Allocated Seat --", ""));
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error loading seating charts: " + ex.Message, "alert-danger");
            }
        }

        private void LoadTickets()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "SELECT T.*, S.ROW_LABEL || S.SEAT_NUMBER AS SEAT_NAME FROM TICKET T " +
                                 "LEFT JOIN SEAT S ON T.SEAT_SEAT_ID = S.SEAT_ID ORDER BY T.TICKET_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvTickets.DataSource = dt;
                    gvTickets.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 942)
                    ShowMessage("CRITICAL: Database Table 'TICKET' does not exist.", "alert-danger");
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
                    string query = "INSERT INTO TICKET (TICKET_ID, TICKET_STATUS, ISSUEDDATETIME, FINALPRICEAPPLIED, BOOKING_BOOKING_ID, SEAT_SEAT_ID) " +
                                 "VALUES (:TID, :Status, SYSDATE, :Price, :BookID, :SeatID)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("TID", txtTicketID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    
                    decimal price;
                    cmd.Parameters.Add(new OracleParameter("Price", decimal.TryParse(txtPrice.Text, out price) ? (object)price : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("BookID", ddlBooking.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("SeatID", ddlSeat.SelectedValue));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! Digital ticket token generated: " + txtTicketID.Text, "alert-success");
                    ClearForm();
                    LoadTickets();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                    ShowMessage("ValidationError: Ticket ID '" + txtTicketID.Text + "' already exists in the ledger.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtTicketID.Text))
                {
                    ShowMessage("Notice: Focus on a ticket token to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "UPDATE TICKET SET TICKET_STATUS = :Status, FINALPRICEAPPLIED = :Price, " +
                                 "BOOKING_BOOKING_ID = :BookID, SEAT_SEAT_ID = :SeatID WHERE TICKET_ID = :TID";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    
                    decimal price;
                    cmd.Parameters.Add(new OracleParameter("Price", decimal.TryParse(txtPrice.Text, out price) ? (object)price : DBNull.Value));
                    
                    cmd.Parameters.Add(new OracleParameter("BookID", ddlBooking.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("SeatID", ddlSeat.SelectedValue));
                    cmd.Parameters.Add(new OracleParameter("TID", txtTicketID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 Ledger Updated successful for Ticket: " + txtTicketID.Text, "alert-success");
                        ClearForm();
                        LoadTickets();
                    }
                    else
                    {
                        ShowMessage("Identification Failure: Ticket identity not found.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtTicketID.Text))
                {
                    ShowMessage("Notice: Focus on a ticket token to void.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM TICKET WHERE TICKET_ID = :TID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("TID", txtTicketID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Ticket identity " + txtTicketID.Text + " removed from ledger.", "alert-success");
                        ClearForm();
                        LoadTickets();
                    }
                    else
                    {
                        ShowMessage("Search Failure: Ticket identity not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                    ShowMessage("Security Violation: Cannot void this ticket. Active payment records or cancellations are linked to this token.", "alert-warning");
                else
                    ShowMessage("Database System Error: " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Execution Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void gvTickets_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvTickets.SelectedRow;
                string ticketId = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtTicketID.Text = ticketId;
                
                PopulateForm(ticketId);
                txtTicketID.ReadOnly = true; 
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
                    string query = "SELECT * FROM TICKET WHERE TICKET_ID = :TID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("TID", id));
                    conn.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtPrice.Text = dr["FINALPRICEAPPLIED"].ToString();
                            ddlStatus.SelectedValue = dr["TICKET_STATUS"].ToString();
                            ddlBooking.SelectedValue = dr["BOOKING_BOOKING_ID"].ToString();
                            ddlSeat.SelectedValue = dr["SEAT_SEAT_ID"].ToString();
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
            txtTicketID.Text = "";
            txtPrice.Text = "";
            ddlStatus.SelectedIndex = 0;
            ddlBooking.SelectedIndex = 0;
            ddlSeat.SelectedIndex = 0;
            txtTicketID.ReadOnly = false;
            gvTickets.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}