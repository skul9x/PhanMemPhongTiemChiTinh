namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x02000064 RID: 100
	public partial class Frm_ASTM_CreateResultFromOrder : global::System.Windows.Forms.Form
	{
		// Token: 0x060006C5 RID: 1733 RVA: 0x000F3128 File Offset: 0x000F1328
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x000F3160 File Offset: 0x000F1360
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.CanLamSang.Frm_ASTM_CreateResultFromOrder));
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cmdCreate = new global::System.Windows.Forms.Button();
			this.cmdRefresh = new global::System.Windows.Forms.Button();
			this.txtFileName = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdList.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 8f);
			this.grdList.FrozenColumns = 3;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 47);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(993, 447);
			this.grdList.TabIndex = 27;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cmdCreate.Location = new global::System.Drawing.Point(882, 500);
			this.cmdCreate.Name = "cmdCreate";
			this.cmdCreate.Size = new global::System.Drawing.Size(114, 23);
			this.cmdCreate.TabIndex = 28;
			this.cmdCreate.Text = "Create";
			this.cmdCreate.UseVisualStyleBackColor = true;
			this.cmdCreate.Click += new global::System.EventHandler(this.cmdCreate_Click);
			this.cmdRefresh.Location = new global::System.Drawing.Point(832, 4);
			this.cmdRefresh.Name = "cmdRefresh";
			this.cmdRefresh.Size = new global::System.Drawing.Size(114, 26);
			this.cmdRefresh.TabIndex = 30;
			this.cmdRefresh.Text = "Refresh";
			this.cmdRefresh.UseVisualStyleBackColor = true;
			this.cmdRefresh.Click += new global::System.EventHandler(this.cmdRefresh_Click);
			this.txtFileName._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtFileName._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtFileName._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtFileName.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtFileName.AutoCompleteList");
			this.txtFileName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtFileName.CaseSensitive = false;
			this.txtFileName.CompareNoID = true;
			this.txtFileName.DefaultCode = "-1";
			this.txtFileName.DefaultID = "-1";
			this.txtFileName.Drug_ID = null;
			this.txtFileName.ExtraWidth = 0;
			this.txtFileName.FillValueAfterSelect = false;
			this.txtFileName.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtFileName.LOAI_DANHMUC = "PHUONGTHUCTHANHTOAN";
			this.txtFileName.Location = new global::System.Drawing.Point(3, 4);
			this.txtFileName.MaxHeight = -1;
			this.txtFileName.MinTypedCharacters = 2;
			this.txtFileName.MyCode = "-1";
			this.txtFileName.MyID = "-1";
			this.txtFileName.Name = "txtFileName";
			this.txtFileName.RaiseEvent = false;
			this.txtFileName.RaiseEventEnter = true;
			this.txtFileName.RaiseEventEnterWhenEmpty = true;
			this.txtFileName.SelectedIndex = -1;
			this.txtFileName.Size = new global::System.Drawing.Size(823, 26);
			this.txtFileName.splitChar = '@';
			this.txtFileName.splitCharIDAndCode = '#';
			this.txtFileName.TabIndex = 29;
			this.txtFileName.TakeCode = false;
			this.txtFileName.txtMyCode = null;
			this.txtFileName.txtMyCode_Edit = null;
			this.txtFileName.txtMyID = null;
			this.txtFileName.txtMyID_Edit = null;
			this.txtFileName.txtMyName = null;
			this.txtFileName.txtMyName_Edit = null;
			this.txtFileName.txtNext = null;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 530);
			base.Controls.Add(this.cmdRefresh);
			base.Controls.Add(this.txtFileName);
			base.Controls.Add(this.cmdCreate);
			base.Controls.Add(this.grdList);
			base.Name = "Frm_ASTM_CreateResultFromOrder";
			this.Text = "Frm_ASTM_CreateResultFromOrder";
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000D1D RID: 3357
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000D1E RID: 3358
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000D1F RID: 3359
		private global::System.Windows.Forms.Button cmdCreate;

		// Token: 0x04000D20 RID: 3360
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtFileName;

		// Token: 0x04000D21 RID: 3361
		private global::System.Windows.Forms.Button cmdRefresh;
	}
}
