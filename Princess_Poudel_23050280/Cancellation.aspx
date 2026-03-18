<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cancellation.aspx.cs" Inherits="Princess_Poudel_23050280.Cancellation" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Revocation Management | KumariCinemas</title>
    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="styles.css" rel="stylesheet" />
    <style>
        .page-header {
            background: linear-gradient(135deg, rgba(244, 63, 94, 0.1), rgba(225, 29, 72, 0.1));
            padding: 2.5rem;
            border-radius: 20px;
            margin-bottom: 2.5rem;
            border: 1px solid var(--border);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container py-5 fade-in">
            <!-- Global Navigation Pills -->
            <div class="d-flex justify-content-center mb-5">
                <nav class="nav nav-pills p-2 bg-card rounded-pill border border-dark shadow">
                    <a class="nav-link" href="Dashboard.aspx"><i class="fas fa-home me-2"></i>Dashboard</a>
                    <a class="nav-link" href="Location.aspx">Locations</a>
                    <a class="nav-link" href="Cinema_Branch.aspx">Branches</a>
                    <a class="nav-link" href="Hall.aspx">Halls</a>
                    <a class="nav-link" href="Seat.aspx">Seats</a>
                    <a class="nav-link" href="Movie.aspx">Movies</a>
                    <a class="nav-link" href="Booking.aspx">Bookings</a>
                    <a class="nav-link active" href="Cancellation.aspx">Cancellations</a>
                    <a class="nav-link" href="Payment.aspx">Payments</a>
                    <a class="nav-link" href="User.aspx">Users</a>
                </nav>
            </div>

            <div class="page-header text-center">
                <h1 class="display-5 fw-bold text-gradient mb-2"><i class="fas fa-undo me-3 text-danger"></i>Reservation Revocation Portal</h1>
                <p class="text-muted lead">Process and manage ticket cancellations and refund requests from the audience network</p>
            </div>

            <div class="row justify-content-center mb-4">
                <div class="col-12">
                   <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="row g-5">
                <!-- Data Entry Sidebar -->
                <div class="col-lg-5">
                    <div class="card shadow-lg h-100">
                        <div class="card-header bg-danger py-3">
                            <h4 class="mb-0 text-white"><i class="fas fa-ban me-2"></i>Revocation Blueprint</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label">Cancellation Token (ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-dark border-secondary text-danger"><i class="fas fa-fingerprint"></i></span>
                                    <asp:TextBox ID="txtCancellationID" runat="server" CssClass="form-control" placeholder="e.g. CN001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvCancellationID" runat="server" ControlToValidate="txtCancellationID" ErrorMessage="Cancellation ID is required" ForeColor="#f43f5e" ValidationGroup="CancelGroup" Display="Dynamic" />
                            </div>
                            
                            <div class="mb-4">
                                <label class="form-label">Target Entrance Token (Ticket)</label>
                                <asp:DropDownList ID="ddlTicket" runat="server" CssClass="form-select"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvTicket" runat="server" ControlToValidate="ddlTicket" InitialValue="" ErrorMessage="Ticket selection required" ForeColor="#f43f5e" ValidationGroup="CancelGroup" Display="Dynamic" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label">Reason for Revocation</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-dark border-secondary text-danger"><i class="fas fa-comment-dots"></i></span>
                                    <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Describe the reason for reversal..." />
                                </div>
                            </div>

                            <div class="mb-5">
                                <label class="form-label">Decision Status</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Approved (Refunded)" Value="Approved"></asp:ListItem>
                                    <asp:ListItem Text="Pending Review" Value="Pending"></asp:ListItem>
                                    <asp:ListItem Text="Rejected" Value="Rejected"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-danger py-3 fw-bold shadow-sm" OnClick="btnSave_Click" ValidationGroup="CancelGroup">
                                    <i class="fas fa-check-circle me-2"></i> Execute Revocation
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-info text-white py-3 w-100 shadow-sm" OnClick="btnUpdate_Click" ValidationGroup="CancelGroup">
                                            <i class="fas fa-sync me-1"></i> Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-secondary py-3 w-100 shadow-sm" OnClick="btnDelete_Click" OnClientClick="return confirm('Warning: Purging an audit log is a permanent action. Continue?');">
                                            <i class="fas fa-trash me-1"></i> Purge
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-outline-secondary py-3 w-100" OnClick="btnClear_Click" CausesValidation="false">
                                    <i class="fas fa-eraser me-2"></i> Reset Registry
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Data Records Visualizer -->
                <div class="col-lg-7">
                    <div class="card shadow-lg h-100">
                        <div class="card-header bg-dark text-white d-flex justify-content-between align-items-center py-3">
                            <h5 class="mb-0"><i class="fas fa-history me-2"></i>Revocation Audit Trail</h5>
                            <span class="badge bg-danger px-3 rounded-pill text-white">System Exceptions</span>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvCancellations" runat="server" AutoGenerateColumns="False" 
                                    CssClass="table table-hover table-borderless mb-0" 
                                    OnSelectedIndexChanged="gvCancellations_SelectedIndexChanged" 
                                    DataKeyNames="CANCELLATION_ID" 
                                    GridLines="None">
                                    <Columns>
                                        <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-magnifying-glass'></i>" ControlStyle-CssClass="btn btn-sm btn-outline-danger rounded-circle" />
                                        <asp:BoundField DataField="CANCELLATION_ID" HeaderText="TXN ID" ItemStyle-Font-Bold="true" HeaderStyle-CssClass="ps-3" ItemStyle-CssClass="ps-3" />
                                        <asp:BoundField DataField="CANCELLATION_REASON" HeaderText="Reason" />
                                        <asp:BoundField DataField="TICKET_ID" HeaderText="Token #" />
                                        <asp:BoundField DataField="CANCELLATION_DATE" HeaderText="Stamp" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                                    </Columns>
                                    <HeaderStyle CssClass="text-uppercase small fw-bold bg-dark text-muted py-3" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center text-muted">
                                            <i class="fas fa-ban fa-4x mb-4 opacity-25"></i>
                                            <h5>Audit Log Synchronized</h5>
                                            <p class="mb-0">No cancellation tokens have been logged in the system trail.</p>
                                        </div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>