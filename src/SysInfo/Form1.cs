using System.Configuration;
using System.Management;
using System.Reflection;
using System.Linq;


namespace SysInfo
{
    enum PositionLocation
    {
        TopLeft,
        TopRight,
        BottomRight,
        BottomLeft
    }
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            TransparencyKey = BackColor = Color.Fuchsia;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;

            lblTitle.ForeColor = Color.White;
            lblHostName.ForeColor = Color.White;
            lblOSVersion.ForeColor = Color.White;
            lblServerUpTime.ForeColor = Color.White;
            lblMemory.ForeColor = Color.White;
            lblUsername.ForeColor = Color.White;
            lblIP.ForeColor = Color.White;
            lblGateway.ForeColor = Color.White;
            lblDNS.ForeColor = Color.White;

            lblTitle.Text = ConfigurationManager.AppSettings["Title"];
            lblHostName.Text = $"Computer: {Environment.MachineName}";
            lblUsername.Text = $"User Name: {Environment.UserDomainName}\\{Environment.UserName}";

            RefreshSystemInfo();

            timer1.Interval = 10000;
            timer1.Enabled = true;
            trayIcon.Visible = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            RefreshSystemInfo();
            Reposition();
        }

        private void RefreshSystemInfo()
        {
            ulong totalRAM = 0;
            ulong availRAM = 0;
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("select * from " + "Win32_OperatingSystem");
            foreach (ManagementObject share in searcher.Get())
            {
                string ss = share.ToString();
                foreach (PropertyData PC in share.Properties)
                {
                    var xx = PC.Name + " : " + PC.Value;
                    if (PC.Name == "TotalVisibleMemorySize")
                        totalRAM = (ulong)PC.Value;
                    if (PC.Name == "FreePhysicalMemory")
                        availRAM = (ulong)PC.Value;
                    if (PC.Name == "Caption")
                        lblOSVersion.Text = "Operating System: " + (string)PC.Value;
                }
            }

            lblServerUpTime.Text = "Up Time: " + TimeSpan.FromMilliseconds(Environment.TickCount64).ToString(@"d\.hh\:mm");

            var dTotalRAM = (decimal)totalRAM / (1024 * 1024);
            var dAvailRAM = (decimal)availRAM / (1024 * 1024);
            lblMemory.Text = string.Format("Total Memory: {0:0.00} GB / Available: {1:0.00} GB", dTotalRAM, dAvailRAM);

            //searcher = new ManagementObjectSearcher("select * from " + "Win32_NetworkAdapterConfiguration");
            searcher = new ManagementObjectSearcher("select * from " + "Win32_NetworkAdapterConfiguration where not Caption like '%VMware%' and IPEnabled=true");
            var netList = searcher.Get();

            foreach (ManagementObject share in netList)
            {
                string ss = share.ToString();

                var props = share.Properties.Cast<PropertyData>().ToList();
                foreach (PropertyData PC in props)
                {
                    var xx = PC.Name + " : " + PC.Value;
                    if (PC.Name == "DefaultIPGateway")
                        if (PC.Value != null && PC.Value.ToString() != "")
                            lblGateway.Text = "Default Gateway: " + string.Join(" , ", (string[])PC.Value);
                    if (PC.Name == "IPAddress")
                        if (PC.Value != null && PC.Value.ToString() != "")
                        {
                            lblIP.Text = "IP Address: " + ((string[])PC.Value)[0];
                        }
                    if (PC.Name == "DNSServerSearchOrder")
                        if (PC.Value != null && PC.Value.ToString() != "")
                            lblDNS.Text = "DNS Server: " + string.Join(" , ", (string[])PC.Value);
                }
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            Reposition();
        }

        private void Reposition()
        {
            Top = Screen.GetWorkingArea(this).Height - this.Height;
            Left = Screen.GetWorkingArea(this).Right - this.Size.Width;
        }

        private void miExitMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CheckPosition(ToolStripMenuItem toolStripMenuItem)
        {
            ((ToolStripMenuItem)toolStripMenuItem.OwnerItem).DropDownItems
                .OfType<ToolStripMenuItem>().ToList()
                .ForEach(item =>
                {
                    item.Checked = false;
                });

            //Check the current items
            toolStripMenuItem.Checked = true;
        }

        private void UpdatePosition(PositionLocation topLeft)
        {
            //throw new NotImplementedException();
        }

        private void miTopLeft_Click(object sender, EventArgs e)
        {
            CheckPosition((ToolStripMenuItem)sender);
            UpdatePosition(PositionLocation.TopLeft);
        }

        private void miTopRight_Click(object sender, EventArgs e)
        {
            CheckPosition((ToolStripMenuItem)sender);
            UpdatePosition(PositionLocation.TopRight);
        }

        private void miBottomRight_Click(object sender, EventArgs e)
        {
            CheckPosition((ToolStripMenuItem)sender);
            UpdatePosition(PositionLocation.BottomRight);
        }

        private void miBottomLeft_Click(object sender, EventArgs e)
        {
            CheckPosition((ToolStripMenuItem)sender);
            UpdatePosition(PositionLocation.TopLeft);
        }
    }
}