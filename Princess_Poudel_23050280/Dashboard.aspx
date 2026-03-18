<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Princess_Poudel_23050280.Dashboard" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SaaS Dashboard | KumariCinemas</title>
    <!-- Fonts: Inter -->
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <!-- Bootstrap 5 -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        :root {
            --bg-dark: #0f172a; --bg-lighter: #1e293b; --text-main: #e5e7eb; --text-muted: #94a3b8;
            --accent-purple: #8b5cf6; --accent-indigo: #6366f1; --accent-green: #22c55e;
            --accent-orange: #f97316; --card-radius: 20px; --glass-bg: rgba(30, 41, 59, 0.7);
            --glass-border: rgba(255, 255, 255, 0.08);
        }
        body { font-family: 'Inter', sans-serif; background: #0f172a; color: #e5e7eb; min-height: 100vh; margin: 0; padding: 0; }
        .top-navbar { background: rgba(15, 23, 42, 0.75); backdrop-filter: blur(16px); border-bottom: 1px solid var(--glass-border); padding: 0.75rem 0; position: sticky; top: 0; z-index: 1000; }
        .navbar-brand { color: #fff !important; font-weight: 800; font-size: 1.35rem; letter-spacing: 0.5px; padding-left: 1.5rem; }
        .nav-link { color: #94a3b8 !important; font-weight: 500; font-size: 0.9rem; padding: 0.6rem 1rem !important; transition: all 0.3s; border-radius: 10px; margin: 0 0.15rem; }
        .nav-link:hover, .nav-link.active { color: #fff !important; background: rgba(255, 255, 255, 0.08); }
        .dashboard-content { padding: 2.5rem; max-width: 1600px; margin: 0 auto; }
        .stat-card { border-radius: 20px; padding: 1.75rem; color: #fff; position: relative; overflow: hidden; display: flex; flex-direction: column; justify-content: space-between; min-height: 165px; border: 1px solid rgba(255, 255, 255, 0.15); transition: all 0.4s; box-shadow: 0 10px 25px rgba(0, 0, 0, 0.2); text-decoration: none; cursor: pointer; }
        .stat-card:hover { transform: translateY(-8px); border-color: rgba(255,255,255,0.4); }
        .stat-icon-wrapper { background: rgba(255, 255, 255, 0.25); width: 48px; height: 48px; border-radius: 14px; display: flex; align-items: center; justify-content: center; font-size: 1.3rem; backdrop-filter: blur(8px); }
        .stat-label { font-size: 1rem; font-weight: 600; opacity: 0.95; }
        .stat-number { font-size: 2.8rem; font-weight: 800; line-height: 1; }
        .bg-gradient-1 { background: linear-gradient(135deg, #4f46e5 0%, #818cf8 100%); }
        .bg-gradient-2 { background: linear-gradient(135deg, #0ea5e9 0%, #38bdf8 100%); }
        .bg-gradient-3 { background: linear-gradient(135deg, #8b5cf6 0%, #c084fc 100%); }
        .bg-gradient-4 { background: linear-gradient(135deg, #e11d48 0%, #fb7185 100%); }
        .bg-gradient-5 { background: linear-gradient(135deg, #d946ef 0%, #f472b6 100%); }
        .bg-gradient-6 { background: linear-gradient(135deg, #ea580c 0%, #fb923c 100%); }
        .bg-gradient-7 { background: linear-gradient(135deg, #ca8a04 0%, #facc15 100%); }
        .bg-gradient-8 { background: linear-gradient(135deg, #059669 0%, #34d399 100%); }
        .bg-gradient-9 { background: linear-gradient(135deg, #0d9488 0%, #2dd4bf 100%); }
        .bg-gradient-10 { background: linear-gradient(135deg, #475569 0%, #94a3b8 100%); }
        .col-md-2-4 { flex: 0 0 auto; width: 20%; }
        @media (max-width: 1200px) { .col-md-2-4 { width: 33%; } }
        @media (max-width: 768px) { .col-md-2-4 { width: 50%; } }
        .chart-container { background: var(--glass-bg); border: 1px solid var(--glass-border); border-radius: 20px; padding: 2rem; margin-top: 2rem; box-shadow: 0 15px 35px rgba(0, 0, 0, 0.4); }
        .chart-header { display: flex; align-items: center; margin-bottom: 2rem; border-bottom: 1px solid var(--glass-border); padding-bottom: 1rem; }
        .chart-icon { background: #6366f1; width: 40px; height: 40px; border-radius: 10px; display: flex; align-items: center; justify-content: center; margin-right: 1rem; color: #fff; }
        .chart-title { margin: 0; font-weight: 700; font-size: 1.2rem; color: #fff; }
        @keyframes pulse-glow { 0% { opacity: 0.4; } 50% { opacity: 1; } 100% { opacity: 0.4; } }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <asp:HiddenField ID="hdnChartLabels" runat="server" />
    <asp:HiddenField ID="hdnChartData" runat="server" />
    <asp:HiddenField ID="hdnPieLabels" runat="server" />
    <asp:HiddenField ID="hdnPieData" runat="server" />

    <nav class="navbar navbar-expand-lg top-navbar">
        <div class="container-fluid px-4">
            <a class="navbar-brand" href="Dashboard.aspx"><i class="fas fa-crown me-2"></i> Kum Cinemas</a>
            <div class="navbar-nav ms-auto align-items-center">
                <a class="nav-link active" href="Dashboard.aspx">Dashboard</a>
                <a class="nav-link" href="Movie.aspx">Movies</a>
                <a class="nav-link" href="Show.aspx">Shows</a>
                <a class="nav-link" href="Ticket.aspx">Tickets</a>
                <a class="nav-link" href="Payment.aspx">Payments</a>
            </div>
        </div>
    </nav>

    <div class="dashboard-content">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2 class="fw-bold mb-1">Intelligence Hub</h2>
                <p class="text-muted mb-0">Live operations analytics</p>
            </div>
            <div class="badge" style="background: rgba(34, 197, 94, 0.1); color: #4ade80; padding: 0.7rem 1.2rem; border-radius: 30px; border: 1px solid rgba(34, 197, 94, 0.2);">
                Oracle XE Connected
            </div>
        </div>

        <div class="row g-4 mb-4">
            <div class="col-md-2-4"><a href="Location.aspx" class="stat-card bg-gradient-1"><div class="stat-label">Locations</div><div class="stat-number"><asp:Label ID="lblLocationCount" runat="server" Text="0" /></div></a></div>
            <div class="col-md-2-4"><a href="Cinema_Branch.aspx" class="stat-card bg-gradient-2"><div class="stat-label">Branches</div><div class="stat-number"><asp:Label ID="lblBranchCount" runat="server" Text="0" /></div></a></div>
            <div class="col-md-2-4"><a href="Hall.aspx" class="stat-card bg-gradient-3"><div class="stat-label">Halls</div><div class="stat-number"><asp:Label ID="lblHallCount" runat="server" Text="0" /></div></a></div>
            <div class="col-md-2-4"><a href="Seat.aspx" class="stat-card bg-gradient-4"><div class="stat-label">Seats</div><div class="stat-number"><asp:Label ID="lblSeatCount" runat="server" Text="0" /></div></a></div>
            <div class="col-md-2-4"><a href="Movie.aspx" class="stat-card bg-gradient-5"><div class="stat-label">Movies</div><div class="stat-number"><asp:Label ID="lblMovieCount" runat="server" Text="0" /></div></a></div>
        </div>
        <div class="row g-4 mb-5">
            <div class="col-md-2-4"><a href="Show.aspx" class="stat-card bg-gradient-6"><div class="stat-label">Shows</div><div class="stat-number"><asp:Label ID="lblShowCount" runat="server" Text="0" /></div></a></div>
            <div class="col-md-2-4"><a href="Booking.aspx" class="stat-card bg-gradient-7"><div class="stat-label">Bookings</div><div class="stat-number"><asp:Label ID="lblBookingCount" runat="server" Text="0" /></div></a></div>
            <div class="col-md-2-4"><a href="Ticket.aspx" class="stat-card bg-gradient-8"><div class="stat-label">Tickets</div><div class="stat-number"><asp:Label ID="lblTicketCount" runat="server" Text="0" /></div></a></div>
            <div class="col-md-2-4"><a href="Payment.aspx" class="stat-card bg-gradient-9"><div class="stat-label">Revenue</div><div class="stat-number">Rs. <asp:Label ID="lblTotalRevenue" runat="server" Text="0" /></div></a></div>
            <div class="col-md-2-4"><a href="User.aspx" class="stat-card bg-gradient-10"><div class="stat-label">Users</div><div class="stat-number"><asp:Label ID="lblActiveUsers" runat="server" Text="0" /></div></a></div>
        </div>

        <div class="row g-4 mb-5">
             <div class="col-md-4"><a href="UserTicket.aspx" class="stat-card" style="background: rgba(30, 41, 59, 0.4); border: 1px dashed #8b5cf6; min-height: 100px; color: #fff;"><h5 class="mb-0 fw-bold">User Ledger</h5></a></div>
             <div class="col-md-4"><a href="Occupancy.aspx" class="stat-card" style="background: rgba(30, 41, 59, 0.4); border: 1px dashed #10b981; min-height: 100px; color: #fff;"><h5 class="mb-0 fw-bold">Occupancy Stats</h5></a></div>
             <div class="col-md-4"><a href="MovieSchedule.aspx" class="stat-card" style="background: rgba(30, 41, 59, 0.4); border: 1px dashed #f97316; min-height: 100px; color: #fff;"><h5 class="mb-0 fw-bold">Movie Timeline</h5></a></div>
        </div>

        <div class="row g-4">
            <div class="col-lg-7">
                <div class="chart-container"><div class="chart-header"><div class="chart-icon"><i class="fas fa-chart-bar"></i></div><h3 class="chart-title">Admissions per Film</h3></div>
                <div style="height: 350px;"><canvas id="barChart"></canvas></div></div>
            </div>
            <div class="col-lg-5">
                <div class="chart-container"><div class="chart-header"><div class="chart-icon" style="background: #f97316;"><i class="fas fa-chart-pie"></i></div><h3 class="chart-title">Genre Saturation</h3></div>
                <div style="height: 350px;"><canvas id="pieChart"></canvas></div></div>
            </div>
        </div>
    </div>
</form>
<script src="https://cdn.jsdelivr.net/npm/chart.js@3.9.1/dist/chart.min.js"></script>
<script>
    document.addEventListener("DOMContentLoaded", function () {
        var rawLabels = document.getElementById('<%= hdnChartLabels.ClientID %>').value;
        var rawData   = document.getElementById('<%= hdnChartData.ClientID %>').value;
        var barLabels = rawLabels ? rawLabels.split('|') : ['No Data'];
        var barData   = rawData ? rawData.split('|').map(Number) : [0];

        var rawPLabels = document.getElementById('<%= hdnPieLabels.ClientID %>').value;
        var rawPData   = document.getElementById('<%= hdnPieData.ClientID %>').value;
        var pieLabels = rawPLabels ? rawPLabels.split('|') : ['No Genre'];
        var pieData   = rawPData ? rawPData.split('|').map(Number) : [0];

        var colors = ['#6366f1', '#f97316', '#8b5cf6', '#22c55e', '#ec4899', '#06b6d4'];

        new Chart(document.getElementById('barChart').getContext('2d'), {
            type: 'bar', data: { labels: barLabels, datasets: [{ label: 'Tickets', data: barData, backgroundColor: colors }] },
            options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { display: false } } }
        });
        new Chart(document.getElementById('pieChart').getContext('2d'), {
            type: 'doughnut', data: { labels: pieLabels, datasets: [{ data: pieData, backgroundColor: colors }] },
            options: { responsive: true, maintainAspectRatio: false, cutout: '65%' }
        });
    });
</script>
</body>
</html>