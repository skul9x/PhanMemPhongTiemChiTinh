using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using SubSonic.Sugar;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010E RID: 270
	public partial class frm_dmuc_phongban : Form
	{
		// Token: 0x06001C37 RID: 7223 RVA: 0x0037783C File Offset: 0x00375A3C
		public frm_dmuc_phongban()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.printPreviewDialog1.WindowState = FormWindowState.Maximized;
			this.IntitalEventControl();
			base.KeyPreview = true;
			base.KeyDown += this.frm_dmuc_phongban_KeyDown;
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x003778C8 File Offset: 0x00375AC8
		private void cmdNew_Click(object sender, EventArgs e)
		{
			new frm_themmoi_phongban
			{
				dsDepartment = this.dsTable,
				m_enAction = action.Insert
			}.ShowDialog();
			this.ModifyCommand();
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x00377900 File Offset: 0x00375B00
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			if (this.grdPhongBan.CurrentRow != null)
			{
				if (this.v_Department_id > -1)
				{
					new frm_themmoi_phongban
					{
						dsDepartment = this.dsTable,
						txtID = 
						{
							Text = this.v_Department_id.ToString()
						},
						drDepartment = Utility.FetchOnebyCondition(this.dsTable, DmucKhoaphong.Columns.IdKhoaphong + "=" + this.v_Department_id),
						m_enAction = action.Update
					}.ShowDialog();
					this.ModifyCommand();
				}
			}
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x0037799C File Offset: 0x00375B9C
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			if (this.grdPhongBan.RowCount <= 0)
			{
				Utility.ShowMsg("Hiện chưa có bản ghi nào chọn", "Thông báo");
				this.grdPhongBan.Focus();
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdPhongBan.GetCheckedRows())
				{
					this.v_Department_id = Utility.Int32Dbnull(gridEXRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value, -1);
					SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdKhoakcb).IsEqualTo(this.v_Department_id).Or(KcbDangkyKcb.Columns.IdCha).IsEqualTo(this.v_Department_id).Or(KcbDangkyKcb.Columns.IdPhongkham).IsEqualTo(this.v_Department_id);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Khoa phòng này đã sử dụng nên không thể xóa", "Thông báo");
						this.grdPhongBan.Focus();
						break;
					}
					if (this.grdPhongBan.CurrentRow != null)
					{
						if (Utility.AcceptQuestion("Bạn có muốn xoá bản ghi này không", "Thông bảo", true))
						{
							ActiveRecord<DmucKhoaphong>.Delete(DmucKhoaphong.Columns.IdKhoaphong, this.v_Department_id);
							DataRow[] array = this.dsTable.Select(DmucKhoaphong.Columns.IdKhoaphong + "=" + this.v_Department_id);
							if (array.GetLength(0) > 0)
							{
								array[0].Delete();
								this.dsTable.AcceptChanges();
							}
							gridEXRow.Delete();
						}
						this.ModifyCommand();
					}
				}
			}
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x00377B6C File Offset: 0x00375D6C
		private void RemoveObjectChecked()
		{
			try
			{
				int count = this.dsTable.DefaultView.Count;
				int num = 0;
				this.m_blnLoaded = false;
				for (;;)
				{
					IL_1C:
					foreach (object obj in this.dsTable.DefaultView)
					{
						DataRowView dataRowView = (DataRowView)obj;
						num++;
						if (dataRowView["CHON"].ToString() == "0")
						{
							this.dsTable.Rows.Remove(dataRowView.Row);
							ActiveRecord<DmucKhoaphong>.Delete(Utility.Int32Dbnull(dataRowView[DmucKhoaphong.Columns.IdKhoaphong], -1));
							if (num < count)
							{
								goto IL_1C;
							}
							break;
						}
						else
						{
							this.dsTable.AcceptChanges();
							this.m_blnLoaded = true;
						}
					}
					break;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x00377C98 File Offset: 0x00375E98
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.Search();
			this.ModifyCommand();
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x00377CA9 File Offset: 0x00375EA9
		private void frm_dmuc_phongban_Load(object sender, EventArgs e)
		{
			this.Search();
			this.ModifyCommand();
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x00377CBA File Offset: 0x00375EBA
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x00377CC4 File Offset: 0x00375EC4
		private void frm_dmuc_phongban_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F1)
			{
				this.cmdPrint.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.toolStripButton1.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdDelete.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdEdit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdNew.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdPrint.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.Search();
			}
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x00377DBC File Offset: 0x00375FBC
		private void IntitalEventControl()
		{
			this.cmdNew.Click += this.cmdNew_Click;
			this.cmdEdit.Click += this.cmdEdit_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.toolStripButton1.Click += this.toolStripButton1_Click;
			this.grdPhongBan.SelectionChanged += this.grdPhongBan_SelectionChanged;
			this.grdPhongBan.ApplyingFilter += this.grdPhongBan_ApplyingFilter;
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x00377E5C File Offset: 0x0037605C
		private void Search()
		{
			try
			{
				this.dsTable = new Select().From(VDmucKhoaphong.Schema).ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdPhongBan, this.dsTable, true, true, "1=1", DmucKhoaphong.Columns.SttHthi);
				this.ModifyCommand();
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x00377ED8 File Offset: 0x003760D8
		private void ModifyCommand()
		{
			try
			{
				this.cmdEdit.Enabled = (this.grdPhongBan.RowCount > 0 && this.grdPhongBan.CurrentRow.RowType == RowType.Record);
				this.cmdDelete.Enabled = (this.grdPhongBan.RowCount > 0 && this.grdPhongBan.CurrentRow.RowType == RowType.Record);
				this.cmdPrint.Enabled = (this.grdPhongBan.RowCount > 0 && this.grdPhongBan.CurrentRow.RowType == RowType.Record);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x00377F94 File Offset: 0x00376194
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.printPreviewDialog1.ShowDialog();
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x00377FA4 File Offset: 0x003761A4
		private void grdPhongBan_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.grdPhongBan.CurrentRow != null)
				{
					this.v_Department_id = Utility.Int32Dbnull(this.grdPhongBan.CurrentRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value, -1);
				}
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x00378020 File Offset: 0x00376220
		private void grdPhongBan_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x0037802C File Offset: 0x0037622C
		private void grdPhongBan_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdPhongBan.CurrentRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value);
			int num2 = new Update(DmucKhoaphong.Schema).Set(DmucKhoaphong.Columns.TenKhoaphong).EqualTo(this.grdPhongBan.CurrentRow.Cells[DmucKhoaphong.Columns.TenKhoaphong].Text).Set(DmucKhoaphong.Columns.SttHthi).EqualTo(this.grdPhongBan.CurrentRow.Cells[DmucKhoaphong.Columns.SttHthi].Text).Where(DmucKhoaphong.Columns.IdKhoaphong).IsEqualTo(Utility.Int32Dbnull(this.grdPhongBan.CurrentRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Text, -1)).Execute();
			if (num2 > 0)
			{
				this.grdPhongBan.UpdateData();
				this.grdPhongBan.Refresh();
				this.dsDepartment.AcceptChanges();
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin ");
			}
			this.ModifyCommand();
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x00378154 File Offset: 0x00376354
		private void grdPhongBan_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			object obj = new object();
			if (e.Column.Key == DmucKhoaphong.Columns.SttHthi)
			{
				obj = e.Value;
				if (!Numbers.IsInteger(Utility.sDbnull(obj)))
				{
					e.Cancel = true;
					Utility.ShowMsg("Chỉ được phép nhập số");
				}
				else if (Utility.Int32Dbnull(obj) < 0)
				{
					e.Cancel = true;
					Utility.ShowMsg("Giá trị nhập vào phải lớn hơn 0");
				}
			}
			else if (e.Column.Key == DmucKhoaphong.Columns.MaKhoaphong)
			{
				obj = e.Value;
				SqlQuery sqlQuery = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.Columns.MaKhoaphong).IsEqualTo(Utility.sDbnull(obj)).And(DmucKhoaphong.Columns.IdKhoaphong).IsNotEqualTo(Utility.Int32Dbnull(this.grdPhongBan.CurrentRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value, -1));
				if (string.IsNullOrEmpty(obj.ToString().Trim()))
				{
					e.Cancel = true;
					Utility.ShowMsg("Mã khoa(phòng) không được để trống", "Thông báo thiếu thông tin", MessageBoxIcon.Exclamation);
				}
				if (sqlQuery.GetRecordCount() > 0)
				{
					e.Cancel = true;
					Utility.ShowMsg("Đã tồn tại mã khoa(phòng)", "Thông báo tồn tại", MessageBoxIcon.Exclamation);
				}
			}
			else if (e.Column.Key == DmucKhoaphong.Columns.TenKhoaphong)
			{
				obj = e.Value;
				if (string.IsNullOrEmpty(obj.ToString().Trim()))
				{
					e.Cancel = true;
					Utility.ShowMsg("Tên khoa(phòng) không được để trống", "Thông báo thiếu thông tin", MessageBoxIcon.Exclamation);
				}
			}
		}

		// Token: 0x04002E41 RID: 11841
		private string RowFilter = "1=1";

		// Token: 0x04002E42 RID: 11842
		private bool m_blnLoaded = false;

		// Token: 0x04002E43 RID: 11843
		private DataTable dsTable = new DataTable();

		// Token: 0x04002E44 RID: 11844
		private DataTable dsDepartment = new DataTable();

		// Token: 0x04002E45 RID: 11845
		private int v_Department_id = -1;
	}
}
