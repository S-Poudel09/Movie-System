<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Booking.aspx.cs" Inherits="Princess_Poudel_23050280.Booking" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Booking Management | KumariCinemas</title>
    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="styles.css" rel="stylesheet" />
</head>
<body class="bg-deep">
    <form id="form1" runat="server">
        <div class="container py-5 fade-in">
            <!-- Advanced Navigation Pills -->
            <div class="d-flex justify-content-center mb-5">
                <nav class="nav p-2 report-pills shadow-lg">
                    <a class="nav-link report-pill-link text-muted" href="Dashboard.aspx"><i class="fas fa-home me-2"></i>Dashboard</a>
                    <a class="nav-link report-pill-link text-muted" href="Movie.aspx">Movies</a>
                    <a class="nav-link report-pill-link text-muted" href="Show.aspx">Shows</a>
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Booking.aspx">Bookings</a>
                    <a class="nav-link report-pill-link text-muted" href="Ticket.aspx">Tickets</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-5 fw-bold text-gradient mb-2"><i class="fas fa-receipt me-3 text-primary fa-beat-slow"></i>Reservation & Booking Control</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Orchestrate audience reservations, manage payment lifecycles, and synchronize screening allocations across the network.</p>
            </div>

            <div class="row justify-content-center mb-4">
                <div class="col-8">
                   <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block text-center" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="row g-5">
                <!-- Data Entry Sidebar -->
                <div class="col-lg-5">
                    <div class="card card-premium shadow-lg h-100 border-0 overflow-hidden">
                        <div class="card-header bg-primary py-4">
                            <h4 class="mb-0 text-white"><i class="fas fa-edit me-2"></i>Booking Particulars</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label">Booking Identity (ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-hashtag"></i></span>
                                    <asp:TextBox ID="txtBookingID" runat="server" CssClass="form-control" placeholder="e.g. BK001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvBookingID" runat="server" ControlToValidate="txtBookingID" ErrorMessage="Booking ID is required" ForeColor="#f43f5e" ValidationGroup="BookingGroup" Display="Dynamic" />
                            </div>
                            
                            <div class="mb-4">
                                <label class="form-label">Target Patron (User)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-user"></i></span>
                                    <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <asp:RequiredFieldValidator ID="rfvUser" runat="server" ControlToValidate="ddlUser" InitialValue="" ErrorMessage="User selection required" ForeColor="#f43f5e" ValidationGroup="BookingGroup" Display="Dynamic" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label">Scheduled Cinematic Show</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-film"></i></span>
                                    <asp:DropDownList ID="ddlShow" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <asp:RequiredFieldValidator ID="rfvShow" runat="server" ControlToValidate="ddlShow" InitialValue="" ErrorMessage="Show selection required" ForeColor="#f43f5e" ValidationGroup="BookingGroup" Display="Dynamic" />
                            </div>

                            <div class="mb-5">
                                <label class="form-label">Reservation lifecycle (Status)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-check-circle"></i></span>
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="Confirmed (Paid)" Value="Confirmed"></asp:ListItem>
                                        <asp:ListItem Text="Reserved (Pending)" Value="Reserved"></asp:ListItem>
                                        <asp:ListItem Text="Cancelled" Value="Cancelled"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary btn-glow py-3" OnClick="btnSave_Click" ValidationGroup="BookingGroup">
                                    <i class="fas fa-cloud-upload-alt me-2"></i> Commit Reservation
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-info text-white py-3 w-100" OnClick="btnUpdate_Click" ValidationGroup="BookingGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger py-3 w-100" OnClick="btnDelete_Click" OnClientClick="return confirm('Note: Revoking this booking will affect associated financial records. Proceed?');">
                                            Revoke
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-outline-secondary py-3 w-100 border-glass" OnClick="btnClear_Click" CausesValidation="false">
                                    Reset Registry
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Data Records Visualizer -->
                <div class="col-lg-7">
                    <div class="card card-premium shadow-lg h-100 border-0">
                        <div class="card-header bg-dark text-white d-flex justify-content-between align-items-center py-4">
                            <h5 class="mb-0 fw-bold"><i class="fas fa-list-ul me-2 text-primary"></i>Global Booking Registry</h5>
                            <span class="badge bg-primary px-3 py-1 rounded-pill">Live Stream</span>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvBookings" runat="server" AutoGenerateColumns="False" 
                                    CssClass="table table-premium mb-0" 
                                    OnSelectedIndexChanged="gvBookings_SelectedIndexChanged" 
                                    DataKeyNames="BOOKING_ID" 
                                    GridLines="None">
                                    <Columns>
                                        <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-pen-nib'></i>" ControlStyle-CssClass="btn btn-sm btn-outline-primary px-3 rounded-pill" />
                                        <asp:BoundField DataField="BOOKING_ID" HeaderText="ID" ItemStyle-Font-Bold="true" />
                                        <asp:BoundField DataField="USER_NAME" HeaderText="Patron" ItemStyle-CssClass="fw-semibold text-white" />
                                        <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" ItemStyle-CssClass="text-gradient-primary fw-bold" />
                                        <asp:BoundField DataField="BOOKINGDATETIME" HeaderText="Recorded" DataFormatString="{0:MMM dd, HH:mm}" />
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <span class='<%# "badge rounded-pill px-3 py-2 " + (Eval("BOOKING_STATUS").ToString() == "Confirmed" ? "bg-success" : (Eval("BOOKING_STATUS").ToString() == "Reserved" ? "bg-warning text-dark" : "bg-danger")) %>'>
                                                    <%# Eval("BOOKING_STATUS") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-receipt fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">Registry Integrity Void</h4>
                                            <p class="text-muted">No booking records have been established in the system network.</p>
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