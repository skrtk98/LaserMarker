namespace LaserMarker
{
    partial class SettingsForm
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
            lblHotkey = new Label();
            txtHotkey = new TextBox();
            btnLeftColor = new Button();
            lblSize = new Label();
            btnOK = new Button();
            btnCancel = new Button();
            btnSetHotkey = new Button();
            pnlLeftPreview = new Panel();
            numFadeDelay = new NumericUpDown();
            lblFadeDelay = new Label();
            numFadeDuration = new NumericUpDown();
            lblFadeDuration = new Label();
            trkSize = new TrackBar();
            lblAlpha = new Label();
            trkAlpha = new TrackBar();
            numSize = new NumericUpDown();
            numAlpha = new NumericUpDown();
            grpHotkey = new GroupBox();
            grpMarker = new GroupBox();
            chkFadePerStroke = new CheckBox();
            chkPassThroughMouseScroll = new CheckBox();
            splitContainer3 = new SplitContainer();
            lblLeftPreview = new Label();
            btnRightColor = new Button();
            pnlRightPreview = new Panel();
            lblRightPreview = new Label();
            splitContainer2 = new SplitContainer();
            splitContainer1 = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)numFadeDelay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFadeDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkAlpha).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAlpha).BeginInit();
            grpHotkey.SuspendLayout();
            grpMarker.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // lblHotkey
            // 
            lblHotkey.AutoSize = true;
            lblHotkey.Location = new Point(6, 26);
            lblHotkey.Name = "lblHotkey";
            lblHotkey.Size = new Size(97, 15);
            lblHotkey.TabIndex = 0;
            lblHotkey.Text = "有効/無効の切替:";
            // 
            // txtHotkey
            // 
            txtHotkey.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHotkey.Location = new Point(109, 22);
            txtHotkey.Name = "txtHotkey";
            txtHotkey.ReadOnly = true;
            txtHotkey.Size = new Size(365, 23);
            txtHotkey.TabIndex = 1;
            // 
            // btnLeftColor
            // 
            btnLeftColor.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLeftColor.Location = new Point(189, 6);
            btnLeftColor.Name = "btnLeftColor";
            btnLeftColor.Size = new Size(80, 23);
            btnLeftColor.TabIndex = 5;
            btnLeftColor.Text = "色を選択";
            btnLeftColor.UseVisualStyleBackColor = true;
            btnLeftColor.Click += btnLeftColor_Click;
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(3, 5);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(38, 15);
            lblSize.TabIndex = 6;
            lblSize.Text = "サイズ:";
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(406, 376);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(80, 23);
            btnOK.TabIndex = 8;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(492, 376);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 23);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "キャンセル";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSetHotkey
            // 
            btnSetHotkey.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetHotkey.Location = new Point(480, 22);
            btnSetHotkey.Name = "btnSetHotkey";
            btnSetHotkey.Size = new Size(80, 23);
            btnSetHotkey.TabIndex = 10;
            btnSetHotkey.Text = "変更";
            btnSetHotkey.UseVisualStyleBackColor = true;
            btnSetHotkey.Click += btnSetHotkey_Click;
            btnSetHotkey.KeyDown += btnSetHotkey_KeyDown;
            // 
            // pnlLeftPreview
            // 
            pnlLeftPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlLeftPreview.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftPreview.Location = new Point(3, 35);
            pnlLeftPreview.Name = "pnlLeftPreview";
            pnlLeftPreview.Size = new Size(266, 85);
            pnlLeftPreview.TabIndex = 12;
            pnlLeftPreview.Paint += pnlLeftPreview_Paint;
            // 
            // numFadeDelay
            // 
            numFadeDelay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numFadeDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numFadeDelay.Location = new Point(189, 3);
            numFadeDelay.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numFadeDelay.Name = "numFadeDelay";
            numFadeDelay.Size = new Size(80, 23);
            numFadeDelay.TabIndex = 13;
            numFadeDelay.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            numFadeDelay.ValueChanged += numFadeDelay_ValueChanged;
            // 
            // lblFadeDelay
            // 
            lblFadeDelay.AutoSize = true;
            lblFadeDelay.Location = new Point(3, 5);
            lblFadeDelay.Name = "lblFadeDelay";
            lblFadeDelay.Size = new Size(115, 15);
            lblFadeDelay.TabIndex = 14;
            lblFadeDelay.Text = "フェード開始待機 (ms):";
            // 
            // numFadeDuration
            // 
            numFadeDuration.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numFadeDuration.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numFadeDuration.Location = new Point(189, 3);
            numFadeDuration.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numFadeDuration.Name = "numFadeDuration";
            numFadeDuration.Size = new Size(80, 23);
            numFadeDuration.TabIndex = 15;
            numFadeDuration.Value = new decimal(new int[] { 500, 0, 0, 0 });
            numFadeDuration.ValueChanged += numFadeDuration_ValueChanged;
            // 
            // lblFadeDuration
            // 
            lblFadeDuration.AutoSize = true;
            lblFadeDuration.Location = new Point(3, 5);
            lblFadeDuration.Name = "lblFadeDuration";
            lblFadeDuration.Size = new Size(91, 15);
            lblFadeDuration.TabIndex = 16;
            lblFadeDuration.Text = "フェード時間 (ms):";
            // 
            // trkSize
            // 
            trkSize.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            trkSize.Location = new Point(3, 32);
            trkSize.Maximum = 50;
            trkSize.Minimum = 10;
            trkSize.Name = "trkSize";
            trkSize.Size = new Size(266, 45);
            trkSize.TabIndex = 18;
            trkSize.TickStyle = TickStyle.Both;
            trkSize.Value = 10;
            trkSize.ValueChanged += trkSize_ValueChanged;
            // 
            // lblAlpha
            // 
            lblAlpha.AutoSize = true;
            lblAlpha.Location = new Point(3, 5);
            lblAlpha.Name = "lblAlpha";
            lblAlpha.Size = new Size(58, 15);
            lblAlpha.TabIndex = 20;
            lblAlpha.Text = "不透明度:";
            // 
            // trkAlpha
            // 
            trkAlpha.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            trkAlpha.LargeChange = 16;
            trkAlpha.Location = new Point(3, 34);
            trkAlpha.Maximum = 255;
            trkAlpha.Minimum = 1;
            trkAlpha.Name = "trkAlpha";
            trkAlpha.Size = new Size(266, 45);
            trkAlpha.TabIndex = 22;
            trkAlpha.TickFrequency = 16;
            trkAlpha.TickStyle = TickStyle.Both;
            trkAlpha.Value = 255;
            trkAlpha.ValueChanged += trackBar1_ValueChanged;
            // 
            // numSize
            // 
            numSize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numSize.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            numSize.Location = new Point(189, 3);
            numSize.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numSize.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numSize.Name = "numSize";
            numSize.Size = new Size(80, 23);
            numSize.TabIndex = 19;
            numSize.Value = new decimal(new int[] { 10, 0, 0, 0 });
            numSize.ValueChanged += numSize_ValueChanged;
            // 
            // numAlpha
            // 
            numAlpha.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numAlpha.Increment = new decimal(new int[] { 16, 0, 0, 0 });
            numAlpha.Location = new Point(189, 3);
            numAlpha.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            numAlpha.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAlpha.Name = "numAlpha";
            numAlpha.Size = new Size(80, 23);
            numAlpha.TabIndex = 23;
            numAlpha.Value = new decimal(new int[] { 255, 0, 0, 0 });
            numAlpha.ValueChanged += numAlpha_ValueChanged;
            // 
            // grpHotkey
            // 
            grpHotkey.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpHotkey.Controls.Add(lblHotkey);
            grpHotkey.Controls.Add(txtHotkey);
            grpHotkey.Controls.Add(btnSetHotkey);
            grpHotkey.Location = new Point(12, 12);
            grpHotkey.Name = "grpHotkey";
            grpHotkey.Size = new Size(560, 53);
            grpHotkey.TabIndex = 24;
            grpHotkey.TabStop = false;
            grpHotkey.Text = "ホットキー";
            // 
            // grpMarker
            // 
            grpMarker.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpMarker.Controls.Add(chkPassThroughMouseScroll);
            grpMarker.Controls.Add(chkFadePerStroke);
            grpMarker.Controls.Add(splitContainer3);
            grpMarker.Controls.Add(splitContainer2);
            grpMarker.Controls.Add(splitContainer1);
            grpMarker.Location = new Point(12, 71);
            grpMarker.Name = "grpMarker";
            grpMarker.Size = new Size(560, 299);
            grpMarker.TabIndex = 25;
            grpMarker.TabStop = false;
            grpMarker.Text = "マーカー";
            // 
            // chkFadePerStroke
            // 
            chkFadePerStroke.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            chkFadePerStroke.AutoSize = true;
            chkFadePerStroke.Location = new Point(409, 274);
            chkFadePerStroke.Name = "chkFadePerStroke";
            chkFadePerStroke.Size = new Size(145, 19);
            chkFadePerStroke.TabIndex = 17;
            chkFadePerStroke.Text = "ストロークごとにフェードする";
            chkFadePerStroke.UseVisualStyleBackColor = true;
            chkFadePerStroke.CheckedChanged += chkFadePerStroke_CheckedChanged;
            // 
            // chkPassThroughMouseScroll
            // 
            chkPassThroughMouseScroll.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkPassThroughMouseScroll.AutoSize = true;
            chkPassThroughMouseScroll.Location = new Point(9, 274);
            chkPassThroughMouseScroll.Name = "chkPassThroughMouseScroll";
            chkPassThroughMouseScroll.Size = new Size(215, 19);
            chkPassThroughMouseScroll.TabIndex = 16;
            chkPassThroughMouseScroll.Text = "スクロールを背後のウィンドウに透過する";
            chkPassThroughMouseScroll.UseVisualStyleBackColor = true;
            chkPassThroughMouseScroll.CheckedChanged += chkPassThroughMouseScroll_CheckedChanged;
            // 
            // splitContainer3
            // 
            splitContainer3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainer3.Location = new Point(6, 22);
            splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(lblLeftPreview);
            splitContainer3.Panel1.Controls.Add(pnlLeftPreview);
            splitContainer3.Panel1.Controls.Add(btnLeftColor);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(btnRightColor);
            splitContainer3.Panel2.Controls.Add(pnlRightPreview);
            splitContainer3.Panel2.Controls.Add(lblRightPreview);
            splitContainer3.Size = new Size(548, 123);
            splitContainer3.SplitterDistance = 272;
            splitContainer3.TabIndex = 16;
            // 
            // lblLeftPreview
            // 
            lblLeftPreview.AutoSize = true;
            lblLeftPreview.Location = new Point(3, 0);
            lblLeftPreview.Name = "lblLeftPreview";
            lblLeftPreview.Size = new Size(63, 15);
            lblLeftPreview.TabIndex = 13;
            lblLeftPreview.Text = "左プレビュー:";
            // 
            // btnRightColor
            // 
            btnRightColor.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRightColor.Location = new Point(189, 6);
            btnRightColor.Name = "btnRightColor";
            btnRightColor.Size = new Size(80, 23);
            btnRightColor.TabIndex = 14;
            btnRightColor.Text = "色を選択";
            btnRightColor.UseVisualStyleBackColor = true;
            btnRightColor.Click += btnRightColor_Click;
            // 
            // pnlRightPreview
            // 
            pnlRightPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlRightPreview.BorderStyle = BorderStyle.FixedSingle;
            pnlRightPreview.Location = new Point(3, 35);
            pnlRightPreview.Name = "pnlRightPreview";
            pnlRightPreview.Size = new Size(266, 85);
            pnlRightPreview.TabIndex = 17;
            pnlRightPreview.Paint += pnlRightPreview_Paint;
            // 
            // lblRightPreview
            // 
            lblRightPreview.AutoSize = true;
            lblRightPreview.Location = new Point(3, 0);
            lblRightPreview.Name = "lblRightPreview";
            lblRightPreview.Size = new Size(63, 15);
            lblRightPreview.TabIndex = 17;
            lblRightPreview.Text = "右プレビュー:";
            // 
            // splitContainer2
            // 
            splitContainer2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainer2.Location = new Point(6, 238);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(numFadeDelay);
            splitContainer2.Panel1.Controls.Add(lblFadeDelay);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(numFadeDuration);
            splitContainer2.Panel2.Controls.Add(lblFadeDuration);
            splitContainer2.Size = new Size(548, 30);
            splitContainer2.SplitterDistance = 272;
            splitContainer2.TabIndex = 15;
            // 
            // splitContainer1
            // 
            splitContainer1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainer1.Location = new Point(6, 151);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(lblSize);
            splitContainer1.Panel1.Controls.Add(numSize);
            splitContainer1.Panel1.Controls.Add(trkSize);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(numAlpha);
            splitContainer1.Panel2.Controls.Add(trkAlpha);
            splitContainer1.Panel2.Controls.Add(lblAlpha);
            splitContainer1.Size = new Size(548, 81);
            splitContainer1.SplitterDistance = 272;
            splitContainer1.TabIndex = 14;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(584, 411);
            Controls.Add(grpMarker);
            Controls.Add(grpHotkey);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "設定";
            Load += SettingsForm_Load;
            KeyDown += btnSetHotkey_KeyDown;
            ((System.ComponentModel.ISupportInitialize)numFadeDelay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFadeDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkAlpha).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAlpha).EndInit();
            grpHotkey.ResumeLayout(false);
            grpHotkey.PerformLayout();
            grpMarker.ResumeLayout(false);
            grpMarker.PerformLayout();
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel1.PerformLayout();
            splitContainer3.Panel2.ResumeLayout(false);
            splitContainer3.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHotkey;
        private TextBox txtHotkey;
        private Button btnLeftColor;
        private Label lblSize;
        private Button btnOK;
        private Button btnCancel;
        private Button btnSetHotkey;
        private Panel pnlLeftPreview;
        private NumericUpDown numFadeDelay;
        private Label lblFadeDelay;
        private NumericUpDown numFadeDuration;
        private Label lblFadeDuration;
        private TrackBar trkSize;
        private Label lblAlpha;
        private TrackBar trkAlpha;
        private NumericUpDown numSize;
        private NumericUpDown numAlpha;
        private GroupBox grpHotkey;
        private GroupBox grpMarker;
        private SplitContainer splitContainer1;
        private Label lblLeftPreview;
        private SplitContainer splitContainer2;
        private SplitContainer splitContainer3;
        private Label lblRightPreview;
        private Panel pnlRightPreview;
        private Button btnRightColor;
        private CheckBox chkFadePerStroke;
        private CheckBox chkPassThroughMouseScroll;
    }
}