using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E2 RID: 226
	public partial class frm_dmuc_buonggiuong : Form
	{
		// Token: 0x060014DF RID: 5343 RVA: 0x00296B2C File Offset: 0x00294D2C
		public frm_dmuc_buonggiuong()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			Utility.VisiableGridEx(this.grdBed, NoitruDmucGiuongbenh.Columns.IdGiuong, globalVariables.IsAdmin);
			Utility.VisiableGridEx(this.grdRoom, NoitruDmucBuong.Columns.IdBuong, globalVariables.IsAdmin);
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x00296BA0 File Offset: 0x00294DA0
		private void InitEvents()
		{
			this.grdRoom.UpdatingCell += this.grdRoom_UpdatingCell;
			this.grdBed.UpdatingCell += this.grdBed_UpdatingCell;
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x00296BD4 File Offset: 0x00294DD4
		private void grdBed_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdBed))
				{
					if (e.InitialValue.ToString() != e.Value.ToString())
					{
						NoitruDmucGiuongbenh noitruDmucGiuongbenh = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID(Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.IdGiuong)));
						noitruDmucGiuongbenh.MaGiuong = ((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.MaGiuong.ToUpper()) ? e.Value.ToString() : Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.MaGiuong), ""));
						noitruDmucGiuongbenh.TenGiuong = ((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.TenGiuong.ToUpper()) ? e.Value.ToString() : Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.TenGiuong), ""));
						noitruDmucGiuongbenh.GiaDichvu = ((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.GiaDichvu.ToUpper()) ? ((decimal)e.Value) : Utility.DecimaltoDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.GiaDichvu), 0));
						noitruDmucGiuongbenh.GiaBhyt = new decimal?((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.GiaBhyt.ToUpper()) ? ((decimal)e.Value) : Utility.DecimaltoDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.GiaBhyt), 0));
						noitruDmucGiuongbenh.GiaKhac = new decimal?((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.GiaKhac.ToUpper()) ? ((decimal)e.Value) : Utility.DecimaltoDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.GiaKhac), 0));
						noitruDmucGiuongbenh.PhuthuDungtuyen = new decimal?((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.PhuthuDungtuyen.ToUpper()) ? ((decimal)e.Value) : Utility.DecimaltoDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.PhuthuDungtuyen), 0));
						noitruDmucGiuongbenh.PhuthuTraituyen = new decimal?((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.PhuthuTraituyen.ToUpper()) ? ((decimal)e.Value) : Utility.DecimaltoDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.PhuthuTraituyen), 0));
						noitruDmucGiuongbenh.SonguoiToida = ((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.SonguoiToida.ToUpper()) ? ((short)((byte)e.Value)) : Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.SonguoiToida), 1));
						noitruDmucGiuongbenh.MotaThem = ((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.MotaThem.ToUpper()) ? e.Value.ToString() : Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.MotaThem), ""));
						noitruDmucGiuongbenh.TrangThai = new byte?((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.TrangThai.ToUpper()) ? ((byte)e.Value) : Utility.ByteDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.TrangThai), 1));
						noitruDmucGiuongbenh.TthaiTunguyen = new byte?((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.TthaiTunguyen.ToUpper()) ? ((byte)e.Value) : Utility.ByteDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.TthaiTunguyen), 0));
						noitruDmucGiuongbenh.DangSudung = new byte?((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.DangSudung.ToUpper()) ? ((byte)e.Value) : Utility.ByteDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.DangSudung), 1));
						noitruDmucGiuongbenh.SttHthi = new short?((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.SttHthi.ToUpper()) ? ((short)e.Value) : Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.SttHthi), 1));
						noitruDmucGiuongbenh.TenBhyt = ((e.Column.DataMember.ToUpper() == NoitruDmucGiuongbenh.Columns.TenBhyt.ToUpper()) ? e.Value.ToString() : Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdBed, NoitruDmucGiuongbenh.Columns.TenBhyt), ""));
						noitruDmucGiuongbenh.IsNew = false;
						noitruDmucGiuongbenh.MarkOld();
						SqlQuery sqlQuery = new Select().From(NoitruDmucGiuongbenh.Schema).Where(NoitruDmucGiuongbenh.Columns.IdBuong).IsEqualTo(noitruDmucGiuongbenh.IdBuong).And(NoitruDmucGiuongbenh.Columns.MaGiuong).IsEqualTo(noitruDmucGiuongbenh.MaGiuong).And(NoitruDmucGiuongbenh.Columns.IdGiuong).IsNotEqualTo(noitruDmucGiuongbenh.IdGiuong);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Mã giường đã tồn tại. Đề nghị bạn nhập mã khác", "Thông báo", MessageBoxIcon.Exclamation);
						}
						else
						{
							noitruDmucGiuongbenh.Save();
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x00297188 File Offset: 0x00295388
		private void grdRoom_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdRoom))
				{
					if (e.InitialValue.ToString() != e.Value.ToString())
					{
						NoitruDmucBuong noitruDmucBuong = ReadOnlyRecord<NoitruDmucBuong>.FetchByID(Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdRoom, NoitruDmucBuong.Columns.IdBuong)));
						noitruDmucBuong.MaBuong = ((e.Column.DataMember.ToUpper() == NoitruDmucBuong.Columns.MaBuong.ToUpper()) ? e.Value.ToString() : Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdRoom, NoitruDmucBuong.Columns.MaBuong), ""));
						noitruDmucBuong.TenBuong = ((e.Column.DataMember.ToUpper() == NoitruDmucBuong.Columns.TenBuong.ToUpper()) ? e.Value.ToString() : Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdRoom, NoitruDmucBuong.Columns.TenBuong), ""));
						noitruDmucBuong.DonGia = ((e.Column.DataMember.ToUpper() == NoitruDmucBuong.Columns.DonGia.ToUpper()) ? ((int)e.Value) : Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdRoom, NoitruDmucBuong.Columns.DonGia), 0));
						noitruDmucBuong.MotaThem = ((e.Column.DataMember.ToUpper() == NoitruDmucBuong.Columns.MotaThem.ToUpper()) ? e.Value.ToString() : Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdRoom, NoitruDmucBuong.Columns.MotaThem), ""));
						noitruDmucBuong.TrangThai = new byte?((e.Column.DataMember.ToUpper() == NoitruDmucBuong.Columns.TrangThai.ToUpper()) ? ((byte)e.Value) : Utility.ByteDbnull(Utility.GetValueFromGridColumn(this.grdRoom, NoitruDmucBuong.Columns.TrangThai), 1));
						noitruDmucBuong.SttHthi = new short?((e.Column.DataMember.ToUpper() == NoitruDmucBuong.Columns.SttHthi.ToUpper()) ? ((short)e.Value) : Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdRoom, NoitruDmucBuong.Columns.SttHthi), 1));
						noitruDmucBuong.IsNew = false;
						noitruDmucBuong.MarkOld();
						noitruDmucBuong.Save();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x00297418 File Offset: 0x00295618
		private void ModifyCommand()
		{
			if (this.grdRoom.CurrentRow != null && this.grdRoom.CurrentRow.RowType == RowType.Record)
			{
				this.cmdSua.Enabled = (this.cmdXoa.Enabled = (this.grdRoom.RowCount > 0 && this.grdRoom.CurrentRow.RowType == RowType.Record));
			}
			else
			{
				this.cmdSua.Enabled = (this.cmdXoa.Enabled = false);
			}
			if (this.grdBed.CurrentRow != null && this.grdBed.CurrentRow.RowType == RowType.Record)
			{
				this.cmdSuaGiuong.Enabled = (this.cmdXoaGiuong.Enabled = (this.grdBed.RowCount > 0 && this.grdBed.CurrentRow.RowType == RowType.Record));
			}
			else
			{
				this.cmdSuaGiuong.Enabled = (this.cmdXoaGiuong.Enabled = false);
			}
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x00297540 File Offset: 0x00295740
		private void cmdThemMoi_Click(object sender, EventArgs e)
		{
			NoitruDmucBuong objRoom = new NoitruDmucBuong();
			new frm_Add_PhongNoiTru
			{
				objRoom = objRoom,
				m_enAct = action.Insert,
				p_dtDataPhong = globalVariables.gv_PhongNoitru,
				MyGetData = new frm_Add_PhongNoiTru.timkiem(this.LoadData),
				grdList = this.grdRoom
			}.ShowDialog();
			this.ModifyCommand();
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x002975A0 File Offset: 0x002957A0
		private void cmdSuaGiuong_Click(object sender, EventArgs e)
		{
			int keyValue = Utility.Int32Dbnull(this.grdBed.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong));
			NoitruDmucGiuongbenh noitruDmucGiuongbenh = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID(keyValue);
			if (noitruDmucGiuongbenh != null)
			{
				new frm_Add_GiuongNoiTru
				{
					objBed = noitruDmucGiuongbenh,
					m_enAct = action.Update,
					p_dtDataGiuong = this.m_dtDataGiuong,
					grdList = this.grdBed,
					MyGetData = new frm_Add_GiuongNoiTru.timkiem(this.LoadData)
				}.ShowDialog();
			}
			this.ModifyCommand();
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x00297624 File Offset: 0x00295824
		private void cmdThemGiuong_Click(object sender, EventArgs e)
		{
			NoitruDmucGiuongbenh objBed = new NoitruDmucGiuongbenh();
			new frm_Add_GiuongNoiTru
			{
				objBed = objBed,
				m_enAct = action.Insert,
				p_dtDataGiuong = this.m_dtDataGiuong,
				grdList = this.grdBed,
				MyGetData = new frm_Add_GiuongNoiTru.timkiem(this.LoadData)
			}.ShowDialog();
			this.ModifyCommand();
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x00297684 File Offset: 0x00295884
		private void cmdSua_Click(object sender, EventArgs e)
		{
			int keyValue = Utility.Int32Dbnull(this.grdRoom.GetValue(NoitruDmucBuong.Columns.IdBuong));
			NoitruDmucBuong noitruDmucBuong = ReadOnlyRecord<NoitruDmucBuong>.FetchByID(keyValue);
			if (noitruDmucBuong != null)
			{
				new frm_Add_PhongNoiTru
				{
					objRoom = noitruDmucBuong,
					m_enAct = action.Update,
					p_dtDataPhong = globalVariables.gv_PhongNoitru,
					grdList = this.grdRoom,
					MyGetData = new frm_Add_PhongNoiTru.timkiem(this.LoadData)
				}.ShowDialog();
			}
			this.ModifyCommand();
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x00297704 File Offset: 0x00295904
		private void cmdXoa_Click(object sender, EventArgs e)
		{
			if (this.grdRoom.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxIcon.Hand);
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdRoom.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[NoitruDmucBuong.Columns.IdBuong].Value);
					string str = Utility.sDbnull(gridEXRow.Cells[NoitruDmucBuong.Columns.TenBuong].Value);
					SqlQuery sqlQuery = new Select().From(NoitruDmucGiuongbenh.Schema).Where(NoitruDmucGiuongbenh.Columns.IdBuong).IsEqualTo(num);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Phòng nội trú " + str + " tồn tại giường, Bạn không thể xóa\n Mời bạn xem lại", "Thông báo");
						this.tabBuonGiuong.SelectedTab = this.tabPageGiuong;
						return;
					}
					sqlQuery = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.IdBuong).IsEqualTo(num);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Phòng nội trú " + str + " đã được sử dụng trong quá trình phân buồng giường, Bạn không thể xóa\n Mời bạn xem lại", "Thông báo");
						return;
					}
				}
				if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin bản ghi đang chọn không ?", "Thông báo", true))
				{
					foreach (GridEXRow gridEXRow in this.grdRoom.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[NoitruDmucBuong.Columns.IdBuong].Value);
						new Delete().From(NoitruDmucBuong.Schema).Where(NoitruDmucBuong.Columns.IdBuong).IsEqualTo(num).Execute();
						gridEXRow.Delete();
					}
					this.grdRoom.UpdateData();
					globalVariables.gv_PhongNoitru.AcceptChanges();
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x00297925 File Offset: 0x00295B25
		private void frm_dmuc_buonggiuong_Load(object sender, EventArgs e)
		{
			this.LoadData();
			this.ModifyCommand();
			this.bHasloaded = true;
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x0029793D File Offset: 0x00295B3D
		private void LoadData()
		{
			this.LoadPhongNoiTru();
			this.SearchGiuong();
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x00297950 File Offset: 0x00295B50
		private void LoadPhongNoiTru()
		{
			globalVariables.gv_PhongNoitru = SPs.NoitruTimkiembuongTheokhoa(new int?(-1)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdRoom, globalVariables.gv_PhongNoitru, true, true, "1=1", NoitruDmucBuong.Columns.SttHthi);
			globalVariables.gv_KhoaNoitru = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			this.m_dtKhoaNoiTru = globalVariables.gv_KhoaNoitru.Copy();
			DataBinding.BindDataCombobox(this.cboKhoaNoiTru, this.m_dtKhoaNoiTru, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Khoa nội trú---", true);
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x002979E0 File Offset: 0x00295BE0
		private void SearchGiuong()
		{
			this.m_dtDataGiuong = SPs.NoitruTimkiemGiuong(new int?(Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboPhongNoiTru.SelectedValue, -1)), this.txtBedCode.Text, this.txtBed_Name.Text).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdBed, this.m_dtDataGiuong, true, true, "1=1", NoitruDmucGiuongbenh.Columns.SttHthi);
			this.ModifyCommand();
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x00297A7A File Offset: 0x00295C7A
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x00297A84 File Offset: 0x00295C84
		private void cmdSearchGiuong_Click(object sender, EventArgs e)
		{
			this.SearchGiuong();
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x00297A90 File Offset: 0x00295C90
		private void cmdXoaGiuong_Click(object sender, EventArgs e)
		{
			if (this.grdBed.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxIcon.Hand);
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdBed.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[NoitruDmucGiuongbenh.Columns.IdGiuong].Value);
					string str = Utility.sDbnull(gridEXRow.Cells[NoitruDmucGiuongbenh.Columns.TenGiuong].Value);
					SqlQuery sqlQuery = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.IdGiuong).IsEqualTo(num);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Giường nội trú " + str + " đã được sử dụng trong quá trình phân buồng giường, Bạn không thể xóa\n Mời bạn xem lại", "Thông báo");
						return;
					}
				}
				if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin bản ghi đang chọn không ?", "Thông báo", true))
				{
					foreach (GridEXRow gridEXRow in this.grdBed.GetCheckedRows())
					{
						short num2 = Utility.Int16Dbnull(gridEXRow.Cells[NoitruDmucGiuongbenh.Columns.IdGiuong].Value);
						ActiveRecord<NoitruDmucGiuongbenh>.Delete(num2);
						gridEXRow.Delete();
					}
					this.grdBed.UpdateData();
					this.m_dtDataGiuong.AcceptChanges();
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x00297C29 File Offset: 0x00295E29
		private void grdRoom_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x00297C33 File Offset: 0x00295E33
		private void grdRoom_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x00297C3D File Offset: 0x00295E3D
		private void grdBed_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x00297C47 File Offset: 0x00295E47
		private void grdBed_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x00297C54 File Offset: 0x00295E54
		private void cboKhoaNoiTru_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.bHasloaded)
			{
				SqlQuery sqlQuery = new Select().From(NoitruDmucBuong.Schema).Where(NoitruDmucBuong.Columns.IdKhoanoitru).IsEqualTo(Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue));
				DataBinding.BindDataCombobox(this.cboPhongNoiTru, sqlQuery.ExecuteDataSet().Tables[0], NoitruDmucBuong.Columns.IdBuong, NoitruDmucBuong.Columns.TenBuong, "Chọn phòng nội trú", true);
			}
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x00297CD2 File Offset: 0x00295ED2
		private void cmdThoatGiuong_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x00297CDC File Offset: 0x00295EDC
		private void frm_dmuc_buonggiuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.Control && e.KeyCode == Keys.N)
			{
				if (this.tabBuonGiuong.SelectedTab == this.tabPagePhong)
				{
					this.cmdThemMoi.PerformClick();
				}
				if (this.tabBuonGiuong.SelectedTab == this.tabPageGiuong)
				{
					this.cmdThemGiuong.PerformClick();
				}
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				if (this.tabBuonGiuong.SelectedTab == this.tabPagePhong)
				{
					this.cmdSua.PerformClick();
				}
				if (this.tabBuonGiuong.SelectedTab == this.tabPageGiuong)
				{
					this.cmdSuaGiuong.PerformClick();
				}
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				if (this.tabBuonGiuong.SelectedTab == this.tabPagePhong)
				{
					this.cmdXoa.PerformClick();
				}
				if (this.tabBuonGiuong.SelectedTab == this.tabPageGiuong)
				{
					this.cmdXoaGiuong.PerformClick();
				}
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearchGiuong.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				if (this.tabBuonGiuong.SelectedTab == this.tabPagePhong)
				{
					this.LoadPhongNoiTru();
				}
				if (this.tabBuonGiuong.SelectedTab == this.tabPageGiuong)
				{
					this.SearchGiuong();
				}
			}
		}

		// Token: 0x04002392 RID: 9106
		private bool bHasloaded;

		// Token: 0x04002393 RID: 9107
		private DataTable m_dtDataGiuong = new DataTable();

		// Token: 0x04002394 RID: 9108
		private DataTable m_dtKhoaNoiTru = new DataTable();
	}
}
