using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.Dock;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000129 RID: 297
	public partial class frm_KiemTra_BHYT : Form
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x003D92AC File Offset: 0x003D74AC
		// (set) Token: 0x06001F79 RID: 8057 RVA: 0x003D92C3 File Offset: 0x003D74C3
		public string tieude { get; set; }

		// Token: 0x06001F7A RID: 8058 RVA: 0x003D92CC File Offset: 0x003D74CC
		public frm_KiemTra_BHYT()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.setProperties();
			this.dtNgayIn.Value = globalVariables.SysDate;
			this.log = LogManager.GetCurrentClassLogger();
			base.KeyDown += this.frm_KiemTra_BHYT_KeyDown;
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x003D9344 File Offset: 0x003D7544
		private void frm_KiemTra_BHYT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdPrintAll.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInPhieu_DongChiTra.PerformClick();
			}
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x003D93C5 File Offset: 0x003D75C5
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x003D93D0 File Offset: 0x003D75D0
		private void txtEventTongTien_KeyPress(object sender, KeyPressEventArgs e)
		{
			EditBox editBox = (EditBox)sender;
			Utility.OnlyDigit(e);
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x003D93EC File Offset: 0x003D75EC
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x003D9408 File Offset: 0x003D7608
		private void setProperties()
		{
			foreach (object obj in this.grpTongTien.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					EditBox editBox = new EditBox();
					editBox = (EditBox)control;
					if (!editBox.Name.Equals(this.txtTieuDe.Name))
					{
						editBox.Clear();
						editBox.ReadOnly = true;
						editBox.TextChanged += this.txtEventTongTien_TextChanged;
						editBox.KeyPress += this.txtEventTongTien_KeyPress;
						editBox.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
					}
				}
			}
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x003D9610 File Offset: 0x003D7810
		private void frm_KiemTra_BHYT_Load(object sender, EventArgs e)
		{
			this.txtTieuDe.Text = Utility.sDbnull(this.tieude);
			if (this.objLuotkham != null)
			{
				this.LayThongTinPaymentDetail();
				SqlQuery sqlQuery = new Select().From(KcbThanhtoanChitiet.Schema).Where(KcbThanhtoanChitiet.Columns.IdThanhtoan).In(new object[]
				{
					new Select(new string[]
					{
						KcbThanhtoan.Columns.IdThanhtoan
					}).From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbThanhtoan.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan)).And(KcbThanhtoan.Columns.KieuThanhtoan).IsEqualTo(0)
				}).And(KcbThanhtoanChitiet.Columns.TrangthaiHuy).IsEqualTo(0).And(KcbThanhtoanChitiet.Columns.TuTuc).IsEqualTo(0);
				KcbThanhtoanChitietCollection source = sqlQuery.ExecuteAsCollection<KcbThanhtoanChitietCollection>();
				if (source.Count<KcbThanhtoanChitiet>() > 0)
				{
					this.txtSoTienGoc.Text = Utility.sDbnull(source.Sum((KcbThanhtoanChitiet c) => c.SoLuong * c.DonGia));
					this.txtTienBHCT.Text = Utility.sDbnull(source.Sum((KcbThanhtoanChitiet c) => c.SoLuong * c.BhytChitra));
					this.txtTienBNCT.Text = Utility.sDbnull(source.Sum((KcbThanhtoanChitiet c) => c.SoLuong * c.BnhanChitra));
					this.txtTienPhuThu.Text = Utility.sDbnull(source.Sum((KcbThanhtoanChitiet c) => c.SoLuong * c.PhuThu));
					this.txtTienBNPhaiTra.Text = Utility.sDbnull(Utility.DecimaltoDbnull(this.txtTienPhuThu.Text) + Utility.DecimaltoDbnull(this.txtTienBNCT.Text));
					Utility.SetMsg(this.lblMoneyLetter, new MoneyByLetter().sMoneyToLetter(this.txtTienBNPhaiTra.Text), true);
				}
			}
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x003D9884 File Offset: 0x003D7A84
		private void LayThongTinPaymentDetail()
		{
			this.m_dtPaymentDetail = SPs.KcbThanhtoanLaydulieuthanhtoanChitiet(new int?(-1), Utility.sDbnull(this.objLuotkham.MaLuotkham), new int?(Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan)), new byte?(0)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdPaymentDetail, this.m_dtPaymentDetail, false, true, "1=1", "");
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x003D9904 File Offset: 0x003D7B04
		private void cmdInPhieu_DongChiTra_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.objLuotkham != null)
				{
					KcbPhieuDct objPhieuDct = this.CreatePhieuDongChiTra();
					ActionResult actionResult = new KCB_THANHTOAN().UpdatePhieuDCT(objPhieuDct, this.objLuotkham);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.InPhieuDCT(this.objLuotkham);
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin đồng  chi trả", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x003D9988 File Offset: 0x003D7B88
		private void InPhieuDCT(KcbLuotkham objPatientExam)
		{
			this.m_dtReportPhieuThu = SPs.BhytLaydulieuinphieudct(objPatientExam.MaLuotkham, new int?(Utility.Int32Dbnull(objPatientExam.IdBenhnhan))).GetDataSet().Tables[0];
			if (this.m_dtReportPhieuThu.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy bản ghi nào", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				new INPHIEU_THANHTOAN_NGOAITRU().INPHIEU_DONGCHITRA(this.m_dtReportPhieuThu, this.dtNgayIn.Value, "PHIẾU THU ĐỒNG CHI TRẢ");
			}
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x003D9A1C File Offset: 0x003D7C1C
		private KcbPhieuDct CreatePhieuDongChiTra()
		{
			return new KcbPhieuDct
			{
				MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham),
				IdBenhnhan = new long?((long)Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan)),
				LoaiThanhtoan = new byte?(0),
				NguoiTao = globalVariables.UserName,
				NgayTao = globalVariables.SysDate,
				TongTien = new decimal?(Utility.DecimaltoDbnull(this.txtSoTienGoc.Text)),
				BnhanChitra = new decimal?(Utility.DecimaltoDbnull(this.txtTienBNCT.Text)),
				BhytChitra = new decimal?(Utility.DecimaltoDbnull(this.txtTienBHCT.Text))
			};
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x003D9AE8 File Offset: 0x003D7CE8
		private void cmdPrintAll_Click(object sender, EventArgs e)
		{
			KcbPhieuDct objPhieuDct = this.CreatePhieuDongChiTra();
			ActionResult actionResult = new KCB_THANHTOAN().UpdatePhieuDCT(objPhieuDct, this.objLuotkham);
			this.LAOKHO_INPHIEU_BAOHIEM();
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x003D9B18 File Offset: 0x003D7D18
		private void LAOKHO_INPHIEU_BAOHIEM()
		{
			this.m_dtReportPhieuThu = SPs.BhytLaythongtinInphoi(new int?(Utility.Int32Dbnull(-1)), Utility.sDbnull(this.objLuotkham.MaLuotkham, ""), new int?(Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1)), new int?(0)).GetDataSet().Tables[0];
			if (this.m_dtReportPhieuThu.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy bản ghi ", "Thông báo");
			}
			else if (this.m_dtReportPhieuThu.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin của bản ghi nào");
			}
			else
			{
				if (!this.m_dtReportPhieuThu.Columns.Contains("Tyle"))
				{
					this.m_dtReportPhieuThu.Columns.Add("Tyle", typeof(string));
				}
				if (!this.m_dtReportPhieuThu.Columns.Contains("BHYT"))
				{
					this.m_dtReportPhieuThu.Columns.Add("BHYT", typeof(string));
				}
				if (!this.m_dtReportPhieuThu.Columns.Contains("BNTT"))
				{
					this.m_dtReportPhieuThu.Columns.Add("BNTT", typeof(string));
				}
				if (!this.m_dtReportPhieuThu.Columns.Contains("TyLe_BH"))
				{
					this.m_dtReportPhieuThu.Columns.Add("TyLe_BH", typeof(string));
				}
				if (!this.m_dtReportPhieuThu.Columns.Contains("Tyle_BN"))
				{
					this.m_dtReportPhieuThu.Columns.Add("Tyle_BN", typeof(string));
				}
				foreach (object obj in this.m_dtReportPhieuThu.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["Tyle"] = 100m - this.objLuotkham.PtramBhyt + " %";
					dataRow["BHYT"] = this.objLuotkham.PtramBhyt + " %";
					dataRow["BNTT"] = 100m - this.objLuotkham.PtramBhyt + " %";
					dataRow["TyLe_BH"] = this.objLuotkham.PtramBhyt + " %";
					dataRow["Tyle_BN"] = 100m - this.objLuotkham.PtramBhyt + " %";
				}
				this.m_dtReportPhieuThu.AcceptChanges();
				foreach (object obj2 in this.m_dtReportPhieuThu.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "1")
					{
						int num = Utility.Int32Dbnull(dataRow["ID_LOAI_DVU"], -1);
						dataRow["TEN_LOAI_DVU"] = string.Empty;
						dataRow["ID_LOAI_DVU"] = num;
						dataRow["STT"] = 1;
					}
					if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "2")
					{
						int num = Utility.Int32Dbnull(dataRow["ID_LOAI_DVU"], -1);
						DmucDichvucl dmucDichvucl = ReadOnlyRecord<DmucDichvucl>.FetchByID(num);
						if (dmucDichvucl != null)
						{
							dataRow["TEN_LOAI_DVU"] = Utility.sDbnull(dmucDichvucl.TenDichvu);
							dataRow["STT"] = Utility.sDbnull(dmucDichvucl.SttHthi);
						}
					}
					if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "3")
					{
						int keyValue = Utility.Int32Dbnull(dataRow["ID_DVU"], -1);
						DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(keyValue);
						if (dmucThuoc != null)
						{
							if (dmucThuoc.KieuThuocvattu == "THUOC")
							{
								dataRow["ID_LOAI_DVU"] = 1;
								dataRow["STT"] = 1;
								dataRow["TEN_LOAI_DVU"] = "Thuốc ";
							}
							else
							{
								dataRow["ID_LOAI_DVU"] = 2;
								dataRow["STT"] = 2;
								dataRow["TEN_LOAI_DVU"] = "Vật tư y tế ";
							}
						}
					}
					if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "5")
					{
						dataRow["ID_LOAI_DVU"] = 1;
						dataRow["STT"] = 1;
						dataRow["TEN_LOAI_DVU"] = "Chi phí thêm  ";
					}
				}
				this.m_dtReportPhieuThu.AcceptChanges();
				new INPHIEU_THANHTOAN_NGOAITRU().LAOKHOA_INPHIEU_BAOHIEM_NGOAITRU(this.m_dtReportPhieuThu, this.txtTieuDe.Text, this.dtNgayIn.Value);
			}
		}

		// Token: 0x0400334F RID: 13135
		private Logger log;

		// Token: 0x04003350 RID: 13136
		public KcbLuotkham objLuotkham;

		// Token: 0x04003351 RID: 13137
		private DataTable m_dtPaymentDetail = new DataTable();

		// Token: 0x04003352 RID: 13138
		private DataTable m_dtReportPhieuThu = new DataTable();
	}
}
