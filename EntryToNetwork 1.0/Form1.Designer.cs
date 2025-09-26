namespace EntryToNetwork_1._0
{
    partial class Form1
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
            connectBtn = new Button();
            sendBtn = new Button();
            disconnectBtn = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            ReadBtn = new Button();
            SuspendLayout();
            // 
            // connectBtn
            // 
            connectBtn.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point, 204);
            connectBtn.Location = new Point(12, 202);
            connectBtn.Name = "connectBtn";
            connectBtn.Size = new Size(529, 79);
            connectBtn.TabIndex = 0;
            connectBtn.Text = "Приєднатись";
            connectBtn.UseVisualStyleBackColor = true;
            connectBtn.Click += connectBtn_Click;
            // 
            // sendBtn
            // 
            sendBtn.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point, 204);
            sendBtn.Location = new Point(12, 287);
            sendBtn.Name = "sendBtn";
            sendBtn.Size = new Size(267, 84);
            sendBtn.TabIndex = 2;
            sendBtn.Text = "Відправити";
            sendBtn.UseVisualStyleBackColor = true;
            sendBtn.Click += sendBtn_Click;
            // 
            // disconnectBtn
            // 
            disconnectBtn.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point, 204);
            disconnectBtn.Location = new Point(12, 377);
            disconnectBtn.Name = "disconnectBtn";
            disconnectBtn.Size = new Size(529, 84);
            disconnectBtn.TabIndex = 3;
            disconnectBtn.Text = "Відключитись";
            disconnectBtn.UseVisualStyleBackColor = true;
            disconnectBtn.Click += disconnectBtn_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(12, 70);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(529, 61);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox2.Location = new Point(12, 137);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(529, 59);
            textBox2.TabIndex = 5;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(12, 12);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(529, 52);
            textBox3.TabIndex = 6;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // ReadBtn
            // 
            ReadBtn.Font = new Font("Segoe UI", 21F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ReadBtn.Location = new Point(285, 287);
            ReadBtn.Name = "ReadBtn";
            ReadBtn.Size = new Size(256, 84);
            ReadBtn.TabIndex = 7;
            ReadBtn.Text = "Прочитати";
            ReadBtn.UseVisualStyleBackColor = true;
            ReadBtn.Click += ReadBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(553, 473);
            Controls.Add(ReadBtn);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(disconnectBtn);
            Controls.Add(sendBtn);
            Controls.Add(connectBtn);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button connectBtn;
        private Button sendBtn;
        private Button disconnectBtn;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button ReadBtn;
    }
}
