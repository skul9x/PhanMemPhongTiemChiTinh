using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000080 RID: 128
	public partial class frm_ChonDoituongKCB : Form
	{
		// Token: 0x060008DE RID: 2270 RVA: 0x00124054 File Offset: 0x00122254
		public frm_ChonDoituongKCB()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.cmdAccept.Click += this.cmdAccept_Click;
			this.cmdClose.Click += this.cmdClose_Click;
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x001240FC File Offset: 0x001222FC
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00124108 File Offset: 0x00122308
		private void frm_ChonDoituongKCB_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdClose.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdAccept.PerformClick();
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0012415C File Offset: 0x0012235C
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			this.AcceptServiceDetail();
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00124168 File Offset: 0x00122368
		private void AcceptServiceDetail()
		{
			try
			{
				GridEXRow[] checkedRows = this.grdObjectTypeList.GetCheckedRows();
				int i = 0;
				while (i < checkedRows.Length)
				{
					GridEXRow gridEXRow = checkedRows[i];
					DataRow dataRow = this.m_dtObjectDataSource.NewRow();
					dataRow[QheDoituongDichvucl.Columns.MaDoituongKcb] = Utility.sDbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.MaDoituongKcb].Value, "");
					dataRow[VQheDoituongDichvucl.Columns.TenDoituongKcb] = Utility.sDbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.TenDoituongKcb].Value, "");
					dataRow[QheDoituongDichvucl.Columns.PhuthuDungtuyen] = 0;
					dataRow[QheDoituongDichvucl.Columns.PhuthuTraituyen] = 0;
					switch (this._enObjectType)
					{
					case enObjectType.Thuoc:
						dataRow[QheDoituongThuoc.Columns.IdThuoc] = this.DetailService;
						break;
					case enObjectType.DichvuCLS:
						dataRow[QheDoituongDichvucl.Columns.IdChitietdichvu] = this.DetailService;
						break;
					}
					IL_F2:
					dataRow[QheDoituongDichvucl.Columns.IdLoaidoituongKcb] = Utility.Int32Dbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value, -1);
					dataRow[QheDoituongDichvucl.Columns.DonGia] = this.Original_Price;
					dataRow[QheDoituongDichvucl.Columns.TyleTt] = 100;
					dataRow[QheDoituongDichvucl.Columns.MaKhoaThuchien] = this.MaKhoaTHIEN;
					this.m_dtObjectDataSource.Rows.Add(dataRow);
					this.m_blnCancel = false;
					i++;
					continue;
					goto IL_F2;
				}
				this.m_dtObjectDataSource.AcceptChanges();
				base.Close();
			}
			catch
			{
			}
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0012433C File Offset: 0x0012253C
		private void LoadData()
		{
			try
			{
				this.m_dtObjectType = new Select().From(DmucDoituongkcb.Schema).OrderAsc(new string[]
				{
					DmucDoituongkcb.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
				this.grdObjectTypeList.DataSource = this.m_dtObjectType;
				foreach (object obj in this.m_dtObjectDataSource.DefaultView)
				{
					DataRowView dataRowView = (DataRowView)obj;
					DataRow[] array = this.m_dtObjectType.Select(DmucDoituongkcb.Columns.MaDoituongKcb + "='" + Utility.sDbnull(dataRowView[QheDoituongDichvucl.Columns.MaDoituongKcb], "-1") + "'");
					if (array.GetLength(0) > 0)
					{
						this.m_dtObjectType.Rows.Remove(array[0]);
						this.m_dtObjectType.AcceptChanges();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00124490 File Offset: 0x00122690
		private void frm_ChonDoituongKCB_Load(object sender, EventArgs e)
		{
			this.LoadData();
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0012449C File Offset: 0x0012269C
		private void chkCheckAllorNone_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkCheckAllorNone.Checked)
			{
				this.grdObjectTypeList.CheckAllRecords();
			}
			else
			{
				this.grdObjectTypeList.UnCheckAllRecords();
			}
		}

		// Token: 0x0400106C RID: 4204
		public DataTable m_dtObjectDataSource = new DataTable();

		// Token: 0x0400106D RID: 4205
		public decimal Original_Price = 0m;

		// Token: 0x0400106E RID: 4206
		public int DetailService = -1;

		// Token: 0x0400106F RID: 4207
		public string MaGoiDV = "";

		// Token: 0x04001070 RID: 4208
		public bool m_blnCancel = true;

		// Token: 0x04001071 RID: 4209
		public enObjectType _enObjectType = enObjectType.DichvuCLS;

		// Token: 0x04001072 RID: 4210
		public string MaKhoaTHIEN = "";

		// Token: 0x04001073 RID: 4211
		private DataTable m_dtObjectType = new DataTable();
	}
}
