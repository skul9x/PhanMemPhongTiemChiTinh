namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x0200006A RID: 106
	public partial class frm_ViewImages : global::System.Windows.Forms.Form
	{
		// Token: 0x06000718 RID: 1816 RVA: 0x000FBFA8 File Offset: 0x000FA1A8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x000FBFE0 File Offset: 0x000FA1E0
		private void InitializeComponent()
		{
			this.pic4 = new global::System.Windows.Forms.Integration.ElementHost();
			this.imgBox1 = new global::WPF.UCs.ImgBox();
			this.pic3 = new global::System.Windows.Forms.Integration.ElementHost();
			this.imgBox2 = new global::WPF.UCs.ImgBox();
			this.pic2 = new global::System.Windows.Forms.Integration.ElementHost();
			this.imgBox3 = new global::WPF.UCs.ImgBox();
			this.pic1 = new global::System.Windows.Forms.Integration.ElementHost();
			this.imgBox4 = new global::WPF.UCs.ImgBox();
			base.SuspendLayout();
			this.pic4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.pic4.Location = new global::System.Drawing.Point(394, 284);
			this.pic4.Name = "pic4";
			this.pic4.Size = new global::System.Drawing.Size(370, 270);
			this.pic4.TabIndex = 484;
			this.pic4.TabStop = false;
			this.pic4.Text = "elementHost3";
			this.pic4.Child = this.imgBox1;
			this.pic3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.pic3.Location = new global::System.Drawing.Point(18, 284);
			this.pic3.Name = "pic3";
			this.pic3.Size = new global::System.Drawing.Size(370, 270);
			this.pic3.TabIndex = 483;
			this.pic3.TabStop = false;
			this.pic3.Text = "elementHost4";
			this.pic3.Child = this.imgBox2;
			this.pic2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.pic2.Location = new global::System.Drawing.Point(394, 8);
			this.pic2.Name = "pic2";
			this.pic2.Size = new global::System.Drawing.Size(370, 270);
			this.pic2.TabIndex = 482;
			this.pic2.TabStop = false;
			this.pic2.Text = "elementHost2";
			this.pic2.Child = this.imgBox3;
			this.pic1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.pic1.Location = new global::System.Drawing.Point(18, 8);
			this.pic1.Name = "pic1";
			this.pic1.Size = new global::System.Drawing.Size(370, 270);
			this.pic1.TabIndex = 481;
			this.pic1.TabStop = false;
			this.pic1.Text = "elementHost1";
			this.pic1.Child = this.imgBox4;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(784, 560);
			base.Controls.Add(this.pic4);
			base.Controls.Add(this.pic3);
			base.Controls.Add(this.pic2);
			base.Controls.Add(this.pic1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ViewImages";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Xem ảnh Nội soi, siêu âm...(Nhấn F5 để nạp lại ảnh)";
			base.ResumeLayout(false);
		}

		// Token: 0x04000DB9 RID: 3513
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000DBA RID: 3514
		private global::System.Windows.Forms.Integration.ElementHost pic4;

		// Token: 0x04000DBB RID: 3515
		private global::WPF.UCs.ImgBox imgBox1;

		// Token: 0x04000DBC RID: 3516
		private global::System.Windows.Forms.Integration.ElementHost pic3;

		// Token: 0x04000DBD RID: 3517
		private global::WPF.UCs.ImgBox imgBox2;

		// Token: 0x04000DBE RID: 3518
		private global::System.Windows.Forms.Integration.ElementHost pic2;

		// Token: 0x04000DBF RID: 3519
		private global::WPF.UCs.ImgBox imgBox3;

		// Token: 0x04000DC0 RID: 3520
		private global::System.Windows.Forms.Integration.ElementHost pic1;

		// Token: 0x04000DC1 RID: 3521
		private global::WPF.UCs.ImgBox imgBox4;
	}
}
