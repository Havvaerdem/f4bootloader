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
            this.grpBoxConnection = new System.Windows.Forms.GroupBox();
            this.prgBarConnectionStatus = new System.Windows.Forms.ProgressBar();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.btnDisConnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.comBoxParity = new System.Windows.Forms.ComboBox();
            this.comBoxStopBits = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comBoxBaudrate = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comBoxComPort = new System.Windows.Forms.ComboBox();
            this.lblComPort = new System.Windows.Forms.Label();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txtBrowseFile = new System.Windows.Forms.TextBox();
            this.txtWriteMemoryAddress = new System.Windows.Forms.TextBox();
            this.btnWriteMemory = new System.Windows.Forms.Button();
            this.txtGoAddress = new System.Windows.Forms.TextBox();
            this.btnGoAddress = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.btnReadMemory = new System.Windows.Forms.Button();
            this.btnGetID = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtReceiveMessage = new System.Windows.Forms.TextBox();
            this.btnGetVersion = new System.Windows.Forms.Button();
            this.btnGetHelp = new System.Windows.Forms.Button();
            this.grpBoxConnection.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBoxConnection
            // 
            this.grpBoxConnection.Controls.Add(this.prgBarConnectionStatus);
            this.grpBoxConnection.Controls.Add(this.lblConnectionStatus);
            this.grpBoxConnection.Controls.Add(this.btnDisConnect);
            this.grpBoxConnection.Controls.Add(this.btnConnect);
            this.grpBoxConnection.Controls.Add(this.comBoxParity);
            this.grpBoxConnection.Controls.Add(this.comBoxStopBits);
            this.grpBoxConnection.Controls.Add(this.label3);
            this.grpBoxConnection.Controls.Add(this.label2);
            this.grpBoxConnection.Controls.Add(this.comBoxBaudrate);
            this.grpBoxConnection.Controls.Add(this.label1);
            this.grpBoxConnection.Controls.Add(this.comBoxComPort);
            this.grpBoxConnection.Controls.Add(this.lblComPort);
            this.grpBoxConnection.Location = new System.Drawing.Point(16, 15);
            this.grpBoxConnection.Margin = new System.Windows.Forms.Padding(4);
            this.grpBoxConnection.Name = "grpBoxConnection";
            this.grpBoxConnection.Padding = new System.Windows.Forms.Padding(4);
            this.grpBoxConnection.Size = new System.Drawing.Size(427, 282);
            this.grpBoxConnection.TabIndex = 0;
            this.grpBoxConnection.TabStop = false;
            this.grpBoxConnection.Text = "Connection";
            // 
            // prgBarConnectionStatus
            // 
            this.prgBarConnectionStatus.Location = new System.Drawing.Point(229, 237);
            this.prgBarConnectionStatus.Name = "prgBarConnectionStatus";
            this.prgBarConnectionStatus.Size = new System.Drawing.Size(168, 23);
            this.prgBarConnectionStatus.TabIndex = 11;
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.AutoSize = true;
            this.lblConnectionStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblConnectionStatus.Location = new System.Drawing.Point(234, 211);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(155, 20);
            this.lblConnectionStatus.TabIndex = 10;
            this.lblConnectionStatus.Text = "UNSUCCESSFULL";
            this.lblConnectionStatus.Click += new System.EventHandler(this.label4_Click);
            // 
            // btnDisConnect
            // 
            this.btnDisConnect.Location = new System.Drawing.Point(7, 237);
            this.btnDisConnect.Name = "btnDisConnect";
            this.btnDisConnect.Size = new System.Drawing.Size(106, 32);
            this.btnDisConnect.TabIndex = 9;
            this.btnDisConnect.Text = "DisConnect";
            this.btnDisConnect.UseVisualStyleBackColor = true;
            this.btnDisConnect.Click += new System.EventHandler(this.btnDisConnect_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(7, 199);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(106, 32);
            this.btnConnect.TabIndex = 1;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // comBoxParity
            // 
            this.comBoxParity.FormattingEnabled = true;
            this.comBoxParity.Items.AddRange(new object[] {
            "None",
            "Even",
            "Odd"});
            this.comBoxParity.Location = new System.Drawing.Point(120, 154);
            this.comBoxParity.Margin = new System.Windows.Forms.Padding(4);
            this.comBoxParity.Name = "comBoxParity";
            this.comBoxParity.Size = new System.Drawing.Size(265, 24);
            this.comBoxParity.TabIndex = 7;
            this.comBoxParity.Text = "None";
            this.comBoxParity.SelectedIndexChanged += new System.EventHandler(this.comBoxParity_SelectedIndexChanged);
            // 
            // comBoxStopBits
            // 
            this.comBoxStopBits.FormattingEnabled = true;
            this.comBoxStopBits.Items.AddRange(new object[] {
            "One",
            "Two"});
            this.comBoxStopBits.Location = new System.Drawing.Point(120, 115);
            this.comBoxStopBits.Margin = new System.Windows.Forms.Padding(4);
            this.comBoxStopBits.Name = "comBoxStopBits";
            this.comBoxStopBits.Size = new System.Drawing.Size(265, 24);
            this.comBoxStopBits.TabIndex = 6;
            this.comBoxStopBits.Text = "One";
            this.comBoxStopBits.SelectedIndexChanged += new System.EventHandler(this.comBoxStopBits_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 155);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Parity:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 117);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "StopBits:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // comBoxBaudrate
            // 
            this.comBoxBaudrate.FormattingEnabled = true;
            this.comBoxBaudrate.Items.AddRange(new object[] {
            "115200",
            "9600",
            "1200"});
            this.comBoxBaudrate.Location = new System.Drawing.Point(120, 76);
            this.comBoxBaudrate.Margin = new System.Windows.Forms.Padding(4);
            this.comBoxBaudrate.Name = "comBoxBaudrate";
            this.comBoxBaudrate.Size = new System.Drawing.Size(265, 24);
            this.comBoxBaudrate.TabIndex = 3;
            this.comBoxBaudrate.Text = "115200";
            this.comBoxBaudrate.SelectedIndexChanged += new System.EventHandler(this.comBoxBaudrate_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 79);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Baudrate:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // comBoxComPort
            // 
            this.comBoxComPort.FormattingEnabled = true;
            this.comBoxComPort.Location = new System.Drawing.Point(120, 37);
            this.comBoxComPort.Margin = new System.Windows.Forms.Padding(4);
            this.comBoxComPort.Name = "comBoxComPort";
            this.comBoxComPort.Size = new System.Drawing.Size(265, 24);
            this.comBoxComPort.TabIndex = 1;
            this.comBoxComPort.Text = "COM16";
            this.comBoxComPort.SelectedIndexChanged += new System.EventHandler(this.comBoxComPort_SelectedIndexChanged);
            // 
            // lblComPort
            // 
            this.lblComPort.AutoSize = true;
            this.lblComPort.Location = new System.Drawing.Point(20, 41);
            this.lblComPort.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblComPort.Name = "lblComPort";
            this.lblComPort.Size = new System.Drawing.Size(67, 16);
            this.lblComPort.TabIndex = 0;
            this.lblComPort.Text = "COM Port:";
            this.lblComPort.Click += new System.EventHandler(this.lblComPort_Click);
            // 
            // serialPort1
            // 
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnBrowse);
            this.groupBox1.Controls.Add(this.txtBrowseFile);
            this.groupBox1.Controls.Add(this.txtWriteMemoryAddress);
            this.groupBox1.Controls.Add(this.btnWriteMemory);
            this.groupBox1.Controls.Add(this.txtGoAddress);
            this.groupBox1.Controls.Add(this.btnGoAddress);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.txtLength);
            this.groupBox1.Controls.Add(this.txtAddress);
            this.groupBox1.Controls.Add(this.lblLength);
            this.groupBox1.Controls.Add(this.lblAddress);
            this.groupBox1.Controls.Add(this.btnReadMemory);
            this.groupBox1.Controls.Add(this.btnGetID);
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.txtReceiveMessage);
            this.groupBox1.Controls.Add(this.btnGetVersion);
            this.groupBox1.Controls.Add(this.btnGetHelp);
            this.groupBox1.Location = new System.Drawing.Point(450, 15);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(577, 443);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Commands";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(394, 271);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(106, 32);
            this.btnBrowse.TabIndex = 28;
            this.btnBrowse.Text = "BROWSE";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // txtBrowseFile
            // 
            this.txtBrowseFile.Location = new System.Drawing.Point(6, 276);
            this.txtBrowseFile.Name = "txtBrowseFile";
            this.txtBrowseFile.ReadOnly = true;
            this.txtBrowseFile.Size = new System.Drawing.Size(370, 22);
            this.txtBrowseFile.TabIndex = 27;
            this.txtBrowseFile.TextChanged += new System.EventHandler(this.txtBrowseFile_TextChanged);
            // 
            // txtWriteMemoryAddress
            // 
            this.txtWriteMemoryAddress.Location = new System.Drawing.Point(125, 238);
            this.txtWriteMemoryAddress.Name = "txtWriteMemoryAddress";
            this.txtWriteMemoryAddress.Size = new System.Drawing.Size(100, 22);
            this.txtWriteMemoryAddress.TabIndex = 26;
            this.txtWriteMemoryAddress.Text = "0x08008000";
            // 
            // btnWriteMemory
            // 
            this.btnWriteMemory.Location = new System.Drawing.Point(6, 233);
            this.btnWriteMemory.Name = "btnWriteMemory";
            this.btnWriteMemory.Size = new System.Drawing.Size(106, 32);
            this.btnWriteMemory.TabIndex = 25;
            this.btnWriteMemory.Text = "WRITE_MEM";
            this.btnWriteMemory.UseVisualStyleBackColor = true;
            this.btnWriteMemory.Click += new System.EventHandler(this.btnWriteMemory_Click);
            // 
            // txtGoAddress
            // 
            this.txtGoAddress.Location = new System.Drawing.Point(125, 200);
            this.txtGoAddress.Name = "txtGoAddress";
            this.txtGoAddress.Size = new System.Drawing.Size(100, 22);
            this.txtGoAddress.TabIndex = 24;
            this.txtGoAddress.Text = "0x08008000";
            // 
            // btnGoAddress
            // 
            this.btnGoAddress.Location = new System.Drawing.Point(6, 195);
            this.btnGoAddress.Name = "btnGoAddress";
            this.btnGoAddress.Size = new System.Drawing.Size(106, 32);
            this.btnGoAddress.TabIndex = 23;
            this.btnGoAddress.Text = "GO_ADD";
            this.btnGoAddress.UseVisualStyleBackColor = true;
            this.btnGoAddress.Click += new System.EventHandler(this.btnGoAddress_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(394, 184);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(106, 32);
            this.btnSave.TabIndex = 22;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtLength
            // 
            this.txtLength.Location = new System.Drawing.Point(242, 152);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(81, 22);
            this.txtLength.TabIndex = 21;
            this.txtLength.TextChanged += new System.EventHandler(this.txtLength_TextChanged);
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(125, 152);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(100, 22);
            this.txtAddress.TabIndex = 20;
            this.txtAddress.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Location = new System.Drawing.Point(259, 133);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(47, 16);
            this.lblLength.TabIndex = 19;
            this.lblLength.Text = "Length";
            this.lblLength.Click += new System.EventHandler(this.lblLength_Click);
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(146, 133);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(58, 16);
            this.lblAddress.TabIndex = 18;
            this.lblAddress.Text = "Address";
            this.lblAddress.Click += new System.EventHandler(this.lblAddress_Click);
            // 
            // btnReadMemory
            // 
            this.btnReadMemory.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnReadMemory.Location = new System.Drawing.Point(6, 143);
            this.btnReadMemory.Name = "btnReadMemory";
            this.btnReadMemory.Size = new System.Drawing.Size(106, 32);
            this.btnReadMemory.TabIndex = 17;
            this.btnReadMemory.Text = "READ_MEM";
            this.btnReadMemory.UseVisualStyleBackColor = false;
            this.btnReadMemory.Click += new System.EventHandler(this.btnReadMemory_Click);
            // 
            // btnGetID
            // 
            this.btnGetID.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnGetID.Location = new System.Drawing.Point(6, 105);
            this.btnGetID.Name = "btnGetID";
            this.btnGetID.Size = new System.Drawing.Size(106, 32);
            this.btnGetID.TabIndex = 16;
            this.btnGetID.Text = "GET_ID";
            this.btnGetID.UseVisualStyleBackColor = false;
            this.btnGetID.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(394, 146);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(106, 32);
            this.btnClear.TabIndex = 15;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtReceiveMessage
            // 
            this.txtReceiveMessage.Location = new System.Drawing.Point(333, 29);
            this.txtReceiveMessage.Multiline = true;
            this.txtReceiveMessage.Name = "txtReceiveMessage";
            this.txtReceiveMessage.Size = new System.Drawing.Size(228, 104);
            this.txtReceiveMessage.TabIndex = 14;
            // 
            // btnGetVersion
            // 
            this.btnGetVersion.Location = new System.Drawing.Point(6, 67);
            this.btnGetVersion.Name = "btnGetVersion";
            this.btnGetVersion.Size = new System.Drawing.Size(106, 32);
            this.btnGetVersion.TabIndex = 13;
            this.btnGetVersion.Text = "GET_VER";
            this.btnGetVersion.UseVisualStyleBackColor = true;
            this.btnGetVersion.Click += new System.EventHandler(this.btnGetVersion_Click);
            // 
            // btnGetHelp
            // 
            this.btnGetHelp.Location = new System.Drawing.Point(6, 29);
            this.btnGetHelp.Name = "btnGetHelp";
            this.btnGetHelp.Size = new System.Drawing.Size(106, 32);
            this.btnGetHelp.TabIndex = 12;
            this.btnGetHelp.Text = "GET_HELP";
            this.btnGetHelp.UseVisualStyleBackColor = true;
            this.btnGetHelp.Click += new System.EventHandler(this.btnGetHelp_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpBoxConnection);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = " ";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.grpBoxConnection.ResumeLayout(false);
            this.grpBoxConnection.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBoxConnection;
        private System.Windows.Forms.Label lblComPort;
        private System.Windows.Forms.ComboBox comBoxComPort;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comBoxBaudrate;
        private System.Windows.Forms.ComboBox comBoxStopBits;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comBoxParity;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.Button btnDisConnect;
        private System.Windows.Forms.ProgressBar prgBarConnectionStatus;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtReceiveMessage;
        private System.Windows.Forms.Button btnGetVersion;
        private System.Windows.Forms.Button btnGetHelp;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnGetID;
        private System.Windows.Forms.Button btnReadMemory;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtLength;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnGoAddress;
        private System.Windows.Forms.TextBox txtGoAddress;
        private System.Windows.Forms.Button btnWriteMemory;
        private System.Windows.Forms.TextBox txtWriteMemoryAddress;
        private System.Windows.Forms.TextBox txtBrowseFile;
        private System.Windows.Forms.Button btnBrowse;
    }
}
