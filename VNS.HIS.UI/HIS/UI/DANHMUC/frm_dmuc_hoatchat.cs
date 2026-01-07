using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200006B RID: 107
	public partial class frm_dmuc_hoatchat : Form
	{
		// Token: 0x0600071A RID: 1818 RVA: 0x000FC348 File Offset: 0x000FA548
		public frm_dmuc_hoatchat()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.grdSurveys.SelectionChanged += this.grdSurveys_SelectionChanged;
			this.grdSurveys.FilterApplied += this.grdSurveys_FilterApplied;
			this.cmdRefresh.Click += this.cmdRefresh_Click;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x000FC3D0 File Offset: 0x000FA5D0
		private void cmdRefresh_Click(object sender, EventArgs e)
		{
			Utility.WaitNow(this);
			this._dtHoatchat = new Select().OrderAsc(new string[]
			{
				DmucHoatchat.Columns.SttHienthi
			}).From(DmucHoatchat.Schema).ExecuteDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdSurveys, this._dtHoatchat, true, true, "1=1", DmucHoatchat.Columns.SttHienthi);
			Utility.DefaultNow(this);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x000FC444 File Offset: 0x000FA644
		private void frm_dmuc_hoatchat_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.toolStripButton1.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdNew.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdEdit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdDelete.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdPrint.PerformClick();
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x000FC524 File Offset: 0x000FA724
		private void frm_dmuc_hoatchat_Load(object sender, EventArgs e)
		{
			this._dtHoatchat = new Select().OrderAsc(new string[]
			{
				DmucHoatchat.Columns.SttHienthi
			}).From(DmucHoatchat.Schema).ExecuteDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdSurveys, this._dtHoatchat, true, true, "1=1", DmucHoatchat.Columns.SttHienthi);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x000FC58C File Offset: 0x000FA78C
		private void ModifyCommand()
		{
			bool enabled = Utility.isValidGrid(this.grdSurveys);
			this.cmdEdit.Enabled = enabled;
			this.cmdDelete.Enabled = enabled;
			this.cmdPrint.Enabled = enabled;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x000FC5D0 File Offset: 0x000FA7D0
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin đang chọn hay không", "Thông báo", true))
				{
					int num = new Delete().From(DmucHoatchat.Schema).Where(DmucHoatchat.Columns.IdHoatchat).IsEqualTo(Utility.Int32Dbnull(this.grdSurveys.CurrentRow.Cells[DmucHoatchat.Columns.IdHoatchat].Value, "")).Execute();
					if (num > 0)
					{
						DataRow[] array = this._dtHoatchat.Select(string.Concat(new object[]
						{
							DmucHoatchat.Columns.IdHoatchat,
							"='",
							Utility.Int32Dbnull(this.grdSurveys.CurrentRow.Cells[DmucHoatchat.Columns.IdHoatchat].Value, ""),
							"'"
						}));
						if (array.Length > 0)
						{
							this._dtHoatchat.Rows.Remove(array[0]);
						}
						this.grdSurveys.Refresh();
						Utility.ShowMsg("Bạn xóa thông tin hoạt chất đang chọn thành công", "Thông báo");
					}
					else
					{
						Utility.ShowMsg("Có lỗi trong khi xóa thông tin hoạt chất", "Thông báo");
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x000FC728 File Offset: 0x000FA928
		private bool IsValidData()
		{
			int num = Utility.Int32Dbnull(this.grdSurveys.GetValue(DmucHoatchat.Columns.IdHoatchat), "");
			SqlQuery sqlQuery = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.Columns.IdHoatchat).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Hoạt chất đã được sử dụng trong bảng danh mục thuốc. Bạn không thể xóa", "Thông báo");
				this.grdSurveys.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x000FC7AC File Offset: 0x000FA9AC
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x000FC7B8 File Offset: 0x000FA9B8
		private void cmdNew_Click(object sender, EventArgs e)
		{
			new frm_themmoi_hoatchat
			{
				grdList = this.grdSurveys,
				dthoatchat = this._dtHoatchat,
				em_Action = action.Insert
			}.ShowDialog();
			this.ModifyCommand();
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x000FC7FC File Offset: 0x000FA9FC
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			new frm_themmoi_hoatchat
			{
				em_Action = action.Update,
				dthoatchat = this._dtHoatchat,
				grdList = this.grdSurveys,
				txtidhoatchat = 
				{
					Text = Utility.sDbnull(this.grdSurveys.CurrentRow.Cells[DmucHoatchat.Columns.IdHoatchat].Value, "")
				}
			}.ShowDialog();
			this.ModifyCommand();
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x000FC872 File Offset: 0x000FAA72
		private void grdSurveys_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x000FC87C File Offset: 0x000FAA7C
		private void grdSurveys_FilterApplied(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x000FC886 File Offset: 0x000FAA86
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.printPreviewDialog1.ShowDialog();
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x000FC898 File Offset: 0x000FAA98
		private void grdSurveys_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == "so_hoatchat")
			{
				int num = Utility.Int32Dbnull(this.grdSurveys.CurrentRow.Cells[DmucHoatchat.Columns.IdHoatchat].Value, -1);
				if (num > 0)
				{
					new Update(DmucHoatchat.Schema).Set(DmucHoatchat.Columns.SoHoatchat).EqualTo(e.Value).Where(DmucHoatchat.Columns.IdHoatchat).IsEqualTo(num).Execute();
				}
			}
		}

		// Token: 0x04000DC2 RID: 3522
		private DataTable _dtHoatchat = new DataTable();
	}
}
