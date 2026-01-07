using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Printing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using Aspose.Words;
using Aspose.Words.Drawing;
using Aspose.Words.Reporting;
using Aspose.Words.Tables;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Tab;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.HinhAnh;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;
using WPF.UCs;

namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x020000B6 RID: 182
	public partial class FrmQuanlycacphongchucnang : Form
	{
		// Token: 0x06000EE7 RID: 3815 RVA: 0x001D23D4 File Offset: 0x001D05D4
		public FrmQuanlycacphongchucnang(string serviceCode)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this._log = LogManager.GetCurrentClassLogger();
			this.LoadLaserPrinters();
			this.dtmFrom.Value = globalVariables.SysDate;
			this.dtmTo.Value = this.dtmFrom.Value;
			this.cboPatientSex.SelectedIndex = 0;
			this._mStrMaDichvu = serviceCode;
			this.cmdExit.Click += this.cmdExit_Click;
			this.LoadDataSysConfigRadio();
			this.cmdConfig.Visible = globalVariables.IsAdmin;
			this.InitEvents();
			this.CauHinh();
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x001D2530 File Offset: 0x001D0730
		private void InitEvents()
		{
			this.mnuBrowseImage.Click += this.mnuBrowseImage_Click;
			this.mnuDeleteImage.Click += this.mnuDeleteImage_Click;
			this.imgBox1._OnBrowseImage += this.imgBox1__OnBrowseImage;
			this.imgBox2._OnBrowseImage += this.imgBox2__OnBrowseImage;
			this.imgBox3._OnBrowseImage += this.imgBox3__OnBrowseImage;
			this.imgBox4._OnBrowseImage += this.imgBox4__OnBrowseImage;
			this.imgBox1._OnDeleteImage += this.imgBox1__OnDeleteImage;
			this.imgBox2._OnDeleteImage += this.imgBox2__OnDeleteImage;
			this.imgBox3._OnDeleteImage += this.imgBox3__OnDeleteImage;
			this.imgBox4._OnDeleteImage += this.imgBox4__OnDeleteImage;
			this.imgBox1._OnViewImage += this.imgBox__OnViewImage;
			this.imgBox2._OnViewImage += this.imgBox__OnViewImage;
			this.imgBox3._OnViewImage += this.imgBox__OnViewImage;
			this.imgBox4._OnViewImage += this.imgBox__OnViewImage;
			this.cmdBrowseMauChuan.Click += this.cmdBrowseMauChuan_Click;
			this.mnuView.Click += this.mnuView_Click;
			this.lnkMore.Click += this.lnkMore_Click;
			this.chkPreview.CheckedChanged += this.chkPreview_CheckedChanged;
			this.chkInsaukhiluu.CheckedChanged += this.chkInsaukhiluu_CheckedChanged;
			this.txtMauKQ._OnEnterMe += this.txtMauKQ__OnEnterMe;
			this.lnkAutoCorrect.Click += this.lnkAutoCorrect_Click;
			this.lnkDelFTPImages.Click += this.lnkDelFTPImages_Click;
			this.lnkGetImagesFromFTP.Click += this.lnkGetImagesFromFTP_Click;
			this.cboLaserPrinters.SelectedIndexChanged += this.cboLaserPrinters_SelectedIndexChanged;
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x001D277E File Offset: 0x001D097E
		private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.cmdPrintRadio.Enabled = (this.cboLaserPrinters.Items.Count > 0 && this.cboLaserPrinters.SelectedIndex >= 0);
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x001D27B5 File Offset: 0x001D09B5
		private void lnkGetImagesFromFTP_Click(object sender, EventArgs e)
		{
			this.GetImagesFromFtp();
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x001D27BF File Offset: 0x001D09BF
		private void lnkDelFTPImages_Click(object sender, EventArgs e)
		{
			this.DelFtpImages();
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x001D27CC File Offset: 0x001D09CC
		private void lnkAutoCorrect_Click(object sender, EventArgs e)
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG("AUTOCORRECT");
			dmuc_DCHUNG.ShowDialog();
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x001D27EC File Offset: 0x001D09EC
		private void txtMauKQ__OnEnterMe()
		{
			this.txtMauchuan.Text = this.txtMauKQ.Text;
			this.DocChuan = this.txtMauchuan.Text;
			this.FillDynamicValues();
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x001D2820 File Offset: 0x001D0A20
		private void imgBox__OnViewImage(ImgBox imgBox)
		{
			if (File.Exists(Utility.sDbnull(imgBox.Tag, "")))
			{
				Utility.OpenProcess(Utility.sDbnull(imgBox.Tag, ""));
			}
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x001D2860 File Offset: 0x001D0A60
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._FTPProperties);
			frm_Properties.ShowDialog();
			this.SaveConfig();
			this.CauHinh();
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x001D288E File Offset: 0x001D0A8E
		private void chkInsaukhiluu_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._FTPProperties.PrintAfterSave = this.chkInsaukhiluu.Checked;
			PropertyLib.SaveProperty(PropertyLib._FTPProperties);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x001D28B2 File Offset: 0x001D0AB2
		private void chkPreview_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._FTPProperties.PrintPreview = this.chkPreview.Checked;
			PropertyLib.SaveProperty(PropertyLib._FTPProperties);
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x001D28D6 File Offset: 0x001D0AD6
		private void mnuView_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x001D28DC File Offset: 0x001D0ADC
		private void lnkMore_Click(object sender, EventArgs e)
		{
			int keyValue = Utility.Int32Dbnull(this.txtIdDichvuChitiet.Text, -1);
			DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(keyValue);
			try
			{
				if (dmucDichvuclsChitiet == null)
				{
					Utility.ShowMsg("Bạn cần chọn chỉ định chi tiết cần cập nhật kết quả");
				}
				else if (this.txtMauKQ.MyCode == "-1")
				{
					Utility.ShowMsg("Bạn cần chọn mẫu kết quả của dịch vụ trước khi tạo thông tin nhập kết quả");
				}
				else
				{
					frm_DynamicSetup frm_DynamicSetup = new frm_DynamicSetup
					{
						objDichvuchitiet = dmucDichvuclsChitiet,
						MafileDoc = this.txtMauKQ.MyCode,
						ImageID = -1L,
						Id_chidinhchitiet = -1L
					};
					if (frm_DynamicSetup.ShowDialog() == DialogResult.OK)
					{
						this.FillDynamicValues();
						this.FocusMe(this.flowDynamics);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x001D29E0 File Offset: 0x001D0BE0
		private void cmdBrowseMauChuan_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Multiselect = false;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				this.txtMauchuan.Text = Path.GetFileName(openFileDialog.FileName);
				this.DocChuan = this.txtMauchuan.Text;
				new Update(DmucDichvuclsChitiet.Schema).Set(DmucDichvuclsChitiet.Columns.MauChuan).EqualTo(this.txtMauchuan.Text).Where(DmucDichvuclsChitiet.Columns.IdChitietdichvu).IsEqualTo(Utility.Int32Dbnull(this.txtIdDichvuChitiet.Text, -1)).Execute();
			}
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x001D2A8A File Offset: 0x001D0C8A
		private void imgBox1__OnDeleteImage(ImgBox imgBox)
		{
			this.chkSaveImg.Checked = true;
			this.pic1.Tag = "";
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x001D2AAB File Offset: 0x001D0CAB
		private void imgBox2__OnDeleteImage(ImgBox imgBox)
		{
			this.chkSaveImg.Checked = true;
			this.pic2.Tag = "";
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x001D2ACC File Offset: 0x001D0CCC
		private void imgBox3__OnDeleteImage(ImgBox imgBox)
		{
			this.chkSaveImg.Checked = true;
			this.pic3.Tag = "";
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x001D2AED File Offset: 0x001D0CED
		private void imgBox4__OnDeleteImage(ImgBox imgBox)
		{
			this.chkSaveImg.Checked = true;
			this.pic4.Tag = "";
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x001D2B0E File Offset: 0x001D0D0E
		private void imgBox1__OnBrowseImage(ImgBox imgBox)
		{
			this.chkSaveImg.Checked = true;
			this.pic1.Tag = this.imgBox1.Tag;
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x001D2B35 File Offset: 0x001D0D35
		private void imgBox2__OnBrowseImage(ImgBox imgBox)
		{
			this.chkSaveImg.Checked = true;
			this.pic2.Tag = this.imgBox2.Tag;
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x001D2B5C File Offset: 0x001D0D5C
		private void imgBox3__OnBrowseImage(ImgBox imgBox)
		{
			this.chkSaveImg.Checked = true;
			this.pic3.Tag = this.imgBox3.Tag;
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x001D2B83 File Offset: 0x001D0D83
		private void imgBox4__OnBrowseImage(ImgBox imgBox)
		{
			this.chkSaveImg.Checked = true;
			this.pic4.Tag = this.imgBox4.Tag;
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x001D2BAC File Offset: 0x001D0DAC
		private void CauHinh()
		{
			try
			{
				this.chkPreview.Checked = PropertyLib._FTPProperties.PrintPreview;
				this.chkInsaukhiluu.Checked = PropertyLib._FTPProperties.PrintAfterSave;
				this.lnkGetImagesFromFTP.Enabled = PropertyLib._FTPProperties.Push2FTP;
				this.lnkDelFTPImages.Enabled = PropertyLib._FTPProperties.Push2FTP;
				this.FtpClient = new FTPclient(PropertyLib._FTPProperties.IPAddress, PropertyLib._FTPProperties.UID, PropertyLib._FTPProperties.PWD);
				this.FtpClientCurrentDirectory = this.FtpClient.CurrentDirectory;
				this._baseDirectory = Utility.DoTrim(PropertyLib._FTPProperties.ImageFolder);
				if (this._baseDirectory.EndsWith("\\"))
				{
					this._baseDirectory = this._baseDirectory.Substring(0, this._baseDirectory.Length - 1);
				}
				if (!Directory.Exists(this._baseDirectory))
				{
					Directory.CreateDirectory(this._baseDirectory);
				}
				this.FillDynamicValues();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x001D2CF8 File Offset: 0x001D0EF8
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.SearchData();
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x001D2D04 File Offset: 0x001D0F04
		private void SearchData()
		{
			try
			{
				this._objKcbChidinhclsChitiet = null;
				int value = -1;
				string text = Utility.DoTrim(this.txtMaluotkham_tk.Text);
				if (text == "")
				{
					text = "NULL";
				}
				string text2 = Utility.DoTrim(this.txtTenbenhnhan_tk.Text);
				if (text2 == "")
				{
					text2 = "NULL";
				}
				byte value2 = 1;
				if (this.radChuaXacNhan.Checked)
				{
					value2 = 1;
				}
				if (this.radDaXacNhan.Checked)
				{
					value2 = 4;
				}
				if (this.radChoXacNhan.Checked)
				{
					value2 = 3;
				}
				this._mDKcbChidinhclsChitiet = SPs.HinhanhTimkiembnhan(new int?(value), text, text2, new byte?(value2), this.chkByDate.Checked ? this.dtmFrom.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtmTo.Value.ToString("dd/MM/yyyy") : "01/01/1900", new int?(Utility.Int32Dbnull(this.cboObjectType.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboPatientSex.SelectedValue, -1)), this._mStrMaDichvu).GetDataSet().Tables[0];
				THU_VIEN_CHUNG.CreateXML(this._mDKcbChidinhclsChitiet, "HINHANH.xml");
				Utility.SetDataSourceForDataGridEx(this.grdList, this._mDKcbChidinhclsChitiet, true, true, "", "ten_benhnhan");
				if (this.grdList.RowCount > 0)
				{
					Utility.SetMsg(this.lblMsg, "Mời bạn tiếp tục thực hiện công việc", false);
					this.grdList.MoveFirst();
				}
				else
				{
					Utility.SetMsg(this.lblMsg, "Không có dữ liệu theo điều kiện bạn chọn", true);
				}
				this.ModifyButtonCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x001D2F38 File Offset: 0x001D1138
		public static void InphieuHa(DataTable mDtReport, DateTime ngayIn, int coHa)
		{
			if (mDtReport == null || mDtReport.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				string text = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thamkham_InphieuHinhAnh_A4", ref text, ref path);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, mDtReport.Rows.Count > 0);
				int keyValue = Utility.Int32Dbnull(Utility.GetValueOfDataRowFields(mDtReport.Rows[0], "id_dichvu", -1), -1);
				DmucDichvucl dmucDichvucl = ReadOnlyRecord<DmucDichvucl>.FetchByID(keyValue);
				if (dmucDichvucl != null)
				{
					text = dmucDichvucl.MotaThem;
				}
				Utility.UpdateLogotoDatatable(ref mDtReport);
				try
				{
					mDtReport.AcceptChanges();
					report.SetDataSource(mDtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thanhtoan_Hoadondo";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(ngayIn));
					Utility.SetParameterValue(report, "coHA", coHa);
					Utility.SetParameterValue(report, "sTitleReport", text);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					if (globalVariables.IsAdmin)
					{
						Utility.ShowMsg(ex.ToString());
					}
				}
			}
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x001D30D0 File Offset: 0x001D12D0
		private void chkBydate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtmFrom.Enabled = this.chkByDate.Checked;
			this.dtmTo.Enabled = this.chkByDate.Checked;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x001D3101 File Offset: 0x001D1301
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x001D310C File Offset: 0x001D130C
		private void frm_quanlycacphongchucnang_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdPrintRadio.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.BeginExam();
			}
			if (e.KeyCode == Keys.F11 && PropertyLib._AppProperties.ShowActiveControl)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x001D31D4 File Offset: 0x001D13D4
		private void ModifyButtonCommand()
		{
			try
			{
				this.toolChooseBN.Enabled = Utility.isValidGrid(this.grdList);
				this.toolPrintRadio.Enabled = (Utility.isValidGrid(this.grdList) && Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value) >= 3);
				this.toolAccept.Enabled = (Utility.isValidGrid(this.grdList) && Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value) == 3);
				this.toolUnAccept.Enabled = (Utility.isValidGrid(this.grdList) && Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value) == 4);
				this.toolUnAccept.Visible = globalVariables.IsAdmin;
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x001D3310 File Offset: 0x001D1510
		private void frm_quanlycacphongchucnang_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.ModifyCommand();
			this._log = LogManager.GetCurrentClassLogger();
			this._log.Trace("Form Load OK");
			this.TabInfo.SelectedTab = this.tabDanhsach;
			this.txtMaluotkham.Focus();
			this.txtMaluotkham.SelectAll();
			this.dtpPrintDate.Value = globalVariables.SysDate;
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x001D3384 File Offset: 0x001D1584
		private void LoadDataSysConfigRadio()
		{
			SysConfigRadio sysConfigRadio = ReadOnlyRecord<SysConfigRadio>.FetchByID(1);
			if (sysConfigRadio != null)
			{
				PropertyLib._FTPProperties.UNCPath = Utility.sDbnull(sysConfigRadio.PathUNC, "");
				PropertyLib._FTPProperties.PWD = Utility.sDbnull(sysConfigRadio.PassWord, "");
				PropertyLib._FTPProperties.IPAddress = Utility.sDbnull(sysConfigRadio.Domain, "");
				PropertyLib._FTPProperties.UID = Utility.sDbnull(sysConfigRadio.UserName, "");
			}
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x001D340F File Offset: 0x001D160F
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x001D3419 File Offset: 0x001D1619
		private void TabInfo_TabIndexChanged(object sender, EventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x001D3423 File Offset: 0x001D1623
		private void TabInfo_ChangingSelectedTab(object sender, TabCancelEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x001D342D File Offset: 0x001D162D
		private void TabInfo_SelectedTabChanged(object sender, TabEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x001D3438 File Offset: 0x001D1638
		private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (Utility.isValidGrid(this.grdList))
			{
				if (e.Column.Key == "colChooseBN")
				{
					this.BeginExam();
				}
				else
				{
					this.txtMaluotkham.Text = "";
				}
			}
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x001D3494 File Offset: 0x001D1694
		private void BeginExam()
		{
			try
			{
				this.Cursor = Cursors.WaitCursor;
				this.TabInfo.SelectedTab = this.TabInfo.TabPages[0];
				Application.DoEvents();
				DataRowView dataRowView = this.grdList.CurrentRow.DataRow as DataRowView;
				Utility.SetMsg(this.lblMsg, "Đang nạp thông tin bệnh nhân...", false);
				this.txtMaluotkham.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.MaLuotkham], "");
				this.txtTenBN.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.TenBenhnhan], "");
				this.txtIdBenhnhan.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.IdBenhnhan], "");
				this.txtGioitinh.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.GioiTinh], "");
				this.txtTuoi.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.Tuoi], "");
				this.txtDiaChi.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.DiaChi], "");
				this.txtObjectType_Name.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.TenDoituongKcb], "");
				this.txtDiachiBHYT.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.DiachiBhyt], "");
				this.txtSoBHYT.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.MatheBhyt], "");
				this.txtPtram.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.PtramBhyt], "");
				this.dtpNgayhethanBHYT.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.NgayketthucBhyt], "");
				this.ResetImages();
				this.txtIdKham.Text = Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.IdKham], "");
				this.txtidchidinhchitiet.Text = Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.IdChitietchidinh], "");
				this.txtIdDichvuChitiet.Text = Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.IdChitietdichvu], "");
				this.txtTendichvu.Text = Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.TenChitietdichvu], "");
				this.txtPhongchidinh.Text = Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.TenPhongchidinh], "");
				this.txtBSChidinh.Text = Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.TenBacsiChidinh], "");
				this.txtChanDoan.Text = Utility.sDbnull(dataRowView[VKcbLuotkham.Columns.ChanDoan], "");
				this.chkXacnhan.Checked = (Utility.ByteDbnull(dataRowView[VKcbChidinhcl.Columns.TrangThai], 0) == 4);
				this.FtpClient.CurrentDirectory = this.FtpClientCurrentDirectory;
				if (dataRowView != null)
				{
					this.CheckImages(dataRowView.Row);
					Utility.SetMsg(this.lblMsg, "Đang download ảnh từ FTP...", false);
					this.LoadImage(this.imgBox1, Utility.sDbnull(dataRowView["Local1"], ""), Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.ImgPath1], ""));
					this.LoadImage(this.imgBox2, Utility.sDbnull(dataRowView["Local2"], ""), Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.ImgPath2], ""));
					this.LoadImage(this.imgBox3, Utility.sDbnull(dataRowView["Local3"], ""), Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.ImgPath3], ""));
					this.LoadImage(this.imgBox4, Utility.sDbnull(dataRowView["Local4"], ""), Utility.sDbnull(dataRowView[VKcbChidinhcl.Columns.ImgPath4], ""));
				}
				this.pic1.Tag = this.imgBox1.Tag;
				this.pic2.Tag = this.imgBox2.Tag;
				this.pic3.Tag = this.imgBox3.Tag;
				this.pic4.Tag = this.imgBox4.Tag;
				this._objKcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(Utility.Int32Dbnull(this.txtidchidinhchitiet.Text, -1));
				DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(Utility.Int32Dbnull(this.txtIdDichvuChitiet.Text, -1));
				this.txtketluan.Text = this._objKcbChidinhclsChitiet.KetQua;
				DataTable dataTable = clsHinhanh.HinhanhLaydanhsachMauKQtheoDichvuCLS(new int?(dmucDichvuclsChitiet.IdChitietdichvu));
				this.txtMauKQ.Init(dataTable, new List<string>
				{
					QheDichvuMauketqua.Columns.MaMauKQ,
					QheDichvuMauketqua.Columns.MaMauKQ,
					DmucChung.Columns.Ten
				});
				this.txtMauKQ__OnEnterMe();
				new KCB_HinhAnh().UpdateXacNhanDaThucHien(this._vIdChitietchidinh, 2);
				this.ModifyButtonAssignDetail_Status();
				this.FocusMe(this.flowDynamics);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.LoadFileKetQua((long)Utility.Int32Dbnull(this.txtidchidinhchitiet.Text, -1));
				Utility.SetMsg(this.lblMsg, "Mời bạn tiếp tục làm việc...", false);
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x001D3A54 File Offset: 0x001D1C54
		private void LoadFileKetQua(long idChiTietChiDinh)
		{
			try
			{
				KcbKetquaHa kcbKetquaHa = new Select().From(KcbKetquaHa.Schema).Where(KcbKetquaHa.Columns.IdChiTietChiDinh).IsEqualTo(idChiTietChiDinh).ExecuteSingle<KcbKetquaHa>();
				if (kcbKetquaHa != null)
				{
					if (Utility.sDbnull(kcbKetquaHa.NameFile, "") == "")
					{
						this.txtMauKQ._Text = kcbKetquaHa.NameFile;
						this.txtMauchuan.Text = kcbKetquaHa.NameFile;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Không tồn tại File" + ex.Message);
			}
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x001D3B10 File Offset: 0x001D1D10
		private void FillDynamicValues()
		{
			try
			{
				this.flowDynamics.Controls.Clear();
				DataTable dynamicFieldsValues = clsHinhanh.GetDynamicFieldsValues(new int?(Utility.Int32Dbnull(this.txtIdDichvuChitiet.Text)), this.txtMauKQ.MyCode, "", "", new long?(-1L), new long?((long)Utility.Int32Dbnull(this.txtidchidinhchitiet.Text)));
				foreach (DataRow dataRow in dynamicFieldsValues.Select("1=1", "Stt_hthi"))
				{
					dataRow[DynamicValue.Columns.IdChidinhchitiet] = Utility.Int32Dbnull(this.txtidchidinhchitiet.Text);
					ucDynamicParam ucDynamicParam = new ucDynamicParam(dataRow, true);
					ucDynamicParam.TabStop = true;
					ucDynamicParam._OnEnterKey += new ucDynamicParam.OnEnterKey(this._ucTextSysparam__OnEnterKey);
					ucDynamicParam.TabIndex = 10 + Utility.Int32Dbnull(dataRow[DynamicField.Columns.Stt], this.flowDynamics.Controls.Count);
					ucDynamicParam.Init();
					if (Utility.Byte2Bool(dataRow[DynamicField.Columns.Rtxt]))
					{
						ucDynamicParam.Size = PropertyLib._DynamicInputProperties.RtfDynamicSize;
						ucDynamicParam.txtValue.Size = PropertyLib._DynamicInputProperties.RtfTextSize;
						ucDynamicParam.lblName.Size = PropertyLib._DynamicInputProperties.RtfLabelSize;
					}
					else
					{
						ucDynamicParam.Size = PropertyLib._DynamicInputProperties.DynamicSize;
						ucDynamicParam.txtValue.Size = PropertyLib._DynamicInputProperties.TextSize;
						ucDynamicParam.lblName.Size = PropertyLib._DynamicInputProperties.LabelSize;
					}
					this.flowDynamics.Controls.Add(ucDynamicParam);
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x001D3D64 File Offset: 0x001D1F64
		private void _ucTextSysparam__OnEnterKey(ucDynamicParam obj)
		{
			try
			{
				if (!obj._AcceptTab)
				{
					int num = -1;
					IEnumerable<int> enumerable = from p in this.flowDynamics.Controls.Cast<ucDynamicParam>().AsEnumerable<ucDynamicParam>()
					where p.TabIndex > obj.TabIndex
					select p.TabIndex;
					IEnumerable<int> source = (enumerable as int[]) ?? enumerable.ToArray<int>();
					if (source.Any<int>())
					{
						num = source.Min();
					}
					if (num > 0)
					{
						foreach (object obj2 in this.flowDynamics.Controls)
						{
							ucDynamicParam ucDynamicParam = (ucDynamicParam)obj2;
							if (ucDynamicParam.TabIndex == num)
							{
								ucDynamicParam.FocusMe();
								break;
							}
						}
					}
					else
					{
						this.cmdSave.Focus();
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x001D3F04 File Offset: 0x001D2104
		private void CheckImages(DataRow dr)
		{
			try
			{
				if (Utility.Byte2Bool(dr[KcbChidinhclsChitiet.Columns.FTPImage]))
				{
					THU_VIEN_CHUNG.Laygiatrithamsohethong("PACS_SHAREDFOLDER", "", true);
					THU_VIEN_CHUNG.Laygiatrithamsohethong("PACS_IMAGEREPLACEPATH", "", true);
					this.FtpClient.CurrentDirectory = string.Format("{0}{1}", this.FtpClientCurrentDirectory, this.txtidchidinhchitiet.Text);
					string a = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath1], "");
					string value = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.txtidchidinhchitiet.Text, Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath1], ""));
					if (a != "")
					{
						dr["Local1"] = value;
					}
					a = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath2], "");
					value = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.txtidchidinhchitiet.Text, Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath2], ""));
					if (a != "")
					{
						dr["Local2"] = value;
					}
					a = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath3], "");
					value = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.txtidchidinhchitiet.Text, Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath3], ""));
					if (a != "")
					{
						dr["Local3"] = value;
					}
					a = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath4], "");
					value = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.txtidchidinhchitiet.Text, Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath4], ""));
					if (a != "")
					{
						dr["Local4"] = value;
					}
				}
				else
				{
					dr["Local1"] = dr[KcbChidinhclsChitiet.Columns.ImgPath1];
					dr["Local2"] = dr[KcbChidinhclsChitiet.Columns.ImgPath2];
					dr["Local3"] = dr[KcbChidinhclsChitiet.Columns.ImgPath3];
					dr["Local4"] = dr[KcbChidinhclsChitiet.Columns.ImgPath4];
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x001D41A4 File Offset: 0x001D23A4
		private void ModifyButtonAssignDetail_Status()
		{
			try
			{
				if (globalVariables.UserName != "ADMIN")
				{
					this.cmdSaveAndAccept.Enabled = (Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value, 0) <= 1);
					this.cmdSave.Enabled = (Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value, 0) <= 1);
					this.chkXacnhan.Checked = (Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value, 0) >= 2);
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x001D42B8 File Offset: 0x001D24B8
		private void ResetImages()
		{
			this.imgBox1._img.Source = null;
			this.imgBox1.Tag = "";
			this.imgBox2._img.Source = null;
			this.imgBox2.Tag = "";
			this.imgBox3._img.Source = null;
			this.imgBox3.Tag = "";
			this.imgBox4._img.Source = null;
			this.imgBox4.Tag = "";
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x001D4354 File Offset: 0x001D2554
		private void toolAccept_Click(object sender, EventArgs e)
		{
			try
			{
				this._vIdChitietchidinh = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				ActionResult actionResult = new KCB_HinhAnh().UpdateXacNhanDaThucHien(this._vIdChitietchidinh, 4);
				ActionResult actionResult2 = actionResult;
				if (actionResult2 != ActionResult.Error)
				{
					if (actionResult2 == ActionResult.Success)
					{
						this.grdList.CurrentRow.BeginEdit();
						this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value = 4;
						this.grdList.CurrentRow.Cells["ten_trangthai"].Value = this.GetAsssignDetailStatus(4);
						this.grdList.CurrentRow.EndEdit();
						this.grdList.UpdateData();
						this.grdList.Refresh();
						this._mDKcbChidinhclsChitiet.AcceptChanges();
					}
				}
				else
				{
					Utility.ShowMsg("Có lỗi trong quá trình xác nhận", "Thông báo", MessageBoxIcon.Hand);
				}
				this.ModifyButtonAssignDetail_Status();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x001D4494 File Offset: 0x001D2694
		private void toolPrintRadio_Click(object sender, EventArgs e)
		{
			long num = Utility.Int64Dbnull(this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
			DataSet dataSet = new Select().From(KcbKetquaHa.Schema).Where(KcbKetquaHa.Columns.IdChiTietChiDinh).IsEqualTo(num).ExecuteDataSet();
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				Utility.ShowMsg("Không có file kết quả để in");
			}
			else
			{
				byte[] array = (byte[])dataSet.Tables[0].Rows[0]["FileData"];
				string text = dataSet.Tables[0].Rows[0]["NameFile"].ToString();
				using (FileStream fileStream = new FileStream(text, FileMode.Create))
				{
					fileStream.Write(array, 0, array.Length);
					fileStream.Close();
				}
				new Process
				{
					StartInfo = 
					{
						FileName = text
					}
				}.Start();
			}
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x001D45DC File Offset: 0x001D27DC
		private void toolUnAccept_Click(object sender, EventArgs e)
		{
			if (globalVariables.UserName == "ADMIN" || Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.NguoiThuchien].Value, "") == globalVariables.UserName)
			{
				ActionResult actionResult = new KCB_HinhAnh().UpdateXacNhanDaThucHien(this._vIdChitietchidinh, 3);
				ActionResult actionResult2 = actionResult;
				if (actionResult2 != ActionResult.Error)
				{
					if (actionResult2 == ActionResult.Success)
					{
						this.grdList.CurrentRow.BeginEdit();
						this.grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value = 3;
						this.grdList.CurrentRow.Cells["ten_trangthai"].Value = this.GetAsssignDetailStatus(3);
						this.grdList.CurrentRow.EndEdit();
						this.grdList.UpdateData();
						this.grdList.Refresh();
						this._mDKcbChidinhclsChitiet.AcceptChanges();
					}
				}
				else
				{
					Utility.ShowMsg("Có lỗi trong quá trình xác nhận", "Thông báo", MessageBoxIcon.Hand);
				}
			}
			else
			{
				Utility.ShowMsg("Kết quả này được xác nhận bởi bác sĩ khác nên bạn không được phép hủy hoặc thay đổi. Muốn thay đổi bạn cần đăng nhập là Admin hoặc liên hệ bác sĩ xác nhận kết quả này");
			}
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x001D471A File Offset: 0x001D291A
		private void toolChooseBN_Click(object sender, EventArgs e)
		{
			this.BeginExam();
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x001D4724 File Offset: 0x001D2924
		private string UploadFile(string sourcePath, string sFileName)
		{
			string result;
			try
			{
				if (Utility.DoTrim(sourcePath) == "" || !File.Exists(sourcePath))
				{
					result = "";
				}
				else
				{
					string text = this.txtidchidinhchitiet.Text;
					string text2 = this.FtpClientCurrentDirectory + text;
					if (!this.FtpClient.FtpDirectoryExists(text2))
					{
						this.FtpClient.FtpCreateDirectory(text2);
					}
					string text3 = Guid.NewGuid() + Path.GetExtension(sFileName);
					string targetFilename = string.Format("{0}/{1}", text2, text3);
					this.FtpClient.CurrentDirectory = this.FtpClientCurrentDirectory;
					this.FtpClient.Upload(sourcePath, targetFilename);
					result = text3;
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x001D4800 File Offset: 0x001D2A00
		private void Try2DelImageOnFtpFolder()
		{
			if (Directory.Exists(this._baseDirectory))
			{
				foreach (string path in Directory.GetFiles(this._baseDirectory))
				{
					try
					{
						File.Delete(path);
					}
					catch (Exception ex)
					{
						Utility.CatchException(ex);
					}
				}
			}
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x001D4874 File Offset: 0x001D2A74
		private KcbChidinhclsChitiet CreateAssignDetail()
		{
			KcbChidinhclsChitiet result;
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this._objKcbChidinhclsChitiet == null)
				{
					Utility.ShowMsg("Chỉ định cận lâm sàng này đã được người khác xóa hoặc sửa đổi. Đề nghị bạn nhấn lại nút tìm kiếm để kiểm tra lại");
					result = null;
				}
				else
				{
					this._objKcbChidinhclsChitiet.FTPImage = new byte?(Utility.Bool2byte(PropertyLib._FTPProperties.Push2FTP));
					if (this.chkSaveImg.Checked)
					{
						if (PropertyLib._FTPProperties.Push2FTP)
						{
							Utility.SetMsg(this.lblMsg, "Đang xóa ảnh khỏi FTP...", false);
							this.Try2DelImageOnFtp(this._objKcbChidinhclsChitiet.ImgPath1);
							this.Try2DelImageOnFtp(this._objKcbChidinhclsChitiet.ImgPath2);
							this.Try2DelImageOnFtp(this._objKcbChidinhclsChitiet.ImgPath3);
							this.Try2DelImageOnFtp(this._objKcbChidinhclsChitiet.ImgPath4);
							string imgPath = this._objKcbChidinhclsChitiet.ImgPath1;
							string imgPath2 = this._objKcbChidinhclsChitiet.ImgPath2;
							string imgPath3 = this._objKcbChidinhclsChitiet.ImgPath3;
							string imgPath4 = this._objKcbChidinhclsChitiet.ImgPath4;
							Utility.SetMsg(this.lblMsg, "Đang cập nhật lại ảnh trên FTP...", false);
							this._objKcbChidinhclsChitiet.ImgPath1 = this.UploadFile(Utility.sDbnull(this.imgBox1.Tag, ""), Utility.sDbnull(this.imgBox1.Tag, ""));
							this._objKcbChidinhclsChitiet.ImgPath2 = this.UploadFile(Utility.sDbnull(this.imgBox2.Tag, ""), Utility.sDbnull(this.imgBox2.Tag, ""));
							this._objKcbChidinhclsChitiet.ImgPath3 = this.UploadFile(Utility.sDbnull(this.imgBox3.Tag, ""), Utility.sDbnull(this.imgBox3.Tag, ""));
							this._objKcbChidinhclsChitiet.ImgPath4 = this.UploadFile(Utility.sDbnull(this.imgBox4.Tag, ""), Utility.sDbnull(this.imgBox4.Tag, ""));
							Utility.SetMsg(this.lblMsg, "Đang cập nhật ảnh trên Local...", false);
							this.Try2CopyImages2Local(Utility.sDbnull(this.imgBox1.Tag, ""), this._objKcbChidinhclsChitiet.ImgPath1, ref this._localpath1);
							this.Try2CopyImages2Local(Utility.sDbnull(this.imgBox2.Tag, ""), this._objKcbChidinhclsChitiet.ImgPath2, ref this._localpath2);
							this.Try2CopyImages2Local(Utility.sDbnull(this.imgBox3.Tag, ""), this._objKcbChidinhclsChitiet.ImgPath3, ref this._localpath3);
							this.Try2CopyImages2Local(Utility.sDbnull(this.imgBox4.Tag, ""), this._objKcbChidinhclsChitiet.ImgPath4, ref this._localpath4);
							this.imgBox1.Tag = this._localpath1;
							this.imgBox2.Tag = this._localpath2;
							this.imgBox3.Tag = this._localpath3;
							this.imgBox4.Tag = this._localpath4;
							Utility.SetMsg(this.lblMsg, "Đang xóa ảnh khỏi Local...", false);
							this.Try2DelImageOnLocal(imgPath);
							this.Try2DelImageOnLocal(imgPath2);
							this.Try2DelImageOnLocal(imgPath3);
							this.Try2DelImageOnLocal(imgPath4);
						}
						else
						{
							this._localpath1 = Utility.sDbnull(this.imgBox1.Tag, "");
							this._localpath2 = Utility.sDbnull(this.imgBox2.Tag, "");
							this._localpath3 = Utility.sDbnull(this.imgBox3.Tag, "");
							this._localpath4 = Utility.sDbnull(this.imgBox4.Tag, "");
							this._objKcbChidinhclsChitiet.ImgPath1 = Utility.sDbnull(this.imgBox1.Tag, "");
							this._objKcbChidinhclsChitiet.ImgPath2 = Utility.sDbnull(this.imgBox2.Tag, "");
							this._objKcbChidinhclsChitiet.ImgPath3 = Utility.sDbnull(this.imgBox3.Tag, "");
							this._objKcbChidinhclsChitiet.ImgPath4 = Utility.sDbnull(this.imgBox4.Tag, "");
						}
					}
					this.pic1.Tag = this.imgBox1.Tag;
					this.pic2.Tag = this.imgBox2.Tag;
					this.pic3.Tag = this.imgBox3.Tag;
					this.pic4.Tag = this.imgBox4.Tag;
					this._objKcbChidinhclsChitiet.IdKhoaThuchien = new short?(globalVariables.IdKhoaNhanvien);
					this._objKcbChidinhclsChitiet.IdPhongThuchien = new short?(globalVariables.gv_intPhongNhanvien);
					this._objKcbChidinhclsChitiet.KetQua = this.txtketluan.Text.Trim();
					this._objKcbChidinhclsChitiet.TrangThai = new byte?(this.chkXacnhan.Checked ? 4 : 3);
					this._objKcbChidinhclsChitiet.NguoiThuchien = globalVariables.UserName;
					this._objKcbChidinhclsChitiet.NgayThuchien = new DateTime?(globalVariables.SysDate);
					result = this._objKcbChidinhclsChitiet;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi lưu kết quả hình ảnh", ex);
				result = null;
			}
			return result;
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x001D4DFC File Offset: 0x001D2FFC
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (this._objKcbChidinhclsChitiet == null)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn dịch vụ cần nhập kết quả trước khi Lưu", true);
				this.TabInfo.SelectedTab = this.tabDanhsach;
				result = false;
			}
			else if (Utility.DoTrim(Utility.sDbnull(this._objKcbChidinhclsChitiet.NguoiThuchien, "")) != "" && this._objKcbChidinhclsChitiet.NguoiThuchien != globalVariables.UserName)
			{
				this.UpdateSaveMode(false);
				Utility.SetMsg(this.lblMsg, string.Format("Dịch vụ này đã được sửa bởi Người dùng {0} nên bạn chỉ có thể xem và không được phép chỉnh sửa", this._objKcbChidinhclsChitiet.NguoiThuchien), true);
				result = false;
			}
			else if (!this.HasValue(this.flowDynamics))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập ít nhất một kết quả trước khi Lưu", true);
				this.FocusMe(this.flowDynamics);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x001D4F08 File Offset: 0x001D3108
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				if (this.SaveResult() && this.chkInsaukhiluu.Checked)
				{
					this.cmdPrintRadio_Click(this.cmdPrintRadio, e);
				}
			}
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x001D4F50 File Offset: 0x001D3150
		private bool SaveResult()
		{
			bool result;
			try
			{
				this._localpath1 = "";
				this._localpath2 = "";
				this._localpath3 = "";
				this._localpath4 = "";
				KcbChidinhclsChitiet kcbChidinhclsChitiet = this.CreateAssignDetail();
				if (kcbChidinhclsChitiet == null)
				{
					result = false;
				}
				else
				{
					this.SaveNow(this.flowDynamics);
					this._actionResult = new KCB_HinhAnh().PerformActionUpdate(kcbChidinhclsChitiet);
					if (this._actionResult == ActionResult.Success)
					{
						this.UpdateDataTable(kcbChidinhclsChitiet);
						result = true;
					}
					else
					{
						result = false;
					}
				}
			}
			catch
			{
				result = false;
			}
			finally
			{
				Utility.SetMsg(this.lblMsg, "Mời bạn tiếp tục làm việc...", false);
				this.chkSaveImg.Checked = false;
			}
			return result;
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x001D5028 File Offset: 0x001D3228
		private void FocusMe(FlowLayoutPanel pnlParent)
		{
			try
			{
				if (pnlParent.Controls.Count > 0)
				{
					((ucDynamicParam)pnlParent.Controls[0]).FocusMe();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x001D5088 File Offset: 0x001D3288
		private void UpdateSaveMode(bool allowSave)
		{
			foreach (object obj in this.flowDynamics.Controls)
			{
				ucDynamicParam ucDynamicParam = (ucDynamicParam)obj;
				ucDynamicParam.AllowSave = allowSave;
			}
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x001D511C File Offset: 0x001D331C
		private bool HasValue(FlowLayoutPanel pnlParent)
		{
			bool result;
			if (pnlParent.Controls.Count <= 0)
			{
				result = true;
			}
			else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_BATNHAPKETQUA", "0", true) == "1")
			{
				result = pnlParent.Controls.Cast<ucDynamicParam>().Any((ucDynamicParam ctrl) => Utility.DoTrim(ctrl._Giatri) != "");
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x001D519C File Offset: 0x001D339C
		private void SaveNow(FlowLayoutPanel pnlParent)
		{
			foreach (object obj in pnlParent.Controls)
			{
				ucDynamicParam ucDynamicParam = (ucDynamicParam)obj;
				if (!ucDynamicParam.isSaved)
				{
					ucDynamicParam.Save();
				}
			}
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x001D520C File Offset: 0x001D340C
		private void UpdateDataTable(KcbChidinhclsChitiet objAssignDetail)
		{
			try
			{
				if (Utility.isValidGrid(this.grdList))
				{
					DataRow dataRow = this._mDKcbChidinhclsChitiet.Select(VKcbChidinhcl.Columns.IdChitietchidinh + "=" + this.txtidchidinhchitiet.Text)[0];
					dataRow[VKcbChidinhcl.Columns.ImgPath1] = objAssignDetail.ImgPath1;
					dataRow[VKcbChidinhcl.Columns.ImgPath2] = objAssignDetail.ImgPath2;
					dataRow[VKcbChidinhcl.Columns.ImgPath3] = objAssignDetail.ImgPath3;
					dataRow[VKcbChidinhcl.Columns.ImgPath4] = objAssignDetail.ImgPath4;
					if (PropertyLib._FTPProperties.Push2FTP)
					{
						dataRow["Local1"] = this._localpath1;
						dataRow["Local2"] = this._localpath2;
						dataRow["Local3"] = this._localpath3;
						dataRow["Local4"] = this._localpath4;
					}
					else
					{
						dataRow["Local1"] = objAssignDetail.ImgPath1;
						dataRow["Local2"] = objAssignDetail.ImgPath2;
						dataRow["Local3"] = objAssignDetail.ImgPath3;
						dataRow["Local4"] = objAssignDetail.ImgPath4;
					}
					dataRow[KcbChidinhclsChitiet.Columns.KetQua] = this.txtketluan.Text.Trim();
					dataRow[KcbChidinhclsChitiet.Columns.TrangThai] = (this.chkXacnhan.Checked ? 4 : 3);
					dataRow["ten_trangthai"] = this.GetAsssignDetailStatus(this.chkXacnhan.Checked ? 4 : 3);
					this._mDKcbChidinhclsChitiet.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x001D53E4 File Offset: 0x001D35E4
		private void InitData()
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboObjectType, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Đối tượng KCB---", true);
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x001D5434 File Offset: 0x001D3634
		private string GetAsssignDetailStatus(int assginDetailStatus)
		{
			string result = "Chưa thực hiện";
			switch (assginDetailStatus)
			{
			case 0:
				result = "Chưa thực hiện";
				break;
			case 1:
				result = "Đã chuyển CLS";
				break;
			case 2:
				result = "Đang thực hiện";
				break;
			case 3:
				result = "Đã có kết quả";
				break;
			case 4:
				result = "Đã xác nhận";
				break;
			}
			return result;
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x001D5494 File Offset: 0x001D3694
		private void LoadImage(ImgBox pImage, string mylocalImage, string imgPath)
		{
			try
			{
				if (File.Exists(mylocalImage) && !this._mBlnForced2GetImagesFromFtp)
				{
					pImage.fullName = mylocalImage;
					pImage.LoadIMg();
					pImage.Tag = mylocalImage;
				}
				else if (!string.IsNullOrEmpty(imgPath))
				{
					if (!PropertyLib._FTPProperties.IamLocal || this._mBlnForced2GetImagesFromFtp)
					{
						this.FtpClient.CurrentDirectory = string.Format("{0}{1}", this.FtpClientCurrentDirectory, this.txtidchidinhchitiet.Text);
						if (this.FtpClient.FtpFileExists(this.FtpClient.CurrentDirectory + imgPath))
						{
							string text = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.txtidchidinhchitiet.Text, imgPath);
							Utility.CreateFolder(text);
							this.FtpClient.Download(imgPath, text, true);
							pImage.fullName = text;
							pImage.LoadIMg();
							pImage.Tag = text;
							this._log.Trace("load anh thu 1");
						}
						else
						{
							pImage.fullName = this._path + "\\Path\\noimage.jpg";
							pImage.LoadIMg();
							pImage.Tag = "";
						}
					}
					else
					{
						pImage.fullName = imgPath;
						pImage.LoadIMg();
						pImage.Tag = imgPath;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				if (pImage._img.Source == null)
				{
					pImage.fullName = this._path + "\\Path\\noimage.jpg";
					pImage.LoadIMg();
					pImage.Tag = "";
				}
			}
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x001D5680 File Offset: 0x001D3880
		private void mnuDeleteImage_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x001D5684 File Offset: 0x001D3884
		private void Try2DelImageOnFtp(string imgPath)
		{
			try
			{
				if (!string.IsNullOrEmpty(imgPath))
				{
					this.FtpClient.CurrentDirectory = string.Format("{0}{1}", this.FtpClientCurrentDirectory, this.txtidchidinhchitiet.Text);
					if (this.FtpClient.FtpFileExists(this.FtpClient.CurrentDirectory + imgPath))
					{
						this.FtpClient.FtpDelete(imgPath);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x001D5718 File Offset: 0x001D3918
		private void Try2DelImageOnLocal(string imgPath)
		{
			try
			{
				if (!string.IsNullOrEmpty(imgPath))
				{
					string text = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.txtidchidinhchitiet.Text, imgPath);
					Utility.CreateFolder(text);
					if (File.Exists(text))
					{
						File.Delete(text);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x001D5790 File Offset: 0x001D3990
		private void Try2CopyImages2Local(string source, string des, ref string localpath)
		{
			try
			{
				if (!string.IsNullOrEmpty(source) && !string.IsNullOrEmpty(des))
				{
					string text = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.txtidchidinhchitiet.Text, des);
					localpath = text;
					Utility.CreateFolder(text);
					if (File.Exists(source))
					{
						File.Copy(source, text);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x001D5818 File Offset: 0x001D3A18
		private void mnuBrowseImage_Click(object sender, EventArgs e)
		{
			try
			{
				ImgBox imgBox = null;
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Multiselect = false;
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					imgBox.fullName = openFileDialog.FileName;
					imgBox.LoadIMg();
					imgBox.Tag = openFileDialog.FileName;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x001D5884 File Offset: 0x001D3A84
		private Image GetThumbnail(Image imgToResize, Size size)
		{
			int width = imgToResize.Width;
			int height = imgToResize.Height;
			float num = (float)size.Width / (float)width;
			float num2 = (float)size.Height / (float)height;
			float num3 = (num2 < num) ? num2 : num;
			int width2 = (int)((float)width * num3);
			int height2 = (int)((float)height * num3);
			Bitmap bitmap = new Bitmap(width2, height2);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.DrawImage(imgToResize, 0, 0, width2, height2);
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x001D5924 File Offset: 0x001D3B24
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = !string.IsNullOrEmpty(this.txtMaluotkham.Text);
				this.cmdSaveAndAccept.Enabled = !string.IsNullOrEmpty(this.txtMaluotkham.Text);
				this.cmdPrintRadio.Enabled = !string.IsNullOrEmpty(this.txtMaluotkham.Text);
				this.cmdSaveBookMark.Enabled = !string.IsNullOrEmpty(this.txtMaluotkham.Text);
			}
			catch (Exception arg)
			{
				this._log.Error("loi trang thai cua cac nut :" + arg);
			}
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x001D59E0 File Offset: 0x001D3BE0
		private void cmdSaveAndAccept_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.chkXacnhan.Checked = true;
				if (this.SaveResult())
				{
				}
			}
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x001D5A16 File Offset: 0x001D3C16
		private void frm_quanlycacphongchucnang_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x001D5A1C File Offset: 0x001D3C1C
		private void radChuaXacNhan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChuaXacNhan.Checked)
			{
				this.SearchData();
			}
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x001D5A44 File Offset: 0x001D3C44
		private void radChoXacNhan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChoXacNhan.Checked)
			{
				this.SearchData();
			}
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x001D5A6C File Offset: 0x001D3C6C
		private void radDaXacNhan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radDaXacNhan.Checked)
			{
				this.SearchData();
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x001D5A94 File Offset: 0x001D3C94
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdList))
			{
				this.BeginExam();
			}
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x001D5ABC File Offset: 0x001D3CBC
		private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				string text = Utility.AutoFullPatientCode(this.txtMaluotkham.Text);
				this.txtMaluotkham.Text = text;
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x001D5B08 File Offset: 0x001D3D08
		private void cmdPrintRadio_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.cboLaserPrinters.Items.Count <= 0 || this.cboLaserPrinters.SelectedIndex < 0)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn máy in trước khi in", true);
					this.cboLaserPrinters.Focus();
				}
				else
				{
					DataRow[] array = this._mDKcbChidinhclsChitiet.Select("id_chitietchidinh=" + Utility.Int32Dbnull(this.txtidchidinhchitiet.Text, -1));
					this._dtData = this._mDKcbChidinhclsChitiet.Clone();
					if (array.Length > 0)
					{
						this._dtData = array.CopyToDataTable<DataRow>();
					}
					if (!this._dtData.Columns.Contains("img1"))
					{
						this._dtData.Columns.Add("img1", typeof(byte[]));
					}
					if (!this._dtData.Columns.Contains("img2"))
					{
						this._dtData.Columns.Add("img2", typeof(byte[]));
					}
					if (!this._dtData.Columns.Contains("img3"))
					{
						this._dtData.Columns.Add("img3", typeof(byte[]));
					}
					if (!this._dtData.Columns.Contains("img4"))
					{
						this._dtData.Columns.Add("img4", typeof(byte[]));
					}
					this._dtData.Rows[0]["img1"] = Utility.bytGetImage(Utility.sDbnull(this._dtData.Rows[0]["Local1"], ""));
					this._dtData.Rows[0]["img2"] = Utility.bytGetImage(Utility.sDbnull(this._dtData.Rows[0]["Local2"], ""));
					this._dtData.Rows[0]["img3"] = Utility.bytGetImage(Utility.sDbnull(this._dtData.Rows[0]["Local3"], ""));
					this._dtData.Rows[0]["img4"] = Utility.bytGetImage(Utility.sDbnull(this._dtData.Rows[0]["Local4"], ""));
					this.SwapImage(this._dtData.Rows[0]);
					int num = (this._dtData.Rows[0]["img1"] != DBNull.Value) ? 1 : 0;
					if (num == 0)
					{
						num = ((this._dtData.Rows[0]["img2"] != DBNull.Value) ? 1 : 0);
					}
					if (num == 0)
					{
						num = ((this._dtData.Rows[0]["img3"] != DBNull.Value) ? 1 : 0);
					}
					if (num == 0)
					{
						int num2 = (this._dtData.Rows[0]["img4"] != DBNull.Value) ? 1 : 0;
					}
					this.PrintMau(this._dtData.Rows[0]);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x001D5EF0 File Offset: 0x001D40F0
		private void PrintMau(DataRow drData)
		{
			try
			{
				if (Utility.DoTrim(PropertyLib._FTPProperties.TenmayInPhieutraKQ).ToUpper() != Utility.DoTrim(this.cboLaserPrinters.Text).ToUpper())
				{
					PropertyLib._FTPProperties.TenmayInPhieutraKQ = Utility.DoTrim(this.cboLaserPrinters.Text);
					PropertyLib.SaveProperty(PropertyLib._FTPProperties);
				}
				List<string> list = new List<string>
				{
					"TEN_SO_YTE",
					"TEN_BENHVIEN",
					"DIACHI_BENHVIEN",
					"DIENTHOAI_BENHVIEN",
					"MA_LUOTKHAM",
					"ID_BENHNHAN",
					"TEN_BENHNHAN",
					"DIA_CHI",
					"DOITUONG_KCB",
					"NOI_CHIDINH",
					"BACSY_CHIDINH",
					"BACSY_THUCHIEN",
					"CHAN_DOAN",
					"ID_PHIEU",
					"ten_chitietdichvu",
					"NAM_SINH",
					"TUOI",
					"GIOI_TINH",
					"MATHE_BHYT",
					"Ket_qua",
					"KET_LUAN",
					"DE_NGHI",
					"NGAYTHANGNAM",
					"imgPath1",
					"imgPath2",
					"imgPath3",
					"imgPath4"
				};
				List<string> list2 = new List<string>
				{
					globalVariables.ParentBranch_Name,
					globalVariables.Branch_Name,
					globalVariables.Branch_Address,
					globalVariables.Branch_Phone,
					Utility.sDbnull(drData["MA_LUOTKHAM"], ""),
					Utility.sDbnull(drData["ID_BENHNHAN"], ""),
					Utility.sDbnull(drData["TEN_BENHNHAN"], ""),
					Utility.sDbnull(drData["dia_chi"], ""),
					Utility.sDbnull(drData["ten_doituong_kcb"], ""),
					Utility.sDbnull(drData["ten_phongchidinh"], ""),
					Utility.sDbnull(drData["BACSY_CHIDINH"]),
					globalVariables.gv_strTenNhanvien,
					Utility.sDbnull(drData["CHAN_DOAN"], ""),
					Utility.sDbnull(drData["id_chidinh"], ""),
					Utility.sDbnull(drData["ten_chitietdichvu"], ""),
					Utility.sDbnull(drData["nam_sinh"], ""),
					Utility.sDbnull(drData["Tuoi"], ""),
					Utility.sDbnull(drData["gioi_tinh"], ""),
					Utility.sDbnull(drData["mathe_bhyt"], ""),
					"",
					"",
					"",
					Utility.FormatDateTime(globalVariables.SysDate),
					Utility.sDbnull(drData["img1"], ""),
					Utility.sDbnull(drData["img2"], ""),
					Utility.sDbnull(drData["img3"], ""),
					Utility.sDbnull(drData["img4"], "")
				};
				DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(Utility.Int32Dbnull(this.txtIdDichvuChitiet.Text, -1));
				if (dmucDichvuclsChitiet == null)
				{
					Utility.ShowMsg("Không lấy được thông tin dịch vụ CĐHA từ chi tiết chỉ định");
				}
				else
				{
					DataTable dynamicFieldsValues = clsHinhanh.GetDynamicFieldsValues(new int?(dmucDichvuclsChitiet.IdChitietdichvu), this.txtMauKQ.MyCode, dmucDichvuclsChitiet.Bodypart, dmucDichvuclsChitiet.ViewPosition, new long?(-1L), new long?((long)Utility.Int32Dbnull(this.txtidchidinhchitiet.Text, -1)));
					foreach (object obj in dynamicFieldsValues.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string item = Utility.sDbnull(dataRow[DynamicValue.Columns.Ma], "");
						string arg = Utility.sDbnull(dataRow[DynamicValue.Columns.Giatri], "");
						list.Add(item);
						list2.Add(string.Format("{0}", arg));
					}
					string text = Application.StartupPath + "\\MauCDHA\\" + this.DocChuan;
					if (!File.Exists(text))
					{
						Utility.ShowMsg("Chưa có mẫu báo cáo cho dịch vụ đang chọn. Bạn cần tạo mẫu và nhấn nút chọn mẫu để cập nhật cho dịch vụ đang thực hiện");
						this.cmdBrowseMauChuan.Focus();
					}
					else
					{
						string text2 = string.Format("{0}{1}{2}{3}{4}", new object[]
						{
							Path.GetDirectoryName(text),
							Path.DirectorySeparatorChar,
							Path.GetFileNameWithoutExtension(text),
							"_ketqua",
							Path.GetExtension(text)
						});
						string str = string.Format("{0}_{1}_{2}_{3}_{4}_{5}", new object[]
						{
							globalVariables.SysDate.ToString("YYYYMMDD"),
							Utility.Bodau(this.txtTenBN.Text.Trim()).Replace(" ", ""),
							Utility.sDbnull(this.txtMaluotkham.Text),
							Utility.sDbnull(this._objKcbChidinhclsChitiet.IdChitietchidinh),
							Utility.sDbnull(this._objKcbChidinhclsChitiet.IdChitietdichvu),
							Utility.sDbnull(this.txtMauKQ.Text.Trim())
						});
						string text3 = PropertyLib._FTPProperties.UNCFileKetQua + "\\MauCDHA\\" + str;
						if (File.Exists(text))
						{
							this._doc = new Document(text);
							if (this._doc == null)
							{
								Utility.ShowMsg("Không nạp được file word.");
							}
							else
							{
								this._doc.MailMerge.MergeImageField += this.MailMerge_MergeImageField;
								this._doc.MailMerge.MergeField += this.MailMerge_MergeField;
								this._doc.MailMerge.Execute(list.ToArray(), list2.ToArray());
								if (File.Exists(text2))
								{
									File.Delete(text2);
								}
								this._doc.Save(text2, SaveFormat.Doc);
								string path = text2;
								string fileName = Path.GetFileName(path);
								FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
								BinaryReader binaryReader = new BinaryReader(fileStream);
								byte[] fileData = binaryReader.ReadBytes((int)fileStream.Length);
								binaryReader.Close();
								fileStream.Close();
								SqlQuery sqlQuery = new Select().From(KcbKetquaHa.Schema).Where(KcbKetquaHa.Columns.IdChiTietChiDinh).IsEqualTo(this._objKcbChidinhclsChitiet.IdChitietchidinh);
								KcbKetquaHa kcbKetquaHa = new KcbKetquaHa();
								if (sqlQuery.GetRecordCount() > 0)
								{
									kcbKetquaHa.IsNew = false;
									kcbKetquaHa.MarkOld();
								}
								else
								{
									kcbKetquaHa.IsNew = true;
								}
								kcbKetquaHa.NameFile = fileName;
								kcbKetquaHa.FileData = fileData;
								kcbKetquaHa.IdChiTietChiDinh = new long?(this._objKcbChidinhclsChitiet.IdChitietchidinh);
								kcbKetquaHa.MaLanKham = this._objKcbChidinhclsChitiet.MaLuotkham;
								kcbKetquaHa.UploadDate = new DateTime?(globalVariables.SysDate);
								kcbKetquaHa.DisplayName = Utility.sDbnull(this.txtTendichvu.Text);
								kcbKetquaHa.Save();
								string text4 = text2;
								if (this.chkPreview.Checked)
								{
									if (File.Exists(text4))
									{
										Process process = new Process
										{
											StartInfo = 
											{
												FileName = text4
											}
										};
										process.Start();
										process.WaitForInputIdle();
									}
								}
								else
								{
									string fullName = LocalPrintServer.GetDefaultPrintQueue().FullName;
									this.Try2SetDefaultPrinter4Computer(this.cboLaserPrinters.Text);
									Process.Start(new ProcessStartInfo(text4)
									{
										Verb = "Print",
										CreateNoWindow = false,
										WindowStyle = ProcessWindowStyle.Hidden
									});
									this.Try2SetDefaultPrinter4Computer(fullName);
								}
							}
						}
						else
						{
							MessageBox.Show("Không tìm thấy biểu mẫu", "TThông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x001D68CC File Offset: 0x001D4ACC
		private void Try2SetDefaultPrinter4Computer(string printerName)
		{
			FrmQuanlycacphongchucnang.SetDefaultPrinter(printerName);
		}

		// Token: 0x06000F36 RID: 3894
		[DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool SetDefaultPrinter(string name);

		// Token: 0x06000F37 RID: 3895 RVA: 0x001D68D8 File Offset: 0x001D4AD8
		private void LoadLaserPrinters()
		{
			try
			{
				this.cboLaserPrinters.Items.Clear();
				for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
				{
					string item = PrinterSettings.InstalledPrinters[i];
					this.cboLaserPrinters.Items.Add(item);
				}
				if (this.cboLaserPrinters.Items.Count <= 0)
				{
					Utility.ShowMsg("no printers found on your computer", "warning");
				}
				else if (Utility.DoTrim(PropertyLib._FTPProperties.TenmayInPhieutraKQ) == "")
				{
					this.cboLaserPrinters.SelectedIndex = 0;
				}
				else
				{
					this.cboLaserPrinters.Text = Utility.DoTrim(PropertyLib._FTPProperties.TenmayInPhieutraKQ);
				}
				this.cmdPrintRadio.Enabled = (this.cboLaserPrinters.Items.Count > 0 && this.cboLaserPrinters.SelectedIndex >= 0);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x001D6A0C File Offset: 0x001D4C0C
		private void MailMerge_MergeField(object sender, MergeFieldEventArgs e)
		{
			if (e.FieldName.Contains("imgPath"))
			{
				DocumentBuilder builder = new DocumentBuilder(e.Document);
				byte[] imgFile = this.GetImgFile(e.FieldName);
				this.InsertImage(e.FieldName, imgFile, builder);
			}
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x001D6A5C File Offset: 0x001D4C5C
		private void MailMerge_MergeImageField(object sender, MergeImageFieldEventArgs e)
		{
			DocumentBuilder builder = new DocumentBuilder(e.Document);
			byte[] imgFile = this.GetImgFile(e.FieldName);
			this.InsertImage(e.FieldName, imgFile, builder);
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x001D6A94 File Offset: 0x001D4C94
		private byte[] GetImgFile(string fieldName)
		{
			byte[] result;
			try
			{
				if (this._dtData.Rows[0][fieldName.ToLower().Replace("imgpath", "img")] == null || this._dtData.Rows[0][fieldName.ToLower().Replace("imgpath", "img")].Equals(DBNull.Value))
				{
					result = null;
				}
				else
				{
					result = (byte[])this._dtData.Rows[0][fieldName.ToLower().Replace("imgpath", "img")];
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x001D6B78 File Offset: 0x001D4D78
		private void InsertImage(string mergeFieldName, byte[] imagedata, DocumentBuilder builder)
		{
			if (imagedata != null)
			{
				if (builder.MoveToMergeField(mergeFieldName))
				{
					double width = -1.0;
					double height = -1.0;
					Cell cell = (Cell)builder.CurrentParagraph.GetAncestor(typeof(Cell));
					if (cell != null)
					{
						cell.CellFormat.LeftPadding = 0.0;
						cell.CellFormat.RightPadding = 0.0;
						cell.CellFormat.TopPadding = 0.0;
						cell.CellFormat.BottomPadding = 0.0;
						cell.CellFormat.WrapText = false;
						cell.CellFormat.FitText = true;
						width = cell.CellFormat.Width;
						height = cell.ParentRow.RowFormat.Height;
					}
					Shape shape = (Shape)builder.CurrentParagraph.GetAncestor(typeof(Shape));
					if (shape != null && shape.ShapeType == ShapeType.TextBox)
					{
						shape.TextBox.InternalMarginTop = 0.0;
						shape.TextBox.InternalMarginLeft = 0.0;
						shape.TextBox.InternalMarginBottom = 0.0;
						shape.TextBox.InternalMarginRight = 0.0;
					}
					builder.InsertImage(imagedata, width, height);
				}
			}
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x001D6D0C File Offset: 0x001D4F0C
		private void SwapImage(DataRow dr)
		{
			try
			{
				if (dr["img1"] == DBNull.Value || dr["img2"] == DBNull.Value || dr["img3"] == DBNull.Value || dr["img4"] == DBNull.Value)
				{
					if (dr["img1"] == DBNull.Value)
					{
						dr["img1"] = this.FindNextNotNull(new List<string>
						{
							"img2",
							"img3",
							"img4"
						}, dr);
					}
					if (dr["img2"] == DBNull.Value)
					{
						dr["img2"] = this.FindNextNotNull(new List<string>
						{
							"img3",
							"img4"
						}, dr);
					}
					if (dr["img3"] == DBNull.Value)
					{
						dr["img3"] = this.FindNextNotNull(new List<string>
						{
							"img4"
						}, dr);
					}
					if (dr["img4"] != DBNull.Value)
					{
						if (dr["img1"] == DBNull.Value)
						{
							dr["img1"] = dr["img4"];
							dr["img4"] = DBNull.Value;
						}
						if (dr["img2"] == DBNull.Value)
						{
							dr["img2"] = dr["img4"];
							dr["img4"] = DBNull.Value;
						}
						if (dr["img3"] == DBNull.Value)
						{
							dr["img3"] = dr["img4"];
							dr["img4"] = DBNull.Value;
						}
					}
					if (dr["Local1"] == DBNull.Value || dr["Local2"] == DBNull.Value || dr["Local3"] == DBNull.Value || dr["Local4"] == DBNull.Value)
					{
						if (dr["Local1"] == DBNull.Value)
						{
							dr["Local1"] = this.FindNextNotNull(new List<string>
							{
								"Local2",
								"Local3",
								"Local4"
							}, dr);
						}
						if (dr["Local2"] == DBNull.Value)
						{
							dr["Local2"] = this.FindNextNotNull(new List<string>
							{
								"Local3",
								"Local4"
							}, dr);
						}
						if (dr["Local3"] == DBNull.Value)
						{
							dr["Local3"] = this.FindNextNotNull(new List<string>
							{
								"Local4"
							}, dr);
						}
						if (dr["Local4"] != DBNull.Value)
						{
							if (dr["Local1"] == DBNull.Value)
							{
								dr["Local1"] = dr["Local4"];
							}
							if (dr["Local2"] == DBNull.Value)
							{
								dr["Local2"] = dr["Local4"];
								dr["Local4"] = DBNull.Value;
							}
							if (dr["Local3"] == DBNull.Value)
							{
								dr["Local3"] = dr["Local4"];
								dr["Local4"] = DBNull.Value;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x001D71A4 File Offset: 0x001D53A4
		private byte[] FindNextNotNull(IEnumerable<string> lstFields, DataRow dr)
		{
			byte[] result2;
			try
			{
				foreach (string columnName in lstFields)
				{
					if (dr[columnName] != DBNull.Value)
					{
						byte[] result = dr[columnName] as byte[];
						dr[columnName] = DBNull.Value;
						return result;
					}
				}
				result2 = null;
			}
			catch
			{
				result2 = null;
			}
			return result2;
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x001D7244 File Offset: 0x001D5444
		private void GetImagesFromFtp()
		{
			this._mBlnForced2GetImagesFromFtp = true;
			this.BeginExam();
			this._mBlnForced2GetImagesFromFtp = false;
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x001D725C File Offset: 0x001D545C
		private void DelFtpImages()
		{
			if (Directory.Exists(this._baseDirectory))
			{
				List<string> list = Directory.GetFiles(this._baseDirectory).ToList<string>();
				if (list.Count > 0)
				{
					if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa bớt các ảnh đã download từ FTP về không", "Xác nhận", true))
					{
						this.Cursor = Cursors.WaitCursor;
						this.Try2DelImageOnFtpFolder();
						this.Cursor = Cursors.Default;
					}
				}
			}
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x001D72D8 File Offset: 0x001D54D8
		private void chkPush2FTP_CheckedChanged(object sender, EventArgs e)
		{
			this.lnkGetImagesFromFTP.Enabled = PropertyLib._FTPProperties.Push2FTP;
			this.lnkDelFTPImages.Enabled = PropertyLib._FTPProperties.Push2FTP;
			PropertyLib._FTPProperties.Push2FTP = PropertyLib._FTPProperties.Push2FTP;
			PropertyLib.SaveProperty(PropertyLib._FTPProperties);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x001D7334 File Offset: 0x001D5534
		private void txtMaluotkham_tk_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				string text = Utility.AutoFullPatientCode(this.txtMaluotkham_tk.Text);
				this.txtMaluotkham_tk.Text = text;
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x001D737F File Offset: 0x001D557F
		private void cmdConnect_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x001D7384 File Offset: 0x001D5584
		private string GetFileSize(double byteCount)
		{
			string result = "0 Bytes";
			if (byteCount >= 1073741824.0)
			{
				result = string.Format("{0:##.##}", byteCount / 1073741824.0) + " GB";
			}
			else if (byteCount >= 1048576.0)
			{
				result = string.Format("{0:##.##}", byteCount / 1048576.0) + " MB";
			}
			else if (byteCount >= 1024.0)
			{
				result = string.Format("{0:##.##}", byteCount / 1024.0) + " KB";
			}
			else if (byteCount > 0.0 && byteCount < 1024.0)
			{
				result = byteCount + " Bytes";
			}
			return result;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x001D747C File Offset: 0x001D567C
		private void SaveConfig()
		{
			this._baseDirectory = Utility.DoTrim(PropertyLib._FTPProperties.ImageFolder);
			if (this._baseDirectory.EndsWith("\\"))
			{
				this._baseDirectory = this._baseDirectory.Substring(0, this._baseDirectory.Length - 1);
			}
			this._actionResult = new KCB_HinhAnh().UpdateSysConfigRadio(this.CreateNewSysRadio());
			ActionResult actionResult = this._actionResult;
			if (actionResult != ActionResult.Error)
			{
				if (actionResult == ActionResult.Success)
				{
					Utility.ShowMsg("Bạn thực hiện lưu thông tin thành công", "Thông báo thành công");
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình lưu thông tin", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x001D7524 File Offset: 0x001D5724
		private SysConfigRadio CreateNewSysRadio()
		{
			return new SysConfigRadio
			{
				PassWord = PropertyLib._FTPProperties.PWD,
				UserName = PropertyLib._FTPProperties.UID,
				Domain = PropertyLib._FTPProperties.IPAddress,
				PathUNC = PropertyLib._FTPProperties.UNCPath
			};
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x001D7584 File Offset: 0x001D5784
		private void cmdPrintOld_Click(object sender, EventArgs e)
		{
			KcbKetquaHa kcbKetquaHa = new Select().From(KcbKetquaHa.Schema).ExecuteSingle<KcbKetquaHa>();
			string connectionString = "Data Source=.; Initial Catalog=VMS_2408; User ID=sa;Password=123456;";
			SqlConnection selectConnection = new SqlConnection(connectionString);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from kcb_ketqua_ha", selectConnection);
			DataSet dataSet = new DataSet();
			sqlDataAdapter.Fill(dataSet);
			byte[] array = (byte[])dataSet.Tables[0].Rows[0]["FileData"];
			string text = dataSet.Tables[0].Rows[0]["NameFile"].ToString();
			using (FileStream fileStream = new FileStream(text, FileMode.Create))
			{
				fileStream.Write(array, 0, array.Length);
				fileStream.Close();
			}
			new Process
			{
				StartInfo = 
				{
					FileName = text
				}
			}.Start();
		}

		// Token: 0x04001934 RID: 6452
		private readonly string _mStrMaDichvu = "SA";

		// Token: 0x04001935 RID: 6453
		public string SPatientCode = "";

		// Token: 0x04001936 RID: 6454
		public int VPatientId = -1;

		// Token: 0x04001937 RID: 6455
		private Logger _log;

		// Token: 0x04001938 RID: 6456
		private DataTable _mDKcbChidinhclsChitiet = new DataTable();

		// Token: 0x04001939 RID: 6457
		private KcbChidinhclsChitiet _objKcbChidinhclsChitiet;

		// Token: 0x0400193A RID: 6458
		private int _vIdChitietchidinh = -1;

		// Token: 0x0400193B RID: 6459
		private Document _doc;

		// Token: 0x0400193C RID: 6460
		private Document _doc2;

		// Token: 0x0400193D RID: 6461
		private DataTable _dtData;

		// Token: 0x0400193E RID: 6462
		private bool _mBlnForced2GetImagesFromFtp;

		// Token: 0x0400193F RID: 6463
		public string DocChuan = "SA";

		// Token: 0x04001940 RID: 6464
		public FTPclient FtpClient;

		// Token: 0x04001941 RID: 6465
		public string FtpClientCurrentDirectory;

		// Token: 0x04001942 RID: 6466
		public string Mabaocao = "SA";

		// Token: 0x04001943 RID: 6467
		private readonly string _path = Application.StartupPath;

		// Token: 0x04001944 RID: 6468
		private ActionResult _actionResult = ActionResult.Error;

		// Token: 0x04001945 RID: 6469
		private string _baseDirectory = string.Format("{0}{1}", AppDomain.CurrentDomain.BaseDirectory, "Radio\\");

		// Token: 0x04001946 RID: 6470
		private string _localpath1 = "";

		// Token: 0x04001947 RID: 6471
		private string _localpath2 = "";

		// Token: 0x04001948 RID: 6472
		private string _localpath3 = "";

		// Token: 0x04001949 RID: 6473
		private string _localpath4 = "";
	}
}
