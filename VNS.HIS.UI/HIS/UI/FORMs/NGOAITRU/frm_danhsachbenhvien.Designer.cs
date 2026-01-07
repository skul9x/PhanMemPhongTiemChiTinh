namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000CE RID: 206
	public partial class frm_danhsachbenhvien : global::System.Windows.Forms.Form
	{
		// Token: 0x060012B7 RID: 4791 RVA: 0x0024D6FC File Offset: 0x0024B8FC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x0024D734 File Offset: 0x0024B934
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.frm_danhsachbenhvien));
			this.grd_List = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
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
			this.grd_List.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grd_List.FrozenColumns = 1;
			this.grd_List.GroupByBoxVisible = false;
			this.grd_List.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grd_List.Location = new global::System.Drawing.Point(0, 0);
			this.grd_List.Name = "grd_List";
			this.grd_List.RecordNavigator = true;
			this.grd_List.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grd_List.Size = new global::System.Drawing.Size(915, 648);
			this.grd_List.TabIndex = 1;
			this.toolTip1.SetToolTip(this.grd_List, "Click đúp chuột hoặc nhấn phím Enter để chọn Bệnh viện");
			this.grd_List.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(915, 648);
			base.Controls.Add(this.grd_List);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_danhsachbenhvien";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách bệnh viện";
			((global::System.ComponentModel.ISupportInitialize)this.grd_List).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04001F7F RID: 8063
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001F80 RID: 8064
		private global::Janus.Windows.GridEX.GridEX grd_List;

		// Token: 0x04001F81 RID: 8065
		private global::System.Windows.Forms.ToolTip toolTip1;
	}
}
