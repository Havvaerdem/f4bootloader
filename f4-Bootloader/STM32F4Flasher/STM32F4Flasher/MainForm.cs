using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Threading.Tasks;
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

        // STM32F407 flash sektorleri (bootloader sektor 0-1'de, uygulama 2-11)
        const uint APP_START_ADDRESS = 0x08008000;
        static readonly uint[] SectorStart = {
            0x08000000, 0x08004000, 0x08008000, 0x0800C000, 0x08010000, 0x08020000,
            0x08040000, 0x08060000, 0x08080000, 0x080A0000, 0x080C0000, 0x080E0000 };
        static readonly uint[] SectorSize = {
            16 * 1024, 16 * 1024, 16 * 1024, 16 * 1024, 64 * 1024, 128 * 1024,
            128 * 1024, 128 * 1024, 128 * 1024, 128 * 1024, 128 * 1024, 128 * 1024 };

        CheckBox[] sectorCheckBoxes;
        CheckBox[] wrpCheckBoxes;
        bool busy = false;   // yazma sirasinda baska komut gonderilmesin

        // ------------------------------------------------------------------
        // Form / baglanti
        // ------------------------------------------------------------------

        private void MainForm_Load(object sender, EventArgs e)
        {
            sectorCheckBoxes = new CheckBox[] {
                null, null, chkSector2, chkSector3, chkSector4, chkSector5, chkSector6,
                chkSector7, chkSector8, chkSector9, chkSector10, chkSector11 };
            wrpCheckBoxes = new CheckBox[] {
                chkWRP0, chkWRP1, chkWRP2, chkWRP3, chkWRP4, chkWRP5,
                chkWRP6, chkWRP7, chkWRP8, chkWRP9, chkWRP10, chkWRP11 };
            comBoxReadProtect.SelectedIndex = 0;

            // Logo: basliga ve pencere/gorev cubugu simgesine
            picLogo.Image = CreateLogo(40, Color.FromArgb(52, 101, 139));
            using (Bitmap iconBitmap = CreateLogo(32, Color.FromArgb(38, 50, 64)))
            {
                this.Icon = Icon.FromHandle(iconBitmap.GetHicon());
            }

            comBoxBaudrate.SelectedItem = "115200";
            comBoxStopBits.SelectedItem = "One";
            comBoxParity.SelectedItem = "None";
            RefreshPorts();
            SetConnectedState(false);
            Log("STM32F4 Flasher ready. Select a COM port and press CONNECT.", LogType.Info);
        }

        // Logo: yuvarlak koseli kare, icinde "F4" ve yaninda simsek ("F4 flash")
        private static Bitmap CreateLogo(int size, Color backColor)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                float s = size;
                Color textColor = Color.FromArgb(200, 208, 216);
                Color boltColor = Color.FromArgb(150, 190, 220);

                // zemin: yuvarlak koseli kare
                float r = s * 0.2f, d = r * 2;
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                using (SolidBrush back = new SolidBrush(backColor))
                {
                    path.AddArc(0, 0, d, d, 180, 90);
                    path.AddArc(s - 1 - d, 0, d, d, 270, 90);
                    path.AddArc(s - 1 - d, s - 1 - d, d, d, 0, 90);
                    path.AddArc(0, s - 1 - d, d, d, 90, 90);
                    path.CloseFigure();
                    g.FillPath(back, path);
                }

                // "F4" yazisi (solda)
                using (Font font = new Font("Segoe UI", s * 0.40f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush text = new SolidBrush(textColor))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("F4", font, text, new RectangleF(s * 0.03f, s * 0.02f, s * 0.60f, s), sf);
                }

                // simsek (sagda): "flash"
                float bx = s * 0.58f, by = s * 0.20f, bw = s * 0.34f, bh = s * 0.60f;
                PointF[] unit = {
                    new PointF(0.62f, 0f), new PointF(0.08f, 0.58f), new PointF(0.44f, 0.58f),
                    new PointF(0.30f, 1f), new PointF(0.92f, 0.38f), new PointF(0.54f, 0.38f),
                    new PointF(0.74f, 0f) };
                PointF[] bolt = new PointF[unit.Length];
                for (int i = 0; i < unit.Length; i++)
                    bolt[i] = new PointF(bx + unit[i].X * bw, by + unit[i].Y * bh);
                using (SolidBrush boltBrush = new SolidBrush(boltColor))
                {
                    g.FillPolygon(boltBrush, bolt);
                }
            }
            return bmp;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Close();
            }
        }

        private void RefreshPorts()
        {
            string previous = comBoxComPort.Text;
            comBoxComPort.Items.Clear();
            string[] ports = SerialPort.GetPortNames().Distinct().OrderBy(p => p.Length).ThenBy(p => p).ToArray();
            comBoxComPort.Items.AddRange(ports);

            if (ports.Contains(previous)) comBoxComPort.SelectedItem = previous;
            else if (ports.Contains("COM16")) comBoxComPort.SelectedItem = "COM16";
            else if (ports.Length > 0) comBoxComPort.SelectedIndex = 0;
        }

        private void btnRefreshPorts_Click(object sender, EventArgs e)
        {
            RefreshPorts();
            Log("Port list refreshed: " + (comBoxComPort.Items.Count == 0 ? "no ports found" :
                string.Join(", ", comBoxComPort.Items.Cast<string>())), LogType.Info);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (comBoxComPort.Text == "")
            {
                MessageBox.Show("Please select a COM port.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            serialPort1.PortName = comBoxComPort.Text;
            serialPort1.BaudRate = Int32.Parse(comBoxBaudrate.Text);
            serialPort1.DataBits = 8;
            serialPort1.Parity = (Parity)Enum.Parse(typeof(Parity), comBoxParity.Text);
            serialPort1.StopBits = (StopBits)Enum.Parse(typeof(StopBits), comBoxStopBits.Text);

            try
            {
                serialPort1.Open();
                receivedData.Clear();
                txtReceiveMessage.Clear();
                SetConnectedState(true);
                Log("Connected to " + serialPort1.PortName + " @ " + serialPort1.BaudRate + " baud.", LogType.Ok);
            }
            catch (Exception ex)
            {
                SetConnectedState(false);
                Log("Connection failed: " + ex.Message, LogType.Error);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisConnect_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Close();
            }
            SetConnectedState(false);
            Log("Disconnected.", LogType.Info);
        }

        private void SetConnectedState(bool connected)
        {
            btnConnect.Enabled = !connected;
            btnDisConnect.Enabled = connected;
            comBoxComPort.Enabled = !connected;
            btnRefreshPorts.Enabled = !connected;
            comBoxBaudrate.Enabled = !connected;
            comBoxStopBits.Enabled = !connected;
            comBoxParity.Enabled = !connected;

            bool commandsEnabled = connected && !busy;
            grpBoxDevice.Enabled = commandsEnabled;
            grpBoxGo.Enabled = commandsEnabled;
            grpBoxRead.Enabled = commandsEnabled;
            grpBoxWrite.Enabled = commandsEnabled;
            grpBoxErase.Enabled = commandsEnabled;
            grpBoxProtect.Enabled = commandsEnabled;

            if (connected)
            {
                lblConnectionStatus.Text = "Connected: " + serialPort1.PortName + " @ " + serialPort1.BaudRate;
                lblConnectionStatus.ForeColor = Color.FromArgb(46, 110, 60);
                lblHeaderStatus.Text = "\u25CF  CONNECTED";
                lblHeaderStatus.ForeColor = Color.FromArgb(140, 190, 140);
            }
            else
            {
                lblConnectionStatus.Text = "Not connected";
                lblConnectionStatus.ForeColor = Color.FromArgb(110, 110, 110);
                lblHeaderStatus.Text = "\u25CF  DISCONNECTED";
                lblHeaderStatus.ForeColor = Color.FromArgb(200, 120, 110);
            }
        }

        private void SetBusy(bool isBusy, string status)
        {
            busy = isBusy;
            SetConnectedState(serialPort1.IsOpen);
            lblStatus.Text = status;
        }

        // ------------------------------------------------------------------
        // Log penceresi
        // ------------------------------------------------------------------

        enum LogType { Info, Tx, Rx, Ok, Error }

        private void Log(string text, LogType type)
        {
            Color color;
            string prefix;
            switch (type)
            {
                case LogType.Tx: color = Color.FromArgb(31, 78, 121); prefix = "TX  "; break;
                case LogType.Rx: color = Color.FromArgb(46, 110, 60); prefix = "RX  "; break;
                case LogType.Ok: color = Color.FromArgb(46, 110, 60); prefix = "OK  "; break;
                case LogType.Error: color = Color.FromArgb(160, 50, 50); prefix = "ERR "; break;
                default: color = Color.FromArgb(70, 70, 70); prefix = "    "; break;
            }

            txtReceiveMessage.SelectionStart = txtReceiveMessage.TextLength;
            txtReceiveMessage.SelectionLength = 0;
            txtReceiveMessage.SelectionColor = Color.FromArgb(140, 140, 140);
            txtReceiveMessage.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  ");
            txtReceiveMessage.SelectionColor = color;
            txtReceiveMessage.AppendText(prefix + text + Environment.NewLine);
            txtReceiveMessage.SelectionStart = txtReceiveMessage.TextLength;
            txtReceiveMessage.ScrollToCaret();
        }

        private static string ToHex(IEnumerable<byte> data)
        {
            return string.Join(" ", data.Select(b => b.ToString("X2")));
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtReceiveMessage.Clear();
            receivedData.Clear();
            lblStatus.Text = "Log cleared";
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int bytesToRead = serialPort1.BytesToRead;
                byte[] buffer = new byte[bytesToRead];
                serialPort1.Read(buffer, 0, bytesToRead);

                // BeginInvoke: Disconnect'e basinca formun donmasini engeller
                this.BeginInvoke(new Action(() =>
                {
                    receivedData.AddRange(buffer);

                    string hint = "";
                    if (buffer.Length > 0 && buffer[0] == 0x79) hint = "   (ACK)";
                    else if (buffer.Length > 0 && buffer[0] == 0x1F) hint = "   (NACK)";
                    else if (buffer.Length > 0 && buffer[0] == 0x99) hint = "   (UNKNOWN COMMAND)";

                    Log(ToHex(buffer) + hint, LogType.Rx);
                }));
            }
            catch (Exception)
            {
                // Port kapanirken gelen son baytlar: yok say
            }
        }

        // ------------------------------------------------------------------
        // Paketleme (kurstaki gibi)
        // ------------------------------------------------------------------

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
                Log(ToHex(packet) + " 0D 0A", LogType.Tx);
            }
            else
            {
                Log("Serial port is not open.", LogType.Error);
            }
        }

        private static bool TryParseAddress(string text, out uint address)
        {
            text = text.Trim();
            if (text.StartsWith("0x") || text.StartsWith("0X"))
            {
                text = text.Substring(2);
            }
            return uint.TryParse(text, System.Globalization.NumberStyles.HexNumber, null, out address);
        }

        // ------------------------------------------------------------------
        // GET_HELP / GET_VER / GET_ID
        // ------------------------------------------------------------------

        private void btnGetHelp_Click(object sender, EventArgs e)
        {
            byte cmd = (byte)BootloaderCommand.GetHelp;
            sendBootloaderCommand(cmd, new byte[0]);
        }

        private void btnGetVersion_Click(object sender, EventArgs e)
        {
            byte cmd = (byte)BootloaderCommand.GetVersion;
            sendBootloaderCommand(cmd, new byte[0]);
        }

        private void btnGetID_Click(object sender, EventArgs e)
        {
            byte cmd = (byte)BootloaderCommand.GetID;
            sendBootloaderCommand(cmd, new byte[0]);
        }

        // RESET: karti yazilimla resetler. Bootloader bastan baslar (uygulamaya gecmez).
        private void btnReset_Click(object sender, EventArgs e)
        {
            byte cmd = (byte)BootloaderCommand.Reset;
            sendBootloaderCommand(cmd, new byte[0]);
            Log("RESET  (board restarts, bootloader starts again)", LogType.Info);
        }

        // ------------------------------------------------------------------
        // READ_MEMORY + Save
        // ------------------------------------------------------------------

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
            uint address;
            byte length;

            if (!TryParseAddress(txtAddress.Text, out address))
            {
                MessageBox.Show("Please enter a valid hex address (e.g. 0x08008000).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!byte.TryParse(txtLength.Text.Trim(), out length) || length == 0)
            {
                MessageBox.Show("Length must be between 1 and 255.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            receivedData.Clear();
            Log("READ_MEMORY  0x" + address.ToString("X8") + ", " + length + " bytes", LogType.Info);
            sendReadMemoryData(address, length);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (receivedData == null || receivedData.Count < 2)
            {
                MessageBox.Show("No data received to save. Use READ first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        Log("Saved " + dataToSave.Length + " bytes to " + Path.GetFileName(saveFileDialog.FileName), LogType.Ok);
                        receivedData.Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error while saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ------------------------------------------------------------------
        // GO_TO_ADDRESS
        // ------------------------------------------------------------------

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
            uint address;
            if (!TryParseAddress(txtGoAddress.Text, out address))
            {
                MessageBox.Show("Please enter a valid hex address (e.g. 0x08008000).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Log("GO  0x" + address.ToString("X8") + "  (press RESET on the board to return to the bootloader)", LogType.Info);
            sendGoAddressData(address);
        }

        // EXIT BOOT: bootloader'dan cik, uygulamayi calistir (0x08008000'e GO)
        private void btnExitBoot_Click(object sender, EventArgs e)
        {
            Log("EXIT BOOT  -> GO 0x" + APP_START_ADDRESS.ToString("X8") + "  (press RESET on the board to return to the bootloader)", LogType.Info);
            sendGoAddressData(APP_START_ADDRESS);
        }

        // ------------------------------------------------------------------
        // WRITE_MEMORY
        // ------------------------------------------------------------------

        string binFilePath;
        byte[] binData;

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Binary files (*.bin)|*.bin";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtBrowseFile.Text = openFileDialog.FileName;
                    binFilePath = txtBrowseFile.Text;
                    binData = File.ReadAllBytes(binFilePath);
                    lblFileSize.Text = "Size: " + binData.Length + " B (0x" + binData.Length.ToString("X") + ")";
                    Log("File: " + Path.GetFileName(binFilePath) + ", " + binData.Length + " bytes", LogType.Info);

                    SelectSectorsForFile();
                }
            }
        }

        // Dosyanin kaplayacagi sektorleri Erase kisminda otomatik isaretle
        private void SelectSectorsForFile()
        {
            uint address;
            if (binData == null || !TryParseAddress(txtWriteMemoryAddress.Text, out address)) return;

            uint end = address + (uint)binData.Length - 1;
            chkSelectAll.Checked = false;
            List<int> selected = new List<int>();
            for (int s = 2; s < SectorStart.Length; s++)
            {
                uint sStart = SectorStart[s];
                uint sEnd = sStart + SectorSize[s] - 1;
                bool overlaps = address <= sEnd && end >= sStart;
                sectorCheckBoxes[s].Checked = overlaps;
                if (overlaps) selected.Add(s);
            }
            if (selected.Count > 0)
            {
                Log("Sectors needed for this file: " + string.Join(", ", selected) + " (selected in Erase)", LogType.Info);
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
        }

        // Kurstaki sendDataBlocks ile ayni; sadece "await Task.Delay" kullandigi icin form donmuyor
        private async Task sendDataBlocks(uint startAddress)
        {
            int offset = 0;
            prgBarWrite.Value = 0;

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

                if (!sendBytesToSTM32(packet)) return;

                offset += currentBlockSize;
                startAddress += (uint)currentBlockSize;
                prgBarWrite.Value = (int)(100L * offset / binData.Length);
                lblStatus.Text = "Writing... " + offset + " / " + binData.Length + " bytes";

                // 256 baytin gitmesi ~22 ms, kartin flash'a yazmasi da birkac ms suruyor.
                await Task.Delay(50);
            }
        }

        private bool sendBytesToSTM32(byte[] data)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Write(data, 0, data.Length);
                return true;
            }

            Log("Serial port closed during transfer.", LogType.Error);
            return false;
        }

        private async void btnWriteMemory_Click(object sender, EventArgs e)
        {
            if (!serialPort1.IsOpen)
            {
                MessageBox.Show("Serial Port is not Open! Please Connect first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (binData == null || txtBrowseFile.Text == "")
            {
                MessageBox.Show("Please select a .bin file first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            uint address;
            if (!TryParseAddress(txtWriteMemoryAddress.Text, out address))
            {
                MessageBox.Show("Please enter a valid hex address (e.g. 0x08008000).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (address < APP_START_ADDRESS)
            {
                MessageBox.Show("Address 0x" + address.ToString("X8") + " is inside the bootloader area (0x08000000 - 0x08007FFF).\nWriting there would destroy the bootloader.",
                    "Protected area", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetBusy(true, "Writing...");
            try
            {
                Log("WRITE_MEMORY  0x" + address.ToString("X8") + ", " + binData.Length + " bytes  (flash must be erased first)", LogType.Info);
                sendWriteMemoryData(address);
                await sendDataBlocks(address);
                lblStatus.Text = "Write finished: " + binData.Length + " bytes";
                Log("All blocks sent. Expect a single 79 (ACK) from the board.", LogType.Info);
            }
            catch (Exception ex)
            {
                Log("Write failed: " + ex.Message, LogType.Error);
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, lblStatus.Text);
            }
        }

        // ------------------------------------------------------------------
        // ERASE
        // ------------------------------------------------------------------

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            for (int s = 2; s < sectorCheckBoxes.Length; s++)
            {
                sectorCheckBoxes[s].Checked = chkSelectAll.Checked;
                sectorCheckBoxes[s].Enabled = !chkSelectAll.Checked;
            }
        }

        // ERASE paketi verisi:
        //   tum uygulama : [FF] [FF ^ 00]
        //   secili       : [N] [sektor...] [checksum]   (N = sektor sayisi - 1)
        private bool sendEraseData(out string description)
        {
            List<byte> data = new List<byte>();
            List<byte> selectedSectors = new List<byte>();

            for (int s = 2; s < sectorCheckBoxes.Length; s++)
            {
                if (sectorCheckBoxes[s].Checked) selectedSectors.Add((byte)s);
            }

            if (chkSelectAll.Checked)
            {
                data.Add(0xFF);
                data.Add((byte)(0xFF ^ 0x00));
                description = "all application sectors (2-11)";
            }
            else
            {
                if (selectedSectors.Count == 0)
                {
                    description = "";
                    MessageBox.Show("Please select sector or sectors.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                byte N = (byte)(selectedSectors.Count - 1);
                byte checkSum = N;
                data.Add(N);
                foreach (byte sector in selectedSectors)
                {
                    data.Add(sector);
                    checkSum ^= sector;
                }
                data.Add(checkSum);
                description = "sector " + string.Join(", ", selectedSectors);
            }

            byte cmd = (byte)BootloaderCommand.Erase;
            sendBootloaderCommand(cmd, data.ToArray());
            return true;
        }

        private void btnErase_Click(object sender, EventArgs e)
        {
            if (!chkSelectAll.Checked && !sectorCheckBoxes.Skip(2).Any(c => c.Checked))
            {
                MessageBox.Show("Please select sector or sectors.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("The selected flash sectors will be erased.\nThe application stored there will be lost.\n\nContinue?",
                "Erase Flash", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            string description;
            if (sendEraseData(out description))
            {
                Log("ERASE  " + description + "  (large sectors can take a few seconds)", LogType.Info);
                lblStatus.Text = "Erasing " + description + "...";
            }
        }

        // ------------------------------------------------------------------
        // WRITE PROTECT / READOUT PROTECT
        // ------------------------------------------------------------------

        // Paket verisi: [N] [sektor...]  (N = sektor sayisi - 1)
        // Hic sektor secilmezse N = 0xFF -> tum sektorlerin korumasi kaldirilir (kurstaki gibi)
        private void sendWriteProUnProData()
        {
            List<byte> sectorsToProtect = new List<byte>();
            for (int s = 0; s < wrpCheckBoxes.Length; s++)
            {
                if (wrpCheckBoxes[s].Checked) sectorsToProtect.Add((byte)s);
            }

            byte N = (byte)(sectorsToProtect.Count - 1);   // 0 sektor -> 0xFF
            List<byte> payload = new List<byte> { N };
            payload.AddRange(sectorsToProtect);

            byte cmd = (byte)BootloaderCommand.WriteProtect;
            sendBootloaderCommand(cmd, payload.ToArray());

            if (sectorsToProtect.Count > 0)
                Log("WRITE PROTECT  sector " + string.Join(", ", sectorsToProtect) + " protected, the others unprotected", LogType.Info);
            else
                Log("WRITE PROTECT  all sectors unprotected", LogType.Info);
        }

        private void btnWriteProtect_Click(object sender, EventArgs e)
        {
            sendWriteProUnProData();
        }

        // Paket verisi: [seviye]  AA = Level 0, BB = Level 1  (Level 2 kalici oldugu icin yok)
        private void sendReadOutProtectionData()
        {
            byte rdpLevel;
            switch (comBoxReadProtect.SelectedIndex)
            {
                case 0: rdpLevel = 0xAA; break;
                case 1: rdpLevel = 0xBB; break;
                default:
                    MessageBox.Show("Invalid Selection", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }

            byte[] payload = new byte[] { rdpLevel };
            byte cmd = (byte)BootloaderCommand.ReadoutProtect;
            sendBootloaderCommand(cmd, payload);
            Log("READOUT PROTECT  " + comBoxReadProtect.SelectedItem, LogType.Info);
        }

        private void btnReadProtect_Click(object sender, EventArgs e)
        {
            string warning;
            if (comBoxReadProtect.SelectedIndex == 1)
            {
                warning = "Level 1: the flash can no longer be read with ST-LINK / CubeProgrammer.\n" +
                          "Stop any debug session and power-cycle the board (unplug USB) after this.\n\n" +
                          "Going back to Level 0 later ERASES THE WHOLE FLASH, including this bootloader.\n\nContinue?";
            }
            else
            {
                warning = "Level 0: read protection is removed.\n\n" +
                          "If the chip is currently at Level 1, THE WHOLE FLASH IS ERASED,\n" +
                          "including this bootloader. You will need ST-LINK to flash it again.\n\nContinue?";
            }

            if (MessageBox.Show(warning, "Readout Protection", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }
            sendReadOutProtectionData();
        }
    }
}
