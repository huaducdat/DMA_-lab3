//tạo secret user. Sử dung powershell
dotnet user-secrets init
//
$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
dotnet user-secrets set "Jwt:Key" $key
$rng.Dispose()
//
sau khi chạy mở đường dẫn: {host}/Account/Login