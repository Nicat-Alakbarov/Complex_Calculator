namespace Complex_Calculator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            information = new Label();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            button20 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            results = new RichTextBox();
            SuspendLayout();
            // 
            // information
            // 
            information.AutoSize = true;
            information.Cursor = Cursors.IBeam;
            information.Location = new Point(18, 19);
            information.Name = "information";
            information.Size = new Size(0, 28);
            information.TabIndex = 65;
            // 
            // button17
            // 
            button17.BackColor = Color.Blue;
            button17.Cursor = Cursors.Hand;
            button17.FlatStyle = FlatStyle.Popup;
            button17.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button17.ForeColor = Color.White;
            button17.Location = new Point(282, 424);
            button17.Margin = new Padding(4);
            button17.Name = "button17";
            button17.Size = new Size(80, 60);
            button17.TabIndex = 64;
            button17.Text = "=";
            button17.UseVisualStyleBackColor = false;
            button17.Click += Equals_click;
            // 
            // button18
            // 
            button18.Cursor = Cursors.Hand;
            button18.Location = new Point(194, 424);
            button18.Margin = new Padding(4);
            button18.Name = "button18";
            button18.Size = new Size(80, 60);
            button18.TabIndex = 63;
            button18.Text = "%";
            button18.UseVisualStyleBackColor = true;
            button18.Click += Operator_click;
            // 
            // button19
            // 
            button19.Cursor = Cursors.Hand;
            button19.Location = new Point(106, 424);
            button19.Margin = new Padding(4);
            button19.Name = "button19";
            button19.Size = new Size(80, 60);
            button19.TabIndex = 62;
            button19.Text = "0";
            button19.UseVisualStyleBackColor = true;
            button19.Click += button_Click;
            // 
            // button20
            // 
            button20.Cursor = Cursors.Hand;
            button20.Location = new Point(18, 424);
            button20.Margin = new Padding(4);
            button20.Name = "button20";
            button20.Size = new Size(80, 60);
            button20.TabIndex = 61;
            button20.Text = ".";
            button20.UseVisualStyleBackColor = true;
            button20.Click += button_Click;
            // 
            // button13
            // 
            button13.Cursor = Cursors.Hand;
            button13.Location = new Point(282, 356);
            button13.Margin = new Padding(4);
            button13.Name = "button13";
            button13.Size = new Size(80, 60);
            button13.TabIndex = 60;
            button13.Text = "/";
            button13.UseVisualStyleBackColor = true;
            button13.Click += Operator_click;
            // 
            // button14
            // 
            button14.Cursor = Cursors.Hand;
            button14.Location = new Point(194, 356);
            button14.Margin = new Padding(4);
            button14.Name = "button14";
            button14.Size = new Size(80, 60);
            button14.TabIndex = 59;
            button14.Text = "3";
            button14.UseVisualStyleBackColor = true;
            button14.Click += button_Click;
            // 
            // button15
            // 
            button15.Cursor = Cursors.Hand;
            button15.Location = new Point(106, 356);
            button15.Margin = new Padding(4);
            button15.Name = "button15";
            button15.Size = new Size(80, 60);
            button15.TabIndex = 58;
            button15.Text = "2";
            button15.UseVisualStyleBackColor = true;
            button15.Click += button_Click;
            // 
            // button16
            // 
            button16.Cursor = Cursors.Hand;
            button16.Location = new Point(18, 356);
            button16.Margin = new Padding(4);
            button16.Name = "button16";
            button16.Size = new Size(80, 60);
            button16.TabIndex = 57;
            button16.Text = "1";
            button16.UseVisualStyleBackColor = true;
            button16.Click += button_Click;
            // 
            // button9
            // 
            button9.Cursor = Cursors.Hand;
            button9.Location = new Point(282, 288);
            button9.Margin = new Padding(4);
            button9.Name = "button9";
            button9.Size = new Size(80, 60);
            button9.TabIndex = 56;
            button9.Text = "*";
            button9.UseVisualStyleBackColor = true;
            button9.Click += Operator_click;
            // 
            // button10
            // 
            button10.Cursor = Cursors.Hand;
            button10.Location = new Point(194, 288);
            button10.Margin = new Padding(4);
            button10.Name = "button10";
            button10.Size = new Size(80, 60);
            button10.TabIndex = 55;
            button10.Text = "6";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button_Click;
            // 
            // button11
            // 
            button11.Cursor = Cursors.Hand;
            button11.Location = new Point(106, 288);
            button11.Margin = new Padding(4);
            button11.Name = "button11";
            button11.Size = new Size(80, 60);
            button11.TabIndex = 54;
            button11.Text = "5";
            button11.UseVisualStyleBackColor = true;
            button11.Click += button_Click;
            // 
            // button12
            // 
            button12.Cursor = Cursors.Hand;
            button12.Location = new Point(18, 288);
            button12.Margin = new Padding(4);
            button12.Name = "button12";
            button12.Size = new Size(80, 60);
            button12.TabIndex = 53;
            button12.Text = "4";
            button12.UseVisualStyleBackColor = true;
            button12.Click += button_Click;
            // 
            // button5
            // 
            button5.Cursor = Cursors.Hand;
            button5.Location = new Point(282, 220);
            button5.Margin = new Padding(4);
            button5.Name = "button5";
            button5.Size = new Size(80, 60);
            button5.TabIndex = 52;
            button5.Text = "-";
            button5.UseVisualStyleBackColor = true;
            button5.Click += Operator_click;
            // 
            // button6
            // 
            button6.Cursor = Cursors.Hand;
            button6.Location = new Point(194, 220);
            button6.Margin = new Padding(4);
            button6.Name = "button6";
            button6.Size = new Size(80, 60);
            button6.TabIndex = 51;
            button6.Text = "9";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button_Click;
            // 
            // button7
            // 
            button7.Cursor = Cursors.Hand;
            button7.Location = new Point(106, 220);
            button7.Margin = new Padding(4);
            button7.Name = "button7";
            button7.Size = new Size(80, 60);
            button7.TabIndex = 50;
            button7.Text = "8";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button_Click;
            // 
            // button8
            // 
            button8.Cursor = Cursors.Hand;
            button8.Location = new Point(18, 220);
            button8.Margin = new Padding(4);
            button8.Name = "button8";
            button8.Size = new Size(80, 60);
            button8.TabIndex = 49;
            button8.Text = "7";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button_Click;
            // 
            // button4
            // 
            button4.Cursor = Cursors.Hand;
            button4.Location = new Point(282, 152);
            button4.Margin = new Padding(4);
            button4.Name = "button4";
            button4.Size = new Size(80, 60);
            button4.TabIndex = 48;
            button4.Text = "+";
            button4.UseVisualStyleBackColor = true;
            button4.Click += Operator_click;
            // 
            // button3
            // 
            button3.Cursor = Cursors.Hand;
            button3.Location = new Point(194, 152);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(80, 60);
            button3.TabIndex = 47;
            button3.Text = "sqrt";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Operator_click;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.Location = new Point(106, 152);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(80, 60);
            button2.TabIndex = 46;
            button2.Text = "C";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.Location = new Point(18, 152);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(80, 60);
            button1.TabIndex = 45;
            button1.Text = "CE";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // results
            // 
            results.Location = new Point(18, 51);
            results.Margin = new Padding(4);
            results.Name = "results";
            results.Size = new Size(344, 57);
            results.TabIndex = 44;
            results.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(381, 503);
            Controls.Add(information);
            Controls.Add(button17);
            Controls.Add(button18);
            Controls.Add(button19);
            Controls.Add(button20);
            Controls.Add(button13);
            Controls.Add(button14);
            Controls.Add(button15);
            Controls.Add(button16);
            Controls.Add(button9);
            Controls.Add(button10);
            Controls.Add(button11);
            Controls.Add(button12);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(results);
            Cursor = Cursors.IBeam;
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label information;
        private Button button17;
        private Button button18;
        private Button button19;
        private Button button20;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private RichTextBox results;
    }
}
