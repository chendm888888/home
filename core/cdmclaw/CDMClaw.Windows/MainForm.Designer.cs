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
* 文 件 名：MainForm.Designer.cs
* 模块名称：主窗体设计器
* 功能说明：左右布局主界面，左侧任务栏，右侧任务内容
* 作    者：AI Assistant
* 创建日期：2026-03-11
* 版 本 号：3.0
* 错 误 号：
* 修改历史：
*
* 修改日期       姓名            内容
* ---------------------------------------------------------------------------
* 2026-03-10    AI Assistant     初试版本
* 2026-03-11    AI Assistant     改为左右布局
* 2026-03-11    AI Assistant     修复最大化后布局错位问题
*
******************************************************************************/

namespace CDMClaw.Windows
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newTaskToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editTaskToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.taskListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agentSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.testAgentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.refreshToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.newTaskButton = new System.Windows.Forms.ToolStripButton();
            this.refreshButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.agentSettingsButton = new System.Windows.Forms.ToolStripButton();
            this.testAgentButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.executeAllButton = new System.Windows.Forms.ToolStripButton();
            this.stopAllButton = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.connectionStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.taskGridView = new System.Windows.Forms.DataGridView();
            this.taskContentTabControl = new System.Windows.Forms.TabControl();
            this.statusLabel2 = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.logLabel = new System.Windows.Forms.Label();
            this.logTextBox = new System.Windows.Forms.TextBox();
            this.resultLabel = new System.Windows.Forms.Label();
            this.resultConsole = new ConsoleControl();
            this.stopButton = new System.Windows.Forms.Button();
            this.executeButton = new System.Windows.Forms.Button();
            this.taskDescriptionTextBox = new System.Windows.Forms.TextBox();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.taskAgentComboBox = new System.Windows.Forms.ComboBox();
            this.agentLabel = new System.Windows.Forms.Label();
            this.taskNameTextBox = new System.Windows.Forms.TextBox();
            this.taskNameLabel = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newTaskToolStripMenuItem,
            this.editTaskToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.fileToolStripMenuItem.Text = "文件(&F)";
            // 
            // newTaskToolStripMenuItem
            // 
            this.newTaskToolStripMenuItem.Name = "newTaskToolStripMenuItem";
            this.newTaskToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.newTaskToolStripMenuItem.Text = "新建任务(&N)";
            this.newTaskToolStripMenuItem.Click += new System.EventHandler(this.NewTaskToolStripMenuItem_Click);
            // 
            // editTaskToolStripMenuItem
            // 
            this.editTaskToolStripMenuItem.Name = "editTaskToolStripMenuItem";
            this.editTaskToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.editTaskToolStripMenuItem.Text = "编辑任务(&E)";
            this.editTaskToolStripMenuItem.Click += new System.EventHandler(this.EditTaskToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(121, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.exitToolStripMenuItem.Text = "退出(&X)";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItem_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.taskListToolStripMenuItem,
            this.userSettingsToolStripMenuItem,
            this.agentSettingsToolStripMenuItem,
            this.testAgentToolStripMenuItem,
            this.refreshToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.viewToolStripMenuItem.Text = "视图(&V)";
            // 
            // taskListToolStripMenuItem
            // 
            this.taskListToolStripMenuItem.Name = "taskListToolStripMenuItem";
            this.taskListToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.taskListToolStripMenuItem.Text = "任务源配置(&T)";
            this.taskListToolStripMenuItem.Click += new System.EventHandler(this.TaskListToolStripMenuItem_Click);
            // 
            // userSettingsToolStripMenuItem
            // 
            this.userSettingsToolStripMenuItem.Name = "userSettingsToolStripMenuItem";
            this.userSettingsToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.userSettingsToolStripMenuItem.Text = "用户设置(&U)";
            this.userSettingsToolStripMenuItem.Click += new System.EventHandler(this.UserSettingsToolStripMenuItem_Click);
            // 
            // agentSettingsToolStripMenuItem
            // 
            this.agentSettingsToolStripMenuItem.Name = "agentSettingsToolStripMenuItem";
            this.agentSettingsToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.agentSettingsToolStripMenuItem.Text = "Agent设置(&A)";
            this.agentSettingsToolStripMenuItem.Click += new System.EventHandler(this.AgentSettingsToolStripMenuItem_Click);
            // 
            // testAgentToolStripMenuItem
            // 
            this.testAgentToolStripMenuItem.Name = "testAgentToolStripMenuItem";
            this.testAgentToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.testAgentToolStripMenuItem.Text = "测试Agent(&T)";
            this.testAgentToolStripMenuItem.Click += new System.EventHandler(this.TestAgentToolStripMenuItem_Click);
            // 
            // refreshToolStripMenuItem
            // 
            this.refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
            this.refreshToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.refreshToolStripMenuItem.Text = "刷新连接(&R)";
            this.refreshToolStripMenuItem.Click += new System.EventHandler(this.RefreshToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.helpToolStripMenuItem.Text = "帮助(&H)";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.aboutToolStripMenuItem.Text = "关于(&A)";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newTaskButton,
            this.refreshButton,
            this.toolStripSeparator2,
            this.agentSettingsButton,
            this.testAgentButton,
            this.toolStripSeparator3,
            this.executeAllButton,
            this.stopAllButton});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1200, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // newTaskButton
            // 
            this.newTaskButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.newTaskButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.newTaskButton.Name = "newTaskButton";
            this.newTaskButton.Size = new System.Drawing.Size(60, 22);
            this.newTaskButton.Text = "新建任务";
            this.newTaskButton.Click += new System.EventHandler(this.NewTaskButton_Click);
            // 
            // refreshButton
            // 
            this.refreshButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.refreshButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(44, 22);
            this.refreshButton.Text = "刷新";
            this.refreshButton.Click += new System.EventHandler(this.RefreshButton_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // agentSettingsButton
            // 
            this.agentSettingsButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.agentSettingsButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.agentSettingsButton.Name = "agentSettingsButton";
            this.agentSettingsButton.Size = new System.Drawing.Size(56, 22);
            this.agentSettingsButton.Text = "Agent设置";
            this.agentSettingsButton.Click += new System.EventHandler(this.AgentSettingsButton_Click);
            // 
            // testAgentButton
            // 
            this.testAgentButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.testAgentButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.testAgentButton.Name = "testAgentButton";
            this.testAgentButton.Size = new System.Drawing.Size(56, 22);
            this.testAgentButton.Text = "测试Agent";
            this.testAgentButton.Click += new System.EventHandler(this.TestAgentButton_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // executeAllButton
            // 
            this.executeAllButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.executeAllButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.executeAllButton.Name = "executeAllButton";
            this.executeAllButton.Size = new System.Drawing.Size(44, 22);
            this.executeAllButton.Text = "全部执行";
            this.executeAllButton.Click += new System.EventHandler(this.ExecuteAllButton_Click);
            // 
            // stopAllButton
            // 
            this.stopAllButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.stopAllButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.stopAllButton.Name = "stopAllButton";
            this.stopAllButton.Size = new System.Drawing.Size(44, 22);
            this.stopAllButton.Text = "全部停止";
            this.stopAllButton.Click += new System.EventHandler(this.StopAllButton_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel,
            this.connectionStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 729);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(32, 17);
            this.statusLabel.Text = "状态";
            // 
            // connectionStatus
            // 
            this.connectionStatus.Name = "connectionStatus";
            this.connectionStatus.Size = new System.Drawing.Size(32, 17);
            this.connectionStatus.Spring = true;
            this.connectionStatus.Text = "连接状态";
            this.connectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 49);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.taskGridView);
            this.splitContainer.Panel1MinSize = 320;
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.taskContentTabControl);
            this.splitContainer.Panel2MinSize = 420;
            this.splitContainer.Size = new System.Drawing.Size(1200, 680);
            this.splitContainer.SplitterDistance = 477;
            this.splitContainer.SplitterWidth = 8;
            this.splitContainer.TabIndex = 3;
            // 
            // taskGridView
            // 
            this.taskGridView.AllowUserToAddRows = false;
            this.taskGridView.AllowUserToDeleteRows = false;
            this.taskGridView.AllowUserToResizeRows = false;
            this.taskGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.taskGridView.BackgroundColor = System.Drawing.SystemColors.Window;
            this.taskGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.taskGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.taskGridView.Location = new System.Drawing.Point(0, 0);
            this.taskGridView.MultiSelect = false;
            this.taskGridView.Name = "taskGridView";
            this.taskGridView.ReadOnly = true;
            this.taskGridView.RowHeadersVisible = false;
            this.taskGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.taskGridView.Size = new System.Drawing.Size(200, 680);
            this.taskGridView.TabIndex = 0;
            this.taskGridView.SelectionChanged += new System.EventHandler(this.TaskGridView_SelectionChanged);
            
            // 添加列
            var uuidColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            uuidColumn.HeaderText = "UUID";
            uuidColumn.Name = "uuidColumn";
            uuidColumn.ReadOnly = true;
            uuidColumn.FillWeight = 16F;
            uuidColumn.MinimumWidth = 110;

            var requirementIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            requirementIdColumn.HeaderText = "需求ID";
            requirementIdColumn.Name = "requirementIdColumn";
            requirementIdColumn.ReadOnly = true;
            requirementIdColumn.FillWeight = 12F;
            requirementIdColumn.MinimumWidth = 90;

            var productIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            productIdColumn.HeaderText = "产品ID";
            productIdColumn.Name = "productIdColumn";
            productIdColumn.ReadOnly = true;
            productIdColumn.FillWeight = 10F;
            productIdColumn.MinimumWidth = 90;

            var developerColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            developerColumn.HeaderText = "寮€鍙戜汉鍛?";
            developerColumn.Name = "developerColumn";
            developerColumn.ReadOnly = true;
            developerColumn.FillWeight = 12F;
            developerColumn.MinimumWidth = 100;

            var requirementStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            requirementStatusColumn.HeaderText = "闇€姹傜姸鎬?";
            requirementStatusColumn.Name = "requirementStatusColumn";
            requirementStatusColumn.ReadOnly = true;
            requirementStatusColumn.FillWeight = 10F;
            requirementStatusColumn.MinimumWidth = 90;

            var descriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            descriptionColumn.HeaderText = "任务描述";
            descriptionColumn.Name = "descriptionColumn";
            descriptionColumn.ReadOnly = true;
            descriptionColumn.FillWeight = 34F;
            descriptionColumn.MinimumWidth = 220;

            var detailColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            detailColumn.HeaderText = "任务详情";
            detailColumn.Name = "detailColumn";
            detailColumn.ReadOnly = true;
            detailColumn.FillWeight = 22F;
            detailColumn.MinimumWidth = 180;

            var statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            statusColumn.HeaderText = "状态";
            statusColumn.Name = "statusColumn";
            statusColumn.ReadOnly = true;
            statusColumn.FillWeight = 8F;
            statusColumn.MinimumWidth = 70;

            var requirementTimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            requirementTimeColumn.HeaderText = "需求时间";
            requirementTimeColumn.Name = "requirementTimeColumn";
            requirementTimeColumn.ReadOnly = true;
            requirementTimeColumn.FillWeight = 12F;
            requirementTimeColumn.MinimumWidth = 120;

            this.taskGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                uuidColumn,
                requirementIdColumn,
                productIdColumn,
                developerColumn,
                requirementStatusColumn,
                descriptionColumn,
                detailColumn,
                statusColumn,
                requirementTimeColumn
            });
            // 
            // taskContentTabControl
            // 
            this.taskContentTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.taskContentTabControl.Location = new System.Drawing.Point(0, 0);
            this.taskContentTabControl.Name = "taskContentTabControl";
            this.taskContentTabControl.SelectedIndex = 0;
            this.taskContentTabControl.Size = new System.Drawing.Size(996, 680);
            this.taskContentTabControl.TabIndex = 0;
            // 
            // taskNameLabel - AI 2026-03-11: 使用Top, Left锚点
            // 
            this.taskNameLabel.AutoSize = true;
            this.taskNameLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            this.taskNameLabel.Location = new System.Drawing.Point(20, 20);
            this.taskNameLabel.Name = "taskNameLabel";
            this.taskNameLabel.Size = new System.Drawing.Size(72, 19);
            this.taskNameLabel.TabIndex = 0;
            this.taskNameLabel.Text = "任务名称";
            // 
            // taskNameTextBox - AI 2026-03-11: 使用Top, Left, Right锚点
            // 
            this.taskNameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.taskNameTextBox.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.taskNameTextBox.Location = new System.Drawing.Point(20, 45);
            this.taskNameTextBox.Name = "taskNameTextBox";
            this.taskNameTextBox.Size = new System.Drawing.Size(956, 25);
            this.taskNameTextBox.TabIndex = 1;
            // 
            // agentLabel - AI 2026-03-11: 使用Top, Left锚点
            // 
            this.agentLabel.AutoSize = true;
            this.agentLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            this.agentLabel.Location = new System.Drawing.Point(20, 80);
            this.agentLabel.Name = "agentLabel";
            this.agentLabel.Size = new System.Drawing.Size(48, 19);
            this.agentLabel.TabIndex = 2;
            this.agentLabel.Text = "Agent";
            // 
            // taskAgentComboBox - AI 2026-03-11: 使用Top, Left, Right锚点
            // 
            this.taskAgentComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.taskAgentComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.taskAgentComboBox.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.taskAgentComboBox.FormattingEnabled = true;
            this.taskAgentComboBox.Location = new System.Drawing.Point(20, 105);
            this.taskAgentComboBox.Name = "taskAgentComboBox";
            this.taskAgentComboBox.Size = new System.Drawing.Size(956, 27);
            this.taskAgentComboBox.TabIndex = 3;
            // 
            // descriptionLabel - AI 2026-03-11: 使用Top, Left锚点
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            this.descriptionLabel.Location = new System.Drawing.Point(20, 140);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(72, 19);
            this.descriptionLabel.TabIndex = 4;
            this.descriptionLabel.Text = "任务描述";
            // 
            // taskDescriptionTextBox - AI 2026-03-11: 使用Top, Left, Right锚点，固定高度
            // 
            this.taskDescriptionTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.taskDescriptionTextBox.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            this.taskDescriptionTextBox.Location = new System.Drawing.Point(20, 165);
            this.taskDescriptionTextBox.Multiline = true;
            this.taskDescriptionTextBox.Name = "taskDescriptionTextBox";
            this.taskDescriptionTextBox.Size = new System.Drawing.Size(956, 100);
            this.taskDescriptionTextBox.TabIndex = 5;
            // 
            // executeButton - AI 2026-03-11: 使用Top, Left锚点
            // 
            this.executeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.executeButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.executeButton.Location = new System.Drawing.Point(20, 275);
            this.executeButton.Name = "executeButton";
            this.executeButton.Size = new System.Drawing.Size(120, 35);
            this.executeButton.TabIndex = 6;
            this.executeButton.Text = "执行任务";
            this.executeButton.UseVisualStyleBackColor = true;
            this.executeButton.Click += new System.EventHandler(this.ExecuteButton_Click);
            // 
            // stopButton - AI 2026-03-11: 使用Top, Left锚点
            // 
            this.stopButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.stopButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.stopButton.Location = new System.Drawing.Point(150, 275);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(120, 35);
            this.stopButton.TabIndex = 7;
            this.stopButton.Text = "停止任务";
            this.stopButton.UseVisualStyleBackColor = true;
            this.stopButton.Click += new System.EventHandler(this.StopButton_Click);
            // 
            // resultLabel - AI 2026-03-11: 使用Top, Left锚点
            // 
            this.resultLabel.AutoSize = true;
            this.resultLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            this.resultLabel.Location = new System.Drawing.Point(20, 320);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(72, 19);
            this.resultLabel.TabIndex = 8;
            this.resultLabel.Text = "执行结果";
            // 
            // resultConsole - AI 2026-03-11: 使用原生命令窗口展示执行结果
            // 
            this.resultConsole.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.resultConsole.Location = new System.Drawing.Point(20, 345);
            this.resultConsole.Name = "resultConsole";
            this.resultConsole.Size = new System.Drawing.Size(956, 150);
            this.resultConsole.TabIndex = 9;
            // 
            // logLabel - AI 2026-03-11: 使用Bottom, Left锚点
            // 
            this.logLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.logLabel.AutoSize = true;
            this.logLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            this.logLabel.Location = new System.Drawing.Point(20, 505);
            this.logLabel.Name = "logLabel";
            this.logLabel.Size = new System.Drawing.Size(60, 19);
            this.logLabel.TabIndex = 10;
            this.logLabel.Text = "日志";
            // 
            // logTextBox - AI 2026-03-11: 使用Bottom, Left, Right锚点
            // 
            this.logTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.logTextBox.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.logTextBox.Location = new System.Drawing.Point(20, 530);
            this.logTextBox.Multiline = true;
            this.logTextBox.Name = "logTextBox";
            this.logTextBox.ReadOnly = true;
            this.logTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.logTextBox.Size = new System.Drawing.Size(956, 130);
            this.logTextBox.TabIndex = 11;
            // 
            // statusLabel2 - AI 2026-03-11: 使用Top, Right锚点
            // 
            this.statusLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.statusLabel2.AutoSize = true;
            this.statusLabel2.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.statusLabel2.Location = new System.Drawing.Point(870, 20);
            this.statusLabel2.Name = "statusLabel2";
            this.statusLabel2.Size = new System.Drawing.Size(66, 17);
            this.statusLabel2.TabIndex = 12;
            this.statusLabel2.Text = "待执行";
            // 
            // progressBar - AI 2026-03-11: 使用Top, Right锚点
            // 
            this.progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar.Location = new System.Drawing.Point(740, 20);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(120, 15);
            this.progressBar.TabIndex = 13;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 751);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CDMClaw - 个人AI助手系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newTaskToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editTaskToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem taskListToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agentSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem testAgentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem refreshToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton newTaskButton;
        private System.Windows.Forms.ToolStripButton refreshButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton agentSettingsButton;
        private System.Windows.Forms.ToolStripButton testAgentButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton executeAllButton;
        private System.Windows.Forms.ToolStripButton stopAllButton;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripStatusLabel connectionStatus;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.DataGridView taskGridView;
        private System.Windows.Forms.TabControl taskContentTabControl;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox taskNameTextBox;
        private System.Windows.Forms.Label agentLabel;
        private System.Windows.Forms.ComboBox taskAgentComboBox;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.TextBox taskDescriptionTextBox;
        private System.Windows.Forms.Button executeButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Label resultLabel;
        private ConsoleControl resultConsole;
        private System.Windows.Forms.Label logLabel;
        private System.Windows.Forms.TextBox logTextBox;
        private System.Windows.Forms.Label statusLabel2;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label taskNameLabel;
    }
}
