using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Tab;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Libs.AppUI;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x0200011D RID: 285
	public partial class frm_InGopBenhNhan : Form
	{
		// Token: 0x06001E1C RID: 7708 RVA: 0x003B0F78 File Offset: 0x003AF178
		public frm_InGopBenhNhan(string sThamSo)
		{
			this._sThamso = sThamSo;
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtDenNgay.Value = (this.dtTuNgay.Value = THU_VIEN_CHUNG.GetSysDateTime());
			this.txtLydo._OnShowData += this.txtLydo__OnShowData;
			this.txtLydo._OnSaveAs += this.txtLydo__OnSaveAs;
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x003B1028 File Offset: 0x003AF228
		private void txtLydo__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtLydo.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydo.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtLydo.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtLydo.myCode;
					this.txtLydo.Init();
					this.txtLydo.SetCode(myCode);
					this.txtLydo.Focus();
				}
			}
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x003B10C4 File Offset: 0x003AF2C4
		private void txtLydo__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydo.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLydo.myCode;
				this.txtLydo.Init();
				this.txtLydo.SetCode(myCode);
				this.txtLydo.Focus();
			}
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x003B1127 File Offset: 0x003AF327
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiem();
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x003B1131 File Offset: 0x003AF331
		private void m_oWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			this.cmdSave.Enabled = true;
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x003B1141 File Offset: 0x003AF341
		private void m_oWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
		{
			this.prgBar.Value = e.ProgressPercentage;
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x003B1156 File Offset: 0x003AF356
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x003B1160 File Offset: 0x003AF360
		private void frm_InGopBenhNhan_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdTimKiem.PerformClick();
			}
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x003B11CF File Offset: 0x003AF3CF
		private void frm_InGopBenhNhan_Load(object sender, EventArgs e)
		{
			this.LoadInvoiceInfo();
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x003B11DC File Offset: 0x003AF3DC
		private void TimKiem()
		{
			int value = -1;
			if (this.radTatCa.Checked)
			{
				value = -1;
			}
			if (this.radNgoaiTru.Checked)
			{
				value = 0;
			}
			if (this.radNoiTru.Checked)
			{
				value = 1;
			}
			StoredProcedure storedProcedure = SPs.HoaDonTimKiemHoaDonIngop(new DateTime?(this.dtTuNgay.Value), new DateTime?(this.dtDenNgay.Value), this.txtPatient_Code.Text, this.txtTenBN.Text, new int?(this.radDaHoaDon.Checked ? 1 : 0), new int?(value), this._sThamso);
			this.m_dtTimKiem = storedProcedure.GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtTimKiem, true, true, "sotien>0", "");
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x003B12BC File Offset: 0x003AF4BC
		private void LoadHoaDonDoNgoaiTruTheoCoSo(int status)
		{
			try
			{
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				int num = Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonMau.Columns.IdHoadonMau));
				string empty = string.Empty;
				HoadonMau hoadonMau = ReadOnlyRecord<HoadonMau>.FetchByID(num);
				if (hoadonMau != null)
				{
					StoredProcedure storedProcedure = SPs.SinhSysHoadonMau(new int?(num), hoadonMau.MauHoadon, hoadonMau.KiHieu, hoadonMau.MaQuyen, "BV01", new int?(1));
					DataTable dataTable = storedProcedure.GetDataSet().Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.MauHoadon]);
						text4 = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.SerieHientai]);
						text2 = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.KiHieu]);
						text3 = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.MaQuyen]);
					}
				}
				this.txtMauHD.Text = text;
				this.txtSerie.Text = text4;
				this.txtKiHieu.Text = text2;
				this.txtSerieDau.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value, "");
				this.txtSerieCuoi.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieCuoi].Value, "");
				int num2 = Utility.Int32Dbnull(text4);
				this.txtSerie.Text = Utility.sDbnull((num2 <= 0) ? Utility.Int32Dbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value, 0) : num2);
				this.txtSerie.MaxLength = Utility.DoTrim(this.txtSerieCuoi.Text).Length;
				this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value).Length, '0');
				this.txtMaQuyen.Text = text3;
				this.HOADON_CAPPHAT_ID = Utility.Int32Dbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.IdCapphat].Value, 0);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x003B15A8 File Offset: 0x003AF7A8
		private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdTimKiem.PerformClick();
			}
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x003B15D4 File Offset: 0x003AF7D4
		private HoadonLog objHoadonLog(decimal sotien)
		{
			HoadonLog result;
			try
			{
				result = new HoadonLog
				{
					MauHoadon = this.txtMauHD.Text,
					KiHieu = this.txtKiHieu.Text,
					IdCapphat = Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue("id_hoadon_mau"), -1),
					MaQuyen = this.txtMaQuyen.Text,
					Serie = this.txtSerie.Text,
					TongTien = Utility.DecimaltoDbnull(sotien),
					MaNhanvien = globalVariables.UserName,
					MaLydo = "0",
					NgayIn = globalVariables.SysDate,
					TrangThai = 0
				};
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x003B16B0 File Offset: 0x003AF8B0
		private HoadonLog objHoadonLog()
		{
			HoadonLog result;
			try
			{
				result = new HoadonLog
				{
					MauHoadon = this.txtMauHD.Text,
					KiHieu = this.txtKiHieu.Text,
					IdCapphat = Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue("id_hoadon_mau"), -1),
					MaQuyen = this.txtMaQuyen.Text,
					Serie = this.txtSerie.Text,
					MaNhanvien = globalVariables.UserName,
					MaLydo = "0",
					NgayIn = globalVariables.SysDate,
					TrangThai = 0
				};
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x003B1778 File Offset: 0x003AF978
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.UpdateHoaDon();
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x003B1784 File Offset: 0x003AF984
		private void UpdateHoaDon()
		{
			this.rtxtLogs.Clear();
			string empty = string.Empty;
			int num = 0;
			Utility.ResetProgressBar(this.prgBar, this.grdList.GetCheckedRows().Count<GridEXRow>(), true);
			HoadonLog hoadonLog = this.objHoadonLog();
			foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
			{
				num++;
				this.LoadHoaDonDoNgoaiTruTheoCoSo(1);
				decimal tongTien = Utility.DecimaltoDbnull(gridEXRow.Cells["SOTIEN"].Value);
				hoadonLog.IdThanhtoan = (long)Utility.Int32Dbnull(gridEXRow.Cells["id_thanhtoan"].Value);
				hoadonLog.MaLuotkham = Utility.sDbnull(gridEXRow.Cells["ma_luotkham"].Value);
				hoadonLog.IdBenhnhan = (long)Utility.Int32Dbnull(gridEXRow.Cells["id_benhnhan"].Value);
				hoadonLog.TongTien = Utility.DecimaltoDbnull(gridEXRow.Cells["SOTIEN"].Value);
				hoadonLog.MaNhanvien = globalVariables.UserName;
				hoadonLog.TongTien = tongTien;
				hoadonLog.MaLydo = "INGOP";
				hoadonLog.InGop = new byte?(1);
				int status = Utility.Int32Dbnull(gridEXRow.Cells["Kieu_ThanhToan"].Value);
				SqlQuery sqlQuery = new Select().From<HoadonLog>().Where(HoadonLog.Columns.IdThanhtoan).IsEqualTo(hoadonLog.IdThanhtoan).And(HoadonLog.Columns.TrangThai).IsEqualTo(0);
				if (sqlQuery.GetRecordCount() <= 0)
				{
					int num2 = KCB_HOADONDO.RedInsertHoaDonLog(hoadonLog, "BV01", "", status);
					if (num2 > 0)
					{
						int num3 = Utility.Int32Dbnull(hoadonLog.IdCapphat);
						new Update(HoadonCapphat.Schema).Set(HoadonCapphat.Columns.SerieHientai).EqualTo(hoadonLog.Serie).Where(HoadonCapphat.Columns.IdHoadonMau).IsEqualTo(num3).Execute();
						gridEXRow.BeginEdit();
						gridEXRow.Cells[HoadonLog.Columns.MauHoadon].Value = hoadonLog.MauHoadon;
						gridEXRow.Cells["MA_QUYEN"].Value = hoadonLog.MaQuyen;
						gridEXRow.Cells[HoadonLog.Columns.Serie].Value = hoadonLog.Serie;
						gridEXRow.Cells[HoadonLog.Columns.IdHdonLog].Value = hoadonLog.IdHdonLog;
						gridEXRow.Cells[HoadonLog.Columns.KiHieu].Value = hoadonLog.KiHieu;
						gridEXRow.Cells[HoadonLog.Columns.MaNhanvien].Value = globalVariables.UserName;
						gridEXRow.EndEdit();
						this.grdList.UpdateData();
						this.LogText(string.Format("Ghép thành công bệnh nhân {0} vào số hóa đơn {1}", hoadonLog.MaLuotkham, hoadonLog.Serie), Color.DarkBlue);
						UIAction.SetValue4Prg(this.prgBar, 1);
						Application.DoEvents();
						gridEXRow.IsChecked = false;
						Thread.Sleep(10);
					}
					else
					{
						this.LogText(string.Format("Ghép không thành công bệnh nhân {0} vào số hóa đơn {1}", hoadonLog.MaLuotkham, hoadonLog.Serie), Color.Red);
					}
				}
			}
			this.LogText(string.Format("------------------------------------------------", new object[0]), Color.DarkBlue);
			this.LogText(string.Format("Ghép thành công tổng cộng {0} bệnh nhân vào số hóa đơn {1}", num, hoadonLog.Serie), Color.DarkBlue);
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x003B1B40 File Offset: 0x003AFD40
		public void LogText(string sLogText, Color sActionColor)
		{
			if (base.InvokeRequired)
			{
				base.Invoke(new frm_InGopBenhNhan.AddLog(this.LogText), new object[]
				{
					sLogText,
					sActionColor
				});
			}
			else
			{
				this.AddAction(sLogText, sActionColor);
				this.rtxtLogs.AppendText("\r\n");
			}
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x003B1BA4 File Offset: 0x003AFDA4
		private void AddAction(string sLogText, Color color)
		{
			if (sLogText.Length > 0)
			{
				Color selectionColor = this.rtxtLogs.SelectionColor;
				this.rtxtLogs.SelectionLength = 0;
				this.rtxtLogs.SelectionStart = this.rtxtLogs.Text.Length;
				this.rtxtLogs.SelectionColor = color;
				this.rtxtLogs.SelectionFont = new Font(this.rtxtLogs.SelectionFont, FontStyle.Bold);
				this.rtxtLogs.AppendText(sLogText);
				this.rtxtLogs.SelectionColor = selectionColor;
			}
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x003B1C40 File Offset: 0x003AFE40
		private void LoadInvoiceInfo()
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) != "1"))
				{
					Utility.ResetMessageError(this.errorProvider1);
					if (globalVariables.UserName != null)
					{
						this.dtCapPhat = this._THANHTOAN.LayHoaDonCapPhat(globalVariables.IsAdmin ? "ADMIN" : globalVariables.UserName);
						this.hasLoadedRedInvoice = true;
						if (this.dtCapPhat.Rows.Count <= 0)
						{
							this.pHoaDonDo.Enabled = false;
							Utility.SetMsgError(this.errorProvider1, this.pHoaDonDo, "Đã xử dụng hết hóa đơn được cấp ");
						}
						this.grdHoaDonCapPhat.DataSource = this.dtCapPhat;
						this.grdHoaDonCapPhat.AutoSizeColumns();
						HoadonLog hoadonLog = new Select().From(HoadonLog.Schema).Where(HoadonLog.Columns.MaNhanvien).IsEqualTo(globalVariables.UserName).OrderDesc(new string[]
						{
							HoadonLog.Columns.IdHdonLog
						}).And(HoadonLog.Columns.TrangThai).IsEqualTo(0).ExecuteSingle<HoadonLog>();
						if (hoadonLog != null)
						{
							Utility.GotoNewRowJanus(this.grdHoaDonCapPhat, HoadonCapphat.Columns.IdCapphat, Utility.sDbnull(hoadonLog.IdCapphat));
						}
						else
						{
							this.grdHoaDonCapPhat.MoveFirst();
						}
					}
				}
			}
			catch
			{
				this.hasLoadedRedInvoice = false;
			}
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x003B1DD8 File Offset: 0x003AFFD8
		private void cmdLoadHoaDon_Click(object sender, EventArgs e)
		{
			this.LoadInvoiceInfo();
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x003B1DE4 File Offset: 0x003AFFE4
		private void grdHoaDonCapPhat_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) != "1"))
				{
					if (this.grdHoaDonCapPhat.CurrentRow != null)
					{
						if (this.grdHoaDonCapPhat.CurrentRow.RowType == RowType.Record)
						{
							this.LoadHoaDonDoNgoaiTruTheoCoSo(1);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x04003103 RID: 12547
		private const string _sNewline = "\r\n";

		// Token: 0x04003104 RID: 12548
		private DataTable m_dtTimKiem;

		// Token: 0x04003105 RID: 12549
		private string _sThamso = "ALL";

		// Token: 0x04003106 RID: 12550
		private KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();

		// Token: 0x04003107 RID: 12551
		private DataTable dtCapPhat;

		// Token: 0x04003108 RID: 12552
		private int HOADON_CAPPHAT_ID = -1;

		// Token: 0x04003109 RID: 12553
		private int HoaDon_Mau_ID = -1;

		// Token: 0x0400310A RID: 12554
		private BackgroundWorker m_oWorker;

		// Token: 0x0400310B RID: 12555
		private bool hasLoadedRedInvoice = false;

		// Token: 0x0200011E RID: 286
		// (Invoke) Token: 0x06001E34 RID: 7732
		public delegate void AddLog(string logText, Color sActionColor);
	}
}
