namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F0 RID: 240
	public partial class frm_DanhSach_ICD : global::System.Windows.Forms.Form
	{
		// Token: 0x06001741 RID: 5953 RVA: 0x002DBA14 File Offset: 0x002D9C14
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x002DBA4C File Offset: 0x002D9C4C
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_DanhSach_ICD));
			this.grd_List = new global::Janus.Windows.GridEX.GridEX();
			((global::System.ComponentModel.ISupportInitialize)this.grd_List).BeginInit();
			base.SuspendLayout();
			this.grd_List.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin mã bệnh ICD</FilterRowInfoText></LocalizableData>";
			this.grd_List.DefaultAlphaMode = global::Janus.Windows.GridEX.AlphaMode.UseAlpha;
			this.grd_List.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grd_List_DesignTimeLayout.LayoutString");
			this.grd_List.DesignTimeLayout = gridEXLayout;
			this.grd_List.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grd_List.DynamicFiltering = true;
			this.grd_List.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grd_List.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grd_List.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grd_List.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grd_List.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grd_List.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grd_List.FrozenColumns = 1;
			this.grd_List.GroupByBoxVisible = false;
			this.grd_List.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grd_List.Location = new global::System.Drawing.Point(0, 0);
			this.grd_List.Name = "grd_List";
			this.grd_List.RecordNavigator = true;
			this.grd_List.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grd_List.Size = new global::System.Drawing.Size(543, 455);
			this.grd_List.TabIndex = 0;
			this.grd_List.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(543, 455);
			base.Controls.Add(this.grd_List);
			this.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_DanhSach_ICD";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Danh mục ICD Bệnh";
			((global::System.ComponentModel.ISupportInitialize)this.grd_List).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400271A RID: 10010
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400271B RID: 10011
		private global::Janus.Windows.GridEX.GridEX grd_List;
	}
}
