using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Joostit.VFRadarSharpLib.CoreSimulator
{
    public partial class MainForm : Form
    {

        private String successStatusText = "Running...";

        private string infoText = @"Running VFRadar-Core simulator on port {0}. " + Environment.NewLine +
            "Simulation data can be changed in '{1}' and will be" + Environment.NewLine +
            "reloaded every {2}ms.";


        private string simDataFileName = "simulatedTracks.xml";
        private int serverPort = 30002;
        SimulatorRunner simRunner = new SimulatorRunner();

        public MainForm()
        {
            InitializeComponent();

            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint, true);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                simRunner.NewStatus += SimRunner_NewStatus;
                simRunner.Start(serverPort, simDataFileName);
                infoTextLabel.Text = String.Format(infoText, serverPort, simDataFileName, SimulatorRunner.DataReloadIntervalMs);
            }
            catch (Exception exc)
            {
                statusTextBox.Text = exc.ToString();
            }

        }


        private void SimRunner_NewStatus(object s, ServerStatusEventArgs args)
        {
            if (this.InvokeRequired)
            {
                Invoke(new ServerStatusEventHandler(SimRunner_NewStatus), s, args);
            }

            if (args.IsSuccess)
            {
                if (statusTextBox.Text != successStatusText)
                {
                    statusTextBox.Text = successStatusText;
                }
            }
            else
            {
                if (statusTextBox.Text != args.ErrorMessage)
                {
                    statusTextBox.Text = args.ErrorMessage;
                }
            }

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            simRunner.Stop();
        }


    }
}
