using System.Net;

namespace ProxyTester
{
    public partial class Form1 : Form
    {
        private List<string> proxyList = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }
        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                proxyList.Clear();
                dgvResults.Rows.Clear();
                var lines = File.ReadAllLines(openFileDialog1.FileName);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    proxyList.Add(line.Trim());
                    var parts = line.Split(':');
                    dgvResults.Rows.Add(parts[0], parts.Length > 1 ? parts[1] : "", "Ожидание", "");
                }
            }
        }
        private async void btnStartTest_Click(object sender, EventArgs e)
        {
            btnStartTest.Enabled = false;
            for (int i = 0; i < proxyList.Count; i++)
            {
                var proxy = proxyList[i];
                var parts = proxy.Split(':');
                string ip = parts[0];
                int port = parts.Length > 1 ? int.Parse(parts[1]) : 0;
                var result = await TestProxyAsync(ip, port);
                dgvResults.Rows[i].Cells[2].Value = result.Item1;
                dgvResults.Rows[i].Cells[3].Value = result.Item2;
            }
            btnStartTest.Enabled = true;
            MessageBox.Show("Тест завершен!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private async Task<(string status, long responseTime)> TestProxyAsync(string ip, int port)
        {
            if (port == 0) return ("Неверный", 0);
            try
            {
                var handler = new HttpClientHandler
                {
                    Proxy = new WebProxy(ip, port),
                    UseProxy = true
                };
                using var client = new HttpClient(handler)
                {
                    Timeout = TimeSpan.FromSeconds(15)
                };
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var response = await client.GetAsync("http://example.com"); 
                sw.Stop();
                if (response.IsSuccessStatusCode)
                    return ("Живой", sw.ElapsedMilliseconds);
                else
                    return ("Мертвый", sw.ElapsedMilliseconds);
            }
            catch
            {
                return ("Мертвый", 0);
            }
        }
    }
}
