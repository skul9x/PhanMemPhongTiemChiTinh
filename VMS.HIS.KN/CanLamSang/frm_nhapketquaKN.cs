using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.KN.CanLamSang
{
	// Token: 0x0200000C RID: 12
	public partial class frm_nhapketquaKN : Form
	{
		// Token: 0x060000DD RID: 221 RVA: 0x00017C00 File Offset: 0x00015E00
		public frm_nhapketquaKN()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000DE RID: 222 RVA: 0x00017C80 File Offset: 0x00015E80
		// (remove) Token: 0x060000DF RID: 223 RVA: 0x00017CBC File Offset: 0x00015EBC
		public event frm_nhapketquaKN.OnResult _OnResult;

		// Token: 0x060000E0 RID: 224 RVA: 0x00017CF8 File Offset: 0x00015EF8
		private void InitEvents()
		{
			base.Load += this.frm_nhapketquaKN_Load;
			base.KeyDown += this.frm_nhapketquaKN_KeyDown;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.txtidchidinh.KeyDown += this.txtMahoamau_KeyDown;
			this.grdKetqua.UpdatingCell += this.grdKetqua_UpdatingCell;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00017D74 File Offset: 0x00015F74
		public void AutoSearch(long id_chidinh)
		{
			this.txtidchidinh.Text = Utility.sDbnull(id_chidinh);
			this.SearchData();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00017D95 File Offset: 0x00015F95
		private void cmdConfirm_Click(object sender, EventArgs e)
		{
			this.Confirm();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00017DA0 File Offset: 0x00015FA0
		private void Confirm()
		{
			try
			{
				foreach (GridEXRow row in this.grdKetqua.GetDataRows())
				{
				}
				this.lblMessge.Text = "Xác nhận kết quả";
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00017E10 File Offset: 0x00016010
		private void mnuCancelResult_Click(object sender, EventArgs e)
		{
			foreach (object obj in ((IEnumerable)this.grdKetqua.SelectedItems))
			{
				GridEXRow row = (GridEXRow)obj;
			}
			this.lblMessge.Text = "Đã hủy kết quả các xét nghiệm";
			if (this._OnResult != null)
			{
				this._OnResult(-1L, 2);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00017EA8 File Offset: 0x000160A8
		private void grdKetqua_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				int id_kq = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdKetqua, KcbKetquaCl.Columns.IdKq), -1);
				int IdChitietdichvu = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdKetqua, DmucDichvuclsChitiet.Columns.IdChitietdichvu), -1);
				string ketqua = Utility.sDbnull(e.Value, "");
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00017F20 File Offset: 0x00016120
		private void HienthiNhapketqua(long id_dichvu, int co_chitiet)
		{
			try
			{
				DataTable dt = SPs.KnMaukiemnghiemTimkiemchitieu(new long?(Utility.Int64Dbnull(id_dichvu))).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdKetqua, dt, true, true, "1=1", "");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00017FA0 File Offset: 0x000161A0
		private void txtMahoamau_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SearchData();
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00017FC8 File Offset: 0x000161C8
		private void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SearchData();
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00017FF0 File Offset: 0x000161F0
		private void frm_nhapketquaKN_KeyDown(object sender, KeyEventArgs e)
		{
			if ((e.Control && e.KeyCode == Keys.F) || e.KeyCode == Keys.F3)
			{
				this.txtidchidinh.SelectAll();
				this.txtidchidinh.Focus();
			}
			else if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdConfirm_Click(this.cmdConfirm, new EventArgs());
			}
			else if (e.KeyCode == Keys.F2 && this.grdKetqua.GetDataRows().Length > 0)
			{
				Utility.focusCell(this.grdKetqua, KcbKetquaCl.Columns.KetQua);
			}
			else if (e.KeyCode == Keys.F5)
			{
				this.SearchData();
			}
			else if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000180E4 File Offset: 0x000162E4
		private void frm_nhapketquaKN_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtidchidinh.Text))
			{
				this.txtidchidinh.Focus();
			}
			else
			{
				Utility.focusCell(this.grdKetqua, KcbKetquaCl.Columns.KetQua);
			}
			Application.DoEvents();
			this.chkSaveAndConfirm.Enabled = (this.cmdConfirm.Enabled = this.grdKetqua.GetDataRows().Any<GridEXRow>());
			this.lblMessge.Text = "";
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0001816A File Offset: 0x0001636A
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.SearchData();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00018174 File Offset: 0x00016374
		private void FillPatientData(DataRow dr)
		{
			if (dr == null)
			{
				this.txtPatient_Name.Clear();
				this.txtDiaChi.Clear();
			}
			else
			{
				this.txtPatient_Name.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBenhnhan], "");
				this.txtDiaChi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiaChi], "");
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000181F0 File Offset: 0x000163F0
		private void SearchData()
		{
			try
			{
				this.dtChidinh = SPs.KnMaukiemnghiemTimkiemchitieu(new long?(Utility.Int64Dbnull(this.txtidchidinh.Text))).GetDataSet().Tables[0];
				if (this.dtChidinh != null && this.dtChidinh.Rows.Count > 0)
				{
					this.id_dichvu = Utility.Int32Dbnull(this.dtChidinh.Rows[0][VKcbChidinhcl.Columns.IdDichvu], 0);
					this.IdChitietdichvu = Utility.Int32Dbnull(this.dtChidinh.Rows[0][VKcbChidinhcl.Columns.IdChitietdichvu], 0);
					this.co_chitiet = Utility.Int32Dbnull(this.dtChidinh.Rows[0][VKcbChidinhcl.Columns.CoChitiet], 0);
					this.id_chidinh = Utility.Int32Dbnull(this.dtChidinh.Rows[0]["id_chidinh"], 0);
					this.ma_luotkham = Utility.sDbnull(this.dtChidinh.Rows[0]["ma_dangky"], "");
					this.MaChidinh = Utility.sDbnull(this.dtChidinh.Rows[0]["ma_chidinh"], "");
					this.MaBenhpham = Utility.sDbnull(this.dtChidinh.Rows[0]["ma_benhpham"], "");
					this.txtPatient_Name.Text = Utility.sDbnull(this.dtChidinh.Rows[0]["ten_khachhang"], "");
					this.txtDiaChi.Text = Utility.sDbnull(this.dtChidinh.Rows[0]["dia_chi"], "");
					this.objChidinh = ReadOnlyRecord<KcbChidinhcl>.FetchByID(this.id_chidinh);
					this.HienthiNhapketqua((long)this.id_dichvu, this.co_chitiet);
				}
				else
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu chỉ định kiểm nghiệm để nhập kết quả. Liên hệ IT để được trợ giúp");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0001845C File Offset: 0x0001665C
		private void grdKetqua_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x04000116 RID: 278
		private int IdChitietdichvu = -1;

		// Token: 0x04000117 RID: 279
		private string MaBenhpham = "";

		// Token: 0x04000118 RID: 280
		private string MaChidinh = "";

		// Token: 0x04000119 RID: 281
		private int co_chitiet = -1;

		// Token: 0x0400011A RID: 282
		private int currRowIdx = -1;

		// Token: 0x0400011B RID: 283
		private DataTable dtChidinh;

		// Token: 0x0400011C RID: 284
		private long id_benhnhan = -1L;

		// Token: 0x0400011D RID: 285
		private int id_chidinh = -1;

		// Token: 0x0400011E RID: 286
		private int id_dichvu = -1;

		// Token: 0x0400011F RID: 287
		private string ma_luotkham = "";

		// Token: 0x04000120 RID: 288
		private KcbChidinhcl objChidinh;

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x060000F2 RID: 242
		public delegate void OnResult(long id_chitiet, byte tthai_cls);
	}
}
