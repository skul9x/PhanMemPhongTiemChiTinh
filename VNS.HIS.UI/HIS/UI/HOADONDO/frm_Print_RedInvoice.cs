using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Transactions;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.HOADONDO
{
	// Token: 0x020000BE RID: 190
	public partial class frm_Print_RedInvoice : Form
	{
		// Token: 0x06000FBB RID: 4027 RVA: 0x001EB258 File Offset: 0x001E9458
		public frm_Print_RedInvoice()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x001EB284 File Offset: 0x001E9484
		private void frm_Print_RedInvoice_Load(object sender, EventArgs e)
		{
			try
			{
				this.LoadPrinter();
				this.Load_LyDo();
				this.LoadPatientPaymentInfo();
				this.LoadInvoiceInfo();
				if (Utility.Int32Dbnull(this.grdList.GetValue("HDON_LOG_ID")) > 0)
				{
					this.cboLy_Do.SelectedIndex = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x001EB304 File Offset: 0x001E9504
		private void LoadPrinter()
		{
			foreach (object obj in PrinterSettings.InstalledPrinters)
			{
				string text = (string)obj;
				this.cboPrinter.Items.Add(text, text);
			}
			if (this.cboPrinter.Items.Count > 0)
			{
				this.cboPrinter.SelectedIndex = 0;
			}
			if (File.Exists(this.sFileName))
			{
				string[] array = File.ReadAllLines(this.sFileName);
				if (array.Length > 0)
				{
					this.cboPrinter.SelectedValue = array[0];
				}
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x001EB3DC File Offset: 0x001E95DC
		private void Load_LyDo()
		{
			DataTable data = new Select(new string[]
			{
				"*"
			}).From(HoadonTrangthai.Schema).Where(HoadonTrangthai.Columns.MessageType).IsEqualTo("LyDoInHD").OrderAsc(new string[]
			{
				HoadonTrangthai.Columns.MessageOrder
			}).ExecuteDataSet().Tables[0];
			DataBinding.BindData(this.cboLy_Do, data, HoadonTrangthai.Columns.MessageId, HoadonTrangthai.Columns.MessageName);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x001EB45C File Offset: 0x001E965C
		private void LoadInvoiceInfo()
		{
			this.lblStaff_Name.Text = (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien) ? "ADMIN" : globalVariables.gv_strTenNhanvien);
			if (globalVariables.UserName != null)
			{
				this.dtCapPhat = SPs.HoadondoLaydanhsachHoadonDacapphatTheouser(globalVariables.UserName).GetDataSet().Tables[0];
			}
			if (this.dtCapPhat.Rows.Count <= 0)
			{
				Utility.ShowMsg("Đã xử dụng hết hóa đơn được cấp");
				base.Close();
			}
			this.grdHoaDonCapPhat.DataSource = this.dtCapPhat;
			this.grdHoaDonCapPhat.AutoSizeColumns();
			HoadonLog hoadonLog = new Select().From(HoadonLog.Schema).Where(HoadonLog.Columns.MaNhanvien).IsEqualTo(globalVariables.UserName).OrderDesc(new string[]
			{
				HoadonLog.Columns.IdHdonLog
			}).And(HoadonLog.Columns.TrangThai).IsEqualTo(0).ExecuteSingle<HoadonLog>();
			if (hoadonLog != null)
			{
				Utility.GonewRowJanus(this.grdHoaDonCapPhat, HoadonCapphat.Columns.IdCapphat, Utility.sDbnull(HoadonCapphat.Columns.IdCapphat));
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x001EB57C File Offset: 0x001E977C
		private void LoadPatientPaymentInfo()
		{
			try
			{
				this.dtPatientPayment = SPs.HoadondoLaythongtinhoadonTheothanhtoan(new decimal?(this.payment_ID)).GetDataSet().Tables[0];
				this.dtPatientPayment.Rows[0]["sotien_bangchu"] = new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(this.dtPatientPayment.Rows[0]["TONG_TIEN"]));
				Utility.SetDataSourceForDataGridEx(this.grdList, this.dtPatientPayment, false, true, "", "", true);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x001EB640 File Offset: 0x001E9840
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x001EB64C File Offset: 0x001E984C
		private void frm_Print_RedInvoice_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000FC3 RID: 4035 RVA: 0x001EB68C File Offset: 0x001E988C
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			bool flag = false;
			try
			{
				if (!this.ValidData())
				{
					return;
				}
				try
				{
					using (TransactionScope transactionScope = new TransactionScope())
					{
						using (new SharedDbConnectionScope())
						{
							if (Utility.Int32Dbnull(this.grdList.GetValue(HoadonLog.Columns.IdHdonLog)) > 0)
							{
								new Update(HoadonLog.Schema).Set(HoadonLog.Columns.TrangThai).EqualTo(1).Where(HoadonLog.Columns.IdHdonLog).IsEqualTo(Utility.Int32Dbnull(this.grdList.GetValue(HoadonLog.Columns.IdHdonLog))).Execute();
							}
							new HoadonLog
							{
								IdThanhtoan = (long)this.payment_ID,
								TongTien = Utility.DecimaltoDbnull(this.grdList.GetValue(HoadonLog.Columns.TongTien)),
								IdBenhnhan = (long)Utility.Int32Dbnull(this.grdList.GetValue(HoadonLog.Columns.IdBenhnhan)),
								MaLuotkham = Utility.sDbnull(this.grdList.GetValue(HoadonLog.Columns.MaLuotkham)),
								MauHoadon = this.txtMauHD.Text,
								KiHieu = this.txtKiHieu.Text,
								IdCapphat = Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonLog.Columns.IdCapphat)),
								MaQuyen = this.txtMaQuyen.Text,
								Serie = this.txtSerie.Text,
								MaNhanvien = globalVariables.UserName,
								MaLydo = Utility.sDbnull(this.cboLy_Do.SelectedValue),
								NgayIn = globalVariables.SysDate,
								TrangThai = 0,
								IsNew = true
							}.Save();
							new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.SerieHientai).EqualTo(this.txtSerie.Text).Set(HoadonCapphat.Columns.TrangThai).EqualTo(1).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonCapphat.Columns.IdCapphat))).Execute();
						}
						transactionScope.Complete();
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi khi thực hiện in hóa đơn mẫu. Liên hệ VNS để được trợ giúp-->" + ex.Message);
					flag = true;
				}
				if (!flag)
				{
					ActionResult actionResult = new KCB_THANHTOAN().Capnhattrangthaithanhtoan((long)this.payment_ID);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							new INPHIEU_THANHTOAN_NGOAITRU().IN_HOADON(this.payment_ID);
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình in hóa đơn", "Thông báo lỗi", MessageBoxIcon.Exclamation);
					}
				}
			}
			catch (Exception ex2)
			{
				Utility.ShowMsg(ex2.Message);
			}
			base.Close();
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x001EB9D4 File Offset: 0x001E9BD4
		private void SavePrinterConfig()
		{
			try
			{
				File.WriteAllLines(this.sFileName, new string[]
				{
					Utility.sDbnull(this.cboPrinter.SelectedValue)
				});
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x001EBA30 File Offset: 0x001E9C30
		private bool ValidData()
		{
			bool result;
			try
			{
				if (Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonCapphat.Columns.SerieDau)) > Utility.Int32Dbnull(this.txtSerie.Text) | Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonCapphat.Columns.SerieCuoi)) < Utility.Int32Dbnull(this.txtSerie.Text))
				{
					Utility.ShowMsg(string.Format("Số ký tự serie không trong khoảng cho phép ({0} - {1})", Utility.sDbnull(this.grdHoaDonCapPhat.GetValue(HoadonCapphat.Columns.SerieDau)), Utility.sDbnull(this.grdHoaDonCapPhat.GetValue(HoadonCapphat.Columns.SerieCuoi))));
					result = false;
				}
				else if (HoadonLog.CreateQuery().WHERE(HoadonLog.Columns.MauHoadon, this.txtMauHD.Text).AND(HoadonLog.Columns.KiHieu, this.txtKiHieu.Text).AND(HoadonLog.Columns.Serie, this.txtSerie.Text).GetRecordCount() > 0)
				{
					Utility.ShowMsg("Serie đã được sử dụng");
					result = false;
				}
				else
				{
					if (Utility.Int32Dbnull(this.grdList.GetValue(HoadonLog.Columns.IdHdonLog)) > 0)
					{
						if (this.cboLy_Do.SelectedIndex == 0)
						{
							Utility.ShowMsg("Lần thanh toán đã được in hóa đơn. Mời bạn chọn kiểu in thay thế hoặc hủy hóa đơn cũ để in mới");
							return false;
						}
					}
					result = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x001EBBB4 File Offset: 0x001E9DB4
		private void ProcessData(ref DataRow dr)
		{
			try
			{
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x001EBBE8 File Offset: 0x001E9DE8
		private void txtSerie_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x001EBBF4 File Offset: 0x001E9DF4
		private void grdHoaDonCapPhat_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.grdHoaDonCapPhat.CurrentRow != null)
				{
					if (this.grdHoaDonCapPhat.CurrentRow.RowType == RowType.Record)
					{
						this.txtMauHD.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.MauHoadon].Value, "");
						this.txtKiHieu.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.KiHieu].Value, "");
						int num = Utility.Int32Dbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieHientai].Value, 0);
						this.txtSerie.Text = Utility.sDbnull((num <= 0) ? Utility.Int32Dbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value, 0) : (num + 1));
						this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value).Length, '0');
						this.txtMaQuyen.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.MaQuyen].Value, "");
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin mẫu hóa đơn trên lưới.");
			}
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x001EBDC4 File Offset: 0x001E9FC4
		private void cboLy_Do_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình chọn kiểu in");
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x001EBDF8 File Offset: 0x001E9FF8
		private void txtSerie_Leave(object sender, EventArgs e)
		{
			try
			{
				this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value).Length, '0');
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình nhập dữ liệu");
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x001EBE74 File Offset: 0x001EA074
		private void txtSerie_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				try
				{
					this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value).Length, '0');
				}
				catch (Exception)
				{
					Utility.ShowMsg("Có lỗi trong quá trình nhập dữ liệu");
				}
			}
		}

		// Token: 0x04001ABB RID: 6843
		public int payment_ID;

		// Token: 0x04001ABC RID: 6844
		public DataTable dtList;

		// Token: 0x04001ABD RID: 6845
		private DataTable dtPatientPayment;

		// Token: 0x04001ABE RID: 6846
		private DataTable dtCapPhat;

		// Token: 0x04001ABF RID: 6847
		private string sFileName = "RedInvoicePrinterConfig.txt";
	}
}
