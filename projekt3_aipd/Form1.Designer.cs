namespace projekt3_aipd
{
    partial class Form1
    {

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpReferenceBase = new System.Windows.Forms.GroupBox();
            this.btnLoadReference = new System.Windows.Forms.Button();
            this.btnClearReference = new System.Windows.Forms.Button();
            this.lblReferenceCount = new System.Windows.Forms.Label();
            this.lstReferenceFiles = new System.Windows.Forms.ListBox();
            this.grpVerification = new System.Windows.Forms.GroupBox();
            this.btnLoadTestFile = new System.Windows.Forms.Button();
            this.lblTestFileName = new System.Windows.Forms.Label();
            this.lblTestFileInfo = new System.Windows.Forms.Label();
            this.grpResults = new System.Windows.Forms.GroupBox();
            this.lblThresholdTitle = new System.Windows.Forms.Label();
            this.nudThreshold = new System.Windows.Forms.NumericUpDown();
            this.btnRunVerification = new System.Windows.Forms.Button();
            this.lblDistanceTitle = new System.Windows.Forms.Label();
            this.lblDistanceValue = new System.Windows.Forms.Label();
            this.lblMatchTitle = new System.Windows.Forms.Label();
            this.lblMatchValue = new System.Windows.Forms.Label();
            this.lblDecisionValue = new System.Windows.Forms.Label();
            this.plotTestMfcc = new ScottPlot.FormsPlot();
            this.plotRefMfcc = new ScottPlot.FormsPlot();
            this.grpParams = new System.Windows.Forms.GroupBox();
            this.chkVad = new System.Windows.Forms.CheckBox();
            this.chkDelta = new System.Windows.Forms.CheckBox();
            this.lblStaticW = new System.Windows.Forms.Label();
            this.nudStaticW = new System.Windows.Forms.NumericUpDown();
            this.lblDeltaW = new System.Windows.Forms.Label();
            this.nudDeltaW = new System.Windows.Forms.NumericUpDown();
            this.lblDeltaDeltaW = new System.Windows.Forms.Label();
            this.nudDeltaDeltaW = new System.Windows.Forms.NumericUpDown();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.grpReferenceBase.SuspendLayout();
            this.grpVerification.SuspendLayout();
            this.grpResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).BeginInit();
            this.grpParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStaticW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeltaW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeltaDeltaW)).BeginInit();
            this.SuspendLayout();
            // 
            // grpReferenceBase
            // 
            this.grpReferenceBase.Controls.Add(this.btnLoadReference);
            this.grpReferenceBase.Controls.Add(this.btnClearReference);
            this.grpReferenceBase.Controls.Add(this.lblReferenceCount);
            this.grpReferenceBase.Controls.Add(this.lstReferenceFiles);
            this.grpReferenceBase.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpReferenceBase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.grpReferenceBase.Location = new System.Drawing.Point(12, 12);
            this.grpReferenceBase.Name = "grpReferenceBase";
            this.grpReferenceBase.Size = new System.Drawing.Size(890, 352);
            this.grpReferenceBase.TabIndex = 0;
            this.grpReferenceBase.TabStop = false;
            this.grpReferenceBase.Text = "Baza Referencyjna";
            // 
            // btnLoadReference
            // 
            this.btnLoadReference.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnLoadReference.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadReference.FlatAppearance.BorderSize = 0;
            this.btnLoadReference.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadReference.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLoadReference.ForeColor = System.Drawing.Color.White;
            this.btnLoadReference.Location = new System.Drawing.Point(20, 56);
            this.btnLoadReference.Name = "btnLoadReference";
            this.btnLoadReference.Size = new System.Drawing.Size(200, 54);
            this.btnLoadReference.TabIndex = 0;
            this.btnLoadReference.Text = "Załaduj pliki";
            this.btnLoadReference.UseVisualStyleBackColor = false;
            this.btnLoadReference.Click += new System.EventHandler(this.BtnLoadReference_Click);
            // 
            // btnClearReference
            // 
            this.btnClearReference.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnClearReference.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearReference.FlatAppearance.BorderSize = 0;
            this.btnClearReference.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearReference.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClearReference.ForeColor = System.Drawing.Color.White;
            this.btnClearReference.Location = new System.Drawing.Point(237, 56);
            this.btnClearReference.Name = "btnClearReference";
            this.btnClearReference.Size = new System.Drawing.Size(194, 54);
            this.btnClearReference.TabIndex = 1;
            this.btnClearReference.Text = "Wyczyść bazę";
            this.btnClearReference.UseVisualStyleBackColor = false;
            this.btnClearReference.Click += new System.EventHandler(this.BtnClearReference_Click);
            // 
            // lblReferenceCount
            // 
            this.lblReferenceCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblReferenceCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblReferenceCount.Location = new System.Drawing.Point(633, 56);
            this.lblReferenceCount.Name = "lblReferenceCount";
            this.lblReferenceCount.Size = new System.Drawing.Size(251, 33);
            this.lblReferenceCount.TabIndex = 2;
            this.lblReferenceCount.Text = "Załadowane pliki: 0";
            // 
            // lstReferenceFiles
            // 
            this.lstReferenceFiles.BackColor = System.Drawing.Color.White;
            this.lstReferenceFiles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstReferenceFiles.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lstReferenceFiles.HorizontalScrollbar = true;
            this.lstReferenceFiles.ItemHeight = 19;
            this.lstReferenceFiles.Location = new System.Drawing.Point(20, 128);
            this.lstReferenceFiles.Name = "lstReferenceFiles";
            this.lstReferenceFiles.Size = new System.Drawing.Size(845, 192);
            this.lstReferenceFiles.TabIndex = 3;
            // 
            // grpVerification
            // 
            this.grpVerification.Controls.Add(this.btnLoadTestFile);
            this.grpVerification.Controls.Add(this.lblTestFileName);
            this.grpVerification.Controls.Add(this.lblTestFileInfo);
            this.grpVerification.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpVerification.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.grpVerification.Location = new System.Drawing.Point(12, 381);
            this.grpVerification.Name = "grpVerification";
            this.grpVerification.Size = new System.Drawing.Size(890, 120);
            this.grpVerification.TabIndex = 1;
            this.grpVerification.TabStop = false;
            this.grpVerification.Text = "Weryfikacja";
            // 
            // btnLoadTestFile
            // 
            this.btnLoadTestFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnLoadTestFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadTestFile.FlatAppearance.BorderSize = 0;
            this.btnLoadTestFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadTestFile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLoadTestFile.ForeColor = System.Drawing.Color.White;
            this.btnLoadTestFile.Location = new System.Drawing.Point(20, 54);
            this.btnLoadTestFile.Name = "btnLoadTestFile";
            this.btnLoadTestFile.Size = new System.Drawing.Size(280, 51);
            this.btnLoadTestFile.TabIndex = 0;
            this.btnLoadTestFile.Text = "Załaduj plik testowy";
            this.btnLoadTestFile.UseVisualStyleBackColor = false;
            this.btnLoadTestFile.Click += new System.EventHandler(this.BtnLoadTestFile_Click);
            // 
            // lblTestFileName
            // 
            this.lblTestFileName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTestFileName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblTestFileName.Location = new System.Drawing.Point(320, 60);
            this.lblTestFileName.Name = "lblTestFileName";
            this.lblTestFileName.Size = new System.Drawing.Size(545, 40);
            this.lblTestFileName.TabIndex = 1;
            this.lblTestFileName.Text = "Plik testowy: (nie załadowano)";
            // 
            // lblTestFileInfo
            // 
            this.lblTestFileInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblTestFileInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblTestFileInfo.Location = new System.Drawing.Point(320, 60);
            this.lblTestFileInfo.Name = "lblTestFileInfo";
            this.lblTestFileInfo.Size = new System.Drawing.Size(545, 25);
            this.lblTestFileInfo.TabIndex = 2;
            // 
            // grpResults
            // 
            this.grpResults.Controls.Add(this.lblThresholdTitle);
            this.grpResults.Controls.Add(this.nudThreshold);
            this.grpResults.Controls.Add(this.btnRunVerification);
            this.grpResults.Controls.Add(this.lblDistanceTitle);
            this.grpResults.Controls.Add(this.lblDistanceValue);
            this.grpResults.Controls.Add(this.lblMatchTitle);
            this.grpResults.Controls.Add(this.lblMatchValue);
            this.grpResults.Controls.Add(this.lblDecisionValue);
            this.grpResults.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpResults.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.grpResults.Location = new System.Drawing.Point(12, 545);
            this.grpResults.Name = "grpResults";
            this.grpResults.Size = new System.Drawing.Size(890, 342);
            this.grpResults.TabIndex = 2;
            this.grpResults.TabStop = false;
            this.grpResults.Text = "Wyniki";
            // 
            // lblThresholdTitle
            // 
            this.lblThresholdTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblThresholdTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblThresholdTitle.Location = new System.Drawing.Point(20, 57);
            this.lblThresholdTitle.Name = "lblThresholdTitle";
            this.lblThresholdTitle.Size = new System.Drawing.Size(214, 41);
            this.lblThresholdTitle.TabIndex = 0;
            this.lblThresholdTitle.Text = "Próg akceptacji:";
            this.lblThresholdTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudThreshold
            // 
            this.nudThreshold.DecimalPlaces = 2;
            this.nudThreshold.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudThreshold.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudThreshold.Location = new System.Drawing.Point(240, 57);
            this.nudThreshold.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudThreshold.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudThreshold.Name = "nudThreshold";
            this.nudThreshold.Size = new System.Drawing.Size(144, 30);
            this.nudThreshold.TabIndex = 1;
            this.nudThreshold.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // btnRunVerification
            // 
            this.btnRunVerification.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnRunVerification.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRunVerification.FlatAppearance.BorderSize = 0;
            this.btnRunVerification.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunVerification.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRunVerification.ForeColor = System.Drawing.Color.White;
            this.btnRunVerification.Location = new System.Drawing.Point(677, 42);
            this.btnRunVerification.Name = "btnRunVerification";
            this.btnRunVerification.Size = new System.Drawing.Size(188, 56);
            this.btnRunVerification.TabIndex = 2;
            this.btnRunVerification.Text = "Weryfikuj";
            this.btnRunVerification.UseVisualStyleBackColor = false;
            this.btnRunVerification.Click += new System.EventHandler(this.BtnRunVerification_Click);
            // 
            // lblDistanceTitle
            // 
            this.lblDistanceTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDistanceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblDistanceTitle.Location = new System.Drawing.Point(20, 142);
            this.lblDistanceTitle.Name = "lblDistanceTitle";
            this.lblDistanceTitle.Size = new System.Drawing.Size(200, 37);
            this.lblDistanceTitle.TabIndex = 3;
            this.lblDistanceTitle.Text = "Dystans DTW:";
            this.lblDistanceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDistanceValue
            // 
            this.lblDistanceValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDistanceValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblDistanceValue.Location = new System.Drawing.Point(226, 129);
            this.lblDistanceValue.Name = "lblDistanceValue";
            this.lblDistanceValue.Size = new System.Drawing.Size(107, 72);
            this.lblDistanceValue.TabIndex = 4;
            this.lblDistanceValue.Text = "—";
            this.lblDistanceValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMatchTitle
            // 
            this.lblMatchTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMatchTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblMatchTitle.Location = new System.Drawing.Point(348, 139);
            this.lblMatchTitle.Name = "lblMatchTitle";
            this.lblMatchTitle.Size = new System.Drawing.Size(283, 40);
            this.lblMatchTitle.TabIndex = 5;
            this.lblMatchTitle.Text = "Procent dopasowania:";
            this.lblMatchTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMatchValue
            // 
            this.lblMatchValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMatchValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblMatchValue.Location = new System.Drawing.Point(656, 129);
            this.lblMatchValue.Name = "lblMatchValue";
            this.lblMatchValue.Size = new System.Drawing.Size(209, 72);
            this.lblMatchValue.TabIndex = 6;
            this.lblMatchValue.Text = "—";
            this.lblMatchValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDecisionValue
            // 
            this.lblDecisionValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblDecisionValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblDecisionValue.Location = new System.Drawing.Point(204, 224);
            this.lblDecisionValue.Name = "lblDecisionValue";
            this.lblDecisionValue.Size = new System.Drawing.Size(472, 115);
            this.lblDecisionValue.TabIndex = 10;
            this.lblDecisionValue.Text = "OCZEKIWANIE";
            this.lblDecisionValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // plotTestMfcc
            // 
            this.plotTestMfcc.Location = new System.Drawing.Point(966, 43);
            this.plotTestMfcc.Margin = new System.Windows.Forms.Padding(6);
            this.plotTestMfcc.Name = "plotTestMfcc";
            this.plotTestMfcc.Size = new System.Drawing.Size(725, 429);
            this.plotTestMfcc.TabIndex = 11;
            // 
            // plotRefMfcc
            // 
            this.plotRefMfcc.Location = new System.Drawing.Point(966, 484);
            this.plotRefMfcc.Margin = new System.Windows.Forms.Padding(6);
            this.plotRefMfcc.Name = "plotRefMfcc";
            this.plotRefMfcc.Size = new System.Drawing.Size(725, 444);
            this.plotRefMfcc.TabIndex = 12;
            // 
            // grpParams
            // 
            this.grpParams.Controls.Add(this.chkVad);
            this.grpParams.Controls.Add(this.chkDelta);
            this.grpParams.Controls.Add(this.lblStaticW);
            this.grpParams.Controls.Add(this.nudStaticW);
            this.grpParams.Controls.Add(this.lblDeltaW);
            this.grpParams.Controls.Add(this.nudDeltaW);
            this.grpParams.Controls.Add(this.lblDeltaDeltaW);
            this.grpParams.Controls.Add(this.nudDeltaDeltaW);
            this.grpParams.Controls.Add(this.btnRefresh);
            this.grpParams.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpParams.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.grpParams.Location = new System.Drawing.Point(12, 895);
            this.grpParams.Name = "grpParams";
            this.grpParams.Size = new System.Drawing.Size(890, 160);
            this.grpParams.TabIndex = 3;
            this.grpParams.TabStop = false;
            this.grpParams.Text = "Parametry Ekstrakcji i DTW";
            // 
            // chkVad
            // 
            this.chkVad.AutoSize = true;
            this.chkVad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkVad.Location = new System.Drawing.Point(20, 45);
            this.chkVad.Name = "chkVad";
            this.chkVad.Size = new System.Drawing.Size(160, 27);
            this.chkVad.TabIndex = 0;
            this.chkVad.Text = "Usuń ciszę (VAD)";
            this.chkVad.UseVisualStyleBackColor = true;
            this.chkVad.CheckedChanged += new System.EventHandler(this.ChkVad_CheckedChanged);
            // 
            // chkDelta
            // 
            this.chkDelta.AutoSize = true;
            this.chkDelta.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDelta.Location = new System.Drawing.Point(20, 95);
            this.chkDelta.Name = "chkDelta";
            this.chkDelta.Size = new System.Drawing.Size(285, 27);
            this.chkDelta.TabIndex = 1;
            this.chkDelta.Text = "Dołącz cechy dynamiczne (Δ, ΔΔ)";
            this.chkDelta.UseVisualStyleBackColor = true;
            this.chkDelta.CheckedChanged += new System.EventHandler(this.ChkDelta_CheckedChanged);
            // 
            // lblStaticW
            // 
            this.lblStaticW.AutoSize = true;
            this.lblStaticW.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStaticW.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblStaticW.Location = new System.Drawing.Point(300, 35);
            this.lblStaticW.Name = "lblStaticW";
            this.lblStaticW.Size = new System.Drawing.Size(199, 23);
            this.lblStaticW.TabIndex = 2;
            this.lblStaticW.Text = "Waga Statyczna (c1-c13):";
            // 
            // nudStaticW
            // 
            this.nudStaticW.DecimalPlaces = 2;
            this.nudStaticW.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudStaticW.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudStaticW.Location = new System.Drawing.Point(540, 33);
            this.nudStaticW.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudStaticW.Name = "nudStaticW";
            this.nudStaticW.Size = new System.Drawing.Size(70, 30);
            this.nudStaticW.TabIndex = 3;
            this.nudStaticW.ValueChanged += new System.EventHandler(this.NudStaticW_ValueChanged);
            // 
            // lblDeltaW
            // 
            this.lblDeltaW.AutoSize = true;
            this.lblDeltaW.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDeltaW.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblDeltaW.Location = new System.Drawing.Point(300, 75);
            this.lblDeltaW.Name = "lblDeltaW";
            this.lblDeltaW.Size = new System.Drawing.Size(128, 23);
            this.lblDeltaW.TabIndex = 4;
            this.lblDeltaW.Text = "Waga Delta (Δ):";
            // 
            // nudDeltaW
            // 
            this.nudDeltaW.DecimalPlaces = 2;
            this.nudDeltaW.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudDeltaW.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudDeltaW.Location = new System.Drawing.Point(540, 73);
            this.nudDeltaW.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudDeltaW.Name = "nudDeltaW";
            this.nudDeltaW.Size = new System.Drawing.Size(70, 30);
            this.nudDeltaW.TabIndex = 5;
            this.nudDeltaW.ValueChanged += new System.EventHandler(this.NudDeltaW_ValueChanged);
            // 
            // lblDeltaDeltaW
            // 
            this.lblDeltaDeltaW.AutoSize = true;
            this.lblDeltaDeltaW.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDeltaDeltaW.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblDeltaDeltaW.Location = new System.Drawing.Point(300, 115);
            this.lblDeltaDeltaW.Name = "lblDeltaDeltaW";
            this.lblDeltaDeltaW.Size = new System.Drawing.Size(186, 23);
            this.lblDeltaDeltaW.TabIndex = 6;
            this.lblDeltaDeltaW.Text = "Waga Delta-Delta (ΔΔ):";
            // 
            // nudDeltaDeltaW
            // 
            this.nudDeltaDeltaW.DecimalPlaces = 2;
            this.nudDeltaDeltaW.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudDeltaDeltaW.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudDeltaDeltaW.Location = new System.Drawing.Point(540, 113);
            this.nudDeltaDeltaW.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudDeltaDeltaW.Name = "nudDeltaDeltaW";
            this.nudDeltaDeltaW.Size = new System.Drawing.Size(70, 30);
            this.nudDeltaDeltaW.TabIndex = 7;
            this.nudDeltaDeltaW.ValueChanged += new System.EventHandler(this.NudDeltaDeltaW_ValueChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(620, 35);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(250, 100);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Zastosuj i odśwież bazę";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1721, 1080);
            this.Controls.Add(this.plotTestMfcc);
            this.Controls.Add(this.plotRefMfcc);
            this.Controls.Add(this.grpReferenceBase);
            this.Controls.Add(this.grpVerification);
            this.Controls.Add(this.grpResults);
            this.Controls.Add(this.grpParams);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(950, 780);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Weryfikacja Mówcy — MFCC + DTW";
            this.grpReferenceBase.ResumeLayout(false);
            this.grpVerification.ResumeLayout(false);
            this.grpResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).EndInit();
            this.grpParams.ResumeLayout(false);
            this.grpParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStaticW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeltaW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeltaDeltaW)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReferenceBase;
        private System.Windows.Forms.Button btnLoadReference;
        private System.Windows.Forms.Button btnClearReference;
        private System.Windows.Forms.Label lblReferenceCount;
        private System.Windows.Forms.ListBox lstReferenceFiles;

        private System.Windows.Forms.GroupBox grpVerification;
        private System.Windows.Forms.Button btnLoadTestFile;
        private System.Windows.Forms.Label lblTestFileName;
        private System.Windows.Forms.Label lblTestFileInfo;

        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.Label lblThresholdTitle;
        private System.Windows.Forms.NumericUpDown nudThreshold;
        private System.Windows.Forms.Button btnRunVerification;
        private System.Windows.Forms.Label lblDistanceTitle;
        private System.Windows.Forms.Label lblDistanceValue;
        private System.Windows.Forms.Label lblMatchTitle;
        private System.Windows.Forms.Label lblMatchValue;
        private System.Windows.Forms.Label lblDecisionValue;
        private ScottPlot.FormsPlot plotTestMfcc;
        private ScottPlot.FormsPlot plotRefMfcc;

        private System.Windows.Forms.GroupBox grpParams;
        private System.Windows.Forms.CheckBox chkVad;
        private System.Windows.Forms.CheckBox chkDelta;
        private System.Windows.Forms.Label lblStaticW;
        private System.Windows.Forms.NumericUpDown nudStaticW;
        private System.Windows.Forms.Label lblDeltaW;
        private System.Windows.Forms.NumericUpDown nudDeltaW;
        private System.Windows.Forms.Label lblDeltaDeltaW;
        private System.Windows.Forms.NumericUpDown nudDeltaDeltaW;
        private System.Windows.Forms.Button btnRefresh;
    }
}
