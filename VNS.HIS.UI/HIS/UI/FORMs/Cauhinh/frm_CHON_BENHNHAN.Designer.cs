namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x020000ED RID: 237
	public partial class frm_CHON_BENHNHAN : global::System.Windows.Forms.Form
	{
		// Token: 0x060016E3 RID: 5859 RVA: 0x002D1420 File Offset: 0x002CF620
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x002D1458 File Offset: 0x002CF658
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Cauhinh.frm_CHON_BENHNHAN));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grdPatientList = new global::Janus.Windows.GridEX.GridEX();
			((global::System.ComponentModel.ISupportInitialize)this.grdPatientList).BeginInit();
			base.SuspendLayout();
			this.grdPatientList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdPatientList.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("grdPatientList.BackgroundImage");
			this.grdPatientList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPatientList_DesignTimeLayout.LayoutString");
			this.grdPatientList.DesignTimeLayout = gridEXLayout;
			this.grdPatientList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPatientList.DynamicFiltering = true;
			this.grdPatientList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPatientList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdPatientList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPatientList.FocusStyle = global::Janus.Windows.GridEX.FocusStyle.Solid;
			this.grdPatientList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdPatientList.GridLineStyle = global::Janus.Windows.GridEX.GridLineStyle.Solid;
			this.grdPatientList.GroupByBoxVisible = false;
			this.grdPatientList.Location = new global::System.Drawing.Point(0, 0);
			this.grdPatientList.Name = "grdPatientList";
			this.grdPatientList.RecordNavigator = true;
			this.grdPatientList.Size = new global::System.Drawing.Size(784, 562);
			this.grdPatientList.TabIndex = 27;
			this.grdPatientList.TreeLines = false;
			this.grdPatientList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.grdPatientList);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_CHON_BENHNHAN";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chọn Bệnh nhân";
			((global::System.ComponentModel.ISupportInitialize)this.grdPatientList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400269F RID: 9887
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040026A0 RID: 9888
		private global::Janus.Windows.GridEX.GridEX grdPatientList;
	}
}
