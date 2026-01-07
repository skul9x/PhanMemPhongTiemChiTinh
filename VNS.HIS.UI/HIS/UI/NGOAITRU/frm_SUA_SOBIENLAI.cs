using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F9 RID: 249
	public partial class frm_SUA_SOBIENLAI : Form
	{
		// Token: 0x06001A5D RID: 6749 RVA: 0x0034074A File Offset: 0x0033E94A
		public frm_SUA_SOBIENLAI()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x00340774 File Offset: 0x0033E974
		private void frm_SUA_SOBIENLAI_Load(object sender, EventArgs e)
		{
			try
			{
				this.txtmaquyencu.Text = Utility.sDbnull(this._HoadonLog.MaQuyen, "");
				this.txtMauSoCu.Text = Utility.sDbnull(this._HoadonLog.MauHoadon, "");
				this.txtKyHieuCu.Text = Utility.sDbnull(this._HoadonLog.KiHieu, "");
				this.txtSoBienLaiCu.Text = Utility.sDbnull(this._HoadonLog.Serie, "");
				this.txtmaquyenmoi.Text = Utility.sDbnull(this._HoadonLog.MaQuyen, "");
				this.txtMauSoMoi.Text = Utility.sDbnull(this._HoadonLog.MauHoadon, "");
				this.txtKyHieuMoi.Text = Utility.sDbnull(this._HoadonLog.KiHieu, "");
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin");
			}
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x00340890 File Offset: 0x0033EA90
		private bool KTRA_DULIEU()
		{
			bool result;
			try
			{
				if (string.IsNullOrEmpty(this.txtMauSoMoi.Text))
				{
					Utility.ShowMsg("Mẫu số biên lai không được để trống");
					this.txtMauSoMoi.Focus();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtKyHieuMoi.Text))
				{
					Utility.ShowMsg("Ký hiệu biên lai không được để trống");
					this.txtMauSoMoi.Focus();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtSoBienLaiMoi.Text))
				{
					Utility.ShowMsg("Số biên lai không được để trống");
					this.txtMauSoMoi.Focus();
					result = false;
				}
				else if (Utility.DoTrim(this.txtSoBienLaiCu.Text).ToUpper() == Utility.DoTrim(this.txtSoBienLaiMoi.Text).ToUpper())
				{
					Utility.ShowMsg("Số biên lai mới phải khác số biên lai cũ. Nếu bạn không muốn sửa biên lai, hãy nhấn nút thoát hoặc phím Escape");
					this.txtSoBienLaiMoi.Focus();
					result = false;
				}
				else
				{
					QueryCommand queryCommand = HoadonLog.CreateQuery().BuildCommand();
					queryCommand.CommandType = CommandType.Text;
					queryCommand.CommandSql = string.Concat(new string[]
					{
						"SELECT * FROM hoadon_capphat lhm WHERE lhm.mau_hoadon = '",
						this.txtMauSoMoi.Text,
						"' AND lhm.MA_QUYEN = '",
						this.txtmaquyenmoi.Text,
						"' AND lhm.KI_HIEU ='",
						this.txtKyHieuMoi.Text,
						"' AND (CONVERT(INT,lhm.SERIE_DAU) <= CONVERT(INT,'",
						this.txtSoBienLaiMoi.Text,
						"') AND CONVERT(INT, lhm.SERIE_CUOI) >= CONVERT(INT,'",
						this.txtSoBienLaiMoi.Text,
						"'))"
					});
					DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tồn tại số biên lai trong danh sách. Mời bạn nhập lại hoặc khởi tạo danh mục biên lai mới");
						result = false;
					}
					else
					{
						SqlQuery sqlQuery = new Select().From(HoadonLog.Schema).Where(HoadonLog.Columns.MauHoadon).IsEqualTo(this.txtMauSoMoi.Text).And(HoadonLog.Columns.MaQuyen).IsEqualTo(this.txtmaquyenmoi.Text).And(HoadonLog.Columns.KiHieu).IsEqualTo(this.txtKyHieuMoi.Text).And(HoadonLog.Columns.Serie).IsEqualTo(this.txtSoBienLaiMoi.Text).And(HoadonLog.Columns.TrangThai).IsEqualTo(0);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg(string.Format("Số serie mới {0} đã được sử dụng. Bạn không thể đổi sang số serie này. Mời bạn nhập số serie khác", Utility.DoTrim(this.txtSoBienLaiMoi.Text)));
							result = false;
						}
						else
						{
							result = true;
						}
					}
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x00340B70 File Offset: 0x0033ED70
		private HoadonLog get_HoadonLog()
		{
			HoadonLog result;
			try
			{
				HoadonLog hoadonLog = this._HoadonLog;
				hoadonLog.MaQuyen = Utility.sDbnull(this.txtmaquyenmoi.Text, "");
				hoadonLog.MauHoadon = Utility.sDbnull(this.txtMauSoMoi.Text, "");
				hoadonLog.KiHieu = Utility.sDbnull(this.txtKyHieuMoi.Text, "");
				hoadonLog.Serie = Utility.sDbnull(this.txtSoBienLaiMoi.Text, "");
				result = hoadonLog;
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình khởi tạo đối tượng HoadonLog");
				result = null;
			}
			return result;
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x00340C20 File Offset: 0x0033EE20
		private void cmdLuuThongTin_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.KTRA_DULIEU())
				{
					ActionResult actionResult = new KCB_THANHTOAN().UPDATE_SOBIENLAI(this.get_HoadonLog());
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.m_blnCancel = false;
							Utility.ShowMsg("Đã sửa biên lai thành công");
							base.Close();
						}
					}
					else
					{
						Utility.ShowMsg("Sửa biên lai không thành công.");
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Có lỗi khi sửa biên lai", ex);
			}
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x00340CA8 File Offset: 0x0033EEA8
		private void frm_SUA_SOBIENLAI_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x00340CD0 File Offset: 0x0033EED0
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x04002B12 RID: 11026
		public HoadonLog _HoadonLog;

		// Token: 0x04002B13 RID: 11027
		public bool m_blnCancel = true;
	}
}
