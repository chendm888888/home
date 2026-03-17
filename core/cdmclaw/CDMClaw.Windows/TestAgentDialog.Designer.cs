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
* 文 件 名：TestAgentDialog.Designer.cs
* 模块名称：Agent测试对话框设计器
* 功能说明：Agent测试对话框的UI设计
* 作    者：AI Assistant
* 创建日期：2026-03-11
* 版 本 号：1.0
* 错 误 号：
* 修改历史：
*
* 修改日期       姓名            内容
* ---------------------------------------------------------------------------
* 2026-03-11    AI Assistant     初试版本
*
******************************************************************************/

namespace CDMClaw.Windows
{
    partial class TestAgentDialog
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
            this.agentTypeLabel = new System.Windows.Forms.Label();
            this.agentTypeComboBox = new System.Windows.Forms.ComboBox();
            this.contentLabel = new System.Windows.Forms.Label();
            this.contentTextBox = new System.Windows.Forms.TextBox();
            this.executeButton = new System.Windows.Forms.Button();
            this.outputLabel = new System.Windows.Forms.Label();
            this.outputTextBox = new System.Windows.Forms.TextBox();
            this.closeButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // agentTypeLabel
            // 
            this.agentTypeLabel.AutoSize = true;
            this.agentTypeLabel.Location = new System.Drawing.Point(12, 15);
            this.agentTypeLabel.Name = "agentTypeLabel";
            this.agentTypeLabel.Size = new System.Drawing.Size(65, 12);
            this.agentTypeLabel.TabIndex = 0;
            this.agentTypeLabel.Text = "Agent类型:";
            // 
            // agentTypeComboBox
            // 
            this.agentTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.agentTypeComboBox.FormattingEnabled = true;
            this.agentTypeComboBox.Location = new System.Drawing.Point(83, 12);
            this.agentTypeComboBox.Name = "agentTypeComboBox";
            this.agentTypeComboBox.Size = new System.Drawing.Size(200, 20);
            this.agentTypeComboBox.TabIndex = 1;
            // 
            // contentLabel
            // 
            this.contentLabel.AutoSize = true;
            this.contentLabel.Location = new System.Drawing.Point(12, 48);
            this.contentLabel.Name = "contentLabel";
            this.contentLabel.Size = new System.Drawing.Size(59, 12);
            this.contentLabel.TabIndex = 2;
            this.contentLabel.Text = "输入内容:";
            // 
            // contentTextBox
            // 
            this.contentTextBox.Anchor = ((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right);
            this.contentTextBox.Location = new System.Drawing.Point(83, 45);
            this.contentTextBox.Multiline = true;
            this.contentTextBox.Name = "contentTextBox";
            this.contentTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.contentTextBox.Size = new System.Drawing.Size(509, 100);
            this.contentTextBox.TabIndex = 3;
            // 
            // executeButton
            // 
            this.executeButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.executeButton.Location = new System.Drawing.Point(305, 151);
            this.executeButton.Name = "executeButton";
            this.executeButton.Size = new System.Drawing.Size(75, 23);
            this.executeButton.TabIndex = 4;
            this.executeButton.Text = "执行";
            this.executeButton.UseVisualStyleBackColor = true;
            this.executeButton.Click += new System.EventHandler(this.executeButton_Click);
            // 
            // outputLabel
            // 
            this.outputLabel.AutoSize = true;
            this.outputLabel.Location = new System.Drawing.Point(12, 190);
            this.outputLabel.Name = "outputLabel";
            this.outputLabel.Size = new System.Drawing.Size(59, 12);
            this.outputLabel.TabIndex = 5;
            this.outputLabel.Text = "输出结果:";
            // 
            // outputTextBox
            // 
            this.outputTextBox.Anchor = ((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | 
                                         System.Windows.Forms.AnchorStyles.Left | 
                                         System.Windows.Forms.AnchorStyles.Right);
            this.outputTextBox.Location = new System.Drawing.Point(14, 205);
            this.outputTextBox.Multiline = true;
            this.outputTextBox.Name = "outputTextBox";
            this.outputTextBox.ReadOnly = true;
            this.outputTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.outputTextBox.Size = new System.Drawing.Size(578, 244);
            this.outputTextBox.TabIndex = 6;
            // 
            // closeButton
            // 
            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.closeButton.Location = new System.Drawing.Point(517, 455);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(75, 23);
            this.closeButton.TabIndex = 7;
            this.closeButton.Text = "关闭";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.clearButton.Location = new System.Drawing.Point(224, 151);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(75, 23);
            this.clearButton.TabIndex = 8;
            this.clearButton.Text = "清空";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // TestAgentDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(604, 490);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.outputTextBox);
            this.Controls.Add(this.outputLabel);
            this.Controls.Add(this.executeButton);
            this.Controls.Add(this.contentTextBox);
            this.Controls.Add(this.contentLabel);
            this.Controls.Add(this.agentTypeComboBox);
            this.Controls.Add(this.agentTypeLabel);
            this.MinimumSize = new System.Drawing.Size(620, 300);
            this.Name = "TestAgentDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "测试Agent";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TestAgentDialog_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label agentTypeLabel;
        private System.Windows.Forms.ComboBox agentTypeComboBox;
        private System.Windows.Forms.Label contentLabel;
        private System.Windows.Forms.TextBox contentTextBox;
        private System.Windows.Forms.Button executeButton;
        private System.Windows.Forms.Label outputLabel;
        private System.Windows.Forms.TextBox outputTextBox;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button clearButton;
    }
}
