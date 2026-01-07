namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200008C RID: 140
	public partial class SearchOnGridView : global::System.Windows.Forms.Form
	{
		// Token: 0x06000731 RID: 1841 RVA: 0x000265B8 File Offset: 0x000247B8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000265F0 File Offset: 0x000247F0
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.LIS.CommonLibrary.SearchOnGridView));
			this.chkCaption = new global::System.Windows.Forms.CheckBox();
			this.StatusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.PResult = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.cmdSearch = new global::System.Windows.Forms.Button();
			this.chkFirstRowFirstCol = new global::System.Windows.Forms.CheckBox();
			this.GroupBox2 = new global::System.Windows.Forms.GroupBox();
			this.chkCol = new global::System.Windows.Forms.CheckBox();
			this.cboValue = new global::System.Windows.Forms.ComboBox();
			this.cboColName = new global::System.Windows.Forms.ComboBox();
			this.chkLike = new global::System.Windows.Forms.CheckBox();
			this.Label16 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.StatusStrip1.SuspendLayout();
			this.GroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			base.SuspendLayout();
			this.chkCaption.AutoSize = true;
			this.chkCaption.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkCaption.Location = new global::System.Drawing.Point(109, 97);
			this.chkCaption.Name = "chkCaption";
			this.chkCaption.Size = new global::System.Drawing.Size(196, 19);
			this.chkCaption.TabIndex = 4;
			this.chkCaption.Text = "Phân biệt chữ hoa, chữ thường";
			this.chkCaption.UseVisualStyleBackColor = true;
			this.StatusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.PResult
			});
			this.StatusStrip1.Location = new global::System.Drawing.Point(0, 245);
			this.StatusStrip1.Name = "StatusStrip1";
			this.StatusStrip1.Size = new global::System.Drawing.Size(407, 22);
			this.StatusStrip1.TabIndex = 63;
			this.StatusStrip1.Text = "StatusStrip1";
			this.PResult.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.PResult.Name = "PResult";
			this.PResult.Size = new global::System.Drawing.Size(392, 17);
			this.PResult.Spring = true;
			this.PResult.Text = "Kết quả";
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdSearch.Location = new global::System.Drawing.Point(120, 208);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(90, 28);
			this.cmdSearch.TabIndex = 59;
			this.cmdSearch.Text = "Tìm kiếm";
			this.cmdSearch.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdSearch.UseVisualStyleBackColor = true;
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.chkFirstRowFirstCol.AutoSize = true;
			this.chkFirstRowFirstCol.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkFirstRowFirstCol.Location = new global::System.Drawing.Point(109, 122);
			this.chkFirstRowFirstCol.Name = "chkFirstRowFirstCol";
			this.chkFirstRowFirstCol.Size = new global::System.Drawing.Size(196, 19);
			this.chkFirstRowFirstCol.TabIndex = 5;
			this.chkFirstRowFirstCol.Text = "Luôn tìm kiếm từ hàng đầu tiên";
			this.chkFirstRowFirstCol.UseVisualStyleBackColor = true;
			this.GroupBox2.Controls.Add(this.chkFirstRowFirstCol);
			this.GroupBox2.Controls.Add(this.chkCaption);
			this.GroupBox2.Controls.Add(this.chkCol);
			this.GroupBox2.Controls.Add(this.cboValue);
			this.GroupBox2.Controls.Add(this.cboColName);
			this.GroupBox2.Controls.Add(this.chkLike);
			this.GroupBox2.Controls.Add(this.Label16);
			this.GroupBox2.Location = new global::System.Drawing.Point(0, 53);
			this.GroupBox2.Name = "GroupBox2";
			this.GroupBox2.Size = new global::System.Drawing.Size(409, 147);
			this.GroupBox2.TabIndex = 58;
			this.GroupBox2.TabStop = false;
			this.chkCol.AutoSize = true;
			this.chkCol.Location = new global::System.Drawing.Point(15, 44);
			this.chkCol.Name = "chkCol";
			this.chkCol.Size = new global::System.Drawing.Size(69, 17);
			this.chkCol.TabIndex = 60;
			this.chkCol.Text = "Theo cột";
			this.chkCol.UseVisualStyleBackColor = true;
			this.cboValue.FormattingEnabled = true;
			this.cboValue.Location = new global::System.Drawing.Point(109, 15);
			this.cboValue.Name = "cboValue";
			this.cboValue.Size = new global::System.Drawing.Size(283, 21);
			this.cboValue.TabIndex = 1;
			this.cboColName.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboColName.FormattingEnabled = true;
			this.cboColName.Location = new global::System.Drawing.Point(109, 42);
			this.cboColName.Name = "cboColName";
			this.cboColName.Size = new global::System.Drawing.Size(283, 21);
			this.cboColName.TabIndex = 2;
			this.chkLike.AutoSize = true;
			this.chkLike.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLike.Location = new global::System.Drawing.Point(109, 72);
			this.chkLike.Name = "chkLike";
			this.chkLike.Size = new global::System.Drawing.Size(131, 19);
			this.chkLike.TabIndex = 3;
			this.chkLike.Text = "Tìm kiếm chính xác";
			this.chkLike.UseVisualStyleBackColor = true;
			this.Label16.AutoSize = true;
			this.Label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label16.ForeColor = global::System.Drawing.Color.Black;
			this.Label16.Location = new global::System.Drawing.Point(12, 18);
			this.Label16.Name = "Label16";
			this.Label16.Size = new global::System.Drawing.Size(59, 15);
			this.Label16.TabIndex = 54;
			this.Label16.Text = "Giá trị tìm";
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.ForeColor = global::System.Drawing.Color.Navy;
			this.Label2.Location = new global::System.Drawing.Point(67, 0);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(330, 44);
			this.Label2.TabIndex = 62;
			this.Label2.Text = "NHẬP THÔNG TIN TÌM KIẾM VÀ NHẤN ENTER";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdClose.Location = new global::System.Drawing.Point(225, 208);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(90, 28);
			this.cmdClose.TabIndex = 60;
			this.cmdClose.Text = "Thoát";
			this.cmdClose.UseVisualStyleBackColor = true;
			this.cmdClose.Click += new global::System.EventHandler(this.cmdClose_Click);
			this.PictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PictureBox1.Image");
			this.PictureBox1.Location = new global::System.Drawing.Point(7, 3);
			this.PictureBox1.Name = "PictureBox1";
			this.PictureBox1.Size = new global::System.Drawing.Size(54, 54);
			this.PictureBox1.TabIndex = 61;
			this.PictureBox1.TabStop = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(407, 267);
			base.Controls.Add(this.PictureBox1);
			base.Controls.Add(this.StatusStrip1);
			base.Controls.Add(this.cmdSearch);
			base.Controls.Add(this.GroupBox2);
			base.Controls.Add(this.Label2);
			base.Controls.Add(this.cmdClose);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "SearchOnGridView";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Tìm kiếm thông tin trên lưới dữ liệu";
			base.Load += new global::System.EventHandler(this.SearchOnGridView_Load);
			this.StatusStrip1.ResumeLayout(false);
			this.StatusStrip1.PerformLayout();
			this.GroupBox2.ResumeLayout(false);
			this.GroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000405 RID: 1029
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000406 RID: 1030
		internal global::System.Windows.Forms.CheckBox chkCaption;

		// Token: 0x04000407 RID: 1031
		internal global::System.Windows.Forms.StatusStrip StatusStrip1;

		// Token: 0x04000408 RID: 1032
		internal global::System.Windows.Forms.ToolStripStatusLabel PResult;

		// Token: 0x04000409 RID: 1033
		internal global::System.Windows.Forms.Button cmdSearch;

		// Token: 0x0400040A RID: 1034
		internal global::System.Windows.Forms.CheckBox chkFirstRowFirstCol;

		// Token: 0x0400040B RID: 1035
		internal global::System.Windows.Forms.GroupBox GroupBox2;

		// Token: 0x0400040C RID: 1036
		internal global::System.Windows.Forms.CheckBox chkCol;

		// Token: 0x0400040D RID: 1037
		internal global::System.Windows.Forms.ComboBox cboValue;

		// Token: 0x0400040E RID: 1038
		internal global::System.Windows.Forms.ComboBox cboColName;

		// Token: 0x0400040F RID: 1039
		internal global::System.Windows.Forms.CheckBox chkLike;

		// Token: 0x04000410 RID: 1040
		internal global::System.Windows.Forms.Label Label16;

		// Token: 0x04000411 RID: 1041
		internal global::System.Windows.Forms.Label Label2;

		// Token: 0x04000412 RID: 1042
		internal global::System.Windows.Forms.Button cmdClose;

		// Token: 0x04000413 RID: 1043
		internal global::System.Windows.Forms.PictureBox PictureBox1;
	}
}
