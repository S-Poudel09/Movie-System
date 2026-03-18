<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Hall.aspx.cs" Inherits="Princess_Poudel_23050280.Hall" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Auditorium Management | KumariCinemas</title>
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
                    <a class="nav-link report-pill-link text-muted" href="Location.aspx">Locations</a>
                    <a class="nav-link report-pill-link text-muted" href="Cinema_Branch.aspx">Branches</a>
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Hall.aspx">Halls</a>
                    <a class="nav-link report-pill-link text-muted" href="Seat.aspx">Seats</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-4 fw-bold text-gradient mb-2"><i class="fas fa-film me-3 text-info fa-beat-slow"></i>Auditorium & Hall Registry</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Architecting world-class screening environments across your global branch network with precision capacity management.</p>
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
                        <div class="card-header bg-info py-4">
                            <h4 class="mb-0 text-white"><i class="fas fa-hammer me-2"></i>Space Configuration</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label small text-white fw-bold">Hall Identifier (ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-id-card"></i></span>
                                    <asp:TextBox ID="txtHallID" runat="server" CssClass="form-control" placeholder="e.g. H001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvHallID" runat="server" ControlToValidate="txtHallID" ErrorMessage="Hall ID required" ForeColor="#f43f5e" ValidationGroup="HallGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-white fw-bold">Hall Number / Designation</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-door-open"></i></span>
                                    <asp:TextBox ID="txtHallNumber" runat="server" CssClass="form-control" placeholder="e.g. 1 / IMAX" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvNumber" runat="server" ControlToValidate="txtHallNumber" ErrorMessage="Number required" ForeColor="#f43f5e" ValidationGroup="HallGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-white fw-bold">Seat Capacity</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-chair"></i></span>
                                    <asp:TextBox ID="txtCapacity" runat="server" CssClass="form-control" TextMode="Number" placeholder="250" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvCapacity" runat="server" ControlToValidate="txtCapacity" ErrorMessage="Capacity required" ForeColor="#f43f5e" ValidationGroup="HallGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-primary fw-bold">Technological Classification</label>
                                <asp:DropDownList ID="ddlHallType" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Standard 2K Projection" Value="Standard"></asp:ListItem>
                                    <asp:ListItem Text="IMAX with Laser" Value="IMAX"></asp:ListItem>
                                    <asp:ListItem Text="4DX Immersive Experience" Value="4DX"></asp:ListItem>
                                    <asp:ListItem Text="Platinum Luxury Lounge" Value="Platinum"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="mb-5">
                                <label class="form-label small text-primary fw-bold">Branch Anchor</label>
                                <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvBranch" runat="server" ControlToValidate="ddlBranch" InitialValue="" ErrorMessage="Branch link required" ForeColor="#f43f5e" ValidationGroup="HallGroup" Display="Dynamic" CssClass="small" />
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-info text-white btn-glow py-3 fw-bold" OnClick="btnSave_Click" ValidationGroup="HallGroup">
                                    <i class="fas fa-plus-circle me-2"></i> Provision Auditorium
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-primary text-white py-3 w-100 fw-bold" OnClick="btnUpdate_Click" ValidationGroup="HallGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger py-3 w-100 fw-bold" OnClick="btnDelete_Click" OnClientClick="return confirm('Note: Evoking an auditorium record will affect current schedules. Proceed?');">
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
                            <h5 class="mb-0 fw-bold"><i class="fas fa-layer-group me-2 text-info"></i>Hall Ecosystem</h5>
                            <span class="badge bg-info px-3 py-1 rounded-pill text-dark small fw-bold">Live Streams</span>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvHalls" runat="server" AutoGenerateColumns="False" 
                                    CssClass="table table-premium mb-0" 
                                    OnSelectedIndexChanged="gvHalls_SelectedIndexChanged" 
                                    DataKeyNames="HALL_ID" 
                                    GridLines="None">
                                    <Columns>
                                        <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-pen-nib'></i>" ControlStyle-CssClass="btn btn-sm btn-outline-info px-3 rounded-pill" />
                                        <asp:BoundField DataField="HALL_ID" HeaderText="ID" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Designation">
                                            <ItemTemplate>
                                                <span class="text-gradient-primary fw-bold">Hall <%# Eval("HALL_NUMBER") %></span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tech Spec">
                                            <ItemTemplate>
                                                <span class='<%# "badge rounded-pill px-2 py-1 " + (Eval("HALL_TYPE").ToString() == "IMAX" ? "bg-primary" : (Eval("HALL_TYPE").ToString() == "Platinum" ? "bg-warning text-dark" : "bg-info text-dark")) %>'>
                                                    <%# Eval("HALL_TYPE") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" ItemStyle-CssClass="text-white" />
                                        <asp:BoundField DataField="BRANCH_NAME" HeaderText="Branch Network" />
                                        <asp:BoundField DataField="CINEMA_BRANCH_BRANCH_ID" HeaderText="BranchID" HeaderStyle-CssClass="d-none" ItemStyle-CssClass="d-none" />
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-building-circle-exclamation fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">Auditorium Registry Void</h4>
                                            <p class="text-muted">No screening spaces have been established in the network directory.</p>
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