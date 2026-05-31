namespace asyncdemo
{
    partial class AsyncDemoForm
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
            this.CallAsyncVoidButton = new System.Windows.Forms.Button();
            this.listBox = new System.Windows.Forms.ListBox();
            this.CallAsyncTaskButton = new System.Windows.Forms.Button();
            this.SynchronousCallButton = new System.Windows.Forms.Button();
            this.richTextBox = new System.Windows.Forms.RichTextBox();
            this.TaskRunButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // CallAsyncVoidButton
            // 
            this.CallAsyncVoidButton.Location = new System.Drawing.Point(12, 11);
            this.CallAsyncVoidButton.Name = "CallAsyncVoidButton";
            this.CallAsyncVoidButton.Size = new System.Drawing.Size(123, 23);
            this.CallAsyncVoidButton.TabIndex = 0;
            this.CallAsyncVoidButton.Text = "Call async void";
            this.CallAsyncVoidButton.UseVisualStyleBackColor = true;
            this.CallAsyncVoidButton.Click += new System.EventHandler(this.CallAsyncVoidButton_Click);
            // 
            // listBox
            // 
            this.listBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox.FormattingEnabled = true;
            this.listBox.Location = new System.Drawing.Point(849, 11);
            this.listBox.Name = "listBox";
            this.listBox.Size = new System.Drawing.Size(249, 589);
            this.listBox.TabIndex = 1;
            // 
            // CallAsyncTaskButton
            // 
            this.CallAsyncTaskButton.Location = new System.Drawing.Point(12, 40);
            this.CallAsyncTaskButton.Name = "CallAsyncTaskButton";
            this.CallAsyncTaskButton.Size = new System.Drawing.Size(123, 23);
            this.CallAsyncTaskButton.TabIndex = 2;
            this.CallAsyncTaskButton.Text = "Call async Task";
            this.CallAsyncTaskButton.UseVisualStyleBackColor = true;
            this.CallAsyncTaskButton.Click += new System.EventHandler(this.CallAsyncTaskButton_Click);
            // 
            // SynchronousCallButton
            // 
            this.SynchronousCallButton.Location = new System.Drawing.Point(12, 69);
            this.SynchronousCallButton.Name = "SynchronousCallButton";
            this.SynchronousCallButton.Size = new System.Drawing.Size(122, 23);
            this.SynchronousCallButton.TabIndex = 4;
            this.SynchronousCallButton.Text = "Synchronous Call";
            this.SynchronousCallButton.UseVisualStyleBackColor = true;
            this.SynchronousCallButton.Click += new System.EventHandler(this.SynchronousCallButton_Click);
            // 
            // richTextBox
            // 
            this.richTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.richTextBox.Location = new System.Drawing.Point(141, 12);
            this.richTextBox.Name = "richTextBox";
            this.richTextBox.Size = new System.Drawing.Size(702, 584);
            this.richTextBox.TabIndex = 5;
            this.richTextBox.Text = "";
            // 
            // TaskRunButton
            // 
            this.TaskRunButton.Location = new System.Drawing.Point(12, 98);
            this.TaskRunButton.Name = "TaskRunButton";
            this.TaskRunButton.Size = new System.Drawing.Size(122, 23);
            this.TaskRunButton.TabIndex = 6;
            this.TaskRunButton.Text = "Task.Start()";
            this.TaskRunButton.UseVisualStyleBackColor = true;
            this.TaskRunButton.Click += new System.EventHandler(this.TaskStartButton_Click);
            // 
            // AsyncDemoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1110, 606);
            this.Controls.Add(this.TaskRunButton);
            this.Controls.Add(this.richTextBox);
            this.Controls.Add(this.SynchronousCallButton);
            this.Controls.Add(this.CallAsyncTaskButton);
            this.Controls.Add(this.listBox);
            this.Controls.Add(this.CallAsyncVoidButton);
            this.Name = "AsyncDemoForm";
            this.Text = "async await Demo";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button CallAsyncVoidButton;
        private System.Windows.Forms.ListBox listBox;
        private System.Windows.Forms.Button CallAsyncTaskButton;
        private System.Windows.Forms.Button SynchronousCallButton;
        private System.Windows.Forms.RichTextBox richTextBox;
        private System.Windows.Forms.Button TaskRunButton;
    }
}