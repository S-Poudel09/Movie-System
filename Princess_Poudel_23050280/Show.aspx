<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Show.aspx.cs" Inherits="Princess_Poudel_23050280.Show" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Timeline Scheduler | KumariCinemas</title>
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
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Show.aspx">Shows</a>
                    <a class="nav-link report-pill-link text-muted" href="Booking.aspx">Bookings</a>
                    <a class="nav-link report-pill-link text-muted" href="Ticket.aspx">Tickets</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-4 fw-bold text-gradient mb-2"><i class="fas fa-calendar-days me-3 text-success fa-beat-slow"></i>Cinematic Timeline Scheduler</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Synchronize movie screenings, auditorium allocations, and dynamic session pricing across the global network.</p>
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
                        <div class="card-header bg-primary py-4">
                            <h4 class="mb-0 text-white"><i class="fas fa-clock me-2"></i>Session Parameters</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label small text-white fw-bold">Show Token (ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-fingerprint"></i></span>
                                    <asp:TextBox ID="txtShowID" runat="server" CssClass="form-control" placeholder="e.g. SH001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvShowID" runat="server" ControlToValidate="txtShowID" ErrorMessage="Token required" ForeColor="#f43f5e" ValidationGroup="ShowGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="row g-3 mb-4">
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Movie Catalog</label>
                                    <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Auditorium</label>
                                    <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="row g-3 mb-4">
                                <div class="col-md-12">
                                    <label class="form-label small text-white fw-bold">Screening Date</label>
                                    <asp:TextBox ID="txtShowDate" runat="server" CssClass="form-control" TextMode="Date" />
                                    <asp:RequiredFieldValidator ID="rfvDate" runat="server" ControlToValidate="txtShowDate" ErrorMessage="Date required" ForeColor="#f43f5e" ValidationGroup="ShowGroup" Display="Dynamic" CssClass="small" />
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Start Time</label>
                                    <asp:TextBox ID="txtStartTime" runat="server" CssClass="form-control" TextMode="Time" />
                                    <asp:RequiredFieldValidator ID="rfvStart" runat="server" ControlToValidate="txtStartTime" ErrorMessage="Start required" ForeColor="#f43f5e" ValidationGroup="ShowGroup" Display="Dynamic" CssClass="small" />
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">End Time</label>
                                    <asp:TextBox ID="txtEndTime" runat="server" CssClass="form-control" TextMode="Time" />
                                    <asp:RequiredFieldValidator ID="rfvEnd" runat="server" ControlToValidate="txtEndTime" ErrorMessage="End required" ForeColor="#f43f5e" ValidationGroup="ShowGroup" Display="Dynamic" CssClass="small" />
                                </div>
                            </div>

                            <div class="row g-3 mb-5">
                                <div class="col-md-12">
                                    <label class="form-label small text-white fw-bold">Standard Admission Fee (Rs.)</label>
                                    <div class="input-group">
                                        <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-money-bill-1"></i></span>
                                        <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" TextMode="Number" step="0.01" placeholder="e.g. 250.00" />
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <label class="form-label small text-white fw-bold">Event Lifecycle</label>
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="Scheduled (Pending)" Value="Scheduled"></asp:ListItem>
                                        <asp:ListItem Text="Live (Now Airing)" Value="Live"></asp:ListItem>
                                        <asp:ListItem Text="Completed" Value="Completed"></asp:ListItem>
                                        <asp:ListItem Text="Cancelled" Value="Cancelled"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary btn-glow py-3" OnClick="btnSave_Click" ValidationGroup="ShowGroup">
                                    <i class="fas fa-calendar-plus me-2"></i> Register Schedule
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-info text-white py-3 w-100" OnClick="btnUpdate_Click" ValidationGroup="ShowGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger py-3 w-100" OnClick="btnDelete_Click" OnClientClick="return confirm('Note: Deleting a session will revoke all associated audience bookings. Continue?');">
                                            Remove
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-outline-secondary py-3 w-100 border-glass" OnClick="btnClear_Click" CausesValidation="false">
                                    <i class="fas fa-eraser me-2"></i> Reset Registry
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Data Records Visualizer -->
                <div class="col-lg-7">
                    <div class="card card-premium shadow-lg h-100 border-0">
                        <div class="card-header bg-dark text-white d-flex justify-content-between align-items-center py-4">
                            <h5 class="mb-0 fw-bold"><i class="fas fa-list-check me-2 text-primary"></i>Operational Timeline</h5>
                            <span class="badge bg-primary px-3 py-1 rounded-pill">Live Feed</span>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvShows" runat="server" AutoGenerateColumns="False" 
                                    CssClass="table table-premium mb-0" 
                                    OnSelectedIndexChanged="gvShows_SelectedIndexChanged" 
                                    DataKeyNames="SHOW_ID" 
                                    GridLines="None">
                                    <Columns>
                                        <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-pen-nib'></i>" ControlStyle-CssClass="btn btn-sm btn-outline-primary px-3 rounded-pill" />
                                        <asp:BoundField DataField="SHOW_ID" HeaderText="ID" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Feature Film">
                                            <ItemTemplate>
                                                <span class="text-gradient-primary fw-bold"><%# Eval("TITLE") %></span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" DataFormatString="{0:MMM dd}" />
                                        <asp:TemplateField HeaderText="State">
                                            <ItemTemplate>
                                                <span class='<%# "badge rounded-pill px-3 py-2 " + (Eval("SHOW_STATUS").ToString() == "Scheduled" ? "bg-dark border-glass text-muted" : "bg-success shadow-sm") %>'>
                                                    <%# Eval("SHOW_STATUS") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-calendar-xmark fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">Timeline Synchronized</h4>
                                            <p class="text-muted">No cinematic screening sessions have been established in the registry.</p>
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