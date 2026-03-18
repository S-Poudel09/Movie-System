using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace Princess_Poudel_23050280
{
    public partial class Seat : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHalls();
                LoadSeats();
            }
        }

        private void LoadHalls()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Fetch halls with their context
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

        private void LoadSeats()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // Corrected: JOIN with HALL via HALL_SEAT bridge table
                    string query = @"SELECT S.SEAT_ID, S.ROW_LABEL, S.SEAT_NUMBER, S.SEAT_TYPE, S.SEATISACTIVE, 
                                     H.HALL_NUMBER, HS.HALL_HALL_ID 
                                     FROM SEAT S 
                                     JOIN HALL_SEAT HS ON S.SEAT_ID = HS.SEAT_SEAT_ID 
                                     JOIN HALL H ON HS.HALL_HALL_ID = H.HALL_ID 
                                     ORDER BY S.SEAT_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvSeats.DataSource = dt;
                    gvSeats.DataBind();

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
                    ShowMessage("CRITICAL: Database Table 'SEAT' does not exist.", "alert-danger");
                }
                else
                {
                    ShowMessage("Oracle System Error (" + ex.Number + "): " + ex.Message, "alert-danger");
                }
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
                    conn.Open();
                    using (OracleTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insert into SEAT table
                            string seatQuery = "INSERT INTO SEAT (SEAT_ID, ROW_LABEL, SEAT_NUMBER, SEAT_TYPE, SEATISACTIVE) " +
                                             "VALUES (:SID, :SRow, :SNum, :SType, :SActive)";
                            
                            OracleCommand cmdSeat = new OracleCommand(seatQuery, conn);
                            cmdSeat.BindByName = true;
                            cmdSeat.Parameters.Add(new OracleParameter("SID", txtSeatID.Text.Trim()));
                            cmdSeat.Parameters.Add(new OracleParameter("SRow", txtRow.Text.Trim().ToUpper()));
                            cmdSeat.Parameters.Add(new OracleParameter("SNum", txtNumber.Text.Trim())); 
                            cmdSeat.Parameters.Add(new OracleParameter("SType", ddlSeatType.SelectedValue));
                            cmdSeat.Parameters.Add(new OracleParameter("SActive", ddlActive.SelectedValue));
                            cmdSeat.ExecuteNonQuery();

                            // 2. Insert into HALL_SEAT bridge table
                            string bridgeQuery = "INSERT INTO HALL_SEAT (HALL_HALL_ID, SEAT_SEAT_ID) VALUES (:HallID, :SeatID)";
                            OracleCommand cmdBridge = new OracleCommand(bridgeQuery, conn);
                            cmdBridge.BindByName = true;
                            cmdBridge.Parameters.Add(new OracleParameter("HallID", ddlHall.SelectedValue));
                            cmdBridge.Parameters.Add(new OracleParameter("SeatID", txtSeatID.Text.Trim()));
                            cmdBridge.ExecuteNonQuery();

                            tr.Commit();
                            ShowMessage("✨ Success! New seat blueprint logged and linked to auditorium: " + txtRow.Text + txtNumber.Text, "alert-success");
                            ClearForm();
                            LoadSeats();
                        }
                        catch (OracleException ex)
                        {
                            tr.Rollback();
                            if (ex.Number == 1)
                                ShowMessage("ValidationError: Seat identity '" + txtSeatID.Text + "' already exists.", "alert-warning");
                            else
                                ShowMessage("Database Violation: " + ex.Message, "alert-danger");
                        }
                        catch (Exception ex)
                        {
                            tr.Rollback();
                            ShowMessage("Unexpected System Failure: " + ex.Message, "alert-danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtSeatID.Text))
                {
                    ShowMessage("Notice: Focus on a seat record first to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    using (OracleTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Update SEAT table
                            string seatQuery = "UPDATE SEAT SET ROW_LABEL = :SRow, SEAT_NUMBER = :SNum, SEAT_TYPE = :SType, " +
                                             "SEATISACTIVE = :SActive WHERE SEAT_ID = :SID";
                            
                            OracleCommand cmdSeat = new OracleCommand(seatQuery, conn);
                            cmdSeat.BindByName = true;
                            cmdSeat.Parameters.Add(new OracleParameter("SRow", txtRow.Text.Trim().ToUpper()));
                            cmdSeat.Parameters.Add(new OracleParameter("SNum", txtNumber.Text.Trim()));
                            cmdSeat.Parameters.Add(new OracleParameter("SType", ddlSeatType.SelectedValue));
                            cmdSeat.Parameters.Add(new OracleParameter("SActive", ddlActive.SelectedValue));
                            cmdSeat.Parameters.Add(new OracleParameter("SID", txtSeatID.Text.Trim()));
                            cmdSeat.ExecuteNonQuery();

                            // 2. Update bridge table (Delete old link and add new one)
                            string deleteBridge = "DELETE FROM HALL_SEAT WHERE SEAT_SEAT_ID = :SID";
                            OracleCommand cmdDel = new OracleCommand(deleteBridge, conn);
                            cmdDel.BindByName = true;
                            cmdDel.Parameters.Add(new OracleParameter("SID", txtSeatID.Text.Trim()));
                            cmdDel.ExecuteNonQuery();

                            string insertBridge = "INSERT INTO HALL_SEAT (HALL_HALL_ID, SEAT_SEAT_ID) VALUES (:HallID, :SeatID)";
                            OracleCommand cmdIns = new OracleCommand(insertBridge, conn);
                            cmdIns.BindByName = true;
                            cmdIns.Parameters.Add(new OracleParameter("HallID", ddlHall.SelectedValue));
                            cmdIns.Parameters.Add(new OracleParameter("SeatID", txtSeatID.Text.Trim()));
                            cmdIns.ExecuteNonQuery();

                            tr.Commit();
                            ShowMessage("🔄 System Update successful for Seat Identity: " + txtSeatID.Text, "alert-success");
                            ClearForm();
                            LoadSeats();
                        }
                        catch (Exception ex)
                        {
                            tr.Rollback();
                            ShowMessage("Operational Error: " + ex.Message, "alert-danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtSeatID.Text))
                {
                    ShowMessage("Notice: Focus on a seat record to remove.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    using (OracleTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Delete from bridge table first
                            string queryBridge = "DELETE FROM HALL_SEAT WHERE SEAT_SEAT_ID = :SID";
                            OracleCommand cmdBridge = new OracleCommand(queryBridge, conn);
                            cmdBridge.BindByName = true;
                            cmdBridge.Parameters.Add(new OracleParameter("SID", txtSeatID.Text.Trim()));
                            cmdBridge.ExecuteNonQuery();

                            // 2. Delete from SEAT table
                            string querySeat = "DELETE FROM SEAT WHERE SEAT_ID = :SID";
                            OracleCommand cmdSeat = new OracleCommand(querySeat, conn);
                            cmdSeat.BindByName = true;
                            cmdSeat.Parameters.Add(new OracleParameter("SID", txtSeatID.Text.Trim()));
                            int rows = cmdSeat.ExecuteNonQuery();
                            
                            tr.Commit();

                            if (rows > 0)
                            {
                                ShowMessage("🗑️ Record Purged: Seat identity " + txtSeatID.Text + " removed.", "alert-success");
                                ClearForm();
                                LoadSeats();
                            }
                            else
                            {
                                ShowMessage("Search Failure: Seat identity not found.", "alert-warning");
                            }
                        }
                        catch (OracleException ex)
                        {
                            tr.Rollback();
                            if (ex.Number == 2292)
                            {
                                ShowMessage("Security Violation: Cannot remove seat. This seat is linked to active booking histories or ticket tokens.", "alert-warning");
                            }
                            else
                            {
                                ShowMessage("Database System Error: " + ex.Message, "alert-danger");
                            }
                        }
                        catch (Exception ex)
                        {
                            tr.Rollback();
                            ShowMessage("Execution Failure: " + ex.Message, "alert-danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("System Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Visible = false;
        }

        protected void gvSeats_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvSeats.SelectedRow;
                txtSeatID.Text = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtRow.Text = Server.HtmlDecode(row.Cells[2].Text).Trim();
                txtNumber.Text = Server.HtmlDecode(row.Cells[3].Text).Replace("&nbsp;", "").Trim();
                ddlSeatType.SelectedValue = Server.HtmlDecode(row.Cells[4].Text).Trim();
                ddlActive.SelectedValue = Server.HtmlDecode(row.Cells[5].Text).Trim();
                
                // Note: Hall ID might be stored as DataKey or in a hidden column if needed. 
                // For now, we assume cell index 7 or similar if we add it to the GridView, or we find by Hall Number (not ideal).
                // Let's ensure the GridView on .aspx has the HALL_HALL_ID as a BoundField at the end.
                string hallId = Server.HtmlDecode(row.Cells[7].Text).Replace("&nbsp;", "").Trim();
                if (ddlHall.Items.FindByValue(hallId) != null)
                    ddlHall.SelectedValue = hallId;
                
                txtSeatID.ReadOnly = true; 
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Focus Error: " + ex.Message, "alert-danger");
            }
        }

        private void ClearForm()
        {
            txtSeatID.Text = "";
            txtRow.Text = "";
            txtNumber.Text = "";
            ddlSeatType.SelectedIndex = 0;
            ddlActive.SelectedIndex = 0;
            ddlHall.SelectedIndex = 0;
            txtSeatID.ReadOnly = false;
            gvSeats.SelectedIndex = -1;
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert " + cssClass + " d-block fade-in shadow-sm";
            lblMessage.Visible = true;
        }
    }
}