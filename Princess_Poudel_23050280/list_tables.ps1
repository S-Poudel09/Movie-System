
try {
    $dllPath = "c:\Users\HP\source\repos\Princess_Poudel_23050280 -1\Princess_Poudel_23050280\bin\Oracle.ManagedDataAccess.dll"
    [System.Reflection.Assembly]::LoadFrom($dllPath) | Out-Null
    
    $connStr = "User Id=dawd;Password=dawd;Data Source=localhost:1521/XE;"
    $conn = New-Object Oracle.ManagedDataAccess.Client.OracleConnection($connStr)
    $conn.Open()
    
    $tables = $conn.GetSchema("Tables")
    $tables | Select-Object TABLE_NAME | Out-String | Set-Content "c:\Users\HP\source\repos\Princess_Poudel_23050280 -1\Princess_Poudel_23050280\all_tables.txt"
    
    $conn.Close()
} catch {
    $_.Exception.Message | Set-Content "c:\Users\HP\source\repos\Princess_Poudel_23050280 -1\Princess_Poudel_23050280\all_tables.txt"
}
