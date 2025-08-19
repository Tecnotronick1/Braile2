
namespace ImpresoraBraille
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
            comPortComboBox = new ComboBox();
            label1 = new Label();
            inputTextBox = new TextBox();
            label2 = new Label();
            sendButton = new Button();
            statusLabel = new Label();
            labelResponse = new Label();
            starusPrint = new Label();
            braillePanel = new Panel();
            button1 = new Button();
            label3 = new Label();
            pageCounter = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // comPortComboBox
            // 
            comPortComboBox.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            comPortComboBox.FormattingEnabled = true;
            comPortComboBox.Location = new Point(157, 45);
            comPortComboBox.Name = "comPortComboBox";
            comPortComboBox.Size = new Size(121, 33);
            comPortComboBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(59, 45);
            label1.Name = "label1";
            label1.Size = new Size(74, 25);
            label1.TabIndex = 1;
            label1.Text = "Puerto";
            // 
            // inputTextBox
            // 
            inputTextBox.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            inputTextBox.Location = new Point(59, 258);
            inputTextBox.Multiline = true;
            inputTextBox.Name = "inputTextBox";
            inputTextBox.Size = new Size(539, 402);
            inputTextBox.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(59, 220);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 3;
            label2.Text = "Texto a imprimir";
            // 
            // sendButton
            // 
            sendButton.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            sendButton.Location = new Point(254, 666);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(111, 34);
            sendButton.TabIndex = 4;
            sendButton.Text = "Imprimir";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += sendButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            statusLabel.Location = new Point(59, 176);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(0, 25);
            statusLabel.TabIndex = 5;
            // 
            // labelResponse
            // 
            labelResponse.AutoSize = true;
            labelResponse.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            labelResponse.Location = new Point(254, 101);
            labelResponse.Name = "labelResponse";
            labelResponse.Size = new Size(0, 25);
            labelResponse.TabIndex = 8;
            // 
            // starusPrint
            // 
            starusPrint.AutoSize = true;
            starusPrint.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            starusPrint.Location = new Point(59, 101);
            starusPrint.Name = "starusPrint";
            starusPrint.Size = new Size(166, 25);
            starusPrint.TabIndex = 10;
            starusPrint.Text = "Estado Impresion";
            // 
            // braillePanel
            // 
            braillePanel.Location = new Point(604, 54);
            braillePanel.Name = "braillePanel";
            braillePanel.Size = new Size(691, 646);
            braillePanel.TabIndex = 5;
            braillePanel.Paint += braillePanel_Paint;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ButtonFace;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(406, 217);
            button1.Name = "button1";
            button1.Size = new Size(192, 33);
            button1.TabIndex = 12;
            button1.Text = "Archivo Word";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(363, 101);
            label3.Name = "label3";
            label3.Size = new Size(81, 25);
            label3.TabIndex = 13;
            label3.Text = "Páginas";
            // 
            // pageCounter
            // 
            pageCounter.AutoSize = true;
            pageCounter.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            pageCounter.Location = new Point(450, 101);
            pageCounter.Name = "pageCounter";
            pageCounter.Size = new Size(0, 25);
            pageCounter.TabIndex = 14;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Control;
            label4.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(866, 9);
            label4.Name = "label4";
            label4.Size = new Size(216, 23);
            label4.TabIndex = 15;
            label4.Text = "Traducción Código Braille";
            label4.Click += label4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1338, 712);
            Controls.Add(label4);
            Controls.Add(pageCounter);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(braillePanel);
            Controls.Add(starusPrint);
            Controls.Add(labelResponse);
            Controls.Add(statusLabel);
            Controls.Add(sendButton);
            Controls.Add(label2);
            Controls.Add(inputTextBox);
            Controls.Add(label1);
            Controls.Add(comPortComboBox);
            Name = "Form1";
            Text = "Impresora Braille";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private ComboBox comPortComboBox;
        private Label label1;
        private TextBox inputTextBox;
        private Label label2;
        private Button sendButton;
        private Label statusLabel;
        private Label labelResponse;
        private Label starusPrint;
        private Panel braillePanel;
        private Button button1;
        private Label label3;
        private Label pageCounter;
        private Label label4;
    }
}