<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="Princess_Poudel_23050280.Payment" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Financial Management | KumariCinemas</title>
    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="styles.css" rel="stylesheet" />
</head>
<body class="bg-deep">
    <form id="form1" runat="server">
        <div class="container py-5 fade-in">
            <!-- ADVANCED TOP NAVIGATION PILLS -->
            <div class="container-fluid mb-5">
                <div class="d-flex justify-content-center">
                    <nav class="nav p-2 report-pills shadow-lg">
                        <a class="nav-link report-pill-link text-muted" href="Dashboard.aspx"><i class="fas fa-grid-2 me-2"></i>Dashboard</a>
                        <a class="nav-link report-pill-link text-muted" href="Booking.aspx">Bookings</a>
                        <a class="nav-link report-pill-link text-white bg-primary active shadow" href="Payment.aspx">Payments</a>
                        <a class="nav-link report-pill-link text-muted" href="Cancellation.aspx">Revocations</a>
                        <a class="nav-link report-pill-link text-muted" href="Holiday.aspx">Calendar</a>
                        <a class="nav-link report-pill-link text-muted" href="Price_Rule.aspx">Pricing</a>
                    </nav>
                </div>
            </div>

            <div class="row mb-5">
                <div class="col-12 text-center">
                    <span class="badge bg-success px-3 py-2 rounded-pill mb-3 shadow text-uppercase small">Financial Protocol</span>
                    <h1 class="display-4 fw-bold text-white mb-2">Revenue & Fiscal Ledger</h1>
                    <p class="text-muted lead mx-auto" style="max-width: 700px;">Audit cinematic transaction flows, gateway settlements, and fiscal reconciliations across the network.</p>
                </div>
            </div>

            <div class="row justify-content-center mb-4">
                <div class="col-lg-10">
                   <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="row g-5">
                <div class="col-lg-5">
                    <div class="card card-premium shadow-2xl h-100 border-0">
                        <div class="card-header bg-transparent border-glass p-4">
                            <h4 class="mb-0 text-white"><i class="fas fa-vault me-2 text-success"></i>Journal Entry</h4>
                        </div>
                        <div class="card-body p-4 p-xl-5">
                            <div class="mb-4">
                                <label class="form-label small fw-bold">Transaction Identity (PID)</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-receipt"></i></span>
                                    <asp:TextBox ID="txtPaymentID" runat="server" CssClass="form-control" placeholder="e.g. PY001" />
                                </div>
                            </div>
                            
                            <div class="mb-4">
                                <label class="form-label small fw-bold">Settlement Sum</label>
                                <div class="input-group">
                                    <span class="input-group-text bg-transparent text-muted border-glass"><i class="fas fa-money-bill-transfer"></i></span>
                                    <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" placeholder="0.00" TextMode="Number" step="0.01" />
                                </div>
                            </div>

                            <div class="mb-4">
                                <label class="form-label small fw-bold">Linked Entrance Token</label>
                                <asp:DropDownList ID="ddlTicket" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>

                            <div class="row g-3 mb-4">
                                <div class="col-md-6">
                                    <label class="form-label small fw-bold">Gateway Protocol</label>
                                    <asp:DropDownList ID="ddlMethod" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="Credit/Debit" Value="Card"></asp:ListItem>
                                        <asp:ListItem Text="Digital Wallet" Value="Wallet"></asp:ListItem>
                                        <asp:ListItem Text="Cash Settlement" Value="Cash"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label small fw-bold">Gateway Ref #</label>
                                    <asp:TextBox ID="txtRef" runat="server" CssClass="form-control" placeholder="TXN-XXXX" />
                                </div>
                            </div>

                            <div class="mb-5">
                                <label class="form-label small fw-bold">Fiscal Lifecycle</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Settled (Success)" Value="Success"></asp:ListItem>
                                    <asp:ListItem Text="Pending Recon" Value="Pending"></asp:ListItem>
                                    <asp:ListItem Text="Reversed (Failed)" Value="Failed"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            
                            <div class="d-grid gap-3">
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="btn btn-success btn-glow py-3 fw-bold" OnClick="btnSave_Click">
                                    <i class="fas fa-lock me-2"></i> Log Transaction
                                </asp:LinkButton>
                                <div class="row g-2">
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnUpdate" runat="server" CssClass="btn btn-outline-success py-3 w-100" OnClick="btnUpdate_Click">
                                            <i class="fas fa-sync-alt me-1"></i> Update
                                        </asp:LinkButton>
                                    </div>
                                    <div class="col-6">
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-outline-danger py-3 w-100" OnClick="btnDelete_Click">
                                            <i class="fas fa-trash-alt me-1"></i> Void
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-lg-7">
                    <div class="table-container shadow-2xl p-2 rounded-32 bg-glass border border-white-10 h-100">
                        <asp:GridView ID="gvPayments" runat="server" AutoGenerateColumns="False" 
                            CssClass="table table-premium mb-0" GridLines="None"
                            OnSelectedIndexChanged="gvPayments_SelectedIndexChanged">
                            <Columns>
                                <asp:CommandField ShowSelectButton="True" SelectText="<i class='fas fa-magnifying-glass'></i>" ControlStyle-CssClass="btn btn-sm btn-glow-sm btn-success rounded-circle" />
                                <asp:BoundField DataField="PAYMENT_ID" HeaderText="TXN ID" ItemStyle-CssClass="fw-bold text-success" />
                                <asp:BoundField DataField="PAID_AMOUNT" HeaderText="Sum" DataFormatString="Rs. {0:N2}" />
                                <asp:BoundField DataField="PAYMENT_METHOD" HeaderText="Gateway" />
                                <asp:BoundField DataField="PAYMENT_STATUS" HeaderText="Status" />
                                <asp:BoundField DataField="PAYMENTDATETIME" HeaderText="Timestamp" DataFormatString="{0:MMM dd HH:mm}" />
                            </Columns>
                            <HeaderStyle CssClass="text-muted text-uppercase small" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>