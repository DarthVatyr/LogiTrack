# Environment Variables Setup Guide

## For Local Development

### Option 1: Use appsettings.json (Current Setup)
The project is configured to read JWT settings from `appsettings.json`. This works for local development.

**appsettings.json:**
```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyForJWTToken123456789",
    "Issuer": "LogiTrackAPI",
    "Audience": "LogiTrackClient",
    "ExpirationHours": 24
  }
}
```

⚠️ **Important:** Never commit `appsettings.json` with real secrets to Git. Use `appsettings.Example.json` as a template.

---

## For Production Deployment

### Option 1: Environment Variables (Recommended)

Set environment variables on your server or cloud platform:

**Windows PowerShell:**
```powershell
$env:JwtSettings__SecretKey = "YourProductionSecretKey12345678901234567890"
$env:JwtSettings__Issuer = "LogiTrackAPI"
$env:JwtSettings__Audience = "LogiTrackClient"
$env:JwtSettings__ExpirationHours = "24"
```

**Linux/macOS:**
```bash
export JwtSettings__SecretKey="YourProductionSecretKey12345678901234567890"
export JwtSettings__Issuer="LogiTrackAPI"
export JwtSettings__Audience="LogiTrackClient"
export JwtSettings__ExpirationHours="24"
```

**Note:** Use double underscores `__` for nested configuration in environment variables.

### Option 2: Azure App Service Configuration

1. Go to Azure Portal → Your App Service → Configuration
2. Add Application Settings:
   - Name: `JwtSettings__SecretKey`, Value: `<your-secret>`
   - Name: `JwtSettings__Issuer`, Value: `LogiTrackAPI`
   - Name: `JwtSettings__Audience`, Value: `LogiTrackClient`
   - Name: `JwtSettings__ExpirationHours`, Value: `24`

### Option 3: Azure Key Vault (Most Secure)

1. Create Azure Key Vault
2. Store secrets in Key Vault:
   ```
   JwtSecretKey: <your-256-bit-secret>
   ```

3. Update `Program.cs` to read from Key Vault:
   ```csharp
   var keyVaultUrl = builder.Configuration["KeyVaultUrl"];
   builder.Configuration.AddAzureKeyVault(
       new Uri(keyVaultUrl),
       new DefaultAzureCredential()
   );
   ```

4. Reference secret:
   ```csharp
   var secretKey = builder.Configuration["JwtSecretKey"];
   ```

---

## Generating Secure JWT Keys

### Recommended Key Length: 256-bit (32 characters minimum)

**PowerShell (Generate Random Key):**
```powershell
-join ((48..57) + (65..90) + (97..122) | Get-Random -Count 64 | ForEach-Object {[char]$_})
```

**Online Tools:**
- https://randomkeygen.com/ (Fort Knox Passwords section)
- https://www.allkeysgenerator.com/Random/Security-Encryption-Key-Generator.aspx

**Requirements:**
- Minimum 32 characters (256 bits)
- Use random alphanumeric characters
- Store securely (never hardcode in source)
- Rotate periodically (every 90 days recommended)

---

## Connection String Security

### Development (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=logitrack.db"
  }
}
```

### Production (Environment Variable)
```powershell
$env:ConnectionStrings__DefaultConnection = "Server=myserver;Database=LogiTrack;User Id=sa;Password=<secret>;"
```

### Production (Azure SQL with Managed Identity)
```csharp
builder.Services.AddDbContext<LogiTrackContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString);
});
```

---

## Security Checklist

- [ ] JWT secret is at least 32 characters
- [ ] Secrets are NOT committed to Git
- [ ] `.gitignore` excludes `appsettings.json`
- [ ] `appsettings.Example.json` has placeholder values only
- [ ] Production uses environment variables or Key Vault
- [ ] Connection strings use secure authentication
- [ ] Secrets are rotated periodically

---

## Troubleshooting

**Error: "JWT SecretKey not configured"**
- Check `appsettings.json` has `JwtSettings:SecretKey`
- Verify environment variable is set: `$env:JwtSettings__SecretKey`
- Ensure nested keys use double underscores in environment variables

**Error: "InvalidOperationException: IDX10500"**
- JWT key is too short (minimum 128 bits / 16 characters)
- Recommended: 256 bits / 32 characters

**Configuration Priority (highest to lowest):**
1. Environment variables
2. appsettings.{Environment}.json
3. appsettings.json
4. User secrets (development only)
