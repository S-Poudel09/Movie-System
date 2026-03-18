<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Seat.aspx.cs" Inherits="Princess_Poudel_23050280.Seat" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Seat Registry | KumariCinemas</title>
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
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Seat.aspx">Seats</a>
                    <a class="nav-link report-pill-link text-muted" href="Booking.aspx">Bookings</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-4 fw-bold text-gradient mb-2"><i class="fas fa-chair me-3 text-warning fa-beat-slow"></i>Precision Seating Inventory</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Map and categorize individual seat assets across your auditorium network with normalized bridge logic support.</p>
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
                            <h4 class="mb-0 text-white"><i class="fas fa-plus-circle me-2"></i>Seat Configuration</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label small text-white fw-bold">Seat Identifier (ID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-tag"></i></span>
                                    <asp:TextBox ID="txtSeatID" runat="server" CssClass="form-control" placeholder="e.g. S001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvSeatID" runat="server" ControlToValidate="txtSeatID" ErrorMessage="Seat ID is required" ForeColor="#f43f5e" ValidationGroup="SeatGroup" Display="Dynamic" CssClass="small" />
                            </div>

                            <div class="row g-3 mb-4">
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Row Label</label>
                                    <asp:TextBox ID="txtRow" runat="server" CssClass="form-control" placeholder="A" />
                                    <asp:RequiredFieldValidator ID="rfvRow" runat="server" ControlToValidate="txtRow" ErrorMessage="Row required" ForeColor="#f43f5e" ValidationGroup="SeatGroup" Display="Dynamic" CssClass="small" />
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Number</label>
                                    <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control" placeholder="12" />
                                    <asp:RequiredFieldValidator ID="rfvNumber" runat="server" ControlToValidate="txtNumber" ErrorMessage="Number required" ForeColor="#f43f5e" ValidationGroup="SeatGroup" Display="Dynamic" CssClass="small" />
                                </div>
                            </div>

                            <div class="mb-4">
                                <label class="form-label small text-white fw-bold">Seat Classification</label>
                                <asp:DropDownList ID="ddlSeatType" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Standard Economy" Value="Standard"></asp:ListItem>
                                    <asp:ListItem Text="Premium Executive" Value="Premium"></asp:ListItem>
                                    <asp:ListItem Text="VIP Recliner" Value="VIP"></asp:ListItem>
                                    <asp:ListItem Text="Couple Seat" Value="Couple"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="row g-3 mb-5">
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Service Status</label>
                                    <asp:DropDownList ID="ddlActive" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="Active" Value="Y"></asp:ListItem>
                                        <asp:ListItem Text="Inactive" Value="N"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Hall Link</label>
                                    <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvHall" runat="server" ControlToValidate="ddlHall" InitialValue="" ErrorMessage="Hall link required" ForeColor="#f43f5e" ValidationGroup="SeatGroup" Display="Dynamic" CssClass="small" />
                                </div>
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary btn-glow py-3" OnClick="btnSave_Click" ValidationGroup="SeatGroup">
                                    <i class="fas fa-save me-2"></i> Register Seat Asset
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-info text-white py-3 w-100" OnClick="btnUpdate_Click" ValidationGroup="SeatGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger py-3 w-100" OnClick="btnDelete_Click" OnClientClick="return confirm('Warning: Evoking a seat asset will revoke its availability for future bookings. Proceed?');">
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
                            <h5 class="mb-0 fw-bold"><i class="fas fa-border-all me-2 text-primary"></i>Seating Landscape</h5>
                            <span class="badge bg-primary px-3 py-1 rounded-pill">Live Inventory</span>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvSeats" runat="server" AutoGenerateColumns="False" 
                                    CssClass="table table-premium mb-0" 
                                    OnSelectedIndexChanged="gvSeats_SelectedIndexChanged" 
                                    DataKeyNames="SEAT_ID" 
                                    GridLines="None">
                                    <Columns>
                                        <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-pen-nib'></i>" ControlStyle-CssClass="btn btn-sm btn-outline-primary px-3 rounded-pill" />
                                        <asp:BoundField DataField="SEAT_ID" HeaderText="ID" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Designation">
                                            <ItemTemplate>
                                                <span class="text-gradient-primary fw-bold"><%# Eval("ROW_LABEL") %><%# Eval("SEAT_NUMBER") %></span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="SEAT_TYPE" HeaderText="Category" />
                                        <asp:BoundField DataField="SEATISACTIVE" HeaderText="State" />
                                        <asp:BoundField DataField="HALL_NUMBER" HeaderText="Hall" />
                                        <asp:BoundField DataField="HALL_HALL_ID" HeaderText="HallID" HeaderStyle-CssClass="d-none" ItemStyle-CssClass="d-none" />
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-chair-slash fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">Inventory Depleted</h4>
                                            <p class="text-muted">No physical seating assets found in the system registry.</p>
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