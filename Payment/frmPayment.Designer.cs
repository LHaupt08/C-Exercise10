namespace Payment
{
    partial class frmPayment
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
            groupBilling = new GroupBox();
            rdoBillCustomer = new RadioButton();
            rdoCreditCard = new RadioButton();
            lstCreditCardType = new ListBox();
            lblCreditCardType = new Label();
            lblCardNumber = new Label();
            txtCardNumber = new TextBox();
            label3 = new Label();
            chkDefault = new CheckBox();
            btnOk = new Button();
            btnCancel = new Button();
            cboExpirationMonth = new ComboBox();
            cboExpirationYear = new ComboBox();
            groupBilling.SuspendLayout();
            SuspendLayout();
            // 
            // groupBilling
            // 
            groupBilling.Controls.Add(rdoBillCustomer);
            groupBilling.Controls.Add(rdoCreditCard);
            groupBilling.Location = new Point(12, 12);
            groupBilling.Name = "groupBilling";
            groupBilling.Size = new Size(339, 70);
            groupBilling.TabIndex = 7;
            groupBilling.TabStop = false;
            groupBilling.Text = "Billing";
            // 
            // rdoBillCustomer
            // 
            rdoBillCustomer.AutoSize = true;
            rdoBillCustomer.Location = new Point(205, 34);
            rdoBillCustomer.Name = "rdoBillCustomer";
            rdoBillCustomer.Size = new Size(96, 19);
            rdoBillCustomer.TabIndex = 1;
            rdoBillCustomer.Text = "Bill Customer";
            rdoBillCustomer.UseVisualStyleBackColor = true;
            rdoBillCustomer.CheckedChanged += Billing_CheckedChanged;
            // 
            // rdoCreditCard
            // 
            rdoCreditCard.AutoSize = true;
            rdoCreditCard.Checked = true;
            rdoCreditCard.Location = new Point(23, 34);
            rdoCreditCard.Name = "rdoCreditCard";
            rdoCreditCard.Size = new Size(85, 19);
            rdoCreditCard.TabIndex = 0;
            rdoCreditCard.TabStop = true;
            rdoCreditCard.Text = "Credit Card";
            rdoCreditCard.UseVisualStyleBackColor = true;
            // 
            // lstCreditCardType
            // 
            lstCreditCardType.FormattingEnabled = true;
            lstCreditCardType.ItemHeight = 15;
            lstCreditCardType.Location = new Point(152, 88);
            lstCreditCardType.Name = "lstCreditCardType";
            lstCreditCardType.Size = new Size(199, 64);
            lstCreditCardType.TabIndex = 0;
            // 
            // lblCreditCardType
            // 
            lblCreditCardType.AutoSize = true;
            lblCreditCardType.Location = new Point(12, 88);
            lblCreditCardType.Name = "lblCreditCardType";
            lblCreditCardType.Size = new Size(98, 15);
            lblCreditCardType.TabIndex = 10;
            lblCreditCardType.Text = "Credit Card Type:";
            // 
            // lblCardNumber
            // 
            lblCardNumber.AutoSize = true;
            lblCardNumber.Location = new Point(12, 161);
            lblCardNumber.Name = "lblCardNumber";
            lblCardNumber.Size = new Size(82, 15);
            lblCardNumber.TabIndex = 12;
            lblCardNumber.Text = "Card Number:";
            // 
            // txtCardNumber
            // 
            txtCardNumber.Location = new Point(152, 158);
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.Size = new Size(199, 23);
            txtCardNumber.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 196);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 13;
            label3.Text = "Expiration date:";
            // 
            // chkDefault
            // 
            chkDefault.AutoSize = true;
            chkDefault.Checked = true;
            chkDefault.CheckState = CheckState.Checked;
            chkDefault.Location = new Point(12, 222);
            chkDefault.Name = "chkDefault";
            chkDefault.Size = new Size(177, 19);
            chkDefault.TabIndex = 4;
            chkDefault.Text = "Set as default billing method";
            chkDefault.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(181, 247);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 5;
            btnOk.Text = "&OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(276, 247);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // cboExpirationMonth
            // 
            cboExpirationMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExpirationMonth.FormattingEnabled = true;
            cboExpirationMonth.Location = new Point(106, 193);
            cboExpirationMonth.Name = "cboExpirationMonth";
            cboExpirationMonth.Size = new Size(121, 23);
            cboExpirationMonth.TabIndex = 2;
            // 
            // cboExpirationYear
            // 
            cboExpirationYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExpirationYear.FormattingEnabled = true;
            cboExpirationYear.Location = new Point(233, 193);
            cboExpirationYear.Name = "cboExpirationYear";
            cboExpirationYear.Size = new Size(121, 23);
            cboExpirationYear.TabIndex = 3;
            // 
            // frmPayment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(363, 284);
            Controls.Add(cboExpirationYear);
            Controls.Add(cboExpirationMonth);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(chkDefault);
            Controls.Add(label3);
            Controls.Add(txtCardNumber);
            Controls.Add(lblCardNumber);
            Controls.Add(lblCreditCardType);
            Controls.Add(lstCreditCardType);
            Controls.Add(groupBilling);
            Name = "frmPayment";
            Text = "Payment";
            Load += frmPayment_Load;
            groupBilling.ResumeLayout(false);
            groupBilling.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBilling;
        private RadioButton rdoBillCustomer;
        private RadioButton rdoCreditCard;
        private ListBox lstCreditCardType;
        private Label lblCreditCardType;
        private Label lblCardNumber;
        private TextBox txtCardNumber;
        private Label label3;
        private CheckBox chkDefault;
        private Button btnOk;
        private Button btnCancel;
        private ComboBox cboExpirationMonth;
        private ComboBox cboExpirationYear;
    }
}