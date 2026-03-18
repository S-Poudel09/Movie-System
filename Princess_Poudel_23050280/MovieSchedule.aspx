<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MovieSchedule.aspx.cs" Inherits="Princess_Poudel_23050280.MovieSchedule" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Global Cinematic Timeline | KumariCinemas</title>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="styles.css" rel="stylesheet" />
</head>
<body class="bg-deep">
    <form id="form1" runat="server">
        <div class="container-fluid pt-4">
            <div class="d-flex justify-content-center">
                <nav class="nav p-2 report-pills shadow-lg">
                    <a class="nav-link report-pill-link text-muted" href="Dashboard.aspx"><i class="fas fa-grid-2 me-2"></i>Dashboard</a>
                    <a class="nav-link report-pill-link text-muted" href="UserTicket.aspx">User Ledger</a>
                    <a class="nav-link report-pill-link text-muted" href="Occupancy.aspx">Occupancy</a>
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="MovieSchedule.aspx">Schedules</a>
                </nav>
            </div>
        </div>

        <div class="container py-5">
            <div class="row align-items-center mb-5 fade-in">
                <div class="col-lg-6">
                    <h1 class="display-3 fw-bold text-white mb-2">Cinematic Global Timeline</h1>
                    <p class="text-muted lead">Synchronize regional screening schedules and monitor auditorium availability across the global cinematic network.</p>
                </div>
                <div class="col-lg-6">
                    <div class="card card-premium p-4 shadow-2xl border-0">
                        <label class="form-label text-primary fw-bold small mb-2">Regional Synchronizer</label>
                        <div class="d-flex gap-3">
                           <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-select border-1" 
                               AutoPostBack="true" OnSelectedIndexChanged="ddlCity_SelectedIndexChanged"></asp:DropDownList>
                           <asp:LinkButton ID="btnRefresh" runat="server" CssClass="btn btn-primary d-flex align-items-center btn-glow px-4" OnClick="btnRefresh_Click">
                               <i class="fas fa-clock-rotate-left me-2"></i>Sync
                           </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row mb-5">
                <div class="col-12">
                   <div class="table-container p-3 rounded-32 bg-glass border-white-10 shadow-3xl">
                       <asp:GridView ID="gvSchedule" runat="server" AutoGenerateColumns="False" 
                           CssClass="table table-premium mb-0" GridLines="None" ShowHeaderWhenEmpty="true">
                           <Columns>
                               <asp:TemplateField HeaderText="Global Sector">
                                   <ItemTemplate>
                                       <div class="d-flex align-items-center">
                                           <div class="icon-box-sm bg-gradient-2 text-white rounded shadow-sm d-flex align-items-center justify-content-center me-3" style="width: 45px; height: 45px;">
                                               <i class="fas fa-satellite-dish fa-beat-slow"></i>
                                           </div>
                                           <div>
                                               <span class="text-white fw-bold d-block"><%# Eval("THEATER_NAME") %></span>
                                               <small class="text-muted"><i class="fas fa-couch me-2 text-primary"></i>Hall <%# Eval("HALL_NUMBER") %></small>
                                           </div>
                                       </div>
                                   </ItemTemplate>
                               </asp:TemplateField>

                               <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Feature Film" ItemStyle-CssClass="fw-bold text-gradient-primary fs-5" />
                               
                               <asp:TemplateField HeaderText="Screening Window">
                                   <ItemTemplate>
                                       <div class="d-flex align-items-center gap-2">
                                           <span class="badge bg-dark border-glass text-muted rounded-pill px-3 py-2"><i class="fas fa-calendar-day me-2 text-primary"></i><%# Eval("SHOW_DATE", "{0:MMM dd}") %></span>
                                           <span class="badge bg-primary rounded-pill px-4 py-2 shadow-sm fs-6"><%# Eval("STIME") %></span>
                                           <i class="fas fa-long-arrow-right text-muted mx-1"></i>
                                           <span class="badge bg-dark border-glass text-muted rounded-pill px-3 py-2"><%# Eval("ETE_TIME") %></span>
                                       </div>
                                   </ItemTemplate>
                               </asp:TemplateField>

                               <asp:TemplateField HeaderText="Availability Sync">
                                   <ItemTemplate>
                                       <div class="d-flex flex-column align-items-end">
                                           <div class="progress-advanced mb-2" style="width: 150px;">
                                               <div class="progress-bar progress-bar-glow bg-success" 
                                                    style='width: <%# CalculatePercentage(Eval("BOOKED_SEATS"), Eval("TOTAL_SEATS")) %>%;'></div>
                                           </div>
                                           <small class="text-muted"><%# Eval("BOOKED_SEATS") %> / <%# Eval("TOTAL_SEATS") %> Seats Confirmed</small>
                                       </div>
                                   </ItemTemplate>
                               </asp:TemplateField>

                               <asp:TemplateField HeaderText="Entry Valuation">
                                   <ItemTemplate>
                                       <span class="text-white fw-bold fs-5">Rs. <%# Eval("TICKET_PRICE", "{0:N2}") %></span>
                                   </ItemTemplate>
                               </asp:TemplateField>
                           </Columns>
                           <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                           <EmptyDataTemplate>
                               <div class="p-5 text-center fade-in">
                                   <i class="fas fa-calendar-xmark fa-6x mb-4 text-muted opacity-25"></i>
                                   <h4 class="text-white font-outfit">Sourcing Global Timeline...</h4>
                                   <p class="text-muted">No scheduled show sessions were found for the current synchronization parameters.</p>
                               </div>
                           </EmptyDataTemplate>
                       </asp:GridView>
                   </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
