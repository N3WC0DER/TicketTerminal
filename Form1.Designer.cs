namespace TicketTerminal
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
            ticket = new TextBox();
            passport = new TextBox();
            submit = new Button();
            label1 = new Label();
            label2 = new Label();
            statusStrip1 = new StatusStrip();
            status = new ToolStripStatusLabel();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // ticket
            // 
            ticket.Location = new Point(155, 19);
            ticket.Name = "ticket";
            ticket.Size = new Size(260, 27);
            ticket.TabIndex = 0;
            // 
            // passport
            // 
            passport.Location = new Point(155, 52);
            passport.Name = "passport";
            passport.Size = new Size(260, 27);
            passport.TabIndex = 1;
            // 
            // submit
            // 
            submit.Location = new Point(155, 103);
            submit.Name = "submit";
            submit.Size = new Size(136, 29);
            submit.TabIndex = 2;
            submit.Text = "Печать билета";
            submit.UseVisualStyleBackColor = true;
            submit.Click += submit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 22);
            label1.Name = "label1";
            label1.Size = new Size(112, 20);
            label1.TabIndex = 3;
            label1.Text = "Номер билета:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 55);
            label2.Name = "label2";
            label2.Size = new Size(129, 20);
            label2.TabIndex = 4;
            label2.Text = "Номер паспорта:";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { status });
            statusStrip1.Location = new Point(0, 152);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(471, 26);
            statusStrip1.TabIndex = 5;
            statusStrip1.Text = "statusStrip1";
            // 
            // status
            // 
            status.Name = "status";
            status.Size = new Size(127, 20);
            status.Text = "Ожидание ввода";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(471, 178);
            Controls.Add(statusStrip1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(submit);
            Controls.Add(passport);
            Controls.Add(ticket);
            Name = "Form1";
            Text = "Билетный терминал";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ticket;
        private TextBox passport;
        private Button submit;
        private Label label1;
        private Label label2;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel status;
    }
}
