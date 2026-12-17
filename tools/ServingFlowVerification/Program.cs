using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using QLCafeXML.Models;
using QLCafeXML.Services;

Console.OutputEncoding = new System.Text.UTF8Encoding(false);
var folder = new DirectoryInfo(AppContext.BaseDirectory);
while (folder != null && !File.Exists(Path.Combine(folder.FullName, "QLCafeXML.slnx"))) folder = folder.Parent;
var root = folder?.FullName ?? throw new InvalidOperationException("Run from a build inside the QLCafeXML repository.");
var project = Path.Combine(root, "QLCafeXML");
var runId = Guid.NewGuid().ToString("N");
var runRoot = Path.Combine(root, "artifacts", "hoang-serving", runId);
Directory.CreateDirectory(runRoot);
var originalConfig = new ConfigurationBuilder().AddJsonFile(Path.Combine(project, "appsettings.json"))
    .AddJsonFile(Path.Combine(project, "appsettings.Local.json"), true).AddEnvironmentVariables().Build();
var original = new SqlConnectionStringBuilder(originalConfig.GetConnectionString("QLCAFE"));
var database = "QLCafe_HoangVerify_" + runId;
var masterSettings = new SqlConnectionStringBuilder(original.ConnectionString) { InitialCatalog = "master", ConnectTimeout = 5 };
var testSettings = new SqlConnectionStringBuilder(original.ConnectionString) { InitialCatalog = database, ConnectTimeout = 5 };
var testConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:QLCAFE"] = testSettings.ConnectionString }).Build();
var sql = new SqlCafeService(testConfig);
Process? host = null;
string? before = null;
bool creationAttempted = false;
int passed = 0;
int failed = 0;

void Assert(bool condition, string label)
{
    if (!condition) throw new InvalidOperationException(label);
    passed++;
    Console.WriteLine("PASS " + label);
}
string Snapshot(string connectionString)
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();
    using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
    var data = new DataSet("NewDataSet");
    foreach (var entity in CafeSchema.Entities)
    {
        using var command = new SqlCommand($"SELECT * FROM [{entity.Name}] ORDER BY [{entity.Key}]" + (entity.Name == "ChiTietHoaDon" ? ",[MaMon]" : ""), connection, transaction);
        using var adapter = new SqlDataAdapter(command);
        adapter.Fill(data, entity.Name);
    }
    transaction.Commit();
    return data.GetXml();
}
object Scalar(string text)
{
    using var connection = sql.Connect();
    if (connection.Database != database) throw new InvalidOperationException("Expected isolated test database.");
    using var command = new SqlCommand(text, connection);
    return command.ExecuteScalar()!;
}
async Task RunScript(string name, params string[] arguments)
{
    var start = new ProcessStartInfo("powershell.exe") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
    foreach (var arg in new[] { "-NoProfile", "-File", Path.Combine(root, "tools", name) }.Concat(arguments)) start.ArgumentList.Add(arg);
    using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start UI verification script.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));
    try { await process.WaitForExitAsync(timeout.Token); }
    catch { if (!process.HasExited) process.Kill(true); throw; }
    var output = await stdout;
    var errors = await stderr;
    await File.WriteAllTextAsync(Path.Combine(runRoot, Path.GetFileNameWithoutExtension(name) + ".log"), output + errors);
    Console.WriteLine(output.Trim());
    if (process.ExitCode != 0) throw new InvalidOperationException(name + " failed; inspect the log in " + runRoot);
}

