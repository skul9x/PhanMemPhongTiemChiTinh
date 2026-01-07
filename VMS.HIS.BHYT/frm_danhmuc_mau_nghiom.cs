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
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.BHYT
{
	// Token: 0x0200000C RID: 12
	public partial class frm_danhmuc_mau_nghiom : Form
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00016E00 File Offset: 0x00015000
		public frm_danhmuc_mau_nghiom()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.grdList.DoubleClick += this.grdList_DoubleClick;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00016E38 File Offset: 0x00015038
		private void frm_danhmuc_mau_nghiom_Load(object sender, EventArgs e)
		{
			try
			{
				this.LayDanhSachMauNghiOm();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00016E74 File Offset: 0x00015074
		private void LayDanhSachMauNghiOm()
		{
			this.queryList = new Select(new string[]
			{
				"*, (case when getdate() between nghiom_mau.ngay_batdau and nghiom_mau.ngay_ketthuc then 1 else 0 end) as Expired"
			}).From(NghiomMau.Schema).OrderDesc(new string[]
			{
				NghiomMau.Columns.NgayBatdau
			});
			this.dtList = this.queryList.ExecuteDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this.dtList, true, true, "", "", true);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00016EF8 File Offset: 0x000150F8
		private void cmdNew_Click(object sender, EventArgs e)
		{
			try
			{
				new frm_themmoi_mau_nghiom
				{
					dtList = this.dtList
				}.ShowDialog();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00016F48 File Offset: 0x00015148
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ValidData())
				{
					new frm_themmoi_mau_nghiom
					{
						txtmau = 
						{
							Text = Utility.sDbnull(this.grdList.GetValue(NghiomMau.Columns.MauNghiom))
						},
						txtKi_Hieu = 
						{
							Text = Utility.sDbnull(this.grdList.GetValue(NghiomMau.Columns.KiHieu))
						},
						dtList = this.dtList
					}.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00016FE4 File Offset: 0x000151E4
		private bool ValidData()
		{
			bool result;
			if (this.grdList.CurrentRow == null)
			{
				result = false;
			}
			else if (NghiomMau.CreateQuery().WHERE(NghiomMau.Columns.IdMau, Utility.Int32Dbnull(this.grdList.GetValue(NghiomMau.Columns.IdMau))).AND(NghiomMau.Columns.TrangThai, Comparison.GreaterThan, 0).GetRecordCount() > 0)
			{
				Utility.ShowMsg("Mẫu nghỉ ốm đã được sử dụng. Không được sửa hoặc xóa.");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0001706C File Offset: 0x0001526C
		private void frm_danhmuc_mau_nghiom_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.Control)
				{
					Keys keyCode = e.KeyCode;
					switch (keyCode)
					{
					case Keys.D:
						this.cmdDelete.PerformClick();
						break;
					case Keys.E:
						this.cmdEdit.PerformClick();
						break;
					default:
						if (keyCode == Keys.N)
						{
							this.cmdNew.PerformClick();
						}
						break;
					}
				}
				else
				{
					Keys keyCode = e.KeyCode;
					if (keyCode != Keys.Escape)
					{
						switch (keyCode)
						{
						case Keys.F4:
							this.cmdPrint.PerformClick();
							break;
						case Keys.F5:
							this.LayDanhSachMauNghiOm();
							break;
						}
					}
					else
					{
						this.cmdThoat.PerformClick();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00017140 File Offset: 0x00015340
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0001714A File Offset: 0x0001534A
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			this.cmdEdit.PerformClick();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0001715C File Offset: 0x0001535C
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			if (this.ValidData())
			{
				try
				{
					if (Utility.AcceptQuestion(string.Format("Thực hiện xóa mẫu nghỉ ốm {0} với ký hiệu {1}", Utility.sDbnull(this.grdList.GetValue(NghiomMau.Columns.MauNghiom)), Utility.sDbnull(this.grdList.GetValue(NghiomMau.Columns.KiHieu))), "THông báo", false))
					{
						new Delete().From(NghiomMau.Schema).Where(NghiomMau.Columns.MauNghiom).IsEqualTo(Utility.sDbnull(this.grdList.GetValue(NghiomMau.Columns.MauNghiom))).And(NghiomMau.Columns.KiHieu).IsEqualTo(Utility.sDbnull(this.grdList.GetValue(NghiomMau.Columns.KiHieu))).Execute();
						this.grdList.CurrentRow.Delete();
						this.grdList.UpdateData();
						this.dtList.AcceptChanges();
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg(ex.Message);
				}
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00017270 File Offset: 0x00015470
		private void tsmHetHieuLuc_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy hiệu lực của bản ghi này không ?", "Xác nhận", true))
				{
					int num = new Update(NghiomCapphat.Schema).Set(NghiomCapphat.Columns.TrangThai).EqualTo(2).Where(NghiomCapphat.Columns.IdCapphat).IsEqualTo(Utility.Int32Dbnull(this.grdCapPhat.GetValue(NghiomCapphat.Columns.IdCapphat))).Execute();
					if (num > 0)
					{
						Utility.ShowMsg("Đã cập nhật thông tin thành công.");
						this.grdList_SelectionChanged(sender, new EventArgs());
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình update thông tin");
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00017330 File Offset: 0x00015530
		private void tsmKichHoat_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn kích hoạt hiệu lực của bản ghi này không ?", "Xác nhận", true))
				{
					int num = new Update(NghiomCapphat.Schema).Set(NghiomCapphat.Columns.TrangThai).EqualTo(1).Where(NghiomCapphat.Columns.IdCapphat).IsEqualTo(Utility.Int32Dbnull(this.grdCapPhat.GetValue(NghiomCapphat.Columns.IdCapphat))).Execute();
					if (num > 0)
					{
						Utility.ShowMsg("Đã cập nhật thông tin thành công.");
						this.grdList_SelectionChanged(sender, new EventArgs());
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình update thông tin");
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000173F0 File Offset: 0x000155F0
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.CurrentRow != null)
				{
					this.dtCapPhat = new Select(new string[]
					{
						"*, Case when trang_thai = 0  then N'Mới cấp phát' when  trang_thai = 1  then N'Đã kích hoạt' else N'Hết hạn' end  as Trang_Thai_Message,(select top 1 su.sFullName from Sys_Users su where su.PK_sUID = ma_nhanvien) as TEN_NVIEN"
					}).From(NghiomCapphat.Schema).Where(NghiomCapphat.Columns.IdMau).IsEqualTo(Utility.sDbnull(this.grdList.GetValue(NghiomCapphat.Columns.IdMau))).ExecuteDataSet().Tables[0];
					Utility.SetDataSourceForDataGridEx(this.grdCapPhat, this.dtCapPhat, true, true, "", "", true);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000174B8 File Offset: 0x000156B8
		private void cmdAllocate_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.CurrentRow != null)
				{
					new frm_capphat_nghiom
					{
						HDON_MAU_ID = Utility.Int32Dbnull(this.grdList.GetValue(NghiomMau.Columns.IdMau)),
						dtCapPhat = this.dtCapPhat
					}.ShowDialog();
					this.grdList_SelectionChanged(sender, e);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00017544 File Offset: 0x00015744
		private void grdCapPhat_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				string key = this.grdCapPhat.CurrentColumn.Key;
				if (key != null)
				{
					if (!(key == "btnEdit"))
					{
						if (key == "btnDel")
						{
							this.XoaCapPhat();
						}
					}
					else
					{
						this.SuaCapPhat();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000175BC File Offset: 0x000157BC
		private void SuaCapPhat()
		{
			try
			{
				if (this.grdCapPhat.CurrentRow != null)
				{
					new frm_capphat_nghiom
					{
						HDON_MAU_ID = Utility.Int32Dbnull(this.grdList.GetValue(NghiomCapphat.Columns.IdMau)),
						dtCapPhat = this.dtCapPhat,
						id_capphat = Utility.Int32Dbnull(this.grdCapPhat.GetValue(NghiomCapphat.Columns.IdCapphat))
					}.ShowDialog();
					this.grdList_SelectionChanged(new object(), new EventArgs());
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00017668 File Offset: 0x00015868
		private void XoaCapPhat()
		{
			try
			{
				NghiomLog nghiomLog = new Select().From(NghiomLog.Schema).Where(NghiomLog.Columns.IdCapphat).IsEqualTo(this.grdCapPhat.GetValue(NghiomLog.Columns.IdCapphat)).ExecuteSingle<NghiomLog>();
				if (nghiomLog != null)
				{
					Utility.ShowMsg("Đã có số serie của mẫu nghỉ ốm này được in trong khoảng cấp phát này. Bạn không thể xóa");
				}
				else if (Utility.AcceptQuestion(string.Format("Thực hiện xóa mẫu nghỉ ốm {0} với ký hiệu {1} từ serie {2} đến {3} của {4}", new object[]
				{
					Utility.sDbnull(this.grdList.GetValue(NghiomCapphat.Columns.MauNghiom)),
					Utility.sDbnull(this.grdList.GetValue(NghiomCapphat.Columns.KiHieu)),
					Utility.sDbnull(this.grdCapPhat.GetValue(NghiomCapphat.Columns.SerieDau)),
					Utility.sDbnull(this.grdCapPhat.GetValue(NghiomCapphat.Columns.SerieCuoi)),
					Utility.sDbnull(this.grdCapPhat.GetValue(NghiomCapphat.Columns.MaNhanvien))
				}), "Thông báo", false))
				{
					new Delete().From(NghiomCapphat.Schema).Where(NghiomCapphat.Columns.IdCapphat).IsEqualTo(Utility.sDbnull(this.grdCapPhat.GetValue(NghiomCapphat.Columns.IdCapphat))).Execute();
					if (NghiomCapphat.CreateQuery().WHERE(NghiomCapphat.Columns.IdMau, Utility.Int32Dbnull(this.grdList.GetValue(NghiomCapphat.Columns.IdMau))).GetRecordCount() <= 0)
					{
						new Update(NghiomMau.Schema).Set(NghiomMau.Columns.TrangThai).EqualTo(0).Where(NghiomMau.Columns.IdMau).IsEqualTo(Utility.Int32Dbnull(this.grdList.GetValue(NghiomCapphat.Columns.IdMau))).Execute();
					}
					this.grdCapPhat.CurrentRow.Delete();
					this.grdCapPhat.UpdateData();
					this.dtCapPhat.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x040000D2 RID: 210
		private DataTable dtList;

		// Token: 0x040000D3 RID: 211
		private DataTable dtCapPhat;

		// Token: 0x040000D4 RID: 212
		private SqlQuery queryList;
	}
}
