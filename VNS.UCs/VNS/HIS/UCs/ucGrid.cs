using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.Libs;

namespace VNS.HIS.UCs
{
	// Token: 0x02000010 RID: 16
	public class ucGrid : UserControl
	{
		// Token: 0x06000112 RID: 274 RVA: 0x00007020 File Offset: 0x00005220
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007058 File Offset: 0x00005258
		private void InitializeComponent()
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ucGrid));
			this.grdListDrug = new GridEX();
			((ISupportInitialize)this.grdListDrug).BeginInit();
			base.SuspendLayout();
			this.grdListDrug.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdListDrug_DesignTimeLayout.LayoutString");
			this.grdListDrug.DesignTimeLayout = gridEXLayout;
			this.grdListDrug.Dock = DockStyle.Fill;
			this.grdListDrug.EnterKeyBehavior = EnterKeyBehavior.None;
			this.grdListDrug.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.grdListDrug.GroupByBoxVisible = false;
			this.grdListDrug.HideSelection = HideSelection.Highlight;
			this.grdListDrug.Location = new Point(0, 0);
			this.grdListDrug.Name = "grdListDrug";
			this.grdListDrug.RowHeaders = InheritableBoolean.True;
			this.grdListDrug.SelectedFormatStyle.BackColor = Color.SteelBlue;
			this.grdListDrug.Size = new Size(803, 273);
			this.grdListDrug.TabIndex = 518;
			this.grdListDrug.VisualStyle = VisualStyle.VS2005;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.grdListDrug);
			base.Name = "ucGrid";
			base.Size = new Size(803, 273);
			((ISupportInitialize)this.grdListDrug).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000114 RID: 276 RVA: 0x00007200 File Offset: 0x00005400
		// (remove) Token: 0x06000115 RID: 277 RVA: 0x0000723C File Offset: 0x0000543C
		public event ucGrid.OnKeyDown _OnKeyDown;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000116 RID: 278 RVA: 0x00007278 File Offset: 0x00005478
		// (remove) Token: 0x06000117 RID: 279 RVA: 0x000072B4 File Offset: 0x000054B4
		public event ucGrid.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000118 RID: 280 RVA: 0x000072F0 File Offset: 0x000054F0
		// (remove) Token: 0x06000119 RID: 281 RVA: 0x0000732C File Offset: 0x0000552C
		public event ucGrid.OnCellValueChanged _OnCellValueChanged;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600011A RID: 282 RVA: 0x00007368 File Offset: 0x00005568
		// (remove) Token: 0x0600011B RID: 283 RVA: 0x000073A4 File Offset: 0x000055A4
		public event ucGrid.OnPreviewKeyDown _OnPreviewKeyDown;

		// Token: 0x0600011C RID: 284 RVA: 0x000073E0 File Offset: 0x000055E0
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

		// Token: 0x0600011D RID: 285 RVA: 0x000074A4 File Offset: 0x000056A4
		public void HideColums(bool AllowedSelectPrice)
		{
			this.grdListDrug.RootTable.Columns["GIA_BAN"].Visible = AllowedSelectPrice;
			this.grdListDrug.RootTable.Columns["PHU_THU"].Visible = AllowedSelectPrice;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000074F4 File Offset: 0x000056F4
		private void grdListDrug_DoubleClick(object sender, EventArgs e)
		{
			this.grdListDrug_KeyDown(this.grdListDrug, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000750B File Offset: 0x0000570B
		private void grdListDrug_Click(object sender, EventArgs e)
		{
			this.grdListDrug_KeyDown(this.grdListDrug, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00007522 File Offset: 0x00005722
		private void grdListDrug_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.grdListDrug_KeyDown(this.grdListDrug, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00007539 File Offset: 0x00005739
		private void grdListDrug_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000753C File Offset: 0x0000573C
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

		// Token: 0x06000123 RID: 291 RVA: 0x0000762C File Offset: 0x0000582C
		private void grdListDrug_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007630 File Offset: 0x00005830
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

		// Token: 0x06000125 RID: 293 RVA: 0x00007784 File Offset: 0x00005984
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

		// Token: 0x0400006F RID: 111
		private IContainer components = null;

		// Token: 0x04000070 RID: 112
		public GridEX grdListDrug;

		// Token: 0x04000075 RID: 117
		public bool AllowedChanged = false;

		// Token: 0x04000076 RID: 118
		public int RowIndex = -1;

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000127 RID: 295
		public new delegate void OnKeyDown(string ID, int id_thuockho, string _name, string ngayhethan);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x0600012B RID: 299
		public delegate void OnSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x0600012F RID: 303
		public delegate void OnCellValueChanged(string _name, int id_thuockho, string dongia, string donvi);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000133 RID: 307
		public new delegate void OnPreviewKeyDown();
	}
}
