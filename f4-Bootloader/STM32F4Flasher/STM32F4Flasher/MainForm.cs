using System;
using System.Collections.Generic;
using System.IO;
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
            catch (Exception ex)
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
            if (serialPort1.IsOpen)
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
            receivedData.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (receivedData == null || receivedData.Count == 0)
            {
                MessageBox.Show("No data received to save.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Binary files (*.bin)|*.bin";
                saveFileDialog.Title = "Save Binary File";
                saveFileDialog.FileName = "output.bin";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] dataToSave = receivedData.Skip(1).ToArray(); // ilk bayt ACK (79), onu atla
                        File.WriteAllBytes(saveFileDialog.FileName, dataToSave);
                        MessageBox.Show("Data saved successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        receivedData.Clear();
                        txtReceiveMessage.Text = "";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error while saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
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

        private void button1_Click_1(object sender, EventArgs e)
        {
            byte cmd = (byte)BootloaderCommand.GetID;
            sendBootloaderCommand(cmd, new byte[0]);
        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void sendReadMemoryData(uint address, byte length)
        {
            byte[] data = new byte[7];
            data[0] = (byte)((address >> 24) & 0xFF);
            data[1] = (byte)((address >> 16) & 0xFF);
            data[2] = (byte)((address >> 8) & 0xFF);
            data[3] = (byte)(address & 0xFF);
            data[4] = (byte)(data[0] ^ data[1] ^ data[2] ^ data[3]); // adres checksum
            data[5] = (byte)(length - 1);                             // N
            data[6] = (byte)~(length - 1);                            // N'nin tersi

            byte cmd = (byte)BootloaderCommand.ReadMemory;
            sendBootloaderCommand(cmd, data);
        }

        private void btnReadMemory_Click(object sender, EventArgs e)
        {
            if (txtAddress.Text == "" || txtLength.Text == "")
            {
                MessageBox.Show("Please enter the address and length", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string addressText = txtAddress.Text.Trim();
                if (addressText.StartsWith("0x"))
                {
                    addressText = addressText.Substring(2);
                }
                uint address = Convert.ToUInt32(addressText, 16);
                byte length = byte.Parse(txtLength.Text);

                sendReadMemoryData(address, length);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblLength_Click(object sender, EventArgs e)
        {

        }

        private void txtLength_TextChanged(object sender, EventArgs e)
        {

        }

        private void sendGoAddressData(uint address)
        {
            byte[] data = new byte[5];
            data[0] = (byte)((address >> 24) & 0xFF);
            data[1] = (byte)((address >> 16) & 0xFF);
            data[2] = (byte)((address >> 8) & 0xFF);
            data[3] = (byte)(address & 0xFF);
            data[4] = (byte)(data[0] ^ data[1] ^ data[2] ^ data[3]); // adres checksum

            byte cmd = (byte)BootloaderCommand.Go;
            sendBootloaderCommand(cmd, data);
        }

        private void btnGoAddress_Click(object sender, EventArgs e)
        {
            if (txtGoAddress.Text == "")
            {
                MessageBox.Show("Please enter the address", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string addressText = txtGoAddress.Text.Trim();
                if (addressText.StartsWith("0x"))
                {
                    addressText = addressText.Substring(2);
                }
                uint address = Convert.ToUInt32(addressText, 16);

                sendGoAddressData(address);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        string binFilePath;
        byte[] binData;

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Binary files (*.bin)|*.bin";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtBrowseFile.Text = openFileDialog.FileName;
                binFilePath = txtBrowseFile.Text;
                binData = File.ReadAllBytes(binFilePath);
            }
        }

        private void sendWriteMemoryData(uint address)
        {
            byte[] data = new byte[9];
            int length = binData.Length;

            // adres (4 bayt, en buyuk bayt once)
            data[0] = (byte)((address >> 24) & 0xFF);
            data[1] = (byte)((address >> 16) & 0xFF);
            data[2] = (byte)((address >> 8) & 0xFF);
            data[3] = (byte)(address & 0xFF);
            data[4] = (byte)(data[0] ^ data[1] ^ data[2] ^ data[3]); // adres checksum

            // dosya uzunlugu (4 bayt, en buyuk bayt once)
            data[5] = (byte)((length >> 24) & 0xFF);
            data[6] = (byte)((length >> 16) & 0xFF);
            data[7] = (byte)((length >> 8) & 0xFF);
            data[8] = (byte)(length & 0xFF);

            byte cmd = (byte)BootloaderCommand.WriteMemory;
            sendBootloaderCommand(cmd, data);

            sendDataBlocks(address);
        }

        private void sendDataBlocks(uint startAddress)
        {
            int offset = 0;

            while (offset < binData.Length)
            {
                int remaining = binData.Length - offset;
                int currentBlockSize = remaining > 256 ? 256 : remaining;

                // paket: [N] [veri] [checksum]
                byte N = (byte)(currentBlockSize - 1);
                byte[] packet = new byte[currentBlockSize + 2];
                packet[0] = N;

                Array.Copy(binData, offset, packet, 1, currentBlockSize);

                byte checkSum = N;
                for (int i = 1; i <= currentBlockSize; i++)
                {
                    checkSum ^= packet[i];
                }
                packet[packet.Length - 1] = checkSum;

                sendBytesToSTM32(packet);

                offset += currentBlockSize;
                startAddress += (uint)currentBlockSize;
                // 256 baytin gitmesi ~22 ms, kartin flash'a yazmasi da birkac ms suruyor.
                // 10 ms yetmiyordu: sonraki parca kart yazarken geliyor, baytlar kayboluyordu.
                System.Threading.Thread.Sleep(50);
            }
        }

        private void sendBytesToSTM32(byte[] data)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Write(data, 0, data.Length);
            }
            else
            {
                MessageBox.Show("Serial Port is not Open!");
            }
        }

        private void btnWriteMemory_Click(object sender, EventArgs e)
        {
            if (!serialPort1.IsOpen)
            {
                MessageBox.Show("Serial Port is not Open! Please Connect first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtWriteMemoryAddress.Text == "" || txtBrowseFile.Text == "")
            {
                MessageBox.Show("Please enter the address and bin file", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string addressText = txtWriteMemoryAddress.Text.Trim();
                if (addressText.StartsWith("0x"))
                {
                    addressText = addressText.Substring(2);
                }
                uint address = Convert.ToUInt32(addressText, 16);

                sendWriteMemoryData(address);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBrowseFile_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
