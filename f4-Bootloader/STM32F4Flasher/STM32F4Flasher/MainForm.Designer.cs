namespace STM32F4Flasher
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderStatus = new System.Windows.Forms.Label();
            this.grpBoxConnection = new System.Windows.Forms.GroupBox();
            this.lblComPort = new System.Windows.Forms.Label();
            this.comBoxComPort = new System.Windows.Forms.ComboBox();
            this.btnRefreshPorts = new System.Windows.Forms.Button();
            this.lblBaudrate = new System.Windows.Forms.Label();
            this.comBoxBaudrate = new System.Windows.Forms.ComboBox();
            this.lblStopBits = new System.Windows.Forms.Label();
            this.comBoxStopBits = new System.Windows.Forms.ComboBox();
            this.lblParity = new System.Windows.Forms.Label();
            this.comBoxParity = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisConnect = new System.Windows.Forms.Button();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.grpBoxDevice = new System.Windows.Forms.GroupBox();
            this.btnGetHelp = new System.Windows.Forms.Button();
            this.btnGetVersion = new System.Windows.Forms.Button();
            this.btnGetID = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpBoxGo = new System.Windows.Forms.GroupBox();
            this.lblGoAddress = new System.Windows.Forms.Label();
            this.txtGoAddress = new System.Windows.Forms.TextBox();
            this.btnGoAddress = new System.Windows.Forms.Button();
            this.btnExitBoot = new System.Windows.Forms.Button();
            this.grpBoxProtect = new System.Windows.Forms.GroupBox();
            this.chkWRP0 = new System.Windows.Forms.CheckBox();
            this.chkWRP1 = new System.Windows.Forms.CheckBox();
            this.chkWRP2 = new System.Windows.Forms.CheckBox();
            this.chkWRP3 = new System.Windows.Forms.CheckBox();
            this.chkWRP4 = new System.Windows.Forms.CheckBox();
            this.chkWRP5 = new System.Windows.Forms.CheckBox();
            this.chkWRP6 = new System.Windows.Forms.CheckBox();
            this.chkWRP7 = new System.Windows.Forms.CheckBox();
            this.chkWRP8 = new System.Windows.Forms.CheckBox();
            this.chkWRP9 = new System.Windows.Forms.CheckBox();
            this.chkWRP10 = new System.Windows.Forms.CheckBox();
            this.chkWRP11 = new System.Windows.Forms.CheckBox();
            this.btnWriteProtect = new System.Windows.Forms.Button();
            this.comBoxReadProtect = new System.Windows.Forms.ComboBox();
            this.btnReadProtect = new System.Windows.Forms.Button();
            this.grpBoxRead = new System.Windows.Forms.GroupBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.btnReadMemory = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpBoxWrite = new System.Windows.Forms.GroupBox();
            this.lblFile = new System.Windows.Forms.Label();
            this.txtBrowseFile = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblWriteAddress = new System.Windows.Forms.Label();
            this.txtWriteMemoryAddress = new System.Windows.Forms.TextBox();
            this.lblFileSize = new System.Windows.Forms.Label();
            this.btnWriteMemory = new System.Windows.Forms.Button();
            this.prgBarWrite = new System.Windows.Forms.ProgressBar();
            this.grpBoxErase = new System.Windows.Forms.GroupBox();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.chkSector2 = new System.Windows.Forms.CheckBox();
            this.chkSector3 = new System.Windows.Forms.CheckBox();
            this.chkSector4 = new System.Windows.Forms.CheckBox();
            this.chkSector5 = new System.Windows.Forms.CheckBox();
            this.chkSector6 = new System.Windows.Forms.CheckBox();
            this.chkSector7 = new System.Windows.Forms.CheckBox();
            this.chkSector8 = new System.Windows.Forms.CheckBox();
            this.chkSector9 = new System.Windows.Forms.CheckBox();
            this.chkSector10 = new System.Windows.Forms.CheckBox();
            this.chkSector11 = new System.Windows.Forms.CheckBox();
            this.lblEraseNote = new System.Windows.Forms.Label();
            this.btnErase = new System.Windows.Forms.Button();
            this.grpBoxLog = new System.Windows.Forms.GroupBox();
            this.txtReceiveMessage = new System.Windows.Forms.RichTextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpBoxConnection.SuspendLayout();
            this.grpBoxDevice.SuspendLayout();
            this.grpBoxGo.SuspendLayout();
            this.grpBoxProtect.SuspendLayout();
            this.grpBoxRead.SuspendLayout();
            this.grpBoxWrite.SuspendLayout();
            this.grpBoxErase.SuspendLayout();
            this.grpBoxLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblHeaderStatus);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(64)))));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1120, 64);
            this.pnlHeader.TabIndex = 0;
            // 
            // picLogo
            // 
            this.picLogo.Location = new System.Drawing.Point(14, 10);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(44, 44);
            this.picLogo.TabIndex = 1;
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picLogo.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(64, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(80, 20);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "STM32F4 Flasher";
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(239)))), ((int)(((byte)(241)))));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(67, 39);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(80, 20);
            this.lblSubtitle.TabIndex = 3;
            this.lblSubtitle.Text = "UART Bootloader Tool  |  STM32F407 Discovery  |  Bootloader 0x08000000 (S0-1)  |  App 0x08008000 (S2-11)";
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(170)))), ((int)(((byte)(180)))));
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // lblHeaderStatus
            // 
            this.lblHeaderStatus.Location = new System.Drawing.Point(860, 22);
            this.lblHeaderStatus.Name = "lblHeaderStatus";
            this.lblHeaderStatus.Size = new System.Drawing.Size(244, 22);
            this.lblHeaderStatus.TabIndex = 4;
            this.lblHeaderStatus.Text = "\u25CF  DISCONNECTED";
            this.lblHeaderStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(120)))), ((int)(((byte)(110)))));
            this.lblHeaderStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHeaderStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpBoxConnection
            // 
            this.grpBoxConnection.Controls.Add(this.lblComPort);
            this.grpBoxConnection.Controls.Add(this.comBoxComPort);
            this.grpBoxConnection.Controls.Add(this.btnRefreshPorts);
            this.grpBoxConnection.Controls.Add(this.lblBaudrate);
            this.grpBoxConnection.Controls.Add(this.comBoxBaudrate);
            this.grpBoxConnection.Controls.Add(this.lblStopBits);
            this.grpBoxConnection.Controls.Add(this.comBoxStopBits);
            this.grpBoxConnection.Controls.Add(this.lblParity);
            this.grpBoxConnection.Controls.Add(this.comBoxParity);
            this.grpBoxConnection.Controls.Add(this.btnConnect);
            this.grpBoxConnection.Controls.Add(this.btnDisConnect);
            this.grpBoxConnection.Controls.Add(this.lblConnectionStatus);
            this.grpBoxConnection.Location = new System.Drawing.Point(12, 76);
            this.grpBoxConnection.Name = "grpBoxConnection";
            this.grpBoxConnection.Size = new System.Drawing.Size(340, 236);
            this.grpBoxConnection.TabIndex = 5;
            this.grpBoxConnection.Text = "Connection";
            this.grpBoxConnection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.grpBoxConnection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBoxConnection.TabStop = false;
            // 
            // lblComPort
            // 
            this.lblComPort.AutoSize = true;
            this.lblComPort.Location = new System.Drawing.Point(16, 33);
            this.lblComPort.Name = "lblComPort";
            this.lblComPort.Size = new System.Drawing.Size(80, 20);
            this.lblComPort.TabIndex = 6;
            this.lblComPort.Text = "COM Port";
            this.lblComPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblComPort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // comBoxComPort
            // 
            this.comBoxComPort.Location = new System.Drawing.Point(110, 29);
            this.comBoxComPort.Name = "comBoxComPort";
            this.comBoxComPort.Size = new System.Drawing.Size(136, 25);
            this.comBoxComPort.TabIndex = 7;
            this.comBoxComPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comBoxComPort.FormattingEnabled = true;
            this.comBoxComPort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // btnRefreshPorts
            // 
            this.btnRefreshPorts.Location = new System.Drawing.Point(252, 28);
            this.btnRefreshPorts.Name = "btnRefreshPorts";
            this.btnRefreshPorts.Size = new System.Drawing.Size(72, 27);
            this.btnRefreshPorts.TabIndex = 8;
            this.btnRefreshPorts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnRefreshPorts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnRefreshPorts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshPorts.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnRefreshPorts.FlatAppearance.BorderSize = 1;
            this.btnRefreshPorts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRefreshPorts.Text = "Refresh";
            this.btnRefreshPorts.UseVisualStyleBackColor = false;
            this.btnRefreshPorts.Click += new System.EventHandler(this.btnRefreshPorts_Click);
            // 
            // lblBaudrate
            // 
            this.lblBaudrate.AutoSize = true;
            this.lblBaudrate.Location = new System.Drawing.Point(16, 67);
            this.lblBaudrate.Name = "lblBaudrate";
            this.lblBaudrate.Size = new System.Drawing.Size(80, 20);
            this.lblBaudrate.TabIndex = 9;
            this.lblBaudrate.Text = "Baudrate";
            this.lblBaudrate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblBaudrate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // comBoxBaudrate
            // 
            this.comBoxBaudrate.Location = new System.Drawing.Point(110, 63);
            this.comBoxBaudrate.Name = "comBoxBaudrate";
            this.comBoxBaudrate.Size = new System.Drawing.Size(214, 25);
            this.comBoxBaudrate.TabIndex = 10;
            this.comBoxBaudrate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comBoxBaudrate.FormattingEnabled = true;
            this.comBoxBaudrate.Items.AddRange(new object[] {
            "115200",
            "57600",
            "38400",
            "19200",
            "9600"});
            this.comBoxBaudrate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // lblStopBits
            // 
            this.lblStopBits.AutoSize = true;
            this.lblStopBits.Location = new System.Drawing.Point(16, 101);
            this.lblStopBits.Name = "lblStopBits";
            this.lblStopBits.Size = new System.Drawing.Size(80, 20);
            this.lblStopBits.TabIndex = 11;
            this.lblStopBits.Text = "Stop Bits";
            this.lblStopBits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblStopBits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // comBoxStopBits
            // 
            this.comBoxStopBits.Location = new System.Drawing.Point(110, 97);
            this.comBoxStopBits.Name = "comBoxStopBits";
            this.comBoxStopBits.Size = new System.Drawing.Size(214, 25);
            this.comBoxStopBits.TabIndex = 12;
            this.comBoxStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comBoxStopBits.FormattingEnabled = true;
            this.comBoxStopBits.Items.AddRange(new object[] {
            "One",
            "Two"});
            this.comBoxStopBits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // lblParity
            // 
            this.lblParity.AutoSize = true;
            this.lblParity.Location = new System.Drawing.Point(16, 135);
            this.lblParity.Name = "lblParity";
            this.lblParity.Size = new System.Drawing.Size(80, 20);
            this.lblParity.TabIndex = 13;
            this.lblParity.Text = "Parity";
            this.lblParity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblParity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // comBoxParity
            // 
            this.comBoxParity.Location = new System.Drawing.Point(110, 131);
            this.comBoxParity.Name = "comBoxParity";
            this.comBoxParity.Size = new System.Drawing.Size(214, 25);
            this.comBoxParity.TabIndex = 14;
            this.comBoxParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comBoxParity.FormattingEnabled = true;
            this.comBoxParity.Items.AddRange(new object[] {
            "None",
            "Even",
            "Odd"});
            this.comBoxParity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(16, 168);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(150, 34);
            this.btnConnect.TabIndex = 15;
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(139)))));
            this.btnConnect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(79)))), ((int)(((byte)(110)))));
            this.btnConnect.FlatAppearance.BorderSize = 1;
            this.btnConnect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnConnect.Text = "CONNECT";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnDisConnect
            // 
            this.btnDisConnect.Location = new System.Drawing.Point(174, 168);
            this.btnDisConnect.Name = "btnDisConnect";
            this.btnDisConnect.Size = new System.Drawing.Size(150, 34);
            this.btnDisConnect.TabIndex = 16;
            this.btnDisConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnDisConnect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnDisConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisConnect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnDisConnect.FlatAppearance.BorderSize = 1;
            this.btnDisConnect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDisConnect.Text = "DISCONNECT";
            this.btnDisConnect.UseVisualStyleBackColor = false;
            this.btnDisConnect.Click += new System.EventHandler(this.btnDisConnect_Click);
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.Location = new System.Drawing.Point(16, 208);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(308, 20);
            this.lblConnectionStatus.TabIndex = 17;
            this.lblConnectionStatus.Text = "Not connected";
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblConnectionStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // grpBoxDevice
            // 
            this.grpBoxDevice.Controls.Add(this.btnGetHelp);
            this.grpBoxDevice.Controls.Add(this.btnGetVersion);
            this.grpBoxDevice.Controls.Add(this.btnGetID);
            this.grpBoxDevice.Controls.Add(this.btnReset);
            this.grpBoxDevice.Location = new System.Drawing.Point(12, 322);
            this.grpBoxDevice.Name = "grpBoxDevice";
            this.grpBoxDevice.Size = new System.Drawing.Size(340, 84);
            this.grpBoxDevice.TabIndex = 18;
            this.grpBoxDevice.Text = "Device Info";
            this.grpBoxDevice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.grpBoxDevice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBoxDevice.TabStop = false;
            // 
            // btnGetHelp
            // 
            this.btnGetHelp.Location = new System.Drawing.Point(16, 32);
            this.btnGetHelp.Name = "btnGetHelp";
            this.btnGetHelp.Size = new System.Drawing.Size(74, 34);
            this.btnGetHelp.TabIndex = 19;
            this.btnGetHelp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnGetHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnGetHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetHelp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnGetHelp.FlatAppearance.BorderSize = 1;
            this.btnGetHelp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGetHelp.Text = "GET_HELP";
            this.btnGetHelp.UseVisualStyleBackColor = false;
            this.btnGetHelp.Click += new System.EventHandler(this.btnGetHelp_Click);
            // 
            // btnGetVersion
            // 
            this.btnGetVersion.Location = new System.Drawing.Point(94, 32);
            this.btnGetVersion.Name = "btnGetVersion";
            this.btnGetVersion.Size = new System.Drawing.Size(74, 34);
            this.btnGetVersion.TabIndex = 20;
            this.btnGetVersion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnGetVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnGetVersion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetVersion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnGetVersion.FlatAppearance.BorderSize = 1;
            this.btnGetVersion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGetVersion.Text = "GET_VER";
            this.btnGetVersion.UseVisualStyleBackColor = false;
            this.btnGetVersion.Click += new System.EventHandler(this.btnGetVersion_Click);
            // 
            // btnGetID
            // 
            this.btnGetID.Location = new System.Drawing.Point(172, 32);
            this.btnGetID.Name = "btnGetID";
            this.btnGetID.Size = new System.Drawing.Size(74, 34);
            this.btnGetID.TabIndex = 21;
            this.btnGetID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnGetID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnGetID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetID.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnGetID.FlatAppearance.BorderSize = 1;
            this.btnGetID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGetID.Text = "GET_ID";
            this.btnGetID.UseVisualStyleBackColor = false;
            this.btnGetID.Click += new System.EventHandler(this.btnGetID_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(250, 32);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(74, 34);
            this.btnReset.TabIndex = 22;
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnReset.FlatAppearance.BorderSize = 1;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnReset.Text = "RESET";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpBoxGo
            // 
            this.grpBoxGo.Controls.Add(this.lblGoAddress);
            this.grpBoxGo.Controls.Add(this.txtGoAddress);
            this.grpBoxGo.Controls.Add(this.btnGoAddress);
            this.grpBoxGo.Controls.Add(this.btnExitBoot);
            this.grpBoxGo.Location = new System.Drawing.Point(12, 416);
            this.grpBoxGo.Name = "grpBoxGo";
            this.grpBoxGo.Size = new System.Drawing.Size(340, 122);
            this.grpBoxGo.TabIndex = 23;
            this.grpBoxGo.Text = "Run Application";
            this.grpBoxGo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.grpBoxGo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBoxGo.TabStop = false;
            // 
            // lblGoAddress
            // 
            this.lblGoAddress.AutoSize = true;
            this.lblGoAddress.Location = new System.Drawing.Point(16, 40);
            this.lblGoAddress.Name = "lblGoAddress";
            this.lblGoAddress.Size = new System.Drawing.Size(80, 20);
            this.lblGoAddress.TabIndex = 24;
            this.lblGoAddress.Text = "Address";
            this.lblGoAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblGoAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // txtGoAddress
            // 
            this.txtGoAddress.Location = new System.Drawing.Point(82, 36);
            this.txtGoAddress.Name = "txtGoAddress";
            this.txtGoAddress.Size = new System.Drawing.Size(130, 25);
            this.txtGoAddress.TabIndex = 25;
            this.txtGoAddress.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtGoAddress.Text = "0x08008000";
            // 
            // btnGoAddress
            // 
            this.btnGoAddress.Location = new System.Drawing.Point(222, 33);
            this.btnGoAddress.Name = "btnGoAddress";
            this.btnGoAddress.Size = new System.Drawing.Size(102, 32);
            this.btnGoAddress.TabIndex = 26;
            this.btnGoAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(139)))));
            this.btnGoAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnGoAddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoAddress.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(79)))), ((int)(((byte)(110)))));
            this.btnGoAddress.FlatAppearance.BorderSize = 1;
            this.btnGoAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGoAddress.Text = "GO";
            this.btnGoAddress.UseVisualStyleBackColor = false;
            this.btnGoAddress.Click += new System.EventHandler(this.btnGoAddress_Click);
            // 
            // btnExitBoot
            // 
            this.btnExitBoot.Location = new System.Drawing.Point(16, 76);
            this.btnExitBoot.Name = "btnExitBoot";
            this.btnExitBoot.Size = new System.Drawing.Size(308, 32);
            this.btnExitBoot.TabIndex = 27;
            this.btnExitBoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(139)))));
            this.btnExitBoot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnExitBoot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExitBoot.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(79)))), ((int)(((byte)(110)))));
            this.btnExitBoot.FlatAppearance.BorderSize = 1;
            this.btnExitBoot.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnExitBoot.Text = "EXIT BOOT  (run application at 0x08008000)";
            this.btnExitBoot.UseVisualStyleBackColor = false;
            this.btnExitBoot.Click += new System.EventHandler(this.btnExitBoot_Click);
            // 
            // grpBoxProtect
            // 
            this.grpBoxProtect.Controls.Add(this.chkWRP0);
            this.grpBoxProtect.Controls.Add(this.chkWRP1);
            this.grpBoxProtect.Controls.Add(this.chkWRP2);
            this.grpBoxProtect.Controls.Add(this.chkWRP3);
            this.grpBoxProtect.Controls.Add(this.chkWRP4);
            this.grpBoxProtect.Controls.Add(this.chkWRP5);
            this.grpBoxProtect.Controls.Add(this.chkWRP6);
            this.grpBoxProtect.Controls.Add(this.chkWRP7);
            this.grpBoxProtect.Controls.Add(this.chkWRP8);
            this.grpBoxProtect.Controls.Add(this.chkWRP9);
            this.grpBoxProtect.Controls.Add(this.chkWRP10);
            this.grpBoxProtect.Controls.Add(this.chkWRP11);
            this.grpBoxProtect.Controls.Add(this.btnWriteProtect);
            this.grpBoxProtect.Controls.Add(this.comBoxReadProtect);
            this.grpBoxProtect.Controls.Add(this.btnReadProtect);
            this.grpBoxProtect.Location = new System.Drawing.Point(12, 548);
            this.grpBoxProtect.Name = "grpBoxProtect";
            this.grpBoxProtect.Size = new System.Drawing.Size(340, 157);
            this.grpBoxProtect.TabIndex = 28;
            this.grpBoxProtect.Text = "Protection";
            this.grpBoxProtect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.grpBoxProtect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBoxProtect.TabStop = false;
            // 
            // chkWRP0
            // 
            this.chkWRP0.Location = new System.Drawing.Point(16, 26);
            this.chkWRP0.Name = "chkWRP0";
            this.chkWRP0.Size = new System.Drawing.Size(50, 22);
            this.chkWRP0.TabIndex = 29;
            this.chkWRP0.Text = "S0";
            this.chkWRP0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP0.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP0.UseVisualStyleBackColor = true;
            this.chkWRP0.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP1
            // 
            this.chkWRP1.Location = new System.Drawing.Point(68, 26);
            this.chkWRP1.Name = "chkWRP1";
            this.chkWRP1.Size = new System.Drawing.Size(50, 22);
            this.chkWRP1.TabIndex = 30;
            this.chkWRP1.Text = "S1";
            this.chkWRP1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP1.UseVisualStyleBackColor = true;
            this.chkWRP1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP2
            // 
            this.chkWRP2.Location = new System.Drawing.Point(120, 26);
            this.chkWRP2.Name = "chkWRP2";
            this.chkWRP2.Size = new System.Drawing.Size(50, 22);
            this.chkWRP2.TabIndex = 31;
            this.chkWRP2.Text = "S2";
            this.chkWRP2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP2.UseVisualStyleBackColor = true;
            this.chkWRP2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP3
            // 
            this.chkWRP3.Location = new System.Drawing.Point(172, 26);
            this.chkWRP3.Name = "chkWRP3";
            this.chkWRP3.Size = new System.Drawing.Size(50, 22);
            this.chkWRP3.TabIndex = 32;
            this.chkWRP3.Text = "S3";
            this.chkWRP3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP3.UseVisualStyleBackColor = true;
            this.chkWRP3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP4
            // 
            this.chkWRP4.Location = new System.Drawing.Point(224, 26);
            this.chkWRP4.Name = "chkWRP4";
            this.chkWRP4.Size = new System.Drawing.Size(50, 22);
            this.chkWRP4.TabIndex = 33;
            this.chkWRP4.Text = "S4";
            this.chkWRP4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP4.UseVisualStyleBackColor = true;
            this.chkWRP4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP5
            // 
            this.chkWRP5.Location = new System.Drawing.Point(276, 26);
            this.chkWRP5.Name = "chkWRP5";
            this.chkWRP5.Size = new System.Drawing.Size(50, 22);
            this.chkWRP5.TabIndex = 34;
            this.chkWRP5.Text = "S5";
            this.chkWRP5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP5.UseVisualStyleBackColor = true;
            this.chkWRP5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP6
            // 
            this.chkWRP6.Location = new System.Drawing.Point(16, 50);
            this.chkWRP6.Name = "chkWRP6";
            this.chkWRP6.Size = new System.Drawing.Size(50, 22);
            this.chkWRP6.TabIndex = 35;
            this.chkWRP6.Text = "S6";
            this.chkWRP6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP6.UseVisualStyleBackColor = true;
            this.chkWRP6.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP7
            // 
            this.chkWRP7.Location = new System.Drawing.Point(68, 50);
            this.chkWRP7.Name = "chkWRP7";
            this.chkWRP7.Size = new System.Drawing.Size(50, 22);
            this.chkWRP7.TabIndex = 36;
            this.chkWRP7.Text = "S7";
            this.chkWRP7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP7.UseVisualStyleBackColor = true;
            this.chkWRP7.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP8
            // 
            this.chkWRP8.Location = new System.Drawing.Point(120, 50);
            this.chkWRP8.Name = "chkWRP8";
            this.chkWRP8.Size = new System.Drawing.Size(50, 22);
            this.chkWRP8.TabIndex = 37;
            this.chkWRP8.Text = "S8";
            this.chkWRP8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP8.UseVisualStyleBackColor = true;
            this.chkWRP8.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP9
            // 
            this.chkWRP9.Location = new System.Drawing.Point(172, 50);
            this.chkWRP9.Name = "chkWRP9";
            this.chkWRP9.Size = new System.Drawing.Size(50, 22);
            this.chkWRP9.TabIndex = 38;
            this.chkWRP9.Text = "S9";
            this.chkWRP9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP9.UseVisualStyleBackColor = true;
            this.chkWRP9.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP10
            // 
            this.chkWRP10.Location = new System.Drawing.Point(224, 50);
            this.chkWRP10.Name = "chkWRP10";
            this.chkWRP10.Size = new System.Drawing.Size(50, 22);
            this.chkWRP10.TabIndex = 39;
            this.chkWRP10.Text = "S10";
            this.chkWRP10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP10.UseVisualStyleBackColor = true;
            this.chkWRP10.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // chkWRP11
            // 
            this.chkWRP11.Location = new System.Drawing.Point(276, 50);
            this.chkWRP11.Name = "chkWRP11";
            this.chkWRP11.Size = new System.Drawing.Size(50, 22);
            this.chkWRP11.TabIndex = 40;
            this.chkWRP11.Text = "S11";
            this.chkWRP11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkWRP11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkWRP11.UseVisualStyleBackColor = true;
            this.chkWRP11.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // btnWriteProtect
            // 
            this.btnWriteProtect.Location = new System.Drawing.Point(16, 78);
            this.btnWriteProtect.Name = "btnWriteProtect";
            this.btnWriteProtect.Size = new System.Drawing.Size(308, 30);
            this.btnWriteProtect.TabIndex = 41;
            this.btnWriteProtect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnWriteProtect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnWriteProtect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWriteProtect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnWriteProtect.FlatAppearance.BorderSize = 1;
            this.btnWriteProtect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnWriteProtect.Text = "APPLY WRITE PROTECTION";
            this.btnWriteProtect.UseVisualStyleBackColor = false;
            this.btnWriteProtect.Click += new System.EventHandler(this.btnWriteProtect_Click);
            // 
            // comBoxReadProtect
            // 
            this.comBoxReadProtect.Location = new System.Drawing.Point(16, 119);
            this.comBoxReadProtect.Name = "comBoxReadProtect";
            this.comBoxReadProtect.Size = new System.Drawing.Size(198, 25);
            this.comBoxReadProtect.TabIndex = 42;
            this.comBoxReadProtect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comBoxReadProtect.FormattingEnabled = true;
            this.comBoxReadProtect.Items.AddRange(new object[] {
            "Level 0 (no protection)",
            "Level 1 (read protection)"});
            this.comBoxReadProtect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // btnReadProtect
            // 
            this.btnReadProtect.Location = new System.Drawing.Point(222, 117);
            this.btnReadProtect.Name = "btnReadProtect";
            this.btnReadProtect.Size = new System.Drawing.Size(102, 27);
            this.btnReadProtect.TabIndex = 43;
            this.btnReadProtect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnReadProtect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnReadProtect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadProtect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnReadProtect.FlatAppearance.BorderSize = 1;
            this.btnReadProtect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnReadProtect.Text = "SET RDP";
            this.btnReadProtect.UseVisualStyleBackColor = false;
            this.btnReadProtect.Click += new System.EventHandler(this.btnReadProtect_Click);
            // 
            // grpBoxRead
            // 
            this.grpBoxRead.Controls.Add(this.lblAddress);
            this.grpBoxRead.Controls.Add(this.txtAddress);
            this.grpBoxRead.Controls.Add(this.lblLength);
            this.grpBoxRead.Controls.Add(this.txtLength);
            this.grpBoxRead.Controls.Add(this.btnReadMemory);
            this.grpBoxRead.Controls.Add(this.btnSave);
            this.grpBoxRead.Location = new System.Drawing.Point(364, 76);
            this.grpBoxRead.Name = "grpBoxRead";
            this.grpBoxRead.Size = new System.Drawing.Size(370, 116);
            this.grpBoxRead.TabIndex = 44;
            this.grpBoxRead.Text = "Read Memory";
            this.grpBoxRead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.grpBoxRead.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBoxRead.TabStop = false;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(16, 34);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(80, 20);
            this.lblAddress.TabIndex = 45;
            this.lblAddress.Text = "Address";
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(80, 30);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(124, 25);
            this.txtAddress.TabIndex = 46;
            this.txtAddress.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAddress.Text = "0x08008000";
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Location = new System.Drawing.Point(214, 34);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(80, 20);
            this.lblLength.TabIndex = 47;
            this.lblLength.Text = "Length";
            this.lblLength.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblLength.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // txtLength
            // 
            this.txtLength.Location = new System.Drawing.Point(268, 30);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(86, 25);
            this.txtLength.TabIndex = 48;
            this.txtLength.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtLength.Text = "16";
            // 
            // btnReadMemory
            // 
            this.btnReadMemory.Location = new System.Drawing.Point(16, 68);
            this.btnReadMemory.Name = "btnReadMemory";
            this.btnReadMemory.Size = new System.Drawing.Size(165, 34);
            this.btnReadMemory.TabIndex = 49;
            this.btnReadMemory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(139)))));
            this.btnReadMemory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnReadMemory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadMemory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(79)))), ((int)(((byte)(110)))));
            this.btnReadMemory.FlatAppearance.BorderSize = 1;
            this.btnReadMemory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnReadMemory.Text = "READ";
            this.btnReadMemory.UseVisualStyleBackColor = false;
            this.btnReadMemory.Click += new System.EventHandler(this.btnReadMemory_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(189, 68);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(165, 34);
            this.btnSave.TabIndex = 50;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnSave.FlatAppearance.BorderSize = 1;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSave.Text = "SAVE AS .BIN";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpBoxWrite
            // 
            this.grpBoxWrite.Controls.Add(this.lblFile);
            this.grpBoxWrite.Controls.Add(this.txtBrowseFile);
            this.grpBoxWrite.Controls.Add(this.btnBrowse);
            this.grpBoxWrite.Controls.Add(this.lblWriteAddress);
            this.grpBoxWrite.Controls.Add(this.txtWriteMemoryAddress);
            this.grpBoxWrite.Controls.Add(this.lblFileSize);
            this.grpBoxWrite.Controls.Add(this.btnWriteMemory);
            this.grpBoxWrite.Controls.Add(this.prgBarWrite);
            this.grpBoxWrite.Location = new System.Drawing.Point(364, 202);
            this.grpBoxWrite.Name = "grpBoxWrite";
            this.grpBoxWrite.Size = new System.Drawing.Size(370, 172);
            this.grpBoxWrite.TabIndex = 51;
            this.grpBoxWrite.Text = "Write Memory";
            this.grpBoxWrite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.grpBoxWrite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBoxWrite.TabStop = false;
            // 
            // lblFile
            // 
            this.lblFile.AutoSize = true;
            this.lblFile.Location = new System.Drawing.Point(16, 34);
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(80, 20);
            this.lblFile.TabIndex = 52;
            this.lblFile.Text = "File";
            this.lblFile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // txtBrowseFile
            // 
            this.txtBrowseFile.Location = new System.Drawing.Point(80, 30);
            this.txtBrowseFile.Name = "txtBrowseFile";
            this.txtBrowseFile.Size = new System.Drawing.Size(196, 25);
            this.txtBrowseFile.TabIndex = 53;
            this.txtBrowseFile.ReadOnly = true;
            this.txtBrowseFile.BackColor = System.Drawing.Color.White;
            this.txtBrowseFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(282, 29);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(72, 27);
            this.btnBrowse.TabIndex = 54;
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnBrowse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnBrowse.FlatAppearance.BorderSize = 1;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // lblWriteAddress
            // 
            this.lblWriteAddress.AutoSize = true;
            this.lblWriteAddress.Location = new System.Drawing.Point(16, 70);
            this.lblWriteAddress.Name = "lblWriteAddress";
            this.lblWriteAddress.Size = new System.Drawing.Size(80, 20);
            this.lblWriteAddress.TabIndex = 55;
            this.lblWriteAddress.Text = "Address";
            this.lblWriteAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblWriteAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // txtWriteMemoryAddress
            // 
            this.txtWriteMemoryAddress.Location = new System.Drawing.Point(80, 66);
            this.txtWriteMemoryAddress.Name = "txtWriteMemoryAddress";
            this.txtWriteMemoryAddress.Size = new System.Drawing.Size(124, 25);
            this.txtWriteMemoryAddress.TabIndex = 56;
            this.txtWriteMemoryAddress.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtWriteMemoryAddress.Text = "0x08008000";
            // 
            // lblFileSize
            // 
            this.lblFileSize.Location = new System.Drawing.Point(214, 70);
            this.lblFileSize.Name = "lblFileSize";
            this.lblFileSize.Size = new System.Drawing.Size(140, 20);
            this.lblFileSize.TabIndex = 57;
            this.lblFileSize.Text = "Size: -";
            this.lblFileSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblFileSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // btnWriteMemory
            // 
            this.btnWriteMemory.Location = new System.Drawing.Point(16, 102);
            this.btnWriteMemory.Name = "btnWriteMemory";
            this.btnWriteMemory.Size = new System.Drawing.Size(338, 36);
            this.btnWriteMemory.TabIndex = 58;
            this.btnWriteMemory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(139)))));
            this.btnWriteMemory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnWriteMemory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWriteMemory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(79)))), ((int)(((byte)(110)))));
            this.btnWriteMemory.FlatAppearance.BorderSize = 1;
            this.btnWriteMemory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnWriteMemory.Text = "WRITE";
            this.btnWriteMemory.UseVisualStyleBackColor = false;
            this.btnWriteMemory.Click += new System.EventHandler(this.btnWriteMemory_Click);
            // 
            // prgBarWrite
            // 
            this.prgBarWrite.Location = new System.Drawing.Point(16, 146);
            this.prgBarWrite.Name = "prgBarWrite";
            this.prgBarWrite.Size = new System.Drawing.Size(338, 12);
            this.prgBarWrite.TabIndex = 59;
            // 
            // grpBoxErase
            // 
            this.grpBoxErase.Controls.Add(this.chkSelectAll);
            this.grpBoxErase.Controls.Add(this.chkSector2);
            this.grpBoxErase.Controls.Add(this.chkSector3);
            this.grpBoxErase.Controls.Add(this.chkSector4);
            this.grpBoxErase.Controls.Add(this.chkSector5);
            this.grpBoxErase.Controls.Add(this.chkSector6);
            this.grpBoxErase.Controls.Add(this.chkSector7);
            this.grpBoxErase.Controls.Add(this.chkSector8);
            this.grpBoxErase.Controls.Add(this.chkSector9);
            this.grpBoxErase.Controls.Add(this.chkSector10);
            this.grpBoxErase.Controls.Add(this.chkSector11);
            this.grpBoxErase.Controls.Add(this.lblEraseNote);
            this.grpBoxErase.Controls.Add(this.btnErase);
            this.grpBoxErase.Location = new System.Drawing.Point(364, 384);
            this.grpBoxErase.Name = "grpBoxErase";
            this.grpBoxErase.Size = new System.Drawing.Size(370, 321);
            this.grpBoxErase.TabIndex = 60;
            this.grpBoxErase.Text = "Erase Flash";
            this.grpBoxErase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.grpBoxErase.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBoxErase.TabStop = false;
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.Location = new System.Drawing.Point(16, 28);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(338, 22);
            this.chkSelectAll.TabIndex = 61;
            this.chkSelectAll.Text = "All application sectors (2-11)";
            this.chkSelectAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSelectAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSelectAll.UseVisualStyleBackColor = true;
            this.chkSelectAll.CheckedChanged += new System.EventHandler(this.chkSelectAll_CheckedChanged);
            // 
            // chkSector2
            // 
            this.chkSector2.Location = new System.Drawing.Point(16, 56);
            this.chkSector2.Name = "chkSector2";
            this.chkSector2.Size = new System.Drawing.Size(168, 22);
            this.chkSector2.TabIndex = 62;
            this.chkSector2.Text = "S2  0x08008000  16K";
            this.chkSector2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector2.UseVisualStyleBackColor = true;
            // 
            // chkSector3
            // 
            this.chkSector3.Location = new System.Drawing.Point(16, 80);
            this.chkSector3.Name = "chkSector3";
            this.chkSector3.Size = new System.Drawing.Size(168, 22);
            this.chkSector3.TabIndex = 63;
            this.chkSector3.Text = "S3  0x0800C000  16K";
            this.chkSector3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector3.UseVisualStyleBackColor = true;
            // 
            // chkSector4
            // 
            this.chkSector4.Location = new System.Drawing.Point(16, 104);
            this.chkSector4.Name = "chkSector4";
            this.chkSector4.Size = new System.Drawing.Size(168, 22);
            this.chkSector4.TabIndex = 64;
            this.chkSector4.Text = "S4  0x08010000  64K";
            this.chkSector4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector4.UseVisualStyleBackColor = true;
            // 
            // chkSector5
            // 
            this.chkSector5.Location = new System.Drawing.Point(16, 128);
            this.chkSector5.Name = "chkSector5";
            this.chkSector5.Size = new System.Drawing.Size(168, 22);
            this.chkSector5.TabIndex = 65;
            this.chkSector5.Text = "S5  0x08020000  128K";
            this.chkSector5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector5.UseVisualStyleBackColor = true;
            // 
            // chkSector6
            // 
            this.chkSector6.Location = new System.Drawing.Point(16, 152);
            this.chkSector6.Name = "chkSector6";
            this.chkSector6.Size = new System.Drawing.Size(168, 22);
            this.chkSector6.TabIndex = 66;
            this.chkSector6.Text = "S6  0x08040000  128K";
            this.chkSector6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector6.UseVisualStyleBackColor = true;
            // 
            // chkSector7
            // 
            this.chkSector7.Location = new System.Drawing.Point(188, 56);
            this.chkSector7.Name = "chkSector7";
            this.chkSector7.Size = new System.Drawing.Size(168, 22);
            this.chkSector7.TabIndex = 67;
            this.chkSector7.Text = "S7  0x08060000  128K";
            this.chkSector7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector7.UseVisualStyleBackColor = true;
            // 
            // chkSector8
            // 
            this.chkSector8.Location = new System.Drawing.Point(188, 80);
            this.chkSector8.Name = "chkSector8";
            this.chkSector8.Size = new System.Drawing.Size(168, 22);
            this.chkSector8.TabIndex = 68;
            this.chkSector8.Text = "S8  0x08080000  128K";
            this.chkSector8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector8.UseVisualStyleBackColor = true;
            // 
            // chkSector9
            // 
            this.chkSector9.Location = new System.Drawing.Point(188, 104);
            this.chkSector9.Name = "chkSector9";
            this.chkSector9.Size = new System.Drawing.Size(168, 22);
            this.chkSector9.TabIndex = 69;
            this.chkSector9.Text = "S9  0x080A0000  128K";
            this.chkSector9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector9.UseVisualStyleBackColor = true;
            // 
            // chkSector10
            // 
            this.chkSector10.Location = new System.Drawing.Point(188, 128);
            this.chkSector10.Name = "chkSector10";
            this.chkSector10.Size = new System.Drawing.Size(168, 22);
            this.chkSector10.TabIndex = 70;
            this.chkSector10.Text = "S10  0x080C0000  128K";
            this.chkSector10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector10.UseVisualStyleBackColor = true;
            // 
            // chkSector11
            // 
            this.chkSector11.Location = new System.Drawing.Point(188, 152);
            this.chkSector11.Name = "chkSector11";
            this.chkSector11.Size = new System.Drawing.Size(168, 22);
            this.chkSector11.TabIndex = 71;
            this.chkSector11.Text = "S11  0x080E0000  128K";
            this.chkSector11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.chkSector11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkSector11.UseVisualStyleBackColor = true;
            // 
            // lblEraseNote
            // 
            this.lblEraseNote.AutoSize = true;
            this.lblEraseNote.Location = new System.Drawing.Point(16, 249);
            this.lblEraseNote.Name = "lblEraseNote";
            this.lblEraseNote.Size = new System.Drawing.Size(80, 20);
            this.lblEraseNote.TabIndex = 72;
            this.lblEraseNote.Text = "Sector 0-1 holds the bootloader and cannot be erased.";
            this.lblEraseNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblEraseNote.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            // 
            // btnErase
            // 
            this.btnErase.Location = new System.Drawing.Point(16, 273);
            this.btnErase.Name = "btnErase";
            this.btnErase.Size = new System.Drawing.Size(338, 36);
            this.btnErase.TabIndex = 73;
            this.btnErase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(62)))), ((int)(((byte)(62)))));
            this.btnErase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnErase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnErase.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.btnErase.FlatAppearance.BorderSize = 1;
            this.btnErase.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnErase.Text = "ERASE SELECTED";
            this.btnErase.UseVisualStyleBackColor = false;
            this.btnErase.Click += new System.EventHandler(this.btnErase_Click);
            // 
            // grpBoxLog
            // 
            this.grpBoxLog.Controls.Add(this.txtReceiveMessage);
            this.grpBoxLog.Controls.Add(this.btnClear);
            this.grpBoxLog.Location = new System.Drawing.Point(746, 76);
            this.grpBoxLog.Name = "grpBoxLog";
            this.grpBoxLog.Size = new System.Drawing.Size(362, 629);
            this.grpBoxLog.TabIndex = 74;
            this.grpBoxLog.Text = "Log";
            this.grpBoxLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.grpBoxLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBoxLog.TabStop = false;
            // 
            // txtReceiveMessage
            // 
            this.txtReceiveMessage.Location = new System.Drawing.Point(12, 26);
            this.txtReceiveMessage.Name = "txtReceiveMessage";
            this.txtReceiveMessage.Size = new System.Drawing.Size(338, 551);
            this.txtReceiveMessage.TabIndex = 75;
            this.txtReceiveMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtReceiveMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.txtReceiveMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReceiveMessage.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtReceiveMessage.ReadOnly = true;
            this.txtReceiveMessage.Text = "";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(12, 585);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(338, 32);
            this.btnClear.TabIndex = 76;
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(173)))), ((int)(((byte)(173)))));
            this.btnClear.FlatAppearance.BorderSize = 1;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnClear.Text = "CLEAR LOG";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 717);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1120, 22);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 99;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(39, 17);
            this.lblStatus.Text = "Ready";
            // 
            // serialPort1
            // 
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1120, 739);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.grpBoxConnection);
            this.Controls.Add(this.grpBoxDevice);
            this.Controls.Add(this.grpBoxGo);
            this.Controls.Add(this.grpBoxProtect);
            this.Controls.Add(this.grpBoxRead);
            this.Controls.Add(this.grpBoxWrite);
            this.Controls.Add(this.grpBoxErase);
            this.Controls.Add(this.grpBoxLog);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "STM32F4 Flasher";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpBoxConnection.ResumeLayout(false);
            this.grpBoxConnection.PerformLayout();
            this.grpBoxDevice.ResumeLayout(false);
            this.grpBoxDevice.PerformLayout();
            this.grpBoxGo.ResumeLayout(false);
            this.grpBoxGo.PerformLayout();
            this.grpBoxProtect.ResumeLayout(false);
            this.grpBoxProtect.PerformLayout();
            this.grpBoxRead.ResumeLayout(false);
            this.grpBoxRead.PerformLayout();
            this.grpBoxWrite.ResumeLayout(false);
            this.grpBoxWrite.PerformLayout();
            this.grpBoxErase.ResumeLayout(false);
            this.grpBoxErase.PerformLayout();
            this.grpBoxLog.ResumeLayout(false);
            this.grpBoxLog.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblHeaderStatus;
        private System.Windows.Forms.GroupBox grpBoxConnection;
        private System.Windows.Forms.Label lblComPort;
        private System.Windows.Forms.ComboBox comBoxComPort;
        private System.Windows.Forms.Button btnRefreshPorts;
        private System.Windows.Forms.Label lblBaudrate;
        private System.Windows.Forms.ComboBox comBoxBaudrate;
        private System.Windows.Forms.Label lblStopBits;
        private System.Windows.Forms.ComboBox comBoxStopBits;
        private System.Windows.Forms.Label lblParity;
        private System.Windows.Forms.ComboBox comBoxParity;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisConnect;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.GroupBox grpBoxDevice;
        private System.Windows.Forms.Button btnGetHelp;
        private System.Windows.Forms.Button btnGetVersion;
        private System.Windows.Forms.Button btnGetID;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpBoxGo;
        private System.Windows.Forms.Label lblGoAddress;
        private System.Windows.Forms.TextBox txtGoAddress;
        private System.Windows.Forms.Button btnGoAddress;
        private System.Windows.Forms.Button btnExitBoot;
        private System.Windows.Forms.GroupBox grpBoxProtect;
        private System.Windows.Forms.CheckBox chkWRP0;
        private System.Windows.Forms.CheckBox chkWRP1;
        private System.Windows.Forms.CheckBox chkWRP2;
        private System.Windows.Forms.CheckBox chkWRP3;
        private System.Windows.Forms.CheckBox chkWRP4;
        private System.Windows.Forms.CheckBox chkWRP5;
        private System.Windows.Forms.CheckBox chkWRP6;
        private System.Windows.Forms.CheckBox chkWRP7;
        private System.Windows.Forms.CheckBox chkWRP8;
        private System.Windows.Forms.CheckBox chkWRP9;
        private System.Windows.Forms.CheckBox chkWRP10;
        private System.Windows.Forms.CheckBox chkWRP11;
        private System.Windows.Forms.Button btnWriteProtect;
        private System.Windows.Forms.ComboBox comBoxReadProtect;
        private System.Windows.Forms.Button btnReadProtect;
        private System.Windows.Forms.GroupBox grpBoxRead;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.TextBox txtLength;
        private System.Windows.Forms.Button btnReadMemory;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox grpBoxWrite;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.TextBox txtBrowseFile;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblWriteAddress;
        private System.Windows.Forms.TextBox txtWriteMemoryAddress;
        private System.Windows.Forms.Label lblFileSize;
        private System.Windows.Forms.Button btnWriteMemory;
        private System.Windows.Forms.ProgressBar prgBarWrite;
        private System.Windows.Forms.GroupBox grpBoxErase;
        private System.Windows.Forms.CheckBox chkSelectAll;
        private System.Windows.Forms.CheckBox chkSector2;
        private System.Windows.Forms.CheckBox chkSector3;
        private System.Windows.Forms.CheckBox chkSector4;
        private System.Windows.Forms.CheckBox chkSector5;
        private System.Windows.Forms.CheckBox chkSector6;
        private System.Windows.Forms.CheckBox chkSector7;
        private System.Windows.Forms.CheckBox chkSector8;
        private System.Windows.Forms.CheckBox chkSector9;
        private System.Windows.Forms.CheckBox chkSector10;
        private System.Windows.Forms.CheckBox chkSector11;
        private System.Windows.Forms.Label lblEraseNote;
        private System.Windows.Forms.Button btnErase;
        private System.Windows.Forms.GroupBox grpBoxLog;
        private System.Windows.Forms.RichTextBox txtReceiveMessage;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.IO.Ports.SerialPort serialPort1;
    }
}
