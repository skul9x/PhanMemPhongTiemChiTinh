namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AD RID: 173
	public partial class frm_ThuocChoXacNhan : global::System.Windows.Forms.Form
	{
		// Token: 0x06000E2A RID: 3626 RVA: 0x001BF738 File Offset: 0x001BD938
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x001BF770 File Offset: 0x001BD970
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_ThuocChoXacNhan));
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdxoacho = new global::Janus.Windows.EditControls.UIButton();
			this.cmdthoat = new global::Janus.Windows.EditControls.UIButton();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin cập nhập số lượng tồn</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(894, 307);
			this.grdList.TabIndex = 1;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiGroupBox1.Controls.Add(this.cmdxoacho);
			this.uiGroupBox1.Controls.Add(this.cmdthoat);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 307);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(894, 70);
			this.uiGroupBox1.TabIndex = 2;
			this.uiGroupBox1.Text = "Chức năng";
			this.cmdxoacho.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdxoacho.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdxoacho.Location = new global::System.Drawing.Point(319, 20);
			this.cmdxoacho.Name = "cmdxoacho";
			this.cmdxoacho.Size = new global::System.Drawing.Size(128, 31);
			this.cmdxoacho.TabIndex = 471;
			this.cmdxoacho.Text = "Xóa thuốc chờ";
			this.cmdxoacho.Visible = false;
			this.cmdxoacho.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdxoacho.Click += new global::System.EventHandler(this.cmdxoacho_Click);
			this.cmdthoat.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdthoat.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdthoat.Location = new global::System.Drawing.Point(453, 20);
			this.cmdthoat.Name = "cmdthoat";
			this.cmdthoat.Size = new global::System.Drawing.Size(128, 31);
			this.cmdthoat.TabIndex = 470;
			this.cmdthoat.Text = "Thoát";
			this.cmdthoat.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdthoat.Click += new global::System.EventHandler(this.cmdthoat_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(894, 377);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.uiGroupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ThuocChoXacNhan";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thuốc chờ xác nhận";
			base.Load += new global::System.EventHandler(this.frm_ThuocChoXacNhan_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04001831 RID: 6193
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001832 RID: 6194
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001833 RID: 6195
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001834 RID: 6196
		private global::Janus.Windows.EditControls.UIButton cmdxoacho;

		// Token: 0x04001835 RID: 6197
		private global::Janus.Windows.EditControls.UIButton cmdthoat;
	}
}
