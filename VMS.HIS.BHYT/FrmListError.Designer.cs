namespace VMS.HIS.BHYT
{
	// Token: 0x02000002 RID: 2
	public partial class FrmListError : global::System.Windows.Forms.Form
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000021D0 File Offset: 0x000003D0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002208 File Offset: 0x00000408
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.BHYT.FrmListError));
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.lblMessga = new global::System.Windows.Forms.Label();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.BackColor = global::System.Drawing.SystemColors.GradientInactiveCaption;
			this.splitContainer1.Panel1.Controls.Add(this.lblMessga);
			this.splitContainer1.Panel1.Controls.Add(this.cmdTimKiem);
			this.splitContainer1.Panel2.Controls.Add(this.grdList);
			this.splitContainer1.Size = new global::System.Drawing.Size(741, 391);
			this.splitContainer1.SplitterDistance = 46;
			this.splitContainer1.TabIndex = 0;
			this.lblMessga.Font = new global::System.Drawing.Font("Arial", 13f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessga.Location = new global::System.Drawing.Point(29, 11);
			this.lblMessga.Name = "lblMessga";
			this.lblMessga.Size = new global::System.Drawing.Size(516, 23);
			this.lblMessga.TabIndex = 5;
			this.lblMessga.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(602, 7);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(127, 33);
			this.cmdTimKiem.TabIndex = 4;
			this.cmdTimKiem.Text = "Xuất Excel";
			this.cmdTimKiem.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdTimKiem.Click += new global::System.EventHandler(this.cmdTimKiem_Click);
			this.grdList.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectionMode = global::Janus.Windows.GridEX.SelectionMode.MultipleSelection;
			this.grdList.Size = new global::System.Drawing.Size(741, 341);
			this.grdList.TabIndex = 2;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.gridEXExporter1.GridEX = this.grdList;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(741, 391);
			base.Controls.Add(this.splitContainer1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmListError";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Danh sách lỗi dữ liệu";
			base.Load += new global::System.EventHandler(this.FrmListError_Load);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000002 RID: 2
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000003 RID: 3
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04000004 RID: 4
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000005 RID: 5
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x04000006 RID: 6
		private global::System.Windows.Forms.Label lblMessga;

		// Token: 0x04000007 RID: 7
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000008 RID: 8
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;
	}
}
