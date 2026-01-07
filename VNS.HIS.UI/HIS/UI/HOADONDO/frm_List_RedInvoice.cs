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

namespace VNS.HIS.UI.HOADONDO
{
	// Token: 0x020000BC RID: 188
	public partial class frm_List_RedInvoice : Form
	{
		// Token: 0x06000F9A RID: 3994 RVA: 0x001E7187 File Offset: 0x001E5387
		public frm_List_RedInvoice()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x001E71A8 File Offset: 0x001E53A8
		private void frm_List_RedInvoice_Load(object sender, EventArgs e)
		{
			try
			{
				this.grdList.DoubleClick += this.grdList_DoubleClick;
				this.LoadListInvoice();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x001E71FC File Offset: 0x001E53FC
		private void LoadListInvoice()
		{
			this.queryList = new Select(new string[]
			{
				"*,(select top 1 lm.Message_Name from hoadon_trangthai lm where lm.Message_ID = Trang_Thai and lm.Message_Type = 'MauHD') as Trang_Thai_Message,(case when getdate() between hoadon_mau.ngay_hethieuluc and hoadon_mau.ngay_hieuluc then 1 else 0 end) as Expired"
			}).From(HoadonMau.Schema).OrderDesc(new string[]
			{
				HoadonMau.Columns.NgayHethieuluc
			});
			this.dtList = this.queryList.ExecuteDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this.dtList, true, true, "", "", true);
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x001E7280 File Offset: 0x001E5480
		private void cmdNew_Click(object sender, EventArgs e)
		{
			try
			{
				new frm_AddRedInvoice
				{
					dtList = this.dtList
				}.ShowDialog();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x001E72D0 File Offset: 0x001E54D0
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.ValidData())
				{
					new frm_AddRedInvoice
					{
						txtMau_HD = 
						{
							Text = Utility.sDbnull(this.grdList.GetValue(HoadonMau.Columns.MauHoadon))
						},
						txtKi_Hieu = 
						{
							Text = Utility.sDbnull(this.grdList.GetValue(HoadonMau.Columns.KiHieu))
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

		// Token: 0x06000F9F RID: 3999 RVA: 0x001E736C File Offset: 0x001E556C
		private bool ValidData()
		{
			bool result;
			if (this.grdList.CurrentRow == null)
			{
				result = false;
			}
			else if (HoadonMau.CreateQuery().WHERE(HoadonMau.Columns.IdHoadonMau, Utility.Int32Dbnull(this.grdList.GetValue(HoadonMau.Columns.IdHoadonMau))).AND(HoadonMau.Columns.TrangThai, Comparison.GreaterThan, 0).GetRecordCount() > 0)
			{
				Utility.ShowMsg("Hóa đơn đã được sử dụng. Không được sửa hoặc xóa.");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x001E73F4 File Offset: 0x001E55F4
		private void frm_List_RedInvoice_KeyDown(object sender, KeyEventArgs e)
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
						if (keyCode == Keys.F4)
						{
							this.cmdPrint.PerformClick();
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

		// Token: 0x06000FA1 RID: 4001 RVA: 0x001E74B4 File Offset: 0x001E56B4
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x001E74BE File Offset: 0x001E56BE
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			this.cmdEdit.PerformClick();
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x001E74D0 File Offset: 0x001E56D0
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			if (this.ValidData())
			{
				try
				{
					if (Utility.AcceptQuestion(string.Format("Thực hiện xóa mẫu hóa đơn {0} với ký hiệu {1}", Utility.sDbnull(this.grdList.GetValue(HoadonMau.Columns.MauHoadon)), Utility.sDbnull(this.grdList.GetValue(HoadonMau.Columns.KiHieu))), "THông báo", false))
					{
						new Delete().From(HoadonMau.Schema).Where(HoadonMau.Columns.MauHoadon).IsEqualTo(Utility.sDbnull(this.grdList.GetValue(HoadonMau.Columns.MauHoadon))).And(HoadonMau.Columns.KiHieu).IsEqualTo(Utility.sDbnull(this.grdList.GetValue(HoadonMau.Columns.KiHieu))).Execute();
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

		// Token: 0x06000FA4 RID: 4004 RVA: 0x001E75E4 File Offset: 0x001E57E4
		private void cmdAllocate_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.CurrentRow != null)
				{
					new frm_AllocateRedInvoice
					{
						HDON_MAU_ID = Utility.Int32Dbnull(this.grdList.GetValue(HoadonMau.Columns.IdHoadonMau)),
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

		// Token: 0x06000FA5 RID: 4005 RVA: 0x001E7670 File Offset: 0x001E5870
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.CurrentRow != null)
				{
					this.dtCapPhat = new Select(new string[]
					{
						"*,(Select Top 1 lm.Message_Name from hoadon_trangthai lm where lm.Message_ID =  convert(nvarchar(30),Trang_Thai) and lm.Message_Type = 'CapPhatHD') as Trang_Thai_Message,(select top 1 su.sFullName from Sys_Users su where su.PK_sUID = ma_nhanvien) as TEN_NVIEN"
					}).From(HoadonCapphat.Schema).Where(HoadonCapphat.Columns.IdHoadonMau).IsEqualTo(Utility.sDbnull(this.grdList.GetValue(HoadonCapphat.Columns.IdHoadonMau))).ExecuteDataSet().Tables[0];
					Utility.SetDataSourceForDataGridEx(this.grdCapPhat, this.dtCapPhat, true, true, "", "", true);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x001E7738 File Offset: 0x001E5938
		private bool ValidCapPhat()
		{
			return this.grdCapPhat.CurrentRow != null;
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x001E7764 File Offset: 0x001E5964
		private void grdCapPhat_DoubleClick(object sender, EventArgs e)
		{
			this.SuaCapPhat();
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x001E7770 File Offset: 0x001E5970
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

		// Token: 0x06000FA9 RID: 4009 RVA: 0x001E77E8 File Offset: 0x001E59E8
		private void XoaCapPhat()
		{
			try
			{
				HoadonLog hoadonLog = new Select().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdCapphat).IsEqualTo(this.grdCapPhat.GetValue(HoadonLog.Columns.IdCapphat)).ExecuteSingle<HoadonLog>();
				if (hoadonLog != null)
				{
					Utility.ShowMsg("Đã có hóa đơn được in trong khoảng cấp phát này. Bạn không thể xóa");
				}
				else if (Utility.AcceptQuestion(string.Format("Thực hiện xóa mẫu hóa đơn {0} với ký hiệu {1} từ serie {2} đến {3} của {4}", new object[]
				{
					Utility.sDbnull(this.grdList.GetValue(HoadonCapphat.Columns.MauHoadon)),
					Utility.sDbnull(this.grdList.GetValue(HoadonCapphat.Columns.KiHieu)),
					Utility.sDbnull(this.grdCapPhat.GetValue(HoadonCapphat.Columns.SerieDau)),
					Utility.sDbnull(this.grdCapPhat.GetValue(HoadonCapphat.Columns.SerieCuoi)),
					Utility.sDbnull(this.grdCapPhat.GetValue(HoadonCapphat.Columns.MaNhanvien))
				}), "Thông báo", false))
				{
					new Delete().From(HoadonCapphat.Schema).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(Utility.sDbnull(this.grdCapPhat.GetValue(HoadonCapphat.Columns.IdCapphat))).Execute();
					if (HoadonCapphat.CreateQuery().WHERE(HoadonCapphat.Columns.IdHoadonMau, Utility.Int32Dbnull(this.grdList.GetValue(HoadonCapphat.Columns.IdHoadonMau))).GetRecordCount() <= 0)
					{
						new Update(HoadonMau.Schema).Set(HoadonMau.Columns.TrangThai).EqualTo(0).Where(HoadonMau.Columns.IdHoadonMau).IsEqualTo(Utility.Int32Dbnull(this.grdList.GetValue(HoadonCapphat.Columns.IdHoadonMau))).Execute();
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

		// Token: 0x06000FAA RID: 4010 RVA: 0x001E79FC File Offset: 0x001E5BFC
		private void SuaCapPhat()
		{
			try
			{
				if (this.grdCapPhat.CurrentRow != null)
				{
					new frm_AllocateRedInvoice
					{
						HDON_MAU_ID = Utility.Int32Dbnull(this.grdList.GetValue(HoadonCapphat.Columns.IdHoadonMau)),
						dtCapPhat = this.dtCapPhat,
						id_capphat = Utility.Int32Dbnull(this.grdCapPhat.GetValue(HoadonCapphat.Columns.IdCapphat))
					}.ShowDialog();
					this.grdList_SelectionChanged(new object(), new EventArgs());
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x001E7AA8 File Offset: 0x001E5CA8
		private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.grdCapPhat.GetValue("TRANG_THAI")) >= 2)
				{
					this.tsmHetHieuLuc.Visible = false;
					this.tsmKichHoat.Visible = true;
				}
				else
				{
					this.tsmKichHoat.Visible = false;
					this.tsmHetHieuLuc.Visible = true;
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình load menu");
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x001E7B34 File Offset: 0x001E5D34
		private void tsmHetHieuLuc_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy hiệu lực của bản ghi này không ?", "Xác nhận", true))
				{
					int num = new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.TrangThai).EqualTo(2).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(Utility.Int32Dbnull(this.grdCapPhat.GetValue(HoadonCapphat.Columns.IdCapphat))).Execute();
					if (num > 0)
					{
						Utility.ShowMsg("Đã cập nhật thông tin thành công.");
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình update thông tin");
			}
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x001E7BE8 File Offset: 0x001E5DE8
		private void tsmKichHoat_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.AcceptQuestion("Bạn có chắc chắn muốn kích hoạt hiệu lực của bản ghi này không ?", "Xác nhận", true))
				{
					int num = new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.TrangThai).EqualTo(1).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(Utility.Int32Dbnull(this.grdCapPhat.GetValue(HoadonCapphat.Columns.IdCapphat))).Execute();
					if (num > 0)
					{
						Utility.ShowMsg("Đã cập nhật thông tin thành công.");
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình update thông tin");
			}
		}

		// Token: 0x04001A6A RID: 6762
		private DataTable dtList;

		// Token: 0x04001A6B RID: 6763
		private DataTable dtCapPhat;

		// Token: 0x04001A6C RID: 6764
		private SqlQuery queryList;
	}
}
