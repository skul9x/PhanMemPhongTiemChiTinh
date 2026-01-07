namespace VNS.QMS
{
	// Token: 0x02000005 RID: 5
	public partial class frm_QMS : global::System.Windows.Forms.Form
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00002A18 File Offset: 0x00000C18
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002A50 File Offset: 0x00000C50
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.QMS.frm_QMS));
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdConfig = new global::System.Windows.Forms.Button();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label4 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.tabkhoaKcb = new global::System.Windows.Forms.TabControl();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.panel1.SuspendLayout();
			this.panel3.SuspendLayout();
			this.tabkhoaKcb.SuspendLayout();
			base.SuspendLayout();
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.BackgroundImage = (global::System.Drawing.Image)resources.GetObject("cmdConfig.BackgroundImage");
			this.cmdConfig.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.cmdConfig.Location = new global::System.Drawing.Point(978, 0);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(40, 35);
			this.cmdConfig.TabIndex = 45;
			this.toolTip1.SetToolTip(this.cmdConfig, "Nhấn vào đây để cấu hình một số thông tin");
			this.cmdConfig.UseVisualStyleBackColor = true;
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 35);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1018, 57);
			this.panel1.TabIndex = 25;
			this.label4.BackColor = global::System.Drawing.Color.Transparent;
			this.label4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label4.Font = new global::System.Drawing.Font("Arial", 14f, global::System.Drawing.FontStyle.Italic);
			this.label4.ForeColor = global::System.Drawing.Color.Navy;
			this.label4.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label4.Location = new global::System.Drawing.Point(75, 0);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(943, 57);
			this.label4.TabIndex = 26;
			this.label4.Text = "Bạn nhấn vào các nút Lấy số để thực hiện cấp phát số. Muốn in nhiều số bắt đầu từ số đang có, bạn chọn mục Lấy thêm và nhập số lượng số cần in thêm, sau đó nhấn nút Lấy số để thực hiện in";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)resources.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(75, 57);
			this.panel2.TabIndex = 25;
			this.lblMessage.BackColor = global::System.Drawing.Color.SteelBlue;
			this.lblMessage.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lblMessage.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessage.ForeColor = global::System.Drawing.Color.White;
			this.lblMessage.Location = new global::System.Drawing.Point(0, 0);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(1018, 35);
			this.lblMessage.TabIndex = 8;
			this.lblMessage.Text = "BỆNH VIỆN NỘI TIẾT TW CƠ SỞ II";
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel3.Controls.Add(this.cmdConfig);
			this.panel3.Controls.Add(this.tabkhoaKcb);
			this.panel3.Controls.Add(this.panel1);
			this.panel3.Controls.Add(this.lblMessage);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new global::System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(1018, 740);
			this.panel3.TabIndex = 27;
			this.tabkhoaKcb.Controls.Add(this.tabPage2);
			this.tabkhoaKcb.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabkhoaKcb.Font = new global::System.Drawing.Font("Arial", 15.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabkhoaKcb.Location = new global::System.Drawing.Point(0, 92);
			this.tabkhoaKcb.Name = "tabkhoaKcb";
			this.tabkhoaKcb.SelectedIndex = 0;
			this.tabkhoaKcb.Size = new global::System.Drawing.Size(1018, 648);
			this.tabkhoaKcb.TabIndex = 48;
			this.tabPage2.Location = new global::System.Drawing.Point(4, 33);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(1010, 611);
			this.tabPage2.TabIndex = 0;
			this.tabPage2.Text = "Số khám bệnh khoa KCB thường";
			this.tabPage2.UseVisualStyleBackColor = true;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1018, 740);
			base.Controls.Add(this.panel3);
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.Name = "frm_QMS";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "LẤY SỐ CHỜ TIẾP ĐÓN KCB";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.panel1.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.tabkhoaKcb.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000003 RID: 3
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000004 RID: 4
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000005 RID: 5
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000006 RID: 6
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000007 RID: 7
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000008 RID: 8
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04000009 RID: 9
		private global::System.Windows.Forms.Button cmdConfig;

		// Token: 0x0400000A RID: 10
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x0400000B RID: 11
		private global::System.Windows.Forms.TabControl tabkhoaKcb;

		// Token: 0x0400000C RID: 12
		private global::System.Windows.Forms.TabPage tabPage2;
	}
}
