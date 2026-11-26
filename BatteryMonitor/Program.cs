using System;
using System.Drawing;
using System.Windows.Forms;

ApplicationConfiguration.Initialize();

int chargeLimit = 80;
int dischargeLimit = 20;

bool chargeWarningShown = false;
bool dischargeWarningShown = false;

NotifyIcon trayIcon = new NotifyIcon();
trayIcon.Icon = SystemIcons.Information;
trayIcon.Visible = true;
trayIcon.Text = "BatteryMonitor";

ContextMenuStrip menu = new ContextMenuStrip();

ToolStripMenuItem statusItem = new ToolStripMenuItem("Pil Durumu");
ToolStripMenuItem exitItem = new ToolStripMenuItem("Çıkış");

menu.Items.Add(statusItem);
menu.Items.Add(new ToolStripSeparator());
menu.Items.Add(exitItem);

trayIcon.ContextMenuStrip = menu;

System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
timer.Interval = 10000;

bool notified80 = false;
bool notified20 = false;

void CheckBattery()
{
    var battery = SystemInformation.PowerStatus;
    int batteryPercentage = (int)(battery.BatteryLifePercent * 100);

    statusItem.Text = $"Pil Durumu: %{batteryPercentage}";

    if (batteryPercentage >= 80 && battery.BatteryChargeStatus == BatteryChargeStatus.Charging)
    {
        if (!notified80)
        {
            trayIcon.ShowBalloonTip(
                5000,
                "BatteryMonitor",
                "Pil %80 seviyesine ulaştı.",
                ToolTipIcon.Warning
            );

            notified80 = true;
        }
    }
    else if (batteryPercentage < 80)
    {
        notified80 = false;
    }

    if (batteryPercentage <= 20 && battery.BatteryChargeStatus != BatteryChargeStatus.Charging)
    {
        if (!notified20)
        {
            trayIcon.ShowBalloonTip(
                5000,
                "BatteryMonitor",
                "Pil %20 seviyesine düştü.",
                ToolTipIcon.Warning
            );

            notified20 = true;
        }
    }
    else if (batteryPercentage > 20)
    {
        notified20 = false;
    }
}

timer.Tick += (sender, e) =>
{
    CheckBattery();
};

exitItem.Click += (sender, e) =>
{
    trayIcon.Visible = false;
    trayIcon.Dispose();
    Application.Exit();
};

CheckBattery();
timer.Start();

Application.Run();