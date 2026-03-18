<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Release_Week.aspx.cs" Inherits="Princess_Poudel_23050280.Release_Week" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Release Strategy | KumariCinemas</title>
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
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Release_Week.aspx">Release Weeks</a>
                    <a class="nav-link report-pill-link text-muted" href="Price_Rule.aspx">Price Rules</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-5 fw-bold text-gradient mb-2"><i class="fas fa-calendar-week me-3 fa-beat-slow"></i>Opening Week Strategy</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Define and manage screening windows and premiere dates for your global movie catalog with precision scheduling.</p>
            </div>

            <div class="row justify-content-center mb-4">
                <div class="col-lg-8">
                   <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block text-center" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="row g-5">
                <!-- Data Entry -->
                <div class="col-lg-5">
                    <div class="card card-premium shadow-lg border-0 overflow-hidden">
                        <div class="card-header bg-primary py-4">
                            <h4 class="mb-0 text-white"><i class="fas fa-calendar-plus me-2"></i>Schedule Parameter</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label small text-primary fw-bold">Sequence ID</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-hashtag"></i></span>
                                    <asp:TextBox ID="txtReleaseWeekID" runat="server" CssClass="form-control" placeholder="e.g. RW001" />
                                </div>
                                <asp:RequiredFieldValidator ID="rfvID" runat="server" ControlToValidate="txtReleaseWeekID" ErrorMessage="Sequence ID required" ForeColor="#f43f5e" ValidationGroup="RWGroup" Display="Dynamic" CssClass="small" />
                            </div>
                            <div class="mb-4">
                                <label class="form-label small text-primary fw-bold">Associated Movie</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-film"></i></span>
                                    <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <asp:RequiredFieldValidator ID="rfvMovie" runat="server" ControlToValidate="ddlMovie" InitialValue="" ErrorMessage="Movie selection required" ForeColor="#f43f5e" ValidationGroup="RWGroup" Display="Dynamic" CssClass="small" />
                            </div>
                            <div class="row g-3 mb-5">
                                <div class="col-md-6">
                                    <label class="form-label small text-primary fw-bold">Window Start</label>
                                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date" />
                                    <asp:RequiredFieldValidator ID="rfvStart" runat="server" ControlToValidate="txtStartDate" ErrorMessage="Start date required" ForeColor="#f43f5e" ValidationGroup="RWGroup" Display="Dynamic" CssClass="small" />
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-primary fw-bold">Window End</label>
                                    <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date" />
                                    <asp:RequiredFieldValidator ID="rfvEnd" runat="server" ControlToValidate="txtEndDate" ErrorMessage="End date required" ForeColor="#f43f5e" ValidationGroup="RWGroup" Display="Dynamic" CssClass="small" />
                                </div>
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary btn-glow py-3" OnClick="btnSave_Click" ValidationGroup="RWGroup">
                                    <i class="fas fa-save me-2"></i> Register Strategy Window
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-info text-white w-100 py-3" OnClick="btnUpdate_Click" ValidationGroup="RWGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger w-100 py-3" OnClick="btnDelete_Click" OnClientClick="return confirm('Retire this screening window strategy?');">
                                            Retire
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-outline-secondary w-100 py-3 border-glass" OnClick="btnClear_Click" CausesValidation="false">
                                    Clear Form
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Data Visualizer -->
                <div class="col-lg-7">
                    <div class="card card-premium shadow-lg h-100 border-0">
                        <div class="card-header bg-dark text-white p-4 d-flex justify-content-between align-items-center py-4">
                            <h5 class="mb-0 fw-bold"><i class="fas fa-list-check me-2 text-primary"></i>Strategy Timeline</h5>
                            <span class="badge bg-primary px-3 py-1 rounded-pill small">Live Stream</span>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvReleaseWeeks" runat="server" AutoGenerateColumns="False" 
                                    CssClass="table table-premium mb-0" GridLines="None"
                                    OnSelectedIndexChanged="gvReleaseWeeks_SelectedIndexChanged" 
                                    DataKeyNames="RELEASEWEEK_ID,MOVIE_MOVIE_ID">
                                    <Columns>
                                        <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-pen-nib'></i>" ControlStyle-CssClass="btn btn-sm btn-outline-primary px-3 rounded-pill" />
                                        <asp:BoundField DataField="RELEASEWEEK_ID" HeaderText="ID" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Feature Film">
                                            <ItemTemplate>
                                                <span class="text-gradient-primary fw-bold"><%# Eval("MOVIE_TITLE") %></span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="RELEASEWEEKSTARTDATE" HeaderText="Start" DataFormatString="{0:yyyy-MM-dd}" />
                                        <asp:BoundField DataField="RELEASEWEEKENDDATE" HeaderText="End" DataFormatString="{0:yyyy-MM-dd}" />
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-calendar-alt fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">No strategy windows established.</h4>
                                            <p class="text-muted">Register an opening week strategy to see it populating here.</p>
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