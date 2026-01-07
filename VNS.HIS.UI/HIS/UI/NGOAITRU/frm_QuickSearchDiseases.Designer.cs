namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F8 RID: 248
	public partial class frm_QuickSearchDiseases : global::System.Windows.Forms.Form
	{
		// Token: 0x06001A5B RID: 6747 RVA: 0x003402D8 File Offset: 0x0033E4D8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x00340310 File Offset: 0x0033E510
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_QuickSearchDiseases));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grdSearch = new global::Janus.Windows.GridEX.GridEX();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.cmdAccept = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.grdSearch).BeginInit();
			base.SuspendLayout();
			this.grdSearch.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdSearch.AlternatingColors = true;
			this.grdSearch.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("grdSearch.BackgroundImage");
			this.grdSearch.ColumnAutoResize = true;
			this.grdSearch.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdSearch_DesignTimeLayout.LayoutString");
			this.grdSearch.DesignTimeLayout = gridEXLayout;
			this.grdSearch.DynamicFiltering = true;
			this.grdSearch.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdSearch.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdSearch.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdSearch.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdSearch.FocusStyle = global::Janus.Windows.GridEX.FocusStyle.Solid;
			this.grdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdSearch.GroupByBoxVisible = false;
			this.grdSearch.Location = new global::System.Drawing.Point(3, 8);
			this.grdSearch.Name = "grdSearch";
			this.grdSearch.RecordNavigator = true;
			this.grdSearch.Size = new global::System.Drawing.Size(441, 488);
			this.grdSearch.TabIndex = 24;
			this.grdSearch.TreeLines = false;
			this.grdSearch.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdClose.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdClose.Location = new global::System.Drawing.Point(209, 502);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(124, 42);
			this.cmdClose.TabIndex = 2;
			this.cmdClose.Text = "Hủy bỏ(Esc)";
			this.cmdClose.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdClose.UseVisualStyleBackColor = true;
			this.cmdAccept.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdAccept.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAccept.Image");
			this.cmdAccept.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdAccept.Location = new global::System.Drawing.Point(78, 502);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(115, 42);
			this.cmdAccept.TabIndex = 1;
			this.cmdAccept.Text = "Chấp nhận";
			this.cmdAccept.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdAccept.UseVisualStyleBackColor = true;
			base.AcceptButton = this.cmdAccept;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(443, 556);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdAccept);
			base.Controls.Add(this.grdSearch);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.Name = "frm_QuickSearchDiseases";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin danh sách bệnh";
			((global::System.ComponentModel.ISupportInitialize)this.grdSearch).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002B0E RID: 11022
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002B0F RID: 11023
		private global::Janus.Windows.GridEX.GridEX grdSearch;

		// Token: 0x04002B10 RID: 11024
		private global::System.Windows.Forms.Button cmdClose;

		// Token: 0x04002B11 RID: 11025
		private global::System.Windows.Forms.Button cmdAccept;
	}
}
