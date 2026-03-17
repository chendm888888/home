/******************************************************************************
*
*                            个人AI助手系统(CDMClaw) V1.0
*
*           Copyright (C) 2023-2028, SHENZHEN KINGDOM Co., Ltd.
*
*                             All Rights Reserved.
*
* ===========================================================================
*
* 文 件 名：AgentSettingsDialog.Designer.cs
* 模块名称：Agent设置对话框设计器
* 功能说明：AI Agent设置对话框布局设计
* 作    者：AI Assistant
* 创建日期：2026-03-10
* 版 本 号：1.0
* 错 误 号：
* 修改历史：
*
* 修改日期       姓名            内容
* ---------------------------------------------------------------------------
* 2026-03-10    AI Assistant     初试版本
*
******************************************************************************/

namespace CDMClaw.Windows
{
    partial class AgentSettingsDialog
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.agentListView = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.agentDetailPanel = new System.Windows.Forms.Panel();
            this.lblAgentName = new System.Windows.Forms.Label();
            this.txtAgentName = new System.Windows.Forms.TextBox();
            this.lblAgentType = new System.Windows.Forms.Label();
            this.cmbAgentType = new System.Windows.Forms.ComboBox();
            this.lblApiKey = new System.Windows.Forms.Label();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.lblApiEndpoint = new System.Windows.Forms.Label();
            this.txtApiEndpoint = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblMaxTokens = new System.Windows.Forms.Label();
            this.numMaxTokens = new System.Windows.Forms.NumericUpDown();
            this.lblTemperature = new System.Windows.Forms.Label();
            this.numTemperature = new System.Windows.Forms.NumericUpDown();
            this.chkEnabled = new System.Windows.Forms.CheckBox();
            this.numPriority = new System.Windows.Forms.NumericUpDown();
            this.lblPriority = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.agentDetailPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxTokens)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTemperature)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriority)).BeginInit();
            this.SuspendLayout();
            //
            // splitContainer1
            //
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            //
            // splitContainer1.Panel1
            //
            this.splitContainer1.Panel1.Controls.Add(this.agentListView);
            this.splitContainer1.Panel1MinSize = 300;
            //
            // splitContainer1.Panel2
            //
            this.splitContainer1.Panel2.Controls.Add(this.agentDetailPanel);
            this.splitContainer1.Size = new System.Drawing.Size(800, 500);
            this.splitContainer1.SplitterDistance = 300;
            this.splitContainer1.TabIndex = 0;
            //
            // agentListView
            //
            this.agentListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.agentListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.agentListView.FullRowSelect = true;
            this.agentListView.HideSelection = false;
            this.agentListView.Location = new System.Drawing.Point(0, 0);
            this.agentListView.Name = "agentListView";
            this.agentListView.Size = new System.Drawing.Size(300, 500);
            this.agentListView.TabIndex = 0;
            this.agentListView.UseCompatibleStateImageBehavior = false;
            this.agentListView.View = System.Windows.Forms.View.Details;
            this.agentListView.SelectedIndexChanged += new System.EventHandler(this.AgentListView_SelectedIndexChanged);
            //
            // columnHeader1
            //
            this.columnHeader1.Text = "名称";
            this.columnHeader1.Width = 100;
            //
            // columnHeader2
            //
            this.columnHeader2.Text = "类型";
            this.columnHeader2.Width = 80;
            //
            // columnHeader3
            //
            this.columnHeader3.Text = "状态";
            this.columnHeader3.Width = 80;
            //
            // agentDetailPanel
            //
            this.agentDetailPanel.Controls.Add(this.btnClose);
            this.agentDetailPanel.Controls.Add(this.btnTestConnection);
            this.agentDetailPanel.Controls.Add(this.btnSave);
            this.agentDetailPanel.Controls.Add(this.btnDelete);
            this.agentDetailPanel.Controls.Add(this.btnEdit);
            this.agentDetailPanel.Controls.Add(this.btnAdd);
            this.agentDetailPanel.Controls.Add(this.lblPriority);
            this.agentDetailPanel.Controls.Add(this.numPriority);
            this.agentDetailPanel.Controls.Add(this.chkEnabled);
            this.agentDetailPanel.Controls.Add(this.numTemperature);
            this.agentDetailPanel.Controls.Add(this.lblTemperature);
            this.agentDetailPanel.Controls.Add(this.numMaxTokens);
            this.agentDetailPanel.Controls.Add(this.lblMaxTokens);
            this.agentDetailPanel.Controls.Add(this.txtModel);
            this.agentDetailPanel.Controls.Add(this.lblModel);
            this.agentDetailPanel.Controls.Add(this.txtApiEndpoint);
            this.agentDetailPanel.Controls.Add(this.lblApiEndpoint);
            this.agentDetailPanel.Controls.Add(this.txtApiKey);
            this.agentDetailPanel.Controls.Add(this.lblApiKey);
            this.agentDetailPanel.Controls.Add(this.cmbAgentType);
            this.agentDetailPanel.Controls.Add(this.lblAgentType);
            this.agentDetailPanel.Controls.Add(this.txtAgentName);
            this.agentDetailPanel.Controls.Add(this.lblAgentName);
            this.agentDetailPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.agentDetailPanel.Location = new System.Drawing.Point(0, 0);
            this.agentDetailPanel.Name = "agentDetailPanel";
            this.agentDetailPanel.Size = new System.Drawing.Size(496, 500);
            this.agentDetailPanel.TabIndex = 0;
            //
            // lblAgentName
            //
            this.lblAgentName.AutoSize = true;
            this.lblAgentName.Location = new System.Drawing.Point(20, 20);
            this.lblAgentName.Name = "lblAgentName";
            this.lblAgentName.Size = new System.Drawing.Size(56, 17);
            this.lblAgentName.TabIndex = 0;
            this.lblAgentName.Text = "Agent名称:";
            //
            // txtAgentName
            //
            this.txtAgentName.Location = new System.Drawing.Point(100, 17);
            this.txtAgentName.Name = "txtAgentName";
            this.txtAgentName.Size = new System.Drawing.Size(200, 23);
            this.txtAgentName.TabIndex = 1;
            //
            // lblAgentType
            //
            this.lblAgentType.AutoSize = true;
            this.lblAgentType.Location = new System.Drawing.Point(20, 50);
            this.lblAgentType.Name = "lblAgentType";
            this.lblAgentType.Size = new System.Drawing.Size(56, 17);
            this.lblAgentType.TabIndex = 2;
            this.lblAgentType.Text = "Agent类型:";
            //
            // cmbAgentType
            //
            this.cmbAgentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAgentType.FormattingEnabled = true;
            this.cmbAgentType.Items.AddRange(new object[] {
            "Claude",
            "OpenAI",
            "Local",
            "CodebuddyCLI",
            "QoderCLI"});
            this.cmbAgentType.Location = new System.Drawing.Point(100, 47);
            this.cmbAgentType.Name = "cmbAgentType";
            this.cmbAgentType.Size = new System.Drawing.Size(150, 25);
            this.cmbAgentType.TabIndex = 3;
            //
            // lblApiKey
            //
            this.lblApiKey.AutoSize = true;
            this.lblApiKey.Location = new System.Drawing.Point(20, 80);
            this.lblApiKey.Name = "lblApiKey";
            this.lblApiKey.Size = new System.Drawing.Size(56, 17);
            this.lblApiKey.TabIndex = 4;
            this.lblApiKey.Text = "API密钥:";
            //
            // txtApiKey
            //
            this.txtApiKey.Location = new System.Drawing.Point(100, 77);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.PasswordChar = '*';
            this.txtApiKey.Size = new System.Drawing.Size(300, 23);
            this.txtApiKey.TabIndex = 5;
            //
            // lblApiEndpoint
            //
            this.lblApiEndpoint.AutoSize = true;
            this.lblApiEndpoint.Location = new System.Drawing.Point(20, 110);
            this.lblApiEndpoint.Name = "lblApiEndpoint";
            this.lblApiEndpoint.Size = new System.Drawing.Size(68, 17);
            this.lblApiEndpoint.TabIndex = 6;
            this.lblApiEndpoint.Text = "API端点URL:";
            //
            // txtApiEndpoint
            //
            this.txtApiEndpoint.Location = new System.Drawing.Point(100, 107);
            this.txtApiEndpoint.Name = "txtApiEndpoint";
            this.txtApiEndpoint.Size = new System.Drawing.Size(300, 23);
            this.txtApiEndpoint.TabIndex = 7;
            //
            // lblModel
            //
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(20, 140);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(56, 17);
            this.lblModel.TabIndex = 8;
            this.lblModel.Text = "模型名称:";
            //
            // txtModel
            //
            this.txtModel.Location = new System.Drawing.Point(100, 137);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(200, 23);
            this.txtModel.TabIndex = 9;
            //
            // lblMaxTokens
            //
            this.lblMaxTokens.AutoSize = true;
            this.lblMaxTokens.Location = new System.Drawing.Point(20, 170);
            this.lblMaxTokens.Name = "lblMaxTokens";
            this.lblMaxTokens.Size = new System.Drawing.Size(68, 17);
            this.lblMaxTokens.TabIndex = 10;
            this.lblMaxTokens.Text = "最大Token数:";
            //
            // numMaxTokens
            //
            this.numMaxTokens.Location = new System.Drawing.Point(100, 168);
            this.numMaxTokens.Maximum = new decimal(new int[] {
            131072,
            0,
            0,
            0});
            this.numMaxTokens.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMaxTokens.Name = "numMaxTokens";
            this.numMaxTokens.Size = new System.Drawing.Size(120, 23);
            this.numMaxTokens.TabIndex = 11;
            this.numMaxTokens.Value = new decimal(new int[] {
            4096,
            0,
            0,
            0});
            //
            // lblTemperature
            //
            this.lblTemperature.AutoSize = true;
            this.lblTemperature.Location = new System.Drawing.Point(20, 200);
            this.lblTemperature.Name = "lblTemperature";
            this.lblTemperature.Size = new System.Drawing.Size(68, 17);
            this.lblTemperature.TabIndex = 12;
            this.lblTemperature.Text = "温度参数:";
            //
            // numTemperature
            //
            this.numTemperature.DecimalPlaces = 1;
            this.numTemperature.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numTemperature.Location = new System.Drawing.Point(100, 198);
            this.numTemperature.Maximum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numTemperature.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numTemperature.Name = "numTemperature";
            this.numTemperature.Size = new System.Drawing.Size(120, 23);
            this.numTemperature.TabIndex = 13;
            this.numTemperature.Value = new decimal(new int[] {
            7,
            0,
            0,
            65536});
            //
            // chkEnabled
            //
            this.chkEnabled.AutoSize = true;
            this.chkEnabled.Checked = true;
            this.chkEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEnabled.Location = new System.Drawing.Point(100, 230);
            this.chkEnabled.Name = "chkEnabled";
            this.chkEnabled.Size = new System.Drawing.Size(68, 21);
            this.chkEnabled.TabIndex = 14;
            this.chkEnabled.Text = "启用";
            this.chkEnabled.UseVisualStyleBackColor = true;
            //
            // numPriority
            //
            this.numPriority.Location = new System.Drawing.Point(100, 257);
            this.numPriority.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numPriority.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPriority.Name = "numPriority";
            this.numPriority.Size = new System.Drawing.Size(120, 23);
            this.numPriority.TabIndex = 15;
            this.numPriority.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            //
            // lblPriority
            //
            this.lblPriority.AutoSize = true;
            this.lblPriority.Location = new System.Drawing.Point(20, 260);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(56, 17);
            this.lblPriority.TabIndex = 16;
            this.lblPriority.Text = "优先级:";
            //
            // btnAdd
            //
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(20, 310);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(85, 30);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "新增";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnEdit
            //
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(173)))), ((int)(((byte)(78)))));
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(115, 310);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(85, 30);
            this.btnEdit.TabIndex = 18;
            this.btnEdit.Text = "编辑";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(210, 310);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(85, 30);
            this.btnDelete.TabIndex = 19;
            this.btnDelete.Text = "删除";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(315, 310);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 30);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnTestConnection
            //
            this.btnTestConnection.Location = new System.Drawing.Point(20, 350);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(120, 30);
            this.btnTestConnection.TabIndex = 21;
            this.btnTestConnection.Text = "测试连接";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            //
            // btnClose
            //
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(315, 350);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(85, 30);
            this.btnClose.TabIndex = 22;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // AgentSettingsDialog
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AgentSettingsDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AI Agent 设置";
            this.Load += new System.EventHandler(this.AgentSettingsDialog_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.agentDetailPanel.ResumeLayout(false);
            this.agentDetailPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxTokens)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTemperature)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriority)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListView agentListView;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Panel agentDetailPanel;
        private System.Windows.Forms.Label lblAgentName;
        private System.Windows.Forms.TextBox txtAgentName;
        private System.Windows.Forms.Label lblAgentType;
        private System.Windows.Forms.ComboBox cmbAgentType;
        private System.Windows.Forms.Label lblApiKey;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.Label lblApiEndpoint;
        private System.Windows.Forms.TextBox txtApiEndpoint;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblMaxTokens;
        private System.Windows.Forms.NumericUpDown numMaxTokens;
        private System.Windows.Forms.Label lblTemperature;
        private System.Windows.Forms.NumericUpDown numTemperature;
        private System.Windows.Forms.CheckBox chkEnabled;
        private System.Windows.Forms.NumericUpDown numPriority;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Button btnClose;
    }
}
