using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Titanium.Web.Proxy.EventArguments;
using Titanium.Web.Proxy.Models;
using Titanium.Web.Proxy;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private ProxyServer proxyServer;
        private int requestId = 0;

        public Form1()
        {
            InitializeComponent();
            proxyServer = new ProxyServer();

            // Gán sự kiện DoubleClick cho dgRequests (nếu chưa gán trong Designer)
            dgRequests.DoubleClick += DgRequests_DoubleClick;

            // Đảm bảo richTextBoxLog và btnGenHeaderTool tồn tại
            if (richTextBoxLog == null)
            {
                richTextBoxLog = new RichTextBox
                {
                    Location = new System.Drawing.Point(10, 250),
                    Size = new System.Drawing.Size(600, 200),
                    Multiline = true,
                    ScrollBars = RichTextBoxScrollBars.Vertical,
                    ReadOnly = true
                };
                this.Controls.Add(richTextBoxLog);
            }

            if (!this.Controls.ContainsKey("btnGenHeaderTool"))
            {
                var btnGenHeaderTool = new Button
                {
                    Location = new System.Drawing.Point(620, 250),
                    Text = "Generate for Postman",
                    Size = new System.Drawing.Size(150, 30),
                    Name = "btnGenHeaderTool"
                };
                btnGenHeaderTool.Click += btnGenHeaderTool_Click;
                this.Controls.Add(btnGenHeaderTool);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            proxyServer.CertificateManager.EnsureRootCertificate();
            string certPath = Path.Combine(Application.StartupPath, "rootCert.cer");
            var rootCert = proxyServer.CertificateManager.RootCertificate;
            if (rootCert != null)
            {
                File.WriteAllBytes(certPath, rootCert.Export(X509ContentType.Cert));
            }

            proxyServer.BeforeRequest += OnRequest;
            proxyServer.BeforeResponse += OnResponse;

            var explicitProxyEndPoint = new ExplicitProxyEndPoint(System.Net.IPAddress.Any, 8056, true);
            proxyServer.AddEndPoint(explicitProxyEndPoint);
            proxyServer.Start();

            proxyServer.SetAsSystemHttpProxy(explicitProxyEndPoint);
            proxyServer.SetAsSystemHttpsProxy(explicitProxyEndPoint);

            btnStart.Enabled = false;
            btnStop.Enabled = true;
            textBoxInfo.Text = $"Port 8056. CertPath: {certPath}.";
            lbInfoProxy.Text = $"Proxy: 192.168.1.11:8056";
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (proxyServer.ProxyRunning)
            {
                proxyServer.Stop();
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (proxyServer.ProxyRunning)
                proxyServer.Stop();
        }

        private async System.Threading.Tasks.Task OnRequest(object sender, SessionEventArgs e)
        {
            Invoke(new Action(() =>
            {
                requestId++;
                string host = e.HttpClient.Request.RequestUri?.Host ?? "N/A";
                string contentType = e.HttpClient.Request.Headers.GetFirstHeader("Content-Type")?.Value ?? "N/A";

                // Chèn dòng mới vào vị trí đầu tiên
                dgRequests.Rows.Insert(0,
                    requestId,
                    DateTime.Now.ToString("HH:mm:ss"),
                    e.HttpClient.Request.Method,
                    e.HttpClient.Request.Url,
                    "-",
                    e.HttpClient.Request.ContentLength.ToString(),
                    host,
                    contentType
                );

                // Gán session vào Tag của dòng đầu tiên
                dgRequests.Rows[0].Tag = e;

                // Debug: Kiểm tra gán Tag
                if (dgRequests.Rows[0].Tag == null)
                {
                    richTextBoxLog.Text = "Lỗi: Tag không được gán trong OnRequest!";
                }
            }));
        }


        private async System.Threading.Tasks.Task OnResponse(object sender, SessionEventArgs e)
        {
            Invoke(new Action(() =>
            {
                foreach (DataGridViewRow row in dgRequests.Rows)
                {
                    if (row.Cells["URL"].Value != null && row.Cells["URL"].Value.ToString() == e.HttpClient.Request.Url)
                    {
                        row.Cells["Status"].Value = e.HttpClient.Response.StatusCode.ToString();
                        break;
                    }
                }
            }));
        }

        private async void DgRequests_DoubleClick(object sender, EventArgs e)
        {
            if (dgRequests.SelectedRows.Count > 0)
            {
                var row = dgRequests.SelectedRows[0];
                var session = row.Tag as SessionEventArgs;

                if (session != null)
                {
                    string details = "Request Details:\n\n";

                    try
                    {
                        details += $"URL: {session.HttpClient.Request.Url ?? "N/A"}\n";
                        details += $"Method: {session.HttpClient.Request.Method ?? "N/A"}\n";
                        details += $"Status: {session.HttpClient.Response.StatusCode.ToString() ?? "N/A"}\n\n";

                        details += "Request Headers:\n";
                        try
                        {
                            if (session.HttpClient.Request.Headers != null && session.HttpClient.Request.Headers.Count() > 0)
                            {
                                foreach (var header in session.HttpClient.Request.Headers)
                                {
                                    details += $"{header.Name}: {header.Value}\n";
                                }
                            }
                            else
                            {
                                details += "No request headers available.\n";
                            }
                        }
                        catch (Exception ex)
                        {
                            details += $"Error retrieving request headers: {ex.Message}\n";
                        }

                        details += "\nResponse Headers:\n";
                        try
                        {
                            if (session.HttpClient.Response.Headers != null && session.HttpClient.Response.Headers.Count() > 0)
                            {
                                foreach (var header in session.HttpClient.Response.Headers)
                                {
                                    details += $"{header.Name}: {header.Value}\n";
                                }
                            }
                            else
                            {
                                details += "No response headers available.\n";
                            }
                        }
                        catch (Exception ex)
                        {
                            details += $"Error retrieving response headers: {ex.Message}\n";
                        }

                        if (session.HttpClient.Request.HasBody)
                        {
                            try
                            {
                                details += "\nRequest Body:\n";
                                string requestBody = await session.GetRequestBodyAsString();
                                details += string.IsNullOrEmpty(requestBody) ? "Empty" : requestBody;
                            }
                            catch (Exception ex)
                            {
                                details += $"Error retrieving request body: {ex.Message}\n";
                            }
                        }

                        if (session.HttpClient.Response.HasBody)
                        {
                            try
                            {
                                details += "\nResponse Body:\n";
                                string responseBody = await session.GetResponseBodyAsString();
                                details += string.IsNullOrEmpty(responseBody) ? "Empty" : responseBody;
                            }
                            catch (Exception ex)
                            {
                                details += $"Error retrieving response body: {ex.Message}\n";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        details += $"\nGeneral error: {ex.Message}";
                    }

                    richTextBoxLog.Text = details;
                }
                else
                {
                    richTextBoxLog.Text = "Không có dữ liệu chi tiết cho request này! (Tag is null)";
                }
            }
            else
            {
                richTextBoxLog.Text = "Vui lòng chọn một dòng trong DataGridView!";
            }
        }

        private void btnDownloadCert_Click(object sender, EventArgs e)
        {
            string certPath = Path.Combine(Application.StartupPath, "rootCert.cer");
            if (File.Exists(certPath))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Certificate Files (*.cer)|*.cer",
                    FileName = "rootCert.cer",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                };
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.Copy(certPath, saveFileDialog.FileName, true);
                    MessageBox.Show($"Chứng chỉ lưu tại: {saveFileDialog.FileName}");
                }
            }
            else
            {
                MessageBox.Show("Chứng chỉ chưa tạo. Nhấn Start trước!");
            }
        }

        private async void btnGenHeaderTool_Click(object sender, EventArgs e)
        {
            if (dgRequests.SelectedRows.Count > 0)
            {
                var row = dgRequests.SelectedRows[0];
                var session = row.Tag as SessionEventArgs;

                if (session != null)
                {
                    try
                    {
                        // Tạo JSON Postman Collection
                        var postmanCollection = new
                        {
                            info = new
                            {
                                name = "Imported Request",
                                schema = "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
                            },
                            item = new[]
                            {
                        new
                        {
                            name = "Request",
                            request = new
                            {
                                method = session.HttpClient.Request.Method ?? "GET",
                                header = session.HttpClient.Request.Headers != null && session.HttpClient.Request.Headers.Count() > 0
                                    ? session.HttpClient.Request.Headers.Select(h => new { key = h.Name, value = h.Value }).ToArray()
                                    : Array.Empty<object>(),
                                url = new
                                {
                                    raw = session.HttpClient.Request.Url ?? "N/A"
                                },
                                body = session.HttpClient.Request.HasBody
                                    ? new
                                    {
                                        mode = "raw",
                                        raw = await session.GetRequestBodyAsString() ?? "",
                                        options = new
                                        {
                                            raw = new
                                            {
                                                language = TryParseJson(await session.GetRequestBodyAsString()) ? "json" : "text"
                                            }
                                        }
                                    }
                                    : null
                            }
                        }
                    }
                        };

                        // Chuyển thành chuỗi JSON đẹp
                        string postmanJson = JsonSerializer.Serialize(postmanCollection, new JsonSerializerOptions { WriteIndented = true });
                        richTextBoxLog.Text = postmanJson;
                    }
                    catch (Exception ex)
                    {
                        richTextBoxLog.Text = $"Error generating Postman format: {ex.Message}";
                    }
                }
                else
                {
                    richTextBoxLog.Text = "Không có dữ liệu chi tiết cho request này! (Tag is null)";
                }
            }
            else
            {
                richTextBoxLog.Text = "Vui lòng chọn một dòng trong DataGridView!";
            }
        }

        // Hàm hỗ trợ kiểm tra xem chuỗi có phải JSON không
        private bool TryParseJson(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            try
            {
                JsonSerializer.Deserialize<JsonElement>(input);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async void btnViewWebSiteWithHeaderDetect_Click(object sender, EventArgs e)
        {
            if (dgRequests.SelectedRows.Count > 0)
            {
                var row = dgRequests.SelectedRows[0];
                var session = row.Tag as SessionEventArgs;

                if (session != null)
                {
                    try
                    {
                        // Khởi tạo WebView2 nếu cần
                        if (webViewShow.CoreWebView2 == null)
                        {
                            await webViewShow.EnsureCoreWebView2Async();
                        }

                        // Tạo request với headers
                        var httpClient = new System.Net.Http.HttpClient();
                        var requestMessage = new System.Net.Http.HttpRequestMessage
                        {
                            Method = new System.Net.Http.HttpMethod(session.HttpClient.Request.Method ?? "GET"),
                            RequestUri = new Uri(session.HttpClient.Request.Url ?? "N/A")
                        };

                        // Thêm headers từ request gốc
                        if (session.HttpClient.Request.Headers != null)
                        {
                            foreach (var header in session.HttpClient.Request.Headers)
                            {
                                requestMessage.Headers.TryAddWithoutValidation(header.Name, header.Value);
                            }
                        }

                        // Gửi body nếu có
                        if (session.HttpClient.Request.HasBody)
                        {
                            string requestBody = await session.GetRequestBodyAsString();
                            requestMessage.Content = new System.Net.Http.StringContent(requestBody);
                        }

                        // Gửi request và lấy response
                        var response = await httpClient.SendAsync(requestMessage);
                        string responseBody = await response.Content.ReadAsStringAsync();

                        // Điều hướng trang web với WebView2
                        webViewShow.CoreWebView2.Navigate(session.HttpClient.Request.Url);
                    }
                    catch (Exception ex)
                    {
                        richTextBoxLog.Text = $"Lỗi khi gửi request: {ex.Message}";
                    }
                }
                else
                {
                    richTextBoxLog.Text = "Không có dữ liệu chi tiết cho request này! (Tag is null)";
                }
            }
            else
            {
                richTextBoxLog.Text = "Vui lòng chọn một dòng trong DataGridView!";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra DataGridView có dữ liệu không
                if (dgRequests.Rows.Count > 0)
                {
                    // Xóa toàn bộ dòng
                    dgRequests.Rows.Clear();
                    richTextBoxLog.Text = "Đã xóa toàn bộ dòng trong DataGridView.";
                }
                else
                {
                    richTextBoxLog.Text = "Không có dữ liệu để xóa.";
                }
            }
            catch
            {

            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}