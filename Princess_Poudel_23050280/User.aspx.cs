using System;
using System.Data;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Text;

namespace Princess_Poudel_23050280
{
    public partial class User : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    // USER is a reserved word in Oracle, requires double quotes
                    string query = "SELECT USER_ID, USER_NAME, USER_EMAIL, USER_PHONE, REGISTERED_DATE, USER_STATUS FROM \"USER\" ORDER BY USER_ID ASC";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    gvUsers.DataSource = dt;
                    gvUsers.DataBind();

                    if (dt.Rows.Count > 0)
                    {
                        lblMessage.Visible = false;
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 942)
                    ShowMessage("CRITICAL: Database Table 'USER' does not exist.", "alert-danger");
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
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                ShowMessage("Security Violation: A password is required for new digital identity establishment.", "alert-warning");
                return;
            }
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "INSERT INTO \"USER\" (USER_ID, USER_NAME, USER_EMAIL, USER_PHONE, REGISTERED_DATE, USER_STATUS, PASSWORD_HASH) " +
                                 "VALUES (:ID, :Name, :Email, :Phone, SYSDATE, :Status, :Pass)";
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("ID", txtUserID.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Name", txtUserName.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    
                    // Improved Security: SHA256 Hashing with project-specific logic
                    string hashedPassword = HashPassword(txtPassword.Text);
                    cmd.Parameters.Add(new OracleParameter("Pass", hashedPassword));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    
                    ShowMessage("✨ Success! Digital identity created for: " + txtUserName.Text, "alert-success");
                    ClearForm();
                    LoadUsers();
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                    ShowMessage("ValidationError: Identity ID '" + txtUserID.Text + "' already allocated.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtUserID.Text))
                {
                    ShowMessage("Notice: Focus on a user identity first to update.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string password = txtPassword.Text.Trim();
                    string query;
                    
                    if (!string.IsNullOrEmpty(password))
                    {
                        query = "UPDATE \"USER\" SET USER_NAME = :Name, USER_EMAIL = :Email, USER_PHONE = :Phone, " +
                                "USER_STATUS = :Status, PASSWORD_HASH = :Pass WHERE USER_ID = :UserID";
                    }
                    else
                    {
                        query = "UPDATE \"USER\" SET USER_NAME = :Name, USER_EMAIL = :Email, USER_PHONE = :Phone, " +
                                "USER_STATUS = :Status WHERE USER_ID = :UserID";
                    }
                    
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("Name", txtUserName.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Email", txtEmail.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Phone", txtPhone.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("Status", ddlStatus.SelectedValue));
                    
                    if (!string.IsNullOrEmpty(password))
                    {
                        cmd.Parameters.Add(new OracleParameter("Pass", HashPassword(password)));
                    }
                    
                    cmd.Parameters.Add(new OracleParameter("UserID", txtUserID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🔄 System Update successful for Identity: " + txtUserName.Text, "alert-success");
                        ClearForm();
                        LoadUsers();
                    }
                    else
                    {
                        ShowMessage("Identification Failure: User identity not found.", "alert-warning");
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
                if (string.IsNullOrEmpty(txtUserID.Text))
                {
                    ShowMessage("Notice: Focus on a user identity to remove.", "alert-warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string query = "DELETE FROM \"USER\" WHERE USER_ID = :UserID";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(new OracleParameter("UserID", txtUserID.Text.Trim()));

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    
                    if (rows > 0)
                    {
                        ShowMessage("🗑️ Record Purged: Identity " + txtUserID.Text + " removed from registry.", "alert-success");
                        ClearForm();
                        LoadUsers();
                    }
                    else
                    {
                        ShowMessage("Search Failure: User identity not found.", "alert-warning");
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                    ShowMessage("Security Violation: Cannot remove this user. Active bookings or interactions are linked to this identity.", "alert-warning");
                else
                    ShowMessage("Database System Error: " + ex.Message, "alert-danger");
            }
            catch (Exception ex)
            {
                ShowMessage("Execution Failure: " + ex.Message, "alert-danger");
            }
        }

        protected void gvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvUsers.SelectedRow;
                txtUserID.Text = Server.HtmlDecode(row.Cells[1].Text).Trim();
                txtUserName.Text = Server.HtmlDecode(row.Cells[2].Text).Trim();
                txtEmail.Text = Server.HtmlDecode(row.Cells[3].Text).Replace("&nbsp;", "").Trim();
                txtPhone.Text = Server.HtmlDecode(row.Cells[4].Text).Replace("&nbsp;", "").Trim();
                ddlStatus.SelectedValue = Server.HtmlDecode(row.Cells[6].Text).Trim(); // Status is usually 6th column if 5th is date
                
                txtUserID.ReadOnly = true; 
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Focus Error: " + ex.Message, "alert-danger");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Visible = false;
        }

        private void ClearForm()
        {
            txtUserID.Text = "";
            txtUserName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtPassword.Attributes["value"] = ""; // Clear password field
            txtPassword.Text = "";
            ddlStatus.SelectedIndex = 0;
            txtUserID.ReadOnly = false;
            gvUsers.SelectedIndex = -1;
        }

        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;
            
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Simple Salt for project consistency
                string salt = "KumariCinemas_2024_Princess";
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password + salt));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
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