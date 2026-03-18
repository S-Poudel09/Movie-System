
try {
    $dllPath = "c:\Users\HP\source\repos\Princess_Poudel_23050280 -1\Princess_Poudel_23050280\bin\Oracle.ManagedDataAccess.dll"
    [System.Reflection.Assembly]::LoadFrom($dllPath) | Out-Null
    
    $connStr = "User Id=dawd;Password=dawd;Data Source=localhost:1521/XE;"
    $conn = New-Object Oracle.ManagedDataAccess.Client.OracleConnection($connStr)
    $conn.Open()
    
    $tables = @("TICKET", "PAYMENT", "BOOKING", "USER", "RELEASE_WEEK", "PRICE_RULE", "MOVIE", "SEAT", "HALL_SEAT", "SHOW", "HALL", "CINEMA_BRANCH")
    $res = ""
    foreach($t in $tables) {
        $res += "--- $t ---`n"
        $cmd = $conn.CreateCommand()
        $cmd.CommandText = "SELECT column_name FROM user_tab_columns WHERE table_name = '$t' ORDER BY column_id"
        $reader = $cmd.ExecuteReader()
        while($reader.Read()) {
            $res += "  $($reader.GetString(0))`n"
        }
        $reader.Close()
    }
    Set-Content -Path "c:\Users\HP\source\repos\Princess_Poudel_23050280 -1\Princess_Poudel_23050280\extra_schema.txt" -Value $res
    $conn.Close()
} catch {
    Set-Content -Path "c:\Users\HP\source\repos\Princess_Poudel_23050280 -1\Princess_Poudel_23050280\extra_schema.txt" -Value "ERROR: $($_.Exception.Message)"
}
