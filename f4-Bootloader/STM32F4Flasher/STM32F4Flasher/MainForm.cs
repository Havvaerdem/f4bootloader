using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;

namespace STM32F4Flasher
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        List<byte> receivedData = new List<byte>();

        public enum BootloaderCommand : byte
        {
            GetHelp = 0x00,
            GetVersion = 0x01,
            GetID = 0x02,
            ReadMemory = 0x11,
            Go = 0x21,
            WriteMemory = 0x31,
            Erase = 0x43,
            WriteProtect = 0x63,
            ReadoutProtect = 0x82,
            GetChecksum = 0xA1,
            Reset = 0x89
        }

        private void lblComPort_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            String[] ports = SerialPort.GetPortNames();
            comBoxComPort.Items.AddRange(ports);
            btnConnect.Enabled = true;
            btnDisConnect.Enabled = false;
        }

        private void comBoxComPort_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comBoxBaudrate_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comBoxStopBits_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comBoxParity_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            serialPort1.PortName = comBoxComPort.Text;
            serialPort1.BaudRate = Int32.Parse(comBoxBaudrate.Text);
            serialPort1.DataBits = 8;
            serialPort1.Parity = (Parity)Enum.Parse(typeof(Parity), comBoxParity.Text);
            serialPort1.StopBits = (StopBits)Enum.Parse(typeof(StopBits), comBoxStopBits.Text);

            try
            {
                serialPort1.Open();
                btnConnect.Enabled = false;
                btnDisConnect.Enabled = true;
                comBoxComPort.Enabled = false;
                lblConnectionStatus.Text = "SUCCESFUL";
                prgBarConnectionStatus.Value = 100;
                txtReceiveMessage.Text = string.Empty;

            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConnect.Enabled = true;
                btnDisConnect.Enabled = false;
                lblConnectionStatus.Text = "UNSUCCESSFUL";
                
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnDisConnect_Click(object sender, EventArgs e)
        {
            if(serialPort1.IsOpen)
            {
                serialPort1.Close();
                btnConnect.Enabled = true;
                btnDisConnect.Enabled = false;
                comBoxComPort.Enabled = true;
                lblConnectionStatus.Text = "UNSUCCESFUL";
                prgBarConnectionStatus.Value = 0;
                txtReceiveMessage.Text = string.Empty;
            }    
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtReceiveMessage.Text = string.Empty;
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int bytesToRead = serialPort1.BytesToRead;
                byte[] buffer = new byte[bytesToRead];
                serialPort1.Read(buffer, 0, bytesToRead);

                receivedData.AddRange(buffer);

                string hexOutput = BitConverter.ToString(buffer).Replace("-", " ");

                this.Invoke(new Action(() =>
                {
                    txtReceiveMessage.AppendText(hexOutput + Environment.NewLine);
                    txtReceiveMessage.SelectionStart = txtReceiveMessage.TextLength;
                    txtReceiveMessage.ScrollToCaret();
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        byte calculateCRC(byte[] data)
        {
            byte crc = 0x00;
            foreach (byte b in data)
            {
                crc ^= b;
            }
            return crc;
        }
        private void sendBootloaderCommand(byte cmd, byte[] data)
        {
            List<byte> packet = new List<byte>();
            packet.Add(0x7F); //bootloader header
            packet.Add((byte)(1 + data.Length)); // len = cmd + data
            packet.Add(cmd); //cmd 
            packet.AddRange(data);

            byte[] crcInput = packet.Skip(1).ToArray();
            byte crc = calculateCRC(crcInput);
            packet.Add(crc); //crc

            if (serialPort1.IsOpen)
            {
                serialPort1.Write(packet.ToArray(), 0, packet.Count);
                serialPort1.Write("\r");
                serialPort1.Write("\n");
            }
        }

        private void btnGetVersion_Click(object sender, EventArgs e)
        {
            byte cmd = (byte)BootloaderCommand.GetVersion;
            sendBootloaderCommand(cmd, new byte[0]);
        }

        private void btnGetHelp_Click(object sender, EventArgs e)
        {
            byte cmd = (byte)BootloaderCommand.GetHelp;
            sendBootloaderCommand(cmd, new byte[0]);
        }
    }
}
