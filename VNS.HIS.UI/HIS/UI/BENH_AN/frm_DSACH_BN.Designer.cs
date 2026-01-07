namespace VNS.HIS.UI.BENH_AN
{
	// Token: 0x0200005E RID: 94
	public partial class frm_DSACH_BN : global::System.Windows.Forms.Form
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x000E41FC File Offset: 0x000E23FC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000E4234 File Offset: 0x000E2434
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BENH_AN.frm_DSACH_BN));
			this.grdPatient = new global::Janus.Windows.GridEX.GridEX();
			((global::System.ComponentModel.ISupportInitialize)this.grdPatient).BeginInit();
			base.SuspendLayout();
			this.grdPatient.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdPatient.ColumnAutoResize = true;
			this.grdPatient.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPatient_DesignTimeLayout.LayoutString");
			this.grdPatient.DesignTimeLayout = gridEXLayout;
			this.grdPatient.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPatient.DynamicFiltering = true;
			this.grdPatient.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdPatient.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPatient.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPatient.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdPatient.GroupByBoxVisible = false;
			this.grdPatient.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPatient.Location = new global::System.Drawing.Point(0, 0);
			this.grdPatient.Name = "grdPatient";
			this.grdPatient.RecordNavigator = true;
			this.grdPatient.Size = new global::System.Drawing.Size(594, 269);
			this.grdPatient.TabIndex = 0;
			this.grdPatient.DoubleClick += new global::System.EventHandler(this.grdPatient_DoubleClick);
			this.grdPatient.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.grdPatient_KeyDown);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(594, 269);
			base.Controls.Add(this.grdPatient);
			base.KeyPreview = true;
			base.Name = "frm_DSACH_BN";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Danh sách thông tin tìm kiếm bệnh nhân";
			base.Load += new global::System.EventHandler(this.frm_DSACH_BN_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grdPatient).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000C06 RID: 3078
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000C07 RID: 3079
		private global::Janus.Windows.GridEX.GridEX grdPatient;
	}
}
