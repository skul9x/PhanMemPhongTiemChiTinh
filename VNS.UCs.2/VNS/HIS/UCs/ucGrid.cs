using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.Libs;

namespace VNS.HIS.UCs
{
	// Token: 0x02000016 RID: 22
	public class ucGrid : UserControl
	{
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600022A RID: 554 RVA: 0x0000E6C0 File Offset: 0x0000C8C0
		// (remove) Token: 0x0600022B RID: 555 RVA: 0x0000E6FC File Offset: 0x0000C8FC
		public event ucGrid.OnKeyDown _OnKeyDown;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600022C RID: 556 RVA: 0x0000E738 File Offset: 0x0000C938
		// (remove) Token: 0x0600022D RID: 557 RVA: 0x0000E774 File Offset: 0x0000C974
		public event ucGrid.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600022E RID: 558 RVA: 0x0000E7B0 File Offset: 0x0000C9B0
		// (remove) Token: 0x0600022F RID: 559 RVA: 0x0000E7EC File Offset: 0x0000C9EC
		public event ucGrid.OnCellValueChanged _OnCellValueChanged;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000230 RID: 560 RVA: 0x0000E828 File Offset: 0x0000CA28
		// (remove) Token: 0x06000231 RID: 561 RVA: 0x0000E864 File Offset: 0x0000CA64
		public event ucGrid.OnPreviewKeyDown _OnPreviewKeyDown;

		// Token: 0x06000232 RID: 562 RVA: 0x0000E8A0 File Offset: 0x0000CAA0
		public ucGrid()
		{
			this.InitializeComponent();
			this.grdListDrug.CellValueChanged += this.grdListDrug_CellValueChanged;
			this.grdListDrug.KeyDown += this.grdListDrug_KeyDown;
			this.grdListDrug.LostFocus += this.grdListDrug_LostFocus;
			this.grdListDrug.PreviewKeyDown += this.grdListDrug_PreviewKeyDown;
			this.grdListDrug.SelectionChanged += this.grdListDrug_SelectionChanged;
			this.grdListDrug.Click += this.grdListDrug_Click;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000E964 File Offset: 0x0000CB64
		public void HideColums(bool AllowedSelectPrice)
		{
			this.grdListDrug.RootTable.Columns["GIA_BAN"].Visible = AllowedSelectPrice;
			this.grdListDrug.RootTable.Columns["PHU_THU"].Visible = AllowedSelectPrice;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000E9B4 File Offset: 0x0000CBB4
		private void grdListDrug_DoubleClick(object sender, EventArgs e)
		{
			this.grdListDrug_KeyDown(this.grdListDrug, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000E9CC File Offset: 0x0000CBCC
		private void grdListDrug_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdListDrug))
			{
				this.grdListDrug_KeyDown(this.grdListDrug, new KeyEventArgs(Keys.Return));
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000E9FF File Offset: 0x0000CBFF
		private void grdListDrug_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.grdListDrug_KeyDown(this.grdListDrug, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000EA16 File Offset: 0x0000CC16
		private void grdListDrug_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000EA1C File Offset: 0x0000CC1C
		private void grdListDrug_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return && Utility.isValidGrid(this.grdListDrug))
				{
					this.RowIndex = 1;
					this._OnKeyDown(this.grdListDrug.CurrentRow.Cells["id_thuoc"].Value.ToString(), Utility.Int32Dbnull(this.grdListDrug.CurrentRow.Cells["id_thuockho"].Value, -1), this.grdListDrug.GetValue("ten_thuoc").ToString(), "");
				}
				if (e.KeyCode == Keys.Escape)
				{
					this.grdListDrug.Visible = false;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("_KeyDown Error", ex);
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000EB0C File Offset: 0x0000CD0C
		private void grdListDrug_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000EB10 File Offset: 0x0000CD10
		private void grdListDrug_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.AllowedChanged)
				{
					if (!Utility.isValidGrid(this.grdListDrug))
					{
						this.RowIndex = -1;
						this._OnSelectionChanged("", -1, "", "", "", 0);
					}
					else
					{
						this.RowIndex = 1;
						this._OnSelectionChanged(Utility.sDbnull(this.grdListDrug.GetValue("id_thuoc"), "-1"), Utility.Int32Dbnull(this.grdListDrug.CurrentRow.Cells["id_thuockho"].Value, -1), Utility.sDbnull(this.grdListDrug.GetValue("ten_thuoc"), "0"), Utility.sDbnull(this.grdListDrug.GetValue("GIA_BAN"), "0"), Utility.sDbnull(this.grdListDrug.GetValue("phu_thu"), "0"), Utility.Int32Dbnull(this.grdListDrug.GetValue("tu_tuc"), 0));
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("_SelectionChanged Error", ex);
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000EC64 File Offset: 0x0000CE64
		private void grdListDrug_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (this.AllowedChanged)
				{
					if (Utility.isValidGrid(this.grdListDrug))
					{
						this.RowIndex = 1;
						this._OnCellValueChanged(Utility.sDbnull(this.grdListDrug.GetValue("ten_thuoc"), ""), Utility.Int32Dbnull(this.grdListDrug.CurrentRow.Cells["id_thuockho"].Value, -1), Utility.sDbnull(this.grdListDrug.GetValue("gia_ban"), "0"), Utility.sDbnull(this.grdListDrug.GetValue("ten_donvitinh"), "0"));
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("_CellValueChanged Error", ex);
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000ED4C File Offset: 0x0000CF4C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000ED84 File Offset: 0x0000CF84
		private void InitializeComponent()
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ucGrid));
			this.grdListDrug = new GridEX();
			((ISupportInitialize)this.grdListDrug).BeginInit();
			base.SuspendLayout();
			this.grdListDrug.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			this.grdListDrug.DefaultForeColorAlphaMode = AlphaMode.UseAlpha;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdListDrug_DesignTimeLayout.LayoutString");
			this.grdListDrug.DesignTimeLayout = gridEXLayout;
			this.grdListDrug.Dock = DockStyle.Fill;
			this.grdListDrug.EnterKeyBehavior = EnterKeyBehavior.None;
			this.grdListDrug.Font = new Font("Arial", 9f);
			this.grdListDrug.GroupByBoxVisible = false;
			this.grdListDrug.HideSelection = HideSelection.Highlight;
			this.grdListDrug.Location = new Point(0, 0);
			this.grdListDrug.Name = "grdListDrug";
			this.grdListDrug.RecordNavigator = true;
			this.grdListDrug.RowHeaders = InheritableBoolean.True;
			this.grdListDrug.SelectedFormatStyle.BackColor = Color.PaleTurquoise;
			this.grdListDrug.Size = new Size(803, 273);
			this.grdListDrug.TabIndex = 518;
			this.grdListDrug.VisualStyle = VisualStyle.Office2007;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.grdListDrug);
			base.Name = "ucGrid";
			base.Size = new Size(803, 273);
			((ISupportInitialize)this.grdListDrug).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040000EA RID: 234
		public bool AllowedChanged = false;

		// Token: 0x040000EB RID: 235
		public int RowIndex = -1;

		// Token: 0x040000EC RID: 236
		private IContainer components = null;

		// Token: 0x040000ED RID: 237
		public GridEX grdListDrug;

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x0600023F RID: 575
		public new delegate void OnKeyDown(string ID, int id_thuockho, string _name, string ngayhethan);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000243 RID: 579
		public delegate void OnSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000247 RID: 583
		public delegate void OnCellValueChanged(string _name, int id_thuockho, string dongia, string donvi);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x0600024B RID: 587
		public new delegate void OnPreviewKeyDown();
	}
}