try
{
    before = Snapshot(original.ConnectionString);
    Assert(database != original.InitialCatalog && Regex.IsMatch(database, "^QLCafe_HoangVerify_[a-f0-9]{32}$"), "Test database name is isolated");
    using (var connection = new SqlConnection(masterSettings.ConnectionString))
    {
        connection.Open();
        var script = File.ReadAllText(Path.Combine(project, "tài liệu Công Nghệ XML", "Quanlyquancafe.sql"));
        var createIndex = script.IndexOf("CREATE DATABASE QLCAFE;", StringComparison.Ordinal);
        if (createIndex < 0) throw new InvalidOperationException("Expected seed CREATE DATABASE statement was not found.");
        script = Regex.Replace(script[createIndex..], @"\bQLCAFE\b", database);
        creationAttempted = true;
        foreach (var batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(batch)) continue;
            using var command = new SqlCommand(batch, connection) { CommandTimeout = 60 };
            command.ExecuteNonQuery();
        }
    }
    DatabaseMigration.Apply(testConfig, project);
    foreach (var name in new[] { "XMLData", "Schemas", "XSLT" })
    {
        Directory.CreateDirectory(Path.Combine(runRoot, name));
        foreach (var file in Directory.GetFiles(Path.Combine(project, name))) File.Copy(file, Path.Combine(runRoot, name, Path.GetFileName(file)));
    }
    var xmlBefore = File.ReadAllBytes(Path.Combine(project, "XMLData", "QLCAFE.xml"));
    var listener = new TcpListener(IPAddress.Loopback, 0);
    listener.Start();
    var port = ((IPEndPoint)listener.LocalEndpoint).Port;
    listener.Stop();
    var url = "http://127.0.0.1:" + port;
    var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = project };
    var buildOutput = new DirectoryInfo(AppContext.BaseDirectory);
    foreach (var arg in new[] { Path.Combine(project, "bin", buildOutput.Parent!.Name, buildOutput.Name, "QLCafeXML.dll"), "--contentRoot", runRoot, "--webroot", Path.Combine(project, "wwwroot"), "--urls", url }) start.ArgumentList.Add(arg);
    start.Environment["ConnectionStrings__QLCAFE"] = testSettings.ConnectionString;
    start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
    start.Environment["Database__AutoUpgrade"] = "false";
    host = Process.Start(start) ?? throw new InvalidOperationException("Could not start the application.");
    host.OutputDataReceived += (_, _) => { };
    host.ErrorDataReceived += (_, _) => { };
    host.BeginOutputReadLine();
    host.BeginErrorReadLine();
    using var client = new HttpClient(new HttpClientHandler { CookieContainer = new CookieContainer(), AllowAutoRedirect = false }) { BaseAddress = new Uri(url), Timeout = TimeSpan.FromSeconds(15) };
    bool ready = false;
    for (var i = 0; i < 100; i++)
    {
        if (host.HasExited) throw new InvalidOperationException("Application exited before becoming ready.");
        try { using var probe = await client.GetAsync("/Account/Login"); if (probe.IsSuccessStatusCode) { ready = true; break; } } catch (HttpRequestException) { }
        await Task.Delay(100);
    }
    Assert(ready, "Production MVC host starts with isolated SQL, XML and keys");
    async Task<string> Get(string path)
    {
        using var response = await client.GetAsync(path);
        if (response.StatusCode != HttpStatusCode.OK) throw new InvalidOperationException($"GET {path}: {(int)response.StatusCode}");
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }
    async Task<string> Post(string path, Dictionary<string, string> values, string page)
    {
        var token = Regex.Match(page, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
        if (token.Length == 0) throw new InvalidOperationException("Missing antiforgery token.");
        values["__RequestVerificationToken"] = token;
        using var response = await client.PostAsync(path, new FormUrlEncodedContent(values));
        if (response.StatusCode != HttpStatusCode.Redirect) throw new InvalidOperationException($"POST {path}: {(int)response.StatusCode}");
        return response.Headers.Location?.ToString() ?? throw new InvalidOperationException("Missing redirect.");
    }
    async Task<string> Create(string table)
    {
        var destination = await Post("/Invoices/Create", new() { ["maBan"] = table, ["maNV"] = "NV001" }, await Get("/Invoices/Tables"));
        var match = Regex.Match(destination, @"^/Invoices/Detail/(HD\d+)$");
        if (!match.Success) throw new InvalidOperationException("Could not create test invoice: " + destination);
        return match.Groups[1].Value;
    }
    async Task Line(string invoice, string item, int quantity, bool add = false) =>
        await Post("/Invoices/Line", new() { ["id"] = invoice, ["maMon"] = item, ["soLuong"] = quantity.ToString(), ["add"] = add.ToString() }, await Get("/Invoices/Detail/" + invoice));
    async Task Finish(string invoice, string method, string cash) =>
        await Post("/Invoices/Finish", new() { ["id"] = invoice, ["method"] = method, ["cash"] = cash }, await Get("/Invoices/Detail/" + invoice));
    async Task RejectPost(string path, Dictionary<string, string> values, string pagePath, string expectedError, string label)
    {
        var unchanged = Snapshot(testSettings.ConnectionString);
        var destination = await Post(path, values, await Get(pagePath));
        var page = await Get(destination);
        Assert(page.Contains("alert-danger") && page.Contains(expectedError) && Snapshot(testSettings.ConnectionString) == unchanged, label);
    }
    var loginDestination = await Post("/Account/Login", new() { ["username"] = "admin", ["password"] = "12345" }, await Get("/Account/Login"));
    Assert(loginDestination == "/", "Real cookie login succeeds against migrated test SQL");
    Assert((await Get("/Invoices?to=9999-12-31")).Contains("HD001"), "Invoice date filter accepts the last supported calendar day");
    var seedDay = ((DateTime)Scalar("SELECT NgayLap FROM HoaDon WHERE MaHD=N'HD001'")).Date;
    var dateText = seedDay.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
    Assert((await Get($"/Invoices?q=HD001&from={dateText}&to={dateText}")).Contains("class=\"code-label\">HD001</span>"), "Same-day invoice filter includes the entire end date");
    var nextDay = seedDay.AddDays(1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
    Assert(!(await Get($"/Invoices?q=HD001&from={nextDay}")).Contains("class=\"code-label\">HD001</span>"), "Invoice date filter excludes dates before its start");
    foreach (var invalidRange in new[] { "from=invalid", "from=2026-12-18&to=2026-12-17" })
    {
        using var response = await client.GetAsync("/Invoices?" + invalidRange);
        Assert(response.StatusCode == HttpStatusCode.BadRequest, "Invalid date filter is rejected: " + invalidRange);
    }
    var invoice = await Create("B001");
    await RejectPost("/Invoices/Finish", new() { ["id"] = invoice, ["cash"] = "100000" }, "/Invoices/Detail/" + invoice, "tổng tiền lớn hơn 0", "An empty invoice cannot be paid or release its table");
    await RejectPost("/Invoices/Create", new() { ["maBan"] = "B001", ["maNV"] = "NV001" }, "/Invoices/Tables", "Bàn đang có khách", "Opening a busy table cannot create a second invoice");
    await Line(invoice, "M001", 2);
    await Line(invoice, "M002", 1);
    Assert((decimal)Scalar($"SELECT TongTien FROM HoaDon WHERE MaHD=N'{invoice}'") == 65000m, "Two black coffees plus one milk coffee total 65,000");
    foreach (var quantity in new[] { "0", "10001" })
        await RejectPost("/Invoices/Line", new() { ["id"] = invoice, ["maMon"] = "M001", ["soLuong"] = quantity }, "/Invoices/Detail/" + invoice, "Số lượng phải", "Invalid quantity preserves the invoice: " + quantity);
    await RejectPost("/Invoices/Line", new() { ["id"] = invoice, ["maMon"] = "NOITEM", ["soLuong"] = "1" }, "/Invoices/Detail/" + invoice, "Món không tồn tại", "An unknown menu item cannot alter the invoice");
    await RejectPost("/Invoices/Delete", new() { ["id"] = invoice }, "/Invoices/Detail/" + invoice, "Chỉ được xóa hóa đơn đã hủy", "Even Admin cannot delete an open invoice");
    using (var forTable = await client.GetAsync("/Invoices/ForTable/B001"))
        Assert(forTable.StatusCode == HttpStatusCode.Redirect && forTable.Headers.Location?.ToString() == "/Invoices/Detail/" + invoice, "A busy table opens its existing invoice");
    await Line(invoice, "M001", 3);
    Assert((decimal)Scalar($"SELECT TongTien FROM HoaDon WHERE MaHD=N'{invoice}'") == 85000m, "Editing quantity recalculates the total");
    await Line(invoice, "M001", 2);
    await Post("/Invoices/RemoveLine", new() { ["id"] = invoice, ["maMon"] = "M002" }, await Get("/Invoices/Detail/" + invoice));
    Assert((decimal)Scalar($"SELECT TongTien FROM HoaDon WHERE MaHD=N'{invoice}'") == 40000m, "Removing a line recalculates the total");
    await Line(invoice, "M002", 1, true);
    await Post("/Invoices/Header", new() { ["id"] = invoice, ["maBan"] = "B002", ["maNV"] = "NV002" }, await Get("/Invoices/Detail/" + invoice));
    Assert((int)Scalar($"SELECT COUNT(*) FROM HoaDon h JOIN Ban b ON b.MaBan=h.MaBan WHERE h.MaHD=N'{invoice}' AND h.MaBan=N'B002' AND h.MaNV=N'NV002' AND b.TrangThai=N'Có khách'") == 1 && (string)Scalar("SELECT TrangThai FROM Ban WHERE MaBan=N'B001'") == "Trống", "Moving the bill updates both tables and the employee");
    await RejectPost("/Invoices/Header", new() { ["id"] = invoice, ["maBan"] = "B003", ["maNV"] = "BADNV" }, "/Invoices/Detail/" + invoice, "khóa ngoại không hợp lệ", "An invalid employee rolls back the move and both table states");
    foreach (var cash in new[] { "-1", "100000.5", "invalid", "1000000000000000000" })
        await RejectPost("/Invoices/Finish", new() { ["id"] = invoice, ["method"] = "Tiền mặt", ["cash"] = cash }, "/Invoices/Detail/" + invoice, "không hợp lệ", "Invalid cash preserves the invoice and busy table: " + cash);
    await RejectPost("/Invoices/Finish", new() { ["id"] = invoice, ["method"] = "Thẻ", ["cash"] = "100000" }, "/Invoices/Detail/" + invoice, "Phương thức thanh toán không hợp lệ", "An unknown payment method cannot settle the invoice");
    await Finish(invoice, "Tiền mặt", "");
    Assert((string)Scalar($"SELECT TrangThai FROM HoaDon WHERE MaHD=N'{invoice}'") == "Chưa thanh toán" && (await Get("/Invoices/Detail/" + invoice)).Contains("Vui lòng nhập tiền khách đưa"), "Empty cash input cannot silently settle the bill for the exact total");
    await Finish(invoice, "Tiền mặt", "64000");
    Assert((string)Scalar($"SELECT TrangThai FROM HoaDon WHERE MaHD=N'{invoice}'") == "Chưa thanh toán" && (string)Scalar("SELECT TrangThai FROM Ban WHERE MaBan=N'B002'") == "Có khách" && (await Get("/Invoices/Detail/" + invoice)).Contains("chưa đủ"), "Insufficient cash is rejected without closing the bill or table");
    await Finish(invoice, "Tiền mặt", "100000");
    Assert((int)Scalar($"SELECT COUNT(*) FROM HoaDon WHERE MaHD=N'{invoice}' AND TrangThai=N'Đã thanh toán' AND TongTien=65000 AND TienKhachDua=100000 AND TienKhachDua-TongTien=35000 AND PhuongThucThanhToan=N'Tiền mặt' AND NgayThanhToan>=NgayLap AND NgayThanhToanUocTinh=0") == 1, "Cash payment stores 100,000 received and 35,000 change with actual payment time");
    Assert((string)Scalar("SELECT TrangThai FROM Ban WHERE MaBan=N'B002'") == "Trống", "Payment releases the table");
    await RejectPost("/Invoices/Finish", new() { ["id"] = invoice, ["cash"] = "100000" }, "/Invoices/Detail/" + invoice, "Chỉ được thay đổi hóa đơn chưa thanh toán", "Resubmitting payment cannot change the payment record");
    await Line(invoice, "M001", 4);
    Assert((decimal)Scalar($"SELECT TongTien FROM HoaDon WHERE MaHD=N'{invoice}'") == 65000m, "Paid invoice rejects further edits");
    await Post("/Invoices/Delete", new() { ["id"] = invoice }, await Get("/Invoices/Detail/" + invoice));
    Assert((int)Scalar($"SELECT COUNT(*) FROM HoaDon WHERE MaHD=N'{invoice}' AND TrangThai=N'Đã thanh toán' AND TongTien=65000") == 1, "Even Admin cannot delete a paid invoice");
    var receipt = await Get("/Invoices/Receipt/" + invoice);
    Assert(receipt.Contains(invoice) && receipt.Contains("65,000") && receipt.Contains("100,000") && receipt.Contains("35,000"), "XSLT receipt shows the live SQL bill, cash and change");
    Assert(!File.ReadAllText(Path.Combine(runRoot, "XMLData", "QLCAFE.xml")).Contains(invoice), "Printing the new bill does not require an XML export");
    await File.WriteAllTextAsync(Path.Combine(runRoot, "receipt-65000.html"), receipt);
    var transfer = await Create("B003");
    await Line(transfer, "M001", 1);
    await Finish(transfer, "Chuyển khoản", "");
    Assert((int)Scalar($"SELECT COUNT(*) FROM HoaDon WHERE MaHD=N'{transfer}' AND TrangThai=N'Đã thanh toán' AND PhuongThucThanhToan=N'Chuyển khoản' AND TienKhachDua IS NULL") == 1, "Bank transfer records payment without cash received");
    var cancelled = await Create("B004");
    await Post("/Invoices/Finish", new() { ["id"] = cancelled, ["cancel"] = "true" }, await Get("/Invoices/Detail/" + cancelled));
    Assert((string)Scalar($"SELECT TrangThai FROM HoaDon WHERE MaHD=N'{cancelled}'") == "Đã hủy" && (string)Scalar("SELECT TrangThai FROM Ban WHERE MaBan=N'B004'") == "Trống", "Cancellation releases the table");
    await RejectPost("/Invoices/Line", new() { ["id"] = cancelled, ["maMon"] = "M001", ["soLuong"] = "1" }, "/Invoices/Detail/" + cancelled, "Chỉ được thay đổi hóa đơn chưa thanh toán", "A cancelled invoice rejects further edits");
    await Post("/Invoices/Delete", new() { ["id"] = cancelled }, await Get("/Invoices/Detail/" + cancelled));
    Assert((int)Scalar($"SELECT COUNT(*) FROM HoaDon WHERE MaHD=N'{cancelled}'") == 0, "Admin can delete a cancelled test invoice");
    var openInvoice = await Create("B001");
    await Line(openInvoice, "M001", 2);
    await Line(openInvoice, "M002", 1);
    await RunScript("Check-DrinkNavigation.ps1", "-BaseUrl", url);
    await RunScript("Smoke-Http.ps1", "-BaseUrl", url, "-PaidInvoice", invoice, "-OpenInvoice", openInvoice);
    Assert(xmlBefore.SequenceEqual(File.ReadAllBytes(Path.Combine(project, "XMLData", "QLCAFE.xml"))), "Tracked XML remains byte-for-byte unchanged");
    var evidence = new { Url = url, Database = database, PaidInvoice = invoice, OpenInvoice = openInvoice, RunRoot = runRoot, StopFile = Path.Combine(runRoot, "stop") };
    var metadata = JsonSerializer.Serialize(evidence, new JsonSerializerOptions { WriteIndented = true });
    await File.WriteAllTextAsync(Path.Combine(root, "artifacts", "hoang-serving", "latest.json"), metadata);
    Console.WriteLine("EVIDENCE " + metadata);
    if (args.Contains("--serve"))
    {
        Console.WriteLine("READY FOR UI REVIEW: " + url + " ; create the stop file to finish and clean up.");
        using var reviewTimeout = new CancellationTokenSource(TimeSpan.FromMinutes(30));
        while (!File.Exists(evidence.StopFile) && !reviewTimeout.IsCancellationRequested) await Task.Delay(250);
    }
}
catch (Exception exception) { failed++; Console.WriteLine("FAIL " + exception.Message); }
finally
{
    if (host != null && !host.HasExited) { host.Kill(true); host.WaitForExit(5000); }
    if (creationAttempted)
    {
        if (!Regex.IsMatch(database, "^QLCafe_HoangVerify_[a-f0-9]{32}$") || database.Equals(original.InitialCatalog, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Unsafe cleanup target.");
        using var connection = new SqlConnection(masterSettings.ConnectionString);
        connection.Open();
        using var exists = new SqlCommand("SELECT COUNT(*) FROM sys.databases WHERE name=@name", connection);
        exists.Parameters.AddWithValue("@name", database);
        if ((int)exists.ExecuteScalar()! == 1)
        {
            using var cleanup = new SqlCommand($"ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}];", connection);
            cleanup.ExecuteNonQuery();
        }
    }
    if (before != null) Assert(before == Snapshot(original.ConnectionString), "Original business database is unchanged");
}
var result = $"SERVING FLOW RESULT: {passed} passed, {failed} failed";
Console.WriteLine(result);
await File.WriteAllTextAsync(Path.Combine(runRoot, "result.txt"), result);
Environment.ExitCode = failed > 0 ? 1 : 0;
