<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs" Inherits="Princess_Poudel_23050280.UserTicket" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Admission Ledger | KumariCinemas</title>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="styles.css" rel="stylesheet" />
</head>
<body class="bg-deep">
    <form id="form1" runat="server">
        <!-- ADVANCED TOP NAVIGATION PILLS -->
        <div class="container-fluid pt-4">
            <div class="d-flex justify-content-center">
                <nav class="nav p-2 report-pills shadow-lg">
                    <a class="nav-link report-pill-link text-muted" href="Dashboard.aspx"><i class="fas fa-grid-2 me-2"></i>Dashboard</a>
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="UserTicket.aspx">User Ledger</a>
                    <a class="nav-link report-pill-link text-muted" href="Occupancy.aspx">Occupancy</a>
                    <a class="nav-link report-pill-link text-muted" href="MovieSchedule.aspx">Schedules</a>
                </nav>
            </div>
        </div>

        <div class="container py-5">
            <div class="row mb-5 fade-in">
                <div class="col-12 text-center">
                    <span class="badge bg-primary px-3 py-2 rounded-pill mb-3 shadow text-uppercase small">Premium Intelligence Report</span>
                    <h1 class="display-4 fw-bold text-white mb-2">User Admission Ledger</h1>
                    <p class="text-muted lead mx-auto" style="max-width: 700px;">Comprehensive audit trail of historical ticketing distributions and patron reservation activities.</p>
                </div>
            </div>

            <!-- FILTER SECTION -->
            <div class="row mb-5">
                <div class="col-lg-8 mx-auto">
                    <div class="card card-premium p-4 shadow-lg border-0">
                        <div class="row align-items-center">
                            <div class="col-md-8">
                                <label class="form-label text-primary small fw-bold mb-2">Synchronize Patron Directory</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent border-end-0 text-muted"><i class="fas fa-user-tag"></i></span>
                                    <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select border-start-0" 
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlUser_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4 mt-3 mt-md-0 d-flex gap-2">
                                <asp:LinkButton ID="btnRefresh" runat="server" CssClass="btn btn-primary btn-glow w-100 py-3 mt-4" OnClick="btnRefresh_Click">
                                    <i class="fas fa-sync-alt me-2 fa-spin-hover"></i>Refresh Ledger
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- DATA SECTION -->
            <div class="row">
                <div class="col-12">
                   <asp:Label ID="lblMessage" runat="server" CssClass="alert text-center mb-4 d-none" Visible="false"></asp:Label>
                   
                   <div class="table-container shadow-2xl p-2 rounded-32 bg-glass border border-white-10">
                       <asp:GridView ID="gvUserTickets" runat="server" AutoGenerateColumns="False" 
                           CssClass="table table-premium mb-0" GridLines="None" ShowHeaderWhenEmpty="true">
                           <Columns>
                               <asp:TemplateField HeaderText="Reservation Detail">
                                   <ItemTemplate>
                                       <div class="d-flex align-items-center">
                                           <div class="icon-box-sm bg-gradient-primary me-3 text-white rounded-circle d-flex align-items-center justify-content-center shadow-sm" style="width: 45px; height: 45px;">
                                               <i class="fas fa-ticket-alt"></i>
                                           </div>
                                           <div>
                                               <span class="text-white fw-bold d-block">#<%# Eval("BOOKING_ID") %></span>
                                               <small class="text-muted d-block"><%# Eval("SHOW_DATE", "{0:MMM dd, yyyy}") %></small>
                                           </div>
                                       </div>
                                   </ItemTemplate>
                               </asp:TemplateField>
                               
                               <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Feature Film" ItemStyle-CssClass="fw-semibold text-white" />
                               
                               <asp:TemplateField HeaderText="Strategic Location">
                                   <ItemTemplate>
                                       <div class="badge bg-dark border-glass text-muted px-3 py-2 rounded-pill">
                                           <i class="fas fa-couch me-2 text-primary"></i>Hall <%# Eval("HALL_NUMBER") %>: <%# Eval("SEAT_DETAILS") %>
                                       </div>
                                   </ItemTemplate>
                               </asp:TemplateField>

                               <asp:TemplateField HeaderText="Final Valuation">
                                   <ItemTemplate>
                                       <span class="text-gradient-gold fw-bold">Rs. <%# Eval("FINALPRICEAPPLIED", "{0:N2}") %></span>
                                   </ItemTemplate>
                               </asp:TemplateField>

                               <asp:TemplateField HeaderText="Operational Status">
                                   <ItemTemplate>
                                       <span class='<%# "badge rounded-pill px-4 py-2 shadow-sm " + GetStatusClass(Eval("TICKET_STATUS").ToString()) %>'>
                                           <%# Eval("TICKET_STATUS") %>
                                       </span>
                                   </ItemTemplate>
                               </asp:TemplateField>
                           </Columns>
                           <HeaderStyle CssClass="text-muted text-uppercase small" />
                           <EmptyDataTemplate>
                               <div class="p-5 text-center fade-in">
                                   <i class="fas fa-folder-open fa-5x mb-4 text-muted opacity-25"></i>
                                   <h4 class="text-white mb-2">Ledger Stream Unsynchronized</h4>
                                   <p class="text-muted">Select an active patron or check back later for live ticketing data.</p>
                               </div>
                           </EmptyDataTemplate>
                       </asp:GridView>
                   </div>
                </div>
            </div>
        </div>
    </form>
    
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
