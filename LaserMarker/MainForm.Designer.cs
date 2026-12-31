namespace LaserMarker
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            notifyIcon = new NotifyIcon(components);
            contextMenu = new ContextMenuStrip(components);
            openSettingsFrom = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            toggleMarkerStatus = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            exitApplication = new ToolStripMenuItem();
            contextMenu.SuspendLayout();
            SuspendLayout();
            // 
            // notifyIcon
            // 
            notifyIcon.ContextMenuStrip = contextMenu;
            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Text = "LaserMarker";
            notifyIcon.Visible = true;
            // 
            // contextMenu
            // 
            contextMenu.Items.AddRange(new ToolStripItem[] { openSettingsFrom, toolStripSeparator1, toggleMarkerStatus, toolStripSeparator2, exitApplication });
            contextMenu.Name = "contextMenuStrip1";
            contextMenu.ShowCheckMargin = true;
            contextMenu.ShowImageMargin = false;
            contextMenu.Size = new Size(181, 104);
            // 
            // openSettingsFrom
            // 
            openSettingsFrom.Name = "openSettingsFrom";
            openSettingsFrom.Size = new Size(180, 22);
            openSettingsFrom.Text = "設定";
            openSettingsFrom.Click += openSettingsFrom_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(177, 6);
            // 
            // toggleMarkerStatus
            // 
            toggleMarkerStatus.CheckOnClick = true;
            toggleMarkerStatus.Name = "toggleMarkerStatus";
            toggleMarkerStatus.Size = new Size(180, 22);
            toggleMarkerStatus.Text = "マーカー";
            toggleMarkerStatus.Click += toggleMarkerStatus_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(177, 6);
            // 
            // exitApplication
            // 
            exitApplication.Name = "exitApplication";
            exitApplication.Size = new Size(180, 22);
            exitApplication.Text = "終了";
            exitApplication.Click += exitApplication_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 261);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            contextMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private NotifyIcon notifyIcon;
        private ContextMenuStrip contextMenu;
        private ToolStripMenuItem openSettingsFrom;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem toggleMarkerStatus;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem exitApplication;
    }
}
