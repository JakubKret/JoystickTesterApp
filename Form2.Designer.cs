using System.ComponentModel;

namespace JoystickTesterApp;

partial class Form2
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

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
        devicesListBox = new System.Windows.Forms.ListBox();
        deviceGroupBox = new System.Windows.Forms.GroupBox();
        label2 = new System.Windows.Forms.Label();
        button1 = new System.Windows.Forms.Button();
        elementsTextBox = new System.Windows.Forms.RichTextBox();
        label1 = new System.Windows.Forms.Label();
        deviceGroupBox.SuspendLayout();
        SuspendLayout();
        // 
        // devicesListBox
        // 
        devicesListBox.FormattingEnabled = true;
        devicesListBox.Location = new System.Drawing.Point(264, 70);
        devicesListBox.Name = "devicesListBox";
        devicesListBox.Size = new System.Drawing.Size(263, 94);
        devicesListBox.TabIndex = 0;
        devicesListBox.SelectedIndexChanged += devicesListBox_SelectedIndexChanged;
        // 
        // deviceGroupBox
        // 
        deviceGroupBox.Controls.Add(label2);
        deviceGroupBox.Controls.Add(button1);
        deviceGroupBox.Controls.Add(elementsTextBox);
        deviceGroupBox.Location = new System.Drawing.Point(15, 192);
        deviceGroupBox.Name = "deviceGroupBox";
        deviceGroupBox.Size = new System.Drawing.Size(765, 246);
        deviceGroupBox.TabIndex = 1;
        deviceGroupBox.TabStop = false;
        deviceGroupBox.Enter += groupBox1_Enter;
        // 
        // label2
        // 
        label2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
        label2.Location = new System.Drawing.Point(379, 16);
        label2.Name = "label2";
        label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
        label2.Size = new System.Drawing.Size(347, 46);
        label2.TabIndex = 2;
        label2.Text = "Odczyt elementów urządzenia:";
        label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        label2.Click += label2_Click;
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(76, 65);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(234, 92);
        button1.TabIndex = 1;
        button1.Text = "Uruchom tryb kontroli myszy";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // elementsTextBox
        // 
        elementsTextBox.Location = new System.Drawing.Point(379, 65);
        elementsTextBox.Name = "elementsTextBox";
        elementsTextBox.Size = new System.Drawing.Size(377, 174);
        elementsTextBox.TabIndex = 0;
        elementsTextBox.Text = "";
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(264, 13);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(262, 57);
        label1.TabIndex = 2;
        label1.Text = "Wykryte urządzenia:";
        label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // Form2
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(label1);
        Controls.Add(deviceGroupBox);
        Controls.Add(devicesListBox);
        Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
        Text = "JoystickTesterApp";
        deviceGroupBox.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.ListBox devicesListBox;
    private System.Windows.Forms.GroupBox deviceGroupBox;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.RichTextBox elementsTextBox;
    private System.Windows.Forms.Button button1;

    #endregion
}