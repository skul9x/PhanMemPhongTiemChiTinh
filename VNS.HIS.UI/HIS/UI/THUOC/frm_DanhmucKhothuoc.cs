using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A7 RID: 167
	public partial class frm_DanhmucKhothuoc : Form
	{
		// Token: 0x06000D69 RID: 3433 RVA: 0x001AA7A0 File Offset: 0x001A89A0
		public frm_DanhmucKhothuoc(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.Shown += this.frm_DanhmucKhothuoc_Shown;
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x001AA80C File Offset: 0x001A8A0C
		private void frm_DanhmucKhothuoc_Shown(object sender, EventArgs e)
		{
			if (this.AutoNew)
			{
				this.cmdThemMoi_Click(this.cmdThemMoi, e);
			}
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x001AA835 File Offset: 0x001A8A35
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x001AA840 File Offset: 0x001A8A40
		private bool IsValidData()
		{
			bool result;
			if (this.grdKhoThuoc.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một thông tin để thực hiện xóa", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdKhoThuoc.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x001AA88C File Offset: 0x001A8A8C
		private void cmdXoa_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidData())
				{
					if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin của kho thuốc vật tư đang chọn không", "Thông báo", true))
					{
						foreach (GridEXRow gridEXRow in this.grdKhoThuoc.GetCheckedRows())
						{
							new Delete().From(QheDoituongKho.Schema).Where(QheDoituongKho.Columns.IdKho).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells["ID_KHO"].Value, -1)).Execute();
							if (new Delete().From(TDmucKho.Schema).Where(TDmucKho.Columns.IdKho).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[TDmucKho.Columns.IdKho].Value, -1)).Execute() > 0)
							{
								this.m_blnCancel = false;
								gridEXRow.Delete();
							}
						}
						this.grdKhoThuoc.UpdateData();
						this.grdKhoThuoc.Refresh();
						this.m_dtKhoThuoc.AcceptChanges();
						this.ModifyCommand();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x001AA9F4 File Offset: 0x001A8BF4
		private void ModifyCommand()
		{
			try
			{
				this.cmdSua.Enabled = (this.cmdXoa.Enabled = (this.grdKhoThuoc.RowCount > 0 && this.grdKhoThuoc.CurrentRow.RowType == RowType.Record));
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x001AAA5C File Offset: 0x001A8C5C
		private void cmdSua_Click(object sender, EventArgs e)
		{
			frm_themmoi_kho frm_themmoi_kho = new frm_themmoi_kho();
			frm_themmoi_kho.txtIDKHO.Text = Utility.sDbnull(this.grdKhoThuoc.GetValue(TDmucKho.Columns.IdKho));
			frm_themmoi_kho.em_Action = action.Update;
			frm_themmoi_kho.p_dtDataChung = this.m_dtKhoThuoc;
			frm_themmoi_kho.grdList = this.grdKhoThuoc;
			frm_themmoi_kho.ShowDialog();
			this.m_blnCancel = frm_themmoi_kho.m_blnCancel;
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x001AAAC3 File Offset: 0x001A8CC3
		private void frm_DanhmucKhothuoc_Load(object sender, EventArgs e)
		{
			this.m_dtKhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOCVaTuThuoc();
			Utility.SetDataSourceForDataGridEx(this.grdKhoThuoc, this.m_dtKhoThuoc, true, true, "1=1", "");
			this.ModifyCommand();
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x001AAAF8 File Offset: 0x001A8CF8
		private void cmdThemMoi_Click(object sender, EventArgs e)
		{
			frm_themmoi_kho frm_themmoi_kho = new frm_themmoi_kho();
			frm_themmoi_kho.txtIDKHO.Text = "-1";
			frm_themmoi_kho.em_Action = action.Insert;
			frm_themmoi_kho.p_dtDataChung = this.m_dtKhoThuoc;
			frm_themmoi_kho.grdList = this.grdKhoThuoc;
			frm_themmoi_kho.ShowDialog();
			this.m_blnCancel = frm_themmoi_kho.m_blnCancel;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x001AAB50 File Offset: 0x001A8D50
		private void frm_DanhmucKhothuoc_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdThemMoi.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdSua.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdXoa.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdThoat.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.m_dtKhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOCVaTuThuoc();
				Utility.SetDataSourceForDataGridEx(this.grdKhoThuoc, this.m_dtKhoThuoc, true, true, "1=1", "");
				this.ModifyCommand();
			}
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x001AAC39 File Offset: 0x001A8E39
		private void grdKhoThuoc_DoubleClick(object sender, EventArgs e)
		{
			this.cmdSua.PerformClick();
		}

		// Token: 0x0400171C RID: 5916
		private DataTable m_dtKhoThuoc = new DataTable();

		// Token: 0x0400171D RID: 5917
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400171E RID: 5918
		public bool AutoNew = false;

		// Token: 0x0400171F RID: 5919
		public bool m_blnCancel = true;
	}
}
