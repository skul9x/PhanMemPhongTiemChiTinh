using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Transactions;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.Ribbon;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000075 RID: 117
	public partial class FrmUpdateNgaykham : Form
	{
		// Token: 0x060007D2 RID: 2002 RVA: 0x0010BEC8 File Offset: 0x0010A0C8
		public FrmUpdateNgaykham(string maLankham)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.ma_lk = maLankham;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0010BEFC File Offset: 0x0010A0FC
		private void FrmUpdateNgaykham_Load(object sender, EventArgs e)
		{
			this.cmdUpdate.Focus();
			DataTable dataTable = SPs.KcbGetthongtinNgaykham(this.ma_lk).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.txtidbenhnhan.Text = Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan], "-1");
				this.txtHoTen.Text = Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
				this.txtNamSinh.Text = Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.NamSinh], "");
				this.txtDiaChi.Text = Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.DiaChi], "");
				this.cboPatientSex.SelectedIndex = Utility.GetSelectedIndex(this.cboPatientSex, Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdGioitinh]));
				this.txtDoiTuong.Text = Utility.sDbnull(dataTable.Rows[0][DmucDoituongkcb.Columns.TenDoituongKcb], "");
				this.txtNgoaitru.Text = Utility.sDbnull(dataTable.Rows[0][KcbLuotkham.Columns.Noitru], "");
				this.txtSoDT.Text = Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.DienThoai], "");
				this.txtmathe.Text = Utility.sDbnull(dataTable.Rows[0][KcbLuotkham.Columns.MatheBhyt], "");
				this.txtnoidongtruso.Text = Utility.sDbnull(dataTable.Rows[0][KcbLuotkham.Columns.NoiDongtrusoKcbbd], "");
				this.txtnoidkkcb.Text = Utility.sDbnull(dataTable.Rows[0][KcbLuotkham.Columns.MaKcbbd], "");
				if (dataTable.Rows[0][KcbLuotkham.Columns.NgayTiepdon] == null)
				{
					this.dtpNgayTiepDon.IsNullDate = true;
					this.lblngaytiepdon.Text = "Chưa tiếp đón";
				}
				else
				{
					this.dtpNgayTiepDon.Value = Convert.ToDateTime(dataTable.Rows[0][KcbLuotkham.Columns.NgayTiepdon]);
				}
				if (dataTable.Rows[0][KcbLuotkham.Columns.NgayNhapvien].ToString() == "")
				{
					this.dtpNgayNhapVien.IsNullDate = true;
					this.lblngaynhapvien.Text = "Chưa nhập viện";
				}
				else
				{
					this.dtpNgayNhapVien.Value = Convert.ToDateTime(dataTable.Rows[0][KcbLuotkham.Columns.NgayNhapvien]);
				}
				if (dataTable.Rows[0][KcbLuotkham.Columns.NgayRavien].ToString() == "")
				{
					this.dtpNgayRaVien.IsNullDate = true;
					this.lblngayravien.Text = "Chưa ra viện";
				}
				else
				{
					this.dtpNgayRaVien.Value = Convert.ToDateTime(dataTable.Rows[0][KcbLuotkham.Columns.NgayRavien]);
				}
				if (dataTable.Rows[0][KcbLuotkham.Columns.NgayThanhtoan].ToString() == "")
				{
					this.dtpNgayTToan.IsNullDate = true;
					this.lblngayttoan.Text = "Chưa thanh toán";
				}
				else
				{
					this.dtpNgayTToan.Value = Convert.ToDateTime(dataTable.Rows[0][KcbLuotkham.Columns.NgayThanhtoan]);
				}
				this.Text = this.txtHoTen.Text + "-" + this.txtNamSinh.Text;
			}
			else
			{
				Utility.ShowMsg("Không thể load được thông tin bệnh nhân");
				base.Close();
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0010C343 File Offset: 0x0010A543
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0010C350 File Offset: 0x0010A550
		private bool IsvaliUpdate()
		{
			bool result;
			if (this.dtpNgayTToan.Value < this.dtpNgayTiepDon.Value)
			{
				Utility.ShowMsg("Thời gian thanh toán không thể nhỏ hơn thời gian tiếp đón!");
				result = false;
			}
			else if (this.dtpNgayTToan.Value < this.dtpNgayRaVien.Value && this.txtNgoaitru.Text.Trim() == "Nội trú")
			{
				Utility.ShowMsg("Thời gian thanh toán không thể nhỏ hơn  thời gian ra viện!");
				result = false;
			}
			else if (this.dtpNgayTToan.Value < this.dtpNgayNhapVien.Value && this.txtNgoaitru.Text.Trim() == "Nội trú")
			{
				Utility.ShowMsg("Thời gian thanh toán không thể nhỏ hơn  thời gian nhập viện!");
				result = false;
			}
			else if (this.dtpNgayNhapVien.Value < this.dtpNgayTiepDon.Value && this.txtNgoaitru.Text.Trim() == "Nội trú")
			{
				Utility.ShowMsg("Thời gian nhập viện không thể nhỏ hơn  thời gian tiếp đón!");
				result = false;
			}
			else if (this.dtpNgayRaVien.Value < this.dtpNgayNhapVien.Value && this.txtNgoaitru.Text.Trim() == "Nội trú")
			{
				Utility.ShowMsg("Thời gian nhập viện không thể nhỏ hơn  thời gian ra viện!");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0010C4E8 File Offset: 0x0010A6E8
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsvaliUpdate())
				{
					using (TransactionScope transactionScope = new TransactionScope())
					{
						using (new SharedDbConnectionScope())
						{
							new Update(KcbDanhsachBenhnhan.Schema).Set(KcbDanhsachBenhnhan.Columns.DienThoai).EqualTo(this.txtSoDT.Text.Trim()).Set(KcbDanhsachBenhnhan.Columns.TenBenhnhan).EqualTo(this.txtHoTen.Text.Trim()).Set(KcbDanhsachBenhnhan.Columns.IdGioitinh).EqualTo(this.cboPatientSex.SelectedIndex).Set(KcbDanhsachBenhnhan.Columns.GioiTinh).EqualTo(this.cboPatientSex.Text).Set(KcbDanhsachBenhnhan.Columns.NamSinh).EqualTo(Utility.Int16Dbnull(this.txtNamSinh.Text.Trim())).Set(KcbDanhsachBenhnhan.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDanhsachBenhnhan.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbDanhsachBenhnhan.Columns.IpMaysua).EqualTo(globalVariables.gv_strIPAddress).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thực hiện update thông tin bệnh nhân!", new object[0]), action.Update, "");
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgayTiepdon).EqualTo(this.dtpNgayTiepDon.Value).Set(KcbLuotkham.Columns.NgayRavien).EqualTo(this.dtpNgayRaVien.Value).Set(KcbLuotkham.Columns.NgayThanhtoan).EqualTo(this.dtpNgayTToan.Value).Set(KcbLuotkham.Columns.MaKcbbd).EqualTo(this.txtnoidkkcb.Text.Trim()).Set(KcbLuotkham.Columns.MatheBhyt).EqualTo(this.txtmathe.Text.Trim()).Set(KcbLuotkham.Columns.NoiDongtrusoKcbbd).EqualTo(this.txtnoidongtruso.Text.Trim()).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.IpMaysua).EqualTo(globalVariables.gv_strIPAddress).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.ma_lk).Execute();
							new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.NgayTao).EqualTo(this.dtpNgayTToan.Value).Set(KcbPhieuDct.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbPhieuDct.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbPhieuDct.Columns.IpMaysua).EqualTo(globalVariables.gv_strIPAddress).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(this.ma_lk).Execute();
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thực hiện update mã lần khám thành công!", new object[0]), action.Update, "");
							Utility.ShowMsg("Update thông tin thành công");
						}
						transactionScope.Complete();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0010C8C4 File Offset: 0x0010AAC4
		private void FrmUpdateNgaykham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdUpdate.PerformClick();
			}
		}

		// Token: 0x04000EC9 RID: 3785
		private readonly string ma_lk = "";
	}
}
