<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Movie.aspx.cs" Inherits="Princess_Poudel_23050280.Movie" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Movie Library | KumariCinemas</title>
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
                    <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Movie.aspx">Movies</a>
                    <a class="nav-link report-pill-link text-muted" href="Show.aspx">Shows</a>
                    <a class="nav-link report-pill-link text-muted" href="Booking.aspx">Bookings</a>
                    <a class="nav-link report-pill-link text-muted" href="Ticket.aspx">Tickets</a>
                </nav>
            </div>

            <div class="hero-section text-center mb-5">
                <h1 class="display-4 fw-bold text-gradient mb-2"><i class="fas fa-clapperboard me-3 text-danger fa-beat-slow"></i>Cinematic Feature Library</h1>
                <p class="text-muted lead mx-auto" style="max-width: 650px;">Curate and manage your digital film catalog with precision attribute tracking and global screening synchronization.</p>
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
                            <h4 class="mb-0 text-white"><i class="fas fa-film me-2"></i>Feature Specifications</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="row g-3 mb-4">
                                <div class="col-md-12">
                                    <label class="form-label small text-primary fw-bold">Movie Identifier</label>
                                    <div class="input-group">
                                        <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-hashtag"></i></span>
                                        <asp:TextBox ID="txtMovieID" runat="server" CssClass="form-control" placeholder="e.g. MV001" />
                                    </div>
                                    <asp:RequiredFieldValidator ID="rfvMovieID" runat="server" ControlToValidate="txtMovieID" ErrorMessage="Identifier required" ForeColor="#f43f5e" ValidationGroup="MovieGroup" Display="Dynamic" CssClass="small" />
                                </div>
                                <div class="col-md-12">
                                    <label class="form-label small text-primary fw-bold">Feature Title</label>
                                    <label class="form-label small text-white fw-bold">Feature Title</label>
                                    <div class="input-group">
                                        <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-heading"></i></span>
                                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" placeholder="e.g. Avengers: Endgame" />
                                    </div>
                                    <asp:RequiredFieldValidator ID="rfvTitle" runat="server" ControlToValidate="txtTitle" ErrorMessage="Title required" ForeColor="#f43f5e" ValidationGroup="MovieGroup" Display="Dynamic" CssClass="small" />
                                </div>
                            </div>

                            <div class="row g-3 mb-4">
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Genre</label>
                                    <asp:TextBox ID="txtGenre" runat="server" CssClass="form-control" placeholder="Action" />
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Duration (Min)</label>
                                    <label class="form-label small text-white fw-bold">Duration (Min)</label>
                                    <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" TextMode="Number" placeholder="180" />
                                </div>
                            </div>

                            <div class="row g-3 mb-4">
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Language</label>
                                    <asp:TextBox ID="txtLanguage" runat="server" CssClass="form-control" placeholder="English" />
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small text-white fw-bold">Release Date</label>
                                    <asp:TextBox ID="txtReleaseDate" runat="server" CssClass="form-control" TextMode="Date" />
                                </div>
                            </div>

                            <div class="mb-5">
                                <label class="form-label small text-white fw-bold">Digital Status</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-check-circle"></i></span>
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="Currently Airing" Value="Active"></asp:ListItem>
                                        <asp:ListItem Text="Coming Soon" Value="Coming Soon"></asp:ListItem>
                                        <asp:ListItem Text="Archived" Value="Archived"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-primary btn-glow py-3" OnClick="btnSave_Click" ValidationGroup="MovieGroup">
                                    <i class="fas fa-save me-2"></i> Register Feature
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-info text-white py-3 w-100" OnClick="btnUpdate_Click" ValidationGroup="MovieGroup">
                                            Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger py-3 w-100" OnClick="btnDelete_Click" OnClientClick="return confirm('Note: Evoking this feature will purge it from the digital library. Proceed?');">
                                            Remove
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-outline-secondary py-3 w-100 border-glass" OnClick="btnClear_Click" CausesValidation="false">
                                    <i class="fas fa-eraser me-2"></i> Clear Parameters
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Data Records Visualizer -->
                <div class="col-lg-7">
                    <div class="card card-premium shadow-lg h-100 border-0">
                        <div class="card-header bg-dark text-white d-flex justify-content-between align-items-center py-4">
                            <h5 class="mb-0 fw-bold"><i class="fas fa-layer-group me-2 text-primary"></i>Global Feature Registry</h5>
                            <span class="badge bg-primary px-3 py-1 rounded-pill">Digital Vault</span>
                        </div>
                        <div class="card-body p-0">
                            <div class="table-responsive">
                                <asp:GridView ID="gvMovies" runat="server" AutoGenerateColumns="False" 
                                    CssClass="table table-premium mb-0" 
                                    OnSelectedIndexChanged="gvMovies_SelectedIndexChanged" 
                                    DataKeyNames="MOVIE_ID" 
                                    GridLines="None">
                                    <Columns>
                                        <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-pen-nib'></i>" ControlStyle-CssClass="btn btn-sm btn-outline-primary px-3 rounded-pill" />
                                        <asp:BoundField DataField="MOVIE_ID" HeaderText="ID" ItemStyle-Font-Bold="true" />
                                        <asp:TemplateField HeaderText="Feature Title">
                                            <ItemTemplate>
                                                <span class="text-gradient-primary fw-bold"><%# Eval("MOVIE_TITLE") %></span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="MOVIE_GENRE" HeaderText="Genre" />
                                        <asp:BoundField DataField="MOVIE_DURATION" HeaderText="Duration" />
                                        <asp:TemplateField HeaderText="State">
                                            <ItemTemplate>
                                                <span class='<%# "badge rounded-pill px-3 py-2 " + (Eval("MOVIE_RATING").ToString() == "Active" ? "bg-success shadow-sm" : "bg-dark border-glass text-muted") %>'>
                                                    <%# Eval("MOVIE_RATING") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="text-muted text-uppercase small bg-transparent" />
                                    <EmptyDataTemplate>
                                        <div class="p-5 text-center fade-in">
                                            <i class="fas fa-video-slash fa-5x mb-4 text-muted opacity-25"></i>
                                            <h4 class="text-white">Digital Vault Unsynchronized</h4>
                                            <p class="text-muted">No cinematic features have been established in the catalog registry.</p>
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
