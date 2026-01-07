using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010C RID: 268
	public partial class frm_dmucdichvu_kcb : Form
	{
		// Token: 0x06001C08 RID: 7176 RVA: 0x003726E0 File Offset: 0x003708E0
		public frm_dmucdichvu_kcb()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			base.KeyDown += this.frm_ListDisease_KeyDown;
			this.grd_Insurance_Objects.SelectionChanged += this.grd_Insurance_Objects_SelectionChanged;
			this.cboPhongBan.SelectedIndexChanged += this.cboPhongBan_SelectedIndexChanged;
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x00372794 File Offset: 0x00370994
		private void cboPhongBan_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded)
			{
				this.BindRoomDept(Utility.Int32Dbnull(this.cboPhongBan.SelectedValue, -1));
			}
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x003727CC File Offset: 0x003709CC
		private void InitalData()
		{
			try
			{
				this.dtDept = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataTable dataTable = new DmucKieukhamCollection().Load().ToDataTable();
				Utility.AddColumnAlltoDataTable(ref dataTable, DmucDichvukcb.Columns.IdKieukham, DmucKieukham.Columns.TenKieukham, "====Chọn====");
				dataTable.DefaultView.Sort = DmucKieukham.Columns.SttHthi + " ASC";
				this.cboLoaiKham.DataSource = dataTable.DefaultView;
				this.cboLoaiKham.ValueMember = DmucDichvukcb.Columns.IdKieukham;
				this.cboLoaiKham.DisplayMember = DmucKieukham.Columns.TenKieukham;
				this.cboLoaiKham.SelectedValue = -1;
				DataTable dataTable2 = new DmucDoituongkcbCollection().Load().ToDataTable();
				Utility.AddColumnAlltoDataTable(ref dataTable2, DmucDichvukcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "====Chọn====");
				dataTable2.DefaultView.Sort = DmucDoituongkcb.Columns.SttHthi + " ASC";
				this.cboDoituong.DataSource = dataTable2.DefaultView;
				this.cboDoituong.ValueMember = DmucDichvukcb.Columns.IdDoituongKcb;
				this.cboDoituong.DisplayMember = DmucDoituongkcb.Columns.TenDoituongKcb;
				this.BindDepartment();
			}
			catch
			{
			}
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x00372918 File Offset: 0x00370B18
		private void BindStaffList(int departmentID)
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhsachnhanvienthuockhoa(departmentID);
				Utility.AddColumnAlltoDataTable(ref dataTable, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "====Chọn====");
				dataTable.DefaultView.Sort = DmucNhanvien.Columns.IdNhanvien + " ASC";
				this.cboBacsi.DataSource = dataTable.DefaultView;
				this.cboBacsi.ValueMember = DmucNhanvien.Columns.IdNhanvien;
				this.cboBacsi.DisplayMember = DmucNhanvien.Columns.TenNhanvien;
			}
			catch
			{
			}
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x003729B0 File Offset: 0x00370BB0
		private void BindDepartment()
		{
			try
			{
				this.dtDeptRoom = this.dtDept.Copy();
				Utility.AddColumnAlltoDataTable(ref this.dtDept, DmucDichvukcb.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "====Chọn====");
				this.cboPhongBan.DataSource = this.dtDept.DefaultView;
				this.cboPhongBan.ValueMember = DmucDichvukcb.Columns.IdKhoaphong;
				this.cboPhongBan.DisplayMember = DmucKhoaphong.Columns.TenKhoaphong;
				this.dtDept.DefaultView.Sort = DmucKhoaphong.Columns.SttHthi + " ASC";
				if (this.cboPhongBan.Items.Count >= 0)
				{
					this.BindRoomDept(Utility.Int32Dbnull(this.cboPhongBan.SelectedValue, -1));
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x00372A94 File Offset: 0x00370C94
		private void BindRoomDept(int Dept_Id)
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhsachphongthuockhoa(Dept_Id, 0);
				Utility.AddColumnAlltoDataTable(ref dataTable, DmucDichvukcb.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "====Chọn====");
				dataTable.DefaultView.Sort = DmucKhoaphong.Columns.TenKhoaphong + " ASC";
				this.cboRoomDept.DataSource = dataTable.DefaultView;
				this.cboRoomDept.ValueMember = DmucKhoaphong.Columns.IdKhoaphong;
				this.cboRoomDept.DisplayMember = DmucKhoaphong.Columns.TenKhoaphong;
			}
			catch
			{
			}
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x00372B2C File Offset: 0x00370D2C
		private void ModifyCommand()
		{
			if (!Utility.isValidGrid(this.grd_Insurance_Objects))
			{
				this.cmdEdit.Enabled = (this.cmdDelete.Enabled = (this.cmdSaveAll.Enabled = false));
			}
			else
			{
				this.cmdEdit.Enabled = (this.cmdDelete.Enabled = (this.cmdSaveAll.Enabled = true));
			}
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x00372BA8 File Offset: 0x00370DA8
		private void Search()
		{
			try
			{
				SqlQuery sqlQuery = new Select().From(VDmucDichvukcb.Schema);
				if (this.cboLoaiKham.SelectedIndex > 0)
				{
					if (!sqlQuery.HasWhere)
					{
						sqlQuery.Where(VDmucDichvukcb.Columns.IdKieukham).IsEqualTo(Utility.Int32Dbnull(this.cboLoaiKham.SelectedValue, 0));
					}
					else
					{
						sqlQuery.And(VDmucDichvukcb.Columns.IdKieukham).IsEqualTo(Utility.Int32Dbnull(this.cboLoaiKham.SelectedValue, 0));
					}
				}
				if (this.cboDoituong.SelectedIndex > 0)
				{
					if (!sqlQuery.HasWhere)
					{
						sqlQuery.Where(VDmucDichvukcb.Columns.IdDoituongKcb).IsEqualTo(Utility.Int32Dbnull(this.cboDoituong.SelectedValue, 0));
					}
					else
					{
						sqlQuery.And(VDmucDichvukcb.Columns.IdDoituongKcb).IsEqualTo(Utility.Int32Dbnull(this.cboDoituong.SelectedValue, 0));
					}
				}
				if (this.cboPhongBan.SelectedIndex > 0)
				{
					if (!sqlQuery.HasWhere)
					{
						sqlQuery.Where(VDmucDichvukcb.Columns.IdKhoaphong).IsEqualTo(Utility.Int32Dbnull(this.cboPhongBan.SelectedValue, 0));
					}
					else
					{
						sqlQuery.And(VDmucDichvukcb.Columns.IdKhoaphong).IsEqualTo(Utility.Int32Dbnull(this.cboPhongBan.SelectedValue, 0));
					}
				}
				if (this.cboRoomDept.SelectedIndex > 0)
				{
					if (!sqlQuery.HasWhere)
					{
						sqlQuery.Where(VDmucDichvukcb.Columns.IdPhongkham).IsEqualTo(Utility.Int32Dbnull(this.cboRoomDept.SelectedValue, 0));
					}
					else
					{
						sqlQuery.And(VDmucDichvukcb.Columns.IdPhongkham).IsEqualTo(Utility.Int32Dbnull(this.cboRoomDept.SelectedValue, 0));
					}
				}
				if (this.cboBacsi.SelectedIndex > 0)
				{
					if (!sqlQuery.HasWhere)
					{
						sqlQuery.Where(VDmucDichvukcb.Columns.IdBacsy).IsEqualTo(Utility.Int32Dbnull(this.cboBacsi.SelectedValue, 0));
					}
					else
					{
						sqlQuery.And(VDmucDichvukcb.Columns.IdBacsy).IsEqualTo(Utility.Int32Dbnull(this.cboBacsi.SelectedValue, 0));
					}
				}
				this.m_dtDmucDichvu_kcb = sqlQuery.ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grd_Insurance_Objects, this.m_dtDmucDichvu_kcb, true, true, "1=1", "");
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				this.ModifyCommand();
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x00372E98 File Offset: 0x00371098
		private void frm_ListDisease_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.toolStripButton1.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearch.PerformClick();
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
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x00372F5B File Offset: 0x0037115B
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x00372F65 File Offset: 0x00371165
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.Search();
			this.ModifyCommand();
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x00372F76 File Offset: 0x00371176
		private void frm_dmucdichvu_kcb_Load(object sender, EventArgs e)
		{
			this.InitalData();
			this.Search();
			this.ModifyCommand();
			this.m_blnLoaded = true;
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x00372F98 File Offset: 0x00371198
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			if (this.grd_Insurance_Objects.CurrentRow != null)
			{
				if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin bản ghi đang chọn hay không", "Thông báo", true))
				{
					int num = Utility.Int32Dbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDichvukcb.Columns.IdDichvukcb].Value, -1);
					KcbDangkyKcb kcbDangkyKcb = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdDichvuKcb).IsEqualTo(num).ExecuteSingle<KcbDangkyKcb>();
					if (kcbDangkyKcb != null)
					{
						Utility.ShowMsg("Dịch vụ KCB bạn đang chọn xóa đã được áp dụng cho một số Bệnh nhân nên bạn không thể xóa");
					}
					else
					{
						int num2 = new Delete().From(DmucDichvukcb.Schema).Where(DmucDichvukcb.Columns.IdDichvukcb).IsEqualTo(num).Execute();
						if (num2 > 0)
						{
							DataRow[] array = this.m_dtDmucDichvu_kcb.Select(DmucDichvukcb.Columns.IdDichvukcb + "=" + num);
							if (array.GetLength(0) > 0)
							{
								array[0].Delete();
							}
							this.m_dtDmucDichvu_kcb.AcceptChanges();
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình xóa thông tin");
						}
					}
				}
			}
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x003730E0 File Offset: 0x003712E0
		private void cmdNew_Click(object sender, EventArgs e)
		{
			new frm_themmoi_dichvu_kcb
			{
				m_enAction = action.Insert,
				m_dtDataRelation = this.m_dtDmucDichvu_kcb
			}.ShowDialog();
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x00373110 File Offset: 0x00371310
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			new frm_themmoi_dichvu_kcb
			{
				m_enAction = action.Update,
				m_dtDataRelation = this.m_dtDmucDichvu_kcb,
				_txtInsObject_ID = 
				{
					Text = Utility.Int32Dbnull(this.grd_Insurance_Objects.CurrentRow.Cells[DmucDichvukcb.Columns.IdDichvukcb].Value, -1).ToString()
				}
			}.ShowDialog();
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x0037317C File Offset: 0x0037137C
		private void uiCheckBox1_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x00373180 File Offset: 0x00371380
		private void cmdSaveAll_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (object obj in this.m_dtDmucDichvu_kcb.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					new Update(DmucDoituongbhyt.Schema).Set(DmucDoituongbhyt.Columns.PhantramBhyt).EqualTo(Utility.DecimaltoDbnull(dataRow[DmucDoituongbhyt.Columns.PhantramBhyt])).Set(DmucDoituongbhyt.Columns.MaDoituongbhyt).EqualTo(Utility.sDbnull(dataRow[DmucDoituongbhyt.Columns.MaDoituongbhyt])).Set(DmucDoituongbhyt.Columns.TenDoituongbhyt).EqualTo(Utility.sDbnull(dataRow[DmucDoituongbhyt.Columns.TenDoituongbhyt])).Set(DmucDoituongbhyt.Columns.MotaThem).EqualTo(Utility.sDbnull(dataRow[DmucDoituongbhyt.Columns.MotaThem])).Where(DmucDoituongbhyt.Columns.IdDoituongbhyt).IsEqualTo(Utility.Int32Dbnull(dataRow[DmucDoituongbhyt.Columns.IdDoituongbhyt])).Execute();
				}
				Utility.ShowMsg("Cập nhập thành công");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin");
			}
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x003732E8 File Offset: 0x003714E8
		private void grd_Insurance_Objects_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x003732F2 File Offset: 0x003714F2
		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindRoomDept(Utility.Int32Dbnull(this.cboPhongBan.SelectedValue, -1));
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x00373314 File Offset: 0x00371514
		private void cboRoomDept_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					this.BindStaffList(Utility.Int32Dbnull(this.cboRoomDept.SelectedValue));
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x00373360 File Offset: 0x00371560
		private void grd_Insurance_Objects_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x0037336C File Offset: 0x0037156C
		private void grd_Insurance_Objects_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == DmucDichvukcb.Columns.DonGia)
			{
				new Update(DmucDichvukcb.Schema).Set(DmucDichvukcb.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(this.grd_Insurance_Objects.GetValue(DmucDichvukcb.Columns.DonGia))).Where(DmucDichvukcb.Columns.IdDichvukcb).IsEqualTo(Utility.Int32Dbnull(this.grd_Insurance_Objects.GetValue(DmucDichvukcb.Columns.IdDichvukcb))).Execute();
			}
			if (e.Column.Key == DmucDichvukcb.Columns.TenDichvukcb)
			{
				new Update(DmucDichvukcb.Schema).Set(DmucDichvukcb.Columns.TenDichvukcb).EqualTo(Utility.sDbnull(this.grd_Insurance_Objects.GetValue(DmucDichvukcb.Columns.TenDichvukcb))).Where(DmucDichvukcb.Columns.IdDichvukcb).IsEqualTo(Utility.Int32Dbnull(this.grd_Insurance_Objects.GetValue(DmucDichvukcb.Columns.IdDichvukcb))).Execute();
			}
			if (e.Column.Key == DmucDichvukcb.Columns.PhuthuDungtuyen)
			{
				new Update(DmucDichvukcb.Schema).Set(DmucDichvukcb.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(this.grd_Insurance_Objects.GetValue(DmucDichvukcb.Columns.PhuthuDungtuyen))).Where(DmucDichvukcb.Columns.IdDichvukcb).IsEqualTo(Utility.Int32Dbnull(this.grd_Insurance_Objects.GetValue(DmucDichvukcb.Columns.IdDichvukcb))).Execute();
			}
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x003734F8 File Offset: 0x003716F8
		private void grd_Insurance_Objects_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == DmucDichvukcb.Columns.DonGia)
			{
			}
		}

		// Token: 0x04002DF4 RID: 11764
		private DataTable m_dtDmucDichvu_kcb = new DataTable();

		// Token: 0x04002DF5 RID: 11765
		private DataTable m_dtGroupInsurance = new DataTable();

		// Token: 0x04002DF6 RID: 11766
		private DataTable m_dtObjectType = new DataTable();

		// Token: 0x04002DF7 RID: 11767
		private bool m_blnLoaded = false;

		// Token: 0x04002DF8 RID: 11768
		private DataTable dtDeptRoom = new DataTable();

		// Token: 0x04002DF9 RID: 11769
		private DataTable dtDept = new DataTable();
	}
}
