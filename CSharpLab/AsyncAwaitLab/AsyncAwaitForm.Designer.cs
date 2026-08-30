namespace AsyncAwaitLab
{
    partial class AsyncAwaitForm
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
            buttonSync = new Button();
            buttonAsync = new Button();
            buttonParallelAsync = new Button();
            textBoxResult = new TextBox();
            progressBarDemo = new ProgressBar();
            buttonCancel = new Button();
            label1 = new Label();
            buttonParallelAsyncV2 = new Button();
            SuspendLayout();
            // 
            // buttonSync
            // 
            buttonSync.Location = new Point(12, 71);
            buttonSync.Name = "buttonSync";
            buttonSync.Size = new Size(619, 42);
            buttonSync.TabIndex = 0;
            buttonSync.Text = "Sync Execution";
            buttonSync.UseVisualStyleBackColor = true;
            buttonSync.Click += buttonSync_Click;
            // 
            // buttonAsync
            // 
            buttonAsync.Location = new Point(12, 119);
            buttonAsync.Name = "buttonAsync";
            buttonAsync.Size = new Size(619, 42);
            buttonAsync.TabIndex = 0;
            buttonAsync.Text = "Async Execution";
            buttonAsync.UseVisualStyleBackColor = true;
            buttonAsync.Click += buttonAsync_Click;
            // 
            // buttonParallelAsync
            // 
            buttonParallelAsync.Location = new Point(12, 167);
            buttonParallelAsync.Name = "buttonParallelAsync";
            buttonParallelAsync.Size = new Size(619, 42);
            buttonParallelAsync.TabIndex = 0;
            buttonParallelAsync.Text = "Parallel Async Execution";
            buttonParallelAsync.UseVisualStyleBackColor = true;
            buttonParallelAsync.Click += buttonParallelAsync_Click;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(12, 351);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(619, 272);
            textBoxResult.TabIndex = 1;
            // 
            // progressBarDemo
            // 
            progressBarDemo.Enabled = false;
            progressBarDemo.Location = new Point(12, 316);
            progressBarDemo.Name = "progressBarDemo";
            progressBarDemo.Size = new Size(619, 29);
            progressBarDemo.TabIndex = 2;
            // 
            // buttonCancel
            // 
            buttonCancel.Enabled = false;
            buttonCancel.Location = new Point(12, 263);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(619, 42);
            buttonCancel.TabIndex = 0;
            buttonCancel.Text = "Cancel Operation";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(266, 31);
            label1.TabIndex = 3;
            label1.Text = "Simple Async Demo App";
            // 
            // buttonParallelAsyncV2
            // 
            buttonParallelAsyncV2.Location = new Point(12, 215);
            buttonParallelAsyncV2.Name = "buttonParallelAsyncV2";
            buttonParallelAsyncV2.Size = new Size(619, 42);
            buttonParallelAsyncV2.TabIndex = 0;
            buttonParallelAsyncV2.Text = "Parallel Async V2 Execution";
            buttonParallelAsyncV2.UseVisualStyleBackColor = true;
            buttonParallelAsyncV2.Click += buttonParallelAsyncV2_Click;
            // 
            // AsyncAwaitForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 635);
            Controls.Add(label1);
            Controls.Add(progressBarDemo);
            Controls.Add(textBoxResult);
            Controls.Add(buttonCancel);
            Controls.Add(buttonParallelAsyncV2);
            Controls.Add(buttonParallelAsync);
            Controls.Add(buttonAsync);
            Controls.Add(buttonSync);
            Name = "AsyncAwaitForm";
            Text = "AsyncAwaitLab";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSync;
        private Button buttonAsync;
        private Button buttonParallelAsync;
        private TextBox textBoxResult;
        private ProgressBar progressBarDemo;
        private Button buttonCancel;
        private Label label1;
        private Button buttonParallelAsyncV2;
    }
}
