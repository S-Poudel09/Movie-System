<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ticket.aspx.cs" Inherits="Princess_Poudel_23050280.Ticket" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ticket Registry | KumariCinemas</title>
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
                    <a class="nav-link report-pill-link text-muted" href="Booking.aspx">Bookings</a>
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Ticket.aspx">Tickets</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-4 fw-bold text-gradient mb-2"><i class="fas fa-ticket-simple me-3 text-success fa-beat-slow"></i>Digital Token Manifest</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Manage physical entry manifests and cryptographic screening tokens across your cinematic infrastructure.</p>
            </div>

            <div class="row justify-content-center mb-4">
                <div class="col-lg-8">
                   <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block text-center" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="row g-5">
                <!-- Data Entry Sidebar -->
                <div class="col-lg-5">
                    <div class="card card-premium shadow-lg h-100 border-0 overflow-hidden">
                        <div class="card-header bg-success py-4">
                            <h4 class="mb-0 text-white"><i class="fas fa-barcode me-2"></i>Token Blueprint</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label small fw-bold">Ticket Identifier (ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-fingerprint"></i></span>
                                    <asp:TextBox ID="txtTicketID" runat="server" CssClass="form-control" placeholder="e.g. TIC001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvTicketID" runat="server" ControlToValidate="txtTicketID" ErrorMessage="Ticket ID required" ForeColor="#f43f5e" ValidationGroup="TicketGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small fw-bold">Linked Reservation (Booking)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-receipt"></i></span>
                                    <asp:DropDownList ID="ddlBooking" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <asp:RequiredFieldValidator ID="rfvBooking" runat="server" ControlToValidate="ddlBooking" InitialValue="" ErrorMessage="Reservation mapping required" ForeColor="#f43f5e" ValidationGroup="TicketGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small fw-bold">Assigned Physical Asset (Seat)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-couch"></i></span>
                                    <asp:DropDownList ID="ddlSeat" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <asp:RequiredFieldValidator ID="rfvSeat" runat="server" ControlToValidate="ddlSeat" InitialValue="" ErrorMessage="Seat allocation required" ForeColor="#f43f5e" ValidationGroup="TicketGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small fw-bold">Admission Value (Price)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-dollar-sign"></i></span>
                                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" placeholder="0.00" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtPrice" ErrorMessage="Pricing required" ForeColor="#f43f5e" ValidationGroup="TicketGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-5">
                                <label class="form-label small fw-bold">Verification Lifecycle</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Valid (Issued)" Value="Valid"></asp:ListItem>
                                    <asp:ListItem Text="Checked In (Used)" Value="Used"></asp:ListItem>
                                    <asp:ListItem Text="Voided / Revoked" Value="Void"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-success btn-glow py-3 fw-bold" OnClick="btnSave_Click" ValidationGroup="TicketGroup">
                                    <i class="fas fa-print me-2"></i> Authorize & Print Token
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-info text-white py-3 w-100 fw-bold" OnClick="btnUpdate_Click" ValidationGroup="TicketGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger py-3 w-100 fw-bold" OnClick="btnDelete_Click" OnClientClick="return confirm('Warning: Invalidation will permanently revoke this manifest item. Proceed?');">
                                            Revoke
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-outline-secondary py-3 w-100 border-glass" OnClick="btnClear_Click" CausesValidation="false">
                                    <i class="fas fa-eraser me-2"></i> Reset Manifest
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Data Records Visualizer -->
                <div class="col-lg-7">
                    <div class="card card-premium shadow-lg h-100 border-0">
                        <div class="card-header bg-dark text-white d-flex justify-content-between align-items-center py-4">
                            <h5 class="mb-0 fw-bold"><i class="fas fa-sitemap me-2 text-success"></i>Global Ticket Inventory</h5>
                            <span class="badge bg-success px-3 py-1 rounded-pill small fw-bold">Live Stream</span>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False" 
                                    CssClass="table table-premium mb-0" 
                                    OnSelectedIndexChanged="gvTickets_SelectedIndexChanged" 
                                    DataKeyNames="TICKET_ID" 
                                    GridLines="None">
                                    <Columns>
                                        <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-magnifying-glass'></i>" ControlStyle-CssClass="btn btn-sm btn-outline-success px-3 rounded-pill" />
                                        <asp:BoundField DataField="TICKET_ID" HeaderText="ID" ItemStyle-Font-Bold="true" />
                                        <asp:BoundField DataField="FINALPRICEAPPLIED" HeaderText="Fee" DataFormatString="{0:C}" />
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <span class='<%# "badge rounded-pill px-3 py-2 " + (Eval("TICKET_STATUS").ToString() == "Valid" ? "bg-success shadow-sm" : "bg-dark border-glass text-muted") %>'>
                                                    <%# Eval("TICKET_STATUS") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Asset Location">
                                            <ItemTemplate>
                                                <span class="text-gradient-primary fw-bold"><%# Eval("SEAT_NAME") %></span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-ticket-simple fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">Manifest Integrity Void</h4>
                                            <p class="text-muted">No entrance tokens have been established in the digital vault.</p>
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