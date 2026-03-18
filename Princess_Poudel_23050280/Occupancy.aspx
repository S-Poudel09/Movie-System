<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Occupancy.aspx.cs" Inherits="Princess_Poudel_23050280.Occupancy" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Yield & Capacity Intelligence | KumariCinemas</title>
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
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Occupancy.aspx">Occupancy</a>
                    <a class="nav-link report-pill-link text-muted" href="MovieSchedule.aspx">Schedules</a>
                </nav>
            </div>
        </div>

        <div class="container py-5">
            <div class="row mb-5 text-center fade-in">
                <div class="col-12">
                   <h1 class="display-4 fw-bold text-white mb-2">Yield & Capacity Intelligence</h1>
                   <p class="text-muted lead">Real-time performance analytics for auditorium saturation and revenue yield per film catalog.</p>
                </div>
            </div>

            <div class="row mb-5 justify-content-center">
                <div class="col-lg-6">
                    <div class="card card-premium p-4">
                        <label class="form-label text-primary small fw-bold mb-2">Film Catalog Selection</label>
                        <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select border-1 mb-4" 
                            AutoPostBack="true" OnSelectedIndexChanged="ddlMovie_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:LinkButton ID="btnRefresh" runat="server" CssClass="btn btn-primary w-100 py-3 mt-2 btn-glow" OnClick="btnRefresh_Click">
                            <i class="fas fa-sync-alt me-2"></i>Analyze Live Occupancy
                        </asp:LinkButton>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12">
                   <div class="table-container p-2 rounded-32 bg-glass border-white-10 shadow-2xl">
                       <asp:GridView ID="gvOccupancy" runat="server" AutoGenerateColumns="False" 
                           CssClass="table table-premium mb-0" GridLines="None" ShowHeaderWhenEmpty="true">
                           <Columns>
                               <asp:TemplateField HeaderText="Performance Rank">
                                   <ItemTemplate>
                                       <div class='<%# "badge rounded-circle d-flex align-items-center justify-content-center " + GetRankClass(Convert.ToInt32(Eval("RANK"))) %>' 
                                            style="width: 45px; height: 45px; font-size: 1.2rem;">
                                           <%# Eval("RANK") %>
                                       </div>
                                   </ItemTemplate>
                               </asp:TemplateField>

                               <asp:TemplateField HeaderText="Auditorium Metadata">
                                   <ItemTemplate>
                                       <div class="d-flex flex-column">
                                           <span class="text-white fw-bold"><%# Eval("BRANCH_NAME") %></span>
                                           <small class="text-muted"><i class="fas fa-person-booth me-1 ms-3"></i>Hall <%# Eval("HALL_NUMBER") %></small>
                                       </div>
                                   </ItemTemplate>
                               </asp:TemplateField>

                               <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Feature Film" ItemStyle-CssClass="fw-semibold text-white" />
                               
                               <asp:TemplateField HeaderText="Saturation Intelligence" ItemStyle-Width="300px">
                                   <ItemTemplate>
                                       <div class="d-flex align-items-center justify-content-between mb-2">
                                           <span class="text-muted small"><%# Eval("TICKETS_SOLD") %> / <%# Eval("HALL_CAPACITY") %> Admissions</span>
                                           <span class="text-gradient-primary fw-bold"><%# Eval("OCCUPANCY_PERCENTAGE") %>%</span>
                                       </div>
                                       <div class="progress-advanced">
                                            <div class='<%# "progress-bar progress-bar-glow " + GetProgressColor(Convert.ToDouble(Eval("OCCUPANCY_PERCENTAGE"))) %>' 
                                                 style='width: <%# Eval("OCCUPANCY_PERCENTAGE") %>%;'></div>
                                        </div>
                                   </ItemTemplate>
                               </asp:TemplateField>

                               <asp:TemplateField HeaderText="Yield Valuation">
                                   <ItemTemplate>
                                       <span class="text-gradient-gold fw-bold">Rs. <%# Eval("TOTAL_SALES", "{0:N2}") %></span>
                                   </ItemTemplate>
                               </asp:TemplateField>
                           </Columns>
                           <HeaderStyle CssClass="text-muted text-uppercase small" />
                           <EmptyDataTemplate>
                               <div class="p-5 text-center fade-in">
                                   <i class="fas fa-chart-areaspline fa-5x mb-4 opacity-25 text-muted"></i>
                                   <h4 class="text-white">Analyzing Market Saturation...</h4>
                                   <p class="text-muted">No live performance data available for this selection.</p>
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
