namespace VNS.HIS.UI.HinhAnh
{
	// Token: 0x02000066 RID: 102
	public partial class frm_DynamicSetup : global::System.Windows.Forms.Form
	{
		// Token: 0x060006DF RID: 1759 RVA: 0x000F4960 File Offset: 0x000F2B60
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000F4998 File Offset: 0x000F2B98
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.HinhAnh.frm_DynamicSetup));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.cmdConfig);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Controls.Add(this.cmdSave);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 513);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(784, 49);
			this.panel1.TabIndex = 0;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(3, 3);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(43, 34);
			this.cmdConfig.TabIndex = 505;
			this.cmdConfig.TabStop = false;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(657, 6);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(115, 31);
			this.cmdExit.TabIndex = 10;
			this.cmdExit.Text = "Hủy bỏ(Esc)";
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(510, 6);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(132, 31);
			this.cmdSave.TabIndex = 9;
			this.cmdSave.Text = "Cập nhập(Ctrl+S)";
			this.toolTip1.SetToolTip(this.cmdSave, "Cập nhật lại tất cả dữ liệu");
			this.grdList.AllowAddNew = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.AllowDelete = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.AutoEdit = true;
			this.grdList.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			this.grdList.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HeaderFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaderFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(784, 513);
			this.grdList.TabIndex = 0;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_DynamicSetup";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Khai báo các mã - giá trị nhập kết quả CĐHA";
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000D2F RID: 3375
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000D30 RID: 3376
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000D31 RID: 3377
		public global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000D32 RID: 3378
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000D33 RID: 3379
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000D34 RID: 3380
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x04000D35 RID: 3381
		private global::System.Windows.Forms.ToolTip toolTip1;
	}
}
