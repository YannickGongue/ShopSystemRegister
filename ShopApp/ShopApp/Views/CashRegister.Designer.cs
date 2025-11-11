
namespace ShopSystem
{
    partial class CashRegister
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
            this.dgvTransaction = new System.Windows.Forms.DataGridView();
            this.dgvColArticleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvColDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvColArticleType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvArticleAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvColDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbSearch = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbAmount = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.tbArticleType = new System.Windows.Forms.TextBox();
            this.lblArticleId = new System.Windows.Forms.Label();
            this.tbTotalAmount = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tbArticleID = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransaction)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTransaction
            // 
            this.dgvTransaction.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransaction.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvColArticleId,
            this.dgvColDate,
            this.dgvColArticleType,
            this.dgvArticleAmount,
            this.dgvColDescription});
            this.dgvTransaction.Location = new System.Drawing.Point(12, 64);
            this.dgvTransaction.Name = "dgvTransaction";
            this.dgvTransaction.RowHeadersWidth = 62;
            this.dgvTransaction.RowTemplate.Height = 33;
            this.dgvTransaction.Size = new System.Drawing.Size(767, 333);
            this.dgvTransaction.TabIndex = 0;
            // 
            // dgvColArticleId
            // 
            this.dgvColArticleId.HeaderText = "ArticleId";
            this.dgvColArticleId.MinimumWidth = 8;
            this.dgvColArticleId.Name = "dgvColArticleId";
            this.dgvColArticleId.Width = 150;
            // 
            // dgvColDate
            // 
            this.dgvColDate.HeaderText = "Date";
            this.dgvColDate.MinimumWidth = 8;
            this.dgvColDate.Name = "dgvColDate";
            this.dgvColDate.Width = 150;
            // 
            // dgvColArticleType
            // 
            this.dgvColArticleType.HeaderText = "ArticleType";
            this.dgvColArticleType.MinimumWidth = 8;
            this.dgvColArticleType.Name = "dgvColArticleType";
            this.dgvColArticleType.Width = 150;
            // 
            // dgvArticleAmount
            // 
            this.dgvArticleAmount.HeaderText = "ArticleAmount";
            this.dgvArticleAmount.MinimumWidth = 8;
            this.dgvArticleAmount.Name = "dgvArticleAmount";
            this.dgvArticleAmount.Width = 150;
            // 
            // dgvColDescription
            // 
            this.dgvColDescription.HeaderText = "Description";
            this.dgvColDescription.MinimumWidth = 8;
            this.dgvColDescription.Name = "dgvColDescription";
            this.dgvColDescription.Width = 150;
            // 
            // tbSearch
            // 
            this.tbSearch.Location = new System.Drawing.Point(-3089, -173);
            this.tbSearch.Name = "tbSearch";
            this.tbSearch.Size = new System.Drawing.Size(507, 31);
            this.tbSearch.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Location = new System.Drawing.Point(591, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(169, 46);
            this.button1.TabIndex = 2;
            this.button1.Text = "Article search";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbAmount);
            this.groupBox1.Controls.Add(this.lblAmount);
            this.groupBox1.Controls.Add(this.lblType);
            this.groupBox1.Controls.Add(this.tbArticleType);
            this.groupBox1.Controls.Add(this.lblArticleId);
            this.groupBox1.Location = new System.Drawing.Point(788, 64);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(367, 279);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Article Info";
            // 
            // tbAmount
            // 
            this.tbAmount.Location = new System.Drawing.Point(233, 32613);
            this.tbAmount.Name = "tbAmount";
            this.tbAmount.Size = new System.Drawing.Size(575, 31);
            this.tbAmount.TabIndex = 4;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(19, 170);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(86, 25);
            this.lblAmount.TabIndex = 3;
            this.lblAmount.Text = "Amount :";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(29, 114);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(58, 25);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Type :";
            // 
            // tbArticleType
            // 
            this.tbArticleType.Location = new System.Drawing.Point(-2997, -170);
            this.tbArticleType.Name = "tbArticleType";
            this.tbArticleType.Size = new System.Drawing.Size(507, 31);
            this.tbArticleType.TabIndex = 1;
            // 
            // lblArticleId
            // 
            this.lblArticleId.AutoSize = true;
            this.lblArticleId.Location = new System.Drawing.Point(20, 62);
            this.lblArticleId.Name = "lblArticleId";
            this.lblArticleId.Size = new System.Drawing.Size(86, 25);
            this.lblArticleId.TabIndex = 0;
            this.lblArticleId.Text = "ArticleId :";
            // 
            // tbTotalAmount
            // 
            this.tbTotalAmount.Location = new System.Drawing.Point(87, 756);
            this.tbTotalAmount.Name = "tbTotalAmount";
            this.tbTotalAmount.Size = new System.Drawing.Size(338, 31);
            this.tbTotalAmount.TabIndex = 4;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnRefresh.Location = new System.Drawing.Point(554, 425);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(225, 48);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = " Total Amount refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // tbArticleID
            // 
            this.tbArticleID.Location = new System.Drawing.Point(237, 755);
            this.tbArticleID.Name = "tbArticleID";
            this.tbArticleID.Size = new System.Drawing.Size(338, 31);
            this.tbArticleID.TabIndex = 6;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAdd.Location = new System.Drawing.Point(788, 349);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(112, 48);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnSave.Location = new System.Drawing.Point(906, 349);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(112, 48);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnDelete.Location = new System.Drawing.Point(1024, 349);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(125, 48);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // CashRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1167, 488);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.tbArticleID);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.tbTotalAmount);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tbSearch);
            this.Controls.Add(this.dgvTransaction);
            this.Name = "CashRegister";
            this.Text = "Cash Register";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransaction)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTransaction;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvColArticleId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvColDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvColArticleType;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvArticleAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvColDescription;
        private System.Windows.Forms.TextBox tbSearch;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblArticleId;
        private System.Windows.Forms.TextBox tbTotalAmount;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox tbAmount;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.TextBox tbArticleType;
        private System.Windows.Forms.TextBox tbArticleID;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
    }
}

