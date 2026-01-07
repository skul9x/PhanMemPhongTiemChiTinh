namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001C RID: 28
	public partial class frm_ListOfRoleFunction : global::System.Windows.Forms.Form
	{
		// Token: 0x060002DB RID: 731 RVA: 0x0001F318 File Offset: 0x0001D718
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				bool flag = this.components != null;
				if (flag)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001F51C File Offset: 0x0001D91C
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frm_ListOfRoleFunction));
			this.grdList = new global::System.Windows.Forms.DataGrid();
			this.Sys_ROLES = new global::System.Windows.Forms.DataGridTableStyle();
			this.DataGridTextBoxColumn1 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn2 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn3 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn4 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.cmdClose = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.SuspendLayout();
			this.grdList.BackgroundColor = global::System.Drawing.Color.White;
			this.grdList.CaptionVisible = false;
			this.grdList.DataMember = "";
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grdList.HeaderForeColor = global::System.Drawing.SystemColors.ControlText;
			global::System.Windows.Forms.Control grdList = this.grdList;
			global::System.Drawing.Point location = new global::System.Drawing.Point(0, 0);
			grdList.Location = location;
			this.grdList.Name = "grdList";
			this.grdList.RowHeaderWidth = 0;
			global::System.Windows.Forms.Control grdList2 = this.grdList;
			global::System.Drawing.Size size = new global::System.Drawing.Size(534, 318);
			grdList2.Size = size;
			this.grdList.TabIndex = 0;
			this.grdList.TableStyles.AddRange(new global::System.Windows.Forms.DataGridTableStyle[]
			{
				this.Sys_ROLES
			});
			this.Sys_ROLES.DataGrid = this.grdList;
			this.Sys_ROLES.GridColumnStyles.AddRange(new global::System.Windows.Forms.DataGridColumnStyle[]
			{
				this.DataGridTextBoxColumn1,
				this.DataGridTextBoxColumn2,
				this.DataGridTextBoxColumn3,
				this.DataGridTextBoxColumn4
			});
			this.Sys_ROLES.HeaderForeColor = global::System.Drawing.SystemColors.ControlText;
			this.Sys_ROLES.MappingName = "";
			this.DataGridTextBoxColumn1.Format = "";
			this.DataGridTextBoxColumn1.FormatInfo = null;
			this.DataGridTextBoxColumn1.MappingName = "";
			this.DataGridTextBoxColumn1.NullText = "";
			this.DataGridTextBoxColumn1.Width = 0;
			this.DataGridTextBoxColumn2.Format = "";
			this.DataGridTextBoxColumn2.FormatInfo = null;
			this.DataGridTextBoxColumn2.HeaderText = "Tên Role-Tiếng Việt";
			this.DataGridTextBoxColumn2.MappingName = "sRoleName";
			this.DataGridTextBoxColumn2.NullText = "";
			this.DataGridTextBoxColumn2.Width = 150;
			this.DataGridTextBoxColumn3.Format = "";
			this.DataGridTextBoxColumn3.FormatInfo = null;
			this.DataGridTextBoxColumn3.HeaderText = "Tên Role-Tiếng Anh";
			this.DataGridTextBoxColumn3.MappingName = "sEngRoleName";
			this.DataGridTextBoxColumn3.NullText = "";
			this.DataGridTextBoxColumn3.Width = 150;
			this.DataGridTextBoxColumn4.Format = "";
			this.DataGridTextBoxColumn4.FormatInfo = null;
			this.DataGridTextBoxColumn4.HeaderText = "Tên chức năng";
			this.DataGridTextBoxColumn4.MappingName = "sFunctionName";
			this.DataGridTextBoxColumn4.NullText = "";
			this.DataGridTextBoxColumn4.Width = 150;
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			location = new global::System.Drawing.Point(3, 324);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			size = new global::System.Drawing.Size(525, 3);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 1;
			this.GroupBox1.TabStop = false;
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(219, 333);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(99, 30);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 2;
			this.cmdClose.Text = "Thoát";
			this.AcceptButton = this.cmdClose;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(534, 368);
			this.ClientSize = size;
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.grdList);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frm_ListOfRoleFunction";
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách các Role đang gắn với chức năng này";
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.ResumeLayout(false);
		}

		// Token: 0x04000131 RID: 305
		private global::System.ComponentModel.IContainer components;
	}
}
