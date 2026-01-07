using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using System.Xml;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using NLog;
using SubSonic;
using VMS.API.Binding;
using VMS.API.Binding.CheckCard;
using VMS.HIS.BHYT.Class;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;

namespace VMS.HIS.BHYT
{
	// Token: 0x02000004 RID: 4
	public partial class FrmDanhsachBenhnhanInphoiBhyt : Form
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00003FE8 File Offset: 0x000021E8
		public FrmDanhsachBenhnhanInphoiBhyt()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtToDate.Value = (this.dtFromDate.Value = globalVariables.SysDate);
			this.txtMaLanKham.LostFocus += this.txtMaLanKham_LostFocus;
			this.txtMaLanKham.KeyDown += this.txtMaLanKham_KeyDown;
			Utility.VisiableGridEx(this.grdList, KcbPhieuDct.Columns.IdPhieuDct, globalVariables.IsAdmin);
			PropertyLib._xmlproperties = PropertyLib.GetXMLProperties();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000040DC File Offset: 0x000022DC
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000040F3 File Offset: 0x000022F3
		private string MalanKam { get; set; }

		// Token: 0x06000010 RID: 16 RVA: 0x000040FC File Offset: 0x000022FC
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.MalanKam = Utility.sDbnull(this.txtMaLanKham.Text.Trim());
				if (!string.IsNullOrEmpty(this.MalanKam) && this.txtMaLanKham.Text.Length < 8)
				{
					this.MalanKam = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaLanKham.Text, 0), "000000");
					this.txtMaLanKham.Text = this.MalanKam;
					this.txtMaLanKham.Select(this.txtMaLanKham.Text.Length, this.txtMaLanKham.Text.Length);
				}
				if (!string.IsNullOrEmpty(this.txtMaLanKham.Text))
				{
					this.cmdTimKiem.PerformClick();
				}
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00004200 File Offset: 0x00002400
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00004234 File Offset: 0x00002434
		private void frm_Danhsach_benhnhan_inphoi_BHYT_Load(object sender, EventArgs e)
		{
			this.ModifyCommand();
			this.txtMaLanKham.Focus();
			this.txtMaLanKham.SelectAll();
			this._macskcb = globalVariables.gv_strNoicapBHYT + globalVariables.gv_strNoiDKKCBBD;
			if (File.Exists(Application.StartupPath + "\\PathXML.txt"))
			{
				string text = File.ReadAllText(Application.StartupPath + "\\PathXML.txt");
				this.txtPath.Text = text.Trim();
			}
			else
			{
				this.txtPath.Text = "C:";
			}
			if (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong_off("XML_CONGVAN", "3", false)) == 1)
			{
				this.rad917.Checked = true;
			}
			else if (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong_off("XML_CONGVAN", "3", false)) == 2)
			{
				this.rad9324.Checked = true;
			}
			else
			{
				this.rad4210.Checked = true;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00004340 File Offset: 0x00002540
		private void txtMaLanKham_LostFocus(object sender, EventArgs eventArgs)
		{
			this.MalanKam = Utility.sDbnull(this.txtMaLanKham.Text.Trim());
			if (!string.IsNullOrEmpty(this.MalanKam) && this.txtMaLanKham.Text.Length < 8)
			{
				this.MalanKam = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaLanKham.Text, 0), "000000");
				this.txtMaLanKham.Text = this.MalanKam;
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000043E0 File Offset: 0x000025E0
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			if (this.chkDuLieuDaTao.Checked)
			{
				this._mDtTimKiem = SPs.SpXmlThongTuBHYT917Search().GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdList, this._mDtTimKiem, true, true, "1=1", "");
				Utility.SetGridEXSortKey(this.grdList, KcbPhieuDct.Columns.IdPhieuDct, Janus.Windows.GridEX.SortOrder.Ascending);
				this._bHasloaded = true;
				this.ModifyCommand();
			}
			else
			{
				this.TimKiemThongTin();
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00004468 File Offset: 0x00002668
		private void TimKiemThongTin()
		{
			try
			{
				int num;
				if (this.chkAllTinhTrang.Checked)
				{
					num = -1;
				}
				else
				{
					num = (this.radNgoaiTru.Checked ? 0 : 1);
				}
				int num2;
				if (this.chkAllTrangThai.Checked)
				{
					num2 = -1;
				}
				else
				{
					num2 = (this.radDaduyet.Checked ? 1 : 0);
				}
				int num3;
				if (this.chkChuaKetThuc.Checked)
				{
					num3 = 1;
				}
				else
				{
					num3 = 0;
				}
				if (!this.chkByDate.Checked)
				{
					this.dtFromDate.Value = Convert.ToDateTime("1900-01-01");
				}
				this._mDtTimKiem = SPs.ThanhtoanDanhsachInphoiBhyt(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), Utility.sDbnull(this.txtMaLanKham.Text, ""), new int?((int)Utility.Int16Dbnull(num2)), new int?(Utility.Int32Dbnull(num)), Utility.sDbnull(num3, 0)).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdList, this._mDtTimKiem, true, true, "1=1", "");
				Utility.SetGridEXSortKey(this.grdList, KcbPhieuDct.Columns.IdPhieuDct, Janus.Windows.GridEX.SortOrder.Ascending);
				this._bHasloaded = true;
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00004658 File Offset: 0x00002858
		private void ModifyCommand()
		{
			if (this._bHasloaded)
			{
				EnumerableRowCollection<DataRow> source = from daxuatxml in this._mDtTimKiem.AsEnumerable()
				where Utility.Int32Dbnull(daxuatxml["trangthai_xml"]) == 1
				select daxuatxml;
				EnumerableRowCollection<DataRow> source2 = from chuaxuatxml in this._mDtTimKiem.AsEnumerable()
				where Utility.Int32Dbnull(chuaxuatxml["trangthai_xml"]) == 0
				select chuaxuatxml;
				Utility.SetMsg(this.lblDaKetThuc, string.Format("Đã xuất xml: {0} ", source.Count<DataRow>()), true);
				Utility.SetMsg(this.lblChuaKetThuc, string.Format("Chưa xuất xml: {0}", source2.Count<DataRow>()), true);
			}
			this.cmdXuatExcel.Enabled = (this.grdList.RowCount > 0);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00004738 File Offset: 0x00002938
		private void cmdXuatExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.RowCount <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu", "Thông báo");
					this.grdList.Focus();
				}
				else
				{
					ExcelUtlity.ExportGridEx(this.grdList);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000047B4 File Offset: 0x000029B4
		private void frm_Danhsach_benhnhan_inphoi_BHYT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				this.cmdTimKiem.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.F2)
			{
				this.txtMaLanKham.Focus();
				this.txtMaLanKham.SelectAll();
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00004824 File Offset: 0x00002A24
		private void txtMaLanKham_TextChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtMaLanKham.Text))
			{
				this.chkByDate.Checked = false;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00004853 File Offset: 0x00002A53
		private void radNgoaiTru_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000485D File Offset: 0x00002A5D
		private void radNoiTru_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00004867 File Offset: 0x00002A67
		private void radChuaduyet_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00004871 File Offset: 0x00002A71
		private void radDaduyet_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000487C File Offset: 0x00002A7C
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			if (PropertyLib._xmlproperties != null)
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._xmlproperties);
				frm_Properties.ShowDialog();
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000048AC File Offset: 0x00002AAC
		private void cmdExportXML_Click(object sender, EventArgs e)
		{
			this.rtxtLogs.Clear();
			if (this.radChitiet.Checked)
			{
				try
				{
					int congvan;
					if (this.rad917.Checked)
					{
						congvan = 1;
					}
					else if (this.rad9324.Checked)
					{
						congvan = 2;
					}
					else
					{
						congvan = 3;
					}
					int num = 0;
					int num2 = 0;
					Utility.ResetProgressBar(this.prgBar, this.grdList.GetCheckedRows().Count<GridEXRow>(), true);
					foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
					{
						string text = Utility.sDbnull(gridEXRow.Cells["ma_luotkham"].Value);
						int num3 = Utility.Int32Dbnull(gridEXRow.Cells["id_benhnhan"].Value);
						string a = Utility.sDbnull(gridEXRow.Cells["IsTao"].Value);
						if (a != "N")
						{
							bool flag = this._kcbBhyt.ProcessCreateXml(text, Utility.sDbnull(this.txtPath.Text.Trim()), congvan);
							if (flag)
							{
								new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml).EqualTo(2).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(text).Execute();
								num++;
								this.LogText(string.Format("{0}. Xuất dữ liệu thành công bệnh nhân: {1}", text, DateTime.Now.ToString("HH:MM:ss")), Color.DarkBlue);
								gridEXRow.BeginEdit();
								gridEXRow.Cells["IsTao"].Value = "S";
								gridEXRow.EndEdit();
							}
							else
							{
								num2++;
								this.LogText(string.Format("{0}. Xuất dữ liệu không thành công bệnh nhân: {1} ", text, DateTime.Now.ToString("HH:MM:ss")), Color.Red);
							}
						}
						else
						{
							num2++;
							this.LogText(string.Format("{0}. Bệnh nhân chưa được tạo dữ liệu", text), Color.Black);
						}
						UIAction.SetValue4Prg(this.prgBar, 1);
						Application.DoEvents();
						gridEXRow.IsChecked = false;
					}
					this.LogText(string.Format("Tạo thành công {0} file XML, {1} không thành công!  ", num, num2), Color.LightSeaGreen);
					Utility.SetMsg(this.lblmsg, string.Format("Tổng số File XML là {0} file", num), false);
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
				finally
				{
					if (this._xmlWriter917 != null)
					{
						this._xmlWriter917.Close();
						this.txtPath.Text = this.folderBrowserDialog1.SelectedPath;
						StreamWriter streamWriter = new StreamWriter(Application.StartupPath + "\\PathXML.txt");
						streamWriter.WriteLine(this.txtPath.Text.Trim());
						streamWriter.Close();
					}
				}
			}
			else
			{
				Utility.ResetProgressBar(this.prgBar, this.grdList.GetCheckedRows().Count<GridEXRow>(), true);
				this._sLocalPath = Utility.sDbnull(PropertyLib._xmlproperties.ChonduongdanFileTonghop);
				this._xmlWriterSettings = new XmlWriterSettings
				{
					Encoding = new UnicodeEncoding(false, false),
					Indent = true,
					IndentChars = "\t",
					OmitXmlDeclaration = true
				};
				if (this.grdList.GetCheckedRows().Any<GridEXRow>())
				{
					this._sFileName = Utility.sDbnull(this._macskcb) + "_" + Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")) + "_CheckOut.xml";
					string sLocalPath = this._sLocalPath;
					if (!Directory.Exists(sLocalPath))
					{
						Directory.CreateDirectory(sLocalPath);
					}
					this._sLocalFilePath = this._sLocalPath + "\\" + this._sFileName;
					using (XmlWriter xmlWriter = XmlWriter.Create(this._sLocalFilePath, this._xmlWriterSettings))
					{
						try
						{
							this._sLocalFilePath = this._sLocalPath + "\\" + this._sFileName;
							xmlWriter.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
							xmlWriter.WriteStartElement("GIAMDINHHS");
							xmlWriter.WriteStartElement("THONGTINDONVI");
							xmlWriter.WriteElementString("MACSKCB", Utility.sDbnull(this._macskcb));
							xmlWriter.WriteEndElement();
							xmlWriter.WriteStartElement("THONGTINHOSO");
							xmlWriter.WriteElementString("NGAYLAP", Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")));
							xmlWriter.WriteElementString("SOLUONGHOSO", Utility.sDbnull(this.grdList.GetCheckedRows().Count<GridEXRow>()));
							xmlWriter.WriteStartElement("DANHSACHHOSO");
							Utility.ResetProgressBar(this.prgBar, this.grdList.GetCheckedRows().Count<GridEXRow>(), true);
							int num = 0;
							foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
							{
								string text = Utility.sDbnull(gridEXRow.Cells["ma_luotkham"].Value);
								int num3 = Utility.Int32Dbnull(gridEXRow.Cells["id_benhnhan"].Value);
								this._dtXml = SPs.SpXmlThongTuBHYT917GetData(Utility.sDbnull(text)).GetDataSet();
								xmlWriter.WriteStartElement("HOSO");
								xmlWriter.WriteStartElement("FILEHOSO");
								xmlWriter.WriteElementString("LOAIHOSO", Utility.sDbnull("XML1"));
								StringBuilder stringBuilder = new StringBuilder();
								using (XmlWriter xmlWriter2 = XmlWriter.Create(stringBuilder, this._xmlWriterSettings))
								{
									xmlWriter2.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
									xmlWriter2.WriteStartElement("TONG_HOP");
									xmlWriter2.WriteElementString("MA_LK", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LK"]));
									xmlWriter2.WriteElementString("STT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["STT"]));
									xmlWriter2.WriteElementString("MA_BN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BN"]));
									xmlWriter2.WriteStartElement("HO_TEN");
									xmlWriter2.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["HO_TEN"]));
									xmlWriter2.WriteEndElement();
									xmlWriter2.WriteElementString("NGAY_SINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_SINH"]));
									xmlWriter2.WriteElementString("GIOI_TINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GIOI_TINH"]));
									xmlWriter2.WriteStartElement("DIA_CHI");
									xmlWriter2.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["DIA_CHI"]));
									xmlWriter2.WriteEndElement();
									xmlWriter2.WriteElementString("MA_THE", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]));
									xmlWriter2.WriteElementString("MA_DKBD", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_DKBD"]));
									xmlWriter2.WriteElementString("GT_THE_TU", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_TU"]));
									xmlWriter2.WriteElementString("GT_THE_DEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_DEN"]));
									xmlWriter2.WriteElementString("MA_BENH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENH"]));
									xmlWriter2.WriteElementString("MA_BENHKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENHKHAC"]));
									xmlWriter2.WriteStartElement("TEN_BENH");
									xmlWriter2.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TEN_BENH"]));
									xmlWriter2.WriteEndElement();
									xmlWriter2.WriteElementString("MA_LYDO_VVIEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LYDO_VVIEN"]));
									xmlWriter2.WriteElementString("MA_NOI_CHUYEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_NOI_CHUYEN"]));
									xmlWriter2.WriteElementString("MA_TAI_NAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_TAI_NAN"]));
									xmlWriter2.WriteElementString("NGAY_VAO", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]));
									xmlWriter2.WriteElementString("NGAY_RA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_RA"]));
									xmlWriter2.WriteElementString("SO_NGAY_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["SO_NGAY_DTRI"]));
									xmlWriter2.WriteElementString("KET_QUA_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["KET_QUA_DTRI"]));
									xmlWriter2.WriteElementString("TINH_TRANG_RV", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TINH_TRANG_RV"]));
									xmlWriter2.WriteElementString("NGAY_TTOAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_TTOAN"]));
									xmlWriter2.WriteElementString("MUC_HUONG", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MUC_HUONG"]));
									xmlWriter2.WriteElementString("T_THUOC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_THUOC"]));
									xmlWriter2.WriteElementString("T_VTYT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_VTYT"]));
									xmlWriter2.WriteElementString("T_TONGCHI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_TONGCHI"]));
									xmlWriter2.WriteElementString("T_BNTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BNTT"]));
									xmlWriter2.WriteElementString("T_BHTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BHTT"]));
									xmlWriter2.WriteElementString("T_NGUONKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGUONKHAC"]));
									xmlWriter2.WriteElementString("T_NGOAIDS", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGOAIDS"]));
									xmlWriter2.WriteElementString("NAM_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NAM_QT"]));
									xmlWriter2.WriteElementString("THANG_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["THANG_QT"]));
									xmlWriter2.WriteElementString("MA_LOAI_KCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LOAI_KCB"]));
									xmlWriter2.WriteElementString("MA_KHOA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHOA"]));
									xmlWriter2.WriteElementString("MA_CSKCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]));
									xmlWriter2.WriteElementString("MA_KHUVUC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHUVUC"], "_"));
									xmlWriter2.WriteElementString("MA_PTTT_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_PTTT_QT"], "_"));
									xmlWriter2.WriteElementString("CAN_NANG", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["CAN_NANG"]));
									xmlWriter2.WriteEndElement();
									xmlWriter2.Flush();
								}
								UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
								string value = Convert.ToBase64String(unicodeEncoding.GetBytes(stringBuilder.ToString()));
								xmlWriter.WriteElementString("NOIDUNGFILE", value);
								xmlWriter.WriteEndElement();
								if (this._dtXml.Tables[1].Rows.Count > 0)
								{
									xmlWriter.WriteStartElement("FILEHOSO");
									xmlWriter.WriteElementString("LOAIHOSO", Utility.sDbnull("XML2"));
									StringBuilder stringBuilder2 = new StringBuilder();
									using (XmlWriter xmlWriter3 = XmlWriter.Create(stringBuilder2, this._xmlWriterSettings))
									{
										if (this._dtXml.Tables[1].Rows.Count > 0)
										{
											xmlWriter3.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
										}
										xmlWriter3.WriteStartElement("DSACH_CHI_TIET_THUOC");
										foreach (object obj in this._dtXml.Tables[1].Rows)
										{
											DataRow dataRow = (DataRow)obj;
											xmlWriter3.WriteStartElement("CHI_TIET_THUOC");
											xmlWriter3.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
											xmlWriter3.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
											xmlWriter3.WriteElementString("MA_THUOC", Utility.sDbnull(dataRow["MA_THUOC"]));
											xmlWriter3.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
											xmlWriter3.WriteStartElement("TEN_THUOC");
											xmlWriter3.WriteCData(Utility.sDbnull(dataRow["TEN_THUOC"]));
											xmlWriter3.WriteEndElement();
											xmlWriter3.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
											xmlWriter3.WriteStartElement("HAM_LUONG");
											xmlWriter3.WriteCData(Utility.sDbnull(dataRow["HAM_LUONG"]));
											xmlWriter3.WriteEndElement();
											xmlWriter3.WriteElementString("DUONG_DUNG", Utility.sDbnull(dataRow["DUONG_DUNG"]));
											xmlWriter3.WriteStartElement("LIEU_DUNG");
											xmlWriter3.WriteCData(Utility.sDbnull(dataRow["LIEU_DUNG"]));
											xmlWriter3.WriteEndElement();
											xmlWriter3.WriteElementString("SO_DANG_KY", Utility.sDbnull(dataRow["SO_DANG_KY"]));
											xmlWriter3.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
											xmlWriter3.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
											xmlWriter3.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
											xmlWriter3.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
											xmlWriter3.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
											xmlWriter3.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
											xmlWriter3.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
											xmlWriter3.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
											xmlWriter3.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow["MA_PTTT"]));
											xmlWriter3.WriteEndElement();
										}
										xmlWriter3.WriteEndElement();
										xmlWriter3.Flush();
									}
									UnicodeEncoding unicodeEncoding2 = new UnicodeEncoding();
									string value2 = Convert.ToBase64String(unicodeEncoding2.GetBytes(stringBuilder2.ToString()));
									xmlWriter.WriteElementString("NOIDUNGFILE", value2);
									xmlWriter.WriteEndElement();
								}
								xmlWriter.WriteStartElement("FILEHOSO");
								xmlWriter.WriteElementString("LOAIHOSO", Utility.sDbnull("XML3"));
								StringBuilder stringBuilder3 = new StringBuilder();
								using (XmlWriter xmlWriter4 = XmlWriter.Create(stringBuilder3, this._xmlWriterSettings))
								{
									xmlWriter4.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
									xmlWriter4.WriteStartElement("DSACH_CHI_TIET_DVKT");
									foreach (object obj2 in this._dtXml.Tables[2].Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										xmlWriter4.WriteStartElement("CHI_TIET_DVKT");
										xmlWriter4.WriteElementString("MA_LK", Utility.sDbnull(dataRow2["MA_LK"]));
										xmlWriter4.WriteElementString("STT", Utility.sDbnull(dataRow2["STT"]));
										xmlWriter4.WriteElementString("MA_DICH_VU", Utility.sDbnull(dataRow2["MA_DICH_VU"]));
										xmlWriter4.WriteElementString("MA_VAT_TU", Utility.sDbnull(dataRow2["MA_VAT_TU"]));
										xmlWriter4.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow2["MA_NHOM"]));
										xmlWriter4.WriteStartElement("TEN_DICH_VU");
										xmlWriter4.WriteCData(Utility.sDbnull(dataRow2["TEN_DICH_VU"]));
										xmlWriter4.WriteEndElement();
										xmlWriter4.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow2["DON_VI_TINH"]));
										xmlWriter4.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow2["SO_LUONG"]));
										xmlWriter4.WriteElementString("DON_GIA", Utility.sDbnull(dataRow2["DON_GIA"]));
										xmlWriter4.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow2["TYLE_TT"]));
										xmlWriter4.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow2["THANH_TIEN"]));
										xmlWriter4.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow2["MA_KHOA"]));
										xmlWriter4.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow2["MA_BAC_SI"]));
										xmlWriter4.WriteElementString("MA_BENH", Utility.sDbnull(dataRow2["MA_BENH"]));
										xmlWriter4.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow2["NGAY_YL"]));
										xmlWriter4.WriteElementString("NGAY_KQ", Utility.sDbnull(dataRow2["NGAY_KQ"]));
										xmlWriter4.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow2["MA_PTTT"]));
										xmlWriter4.WriteEndElement();
									}
									xmlWriter4.WriteEndElement();
									xmlWriter4.Flush();
								}
								UnicodeEncoding unicodeEncoding3 = new UnicodeEncoding();
								string value3 = Convert.ToBase64String(unicodeEncoding3.GetBytes(stringBuilder3.ToString()));
								xmlWriter.WriteElementString("NOIDUNGFILE", value3);
								xmlWriter.WriteEndElement();
								xmlWriter.WriteEndElement();
								new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml).EqualTo(1).Where(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(num3).And(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(text).Execute();
								UIAction.SetValue4Prg(this.prgBar, 1);
								num++;
								this.LogText(string.Format("{0}. Ghi dữ liệu XML thành công bệnh nhân {1} vào File tổng hợp", num, text), Color.DarkBlue);
							}
							xmlWriter.WriteEndElement();
							xmlWriter.WriteEndElement();
							xmlWriter.WriteEndDocument();
							xmlWriter.Flush();
						}
						catch (Exception ex)
						{
							this.log.Trace("Lỗi " + ex.Message);
							this.LogText(string.Format(" Ghi dữ liệu XML không thành công bệnh nhân vào File tổng hợp", new object[0]), Color.Red);
						}
						finally
						{
							if (xmlWriter != null)
							{
								xmlWriter.Close();
							}
						}
					}
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00006150 File Offset: 0x00004350
		private bool ProcessCreateXml(string maluotKham)
		{
			bool result;
			try
			{
				this._dtXml = SPs.SpXmlThongTuBHYT917GetData(Utility.sDbnull(maluotKham)).GetDataSet();
				if (this.rad917.Checked)
				{
					this.ProcessXmlWrite917();
				}
				else
				{
					this.ProcessXmlWrite9324();
				}
				result = true;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
				result = false;
			}
			finally
			{
				if (this._xmlWriter917 != null)
				{
					this._xmlWriter917.Close();
				}
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000061F8 File Offset: 0x000043F8
		private bool ProcessXmlWrite917()
		{
			bool result;
			try
			{
				this._sLocalPath = Utility.sDbnull(PropertyLib._xmlproperties.ChonduongdanFileChiTiet917);
				if (!Directory.Exists(this._sLocalPath))
				{
					Directory.CreateDirectory(this._sLocalPath);
				}
				this._xmlWriterSettings = new XmlWriterSettings
				{
					Encoding = new UnicodeEncoding(false, false),
					Indent = true,
					IndentChars = "\t",
					OmitXmlDeclaration = true
				};
				if (this._dtXml.Tables[0].Rows.Count <= 0)
				{
					result = true;
				}
				else
				{
					this._sFileName = string.Concat(new string[]
					{
						Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]),
						"_",
						Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]),
						"_",
						Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]),
						"_CheckOut.xml"
					});
					string sLocalPath = this._sLocalPath;
					if (!Directory.Exists(sLocalPath))
					{
						Directory.CreateDirectory(sLocalPath);
					}
					this._sLocalFilePath = this._sLocalPath + "\\" + this._sFileName;
					StringBuilder stringBuilder = new StringBuilder();
					using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, this._xmlWriterSettings))
					{
						xmlWriter.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
						xmlWriter.WriteStartElement("TONG_HOP");
						xmlWriter.WriteElementString("MA_LK", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LK"]));
						xmlWriter.WriteElementString("STT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["STT"]));
						xmlWriter.WriteElementString("MA_BN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BN"]));
						xmlWriter.WriteStartElement("HO_TEN");
						xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["HO_TEN"]));
						xmlWriter.WriteEndElement();
						xmlWriter.WriteElementString("NGAY_SINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_SINH"]));
						xmlWriter.WriteElementString("GIOI_TINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GIOI_TINH"]));
						xmlWriter.WriteStartElement("DIA_CHI");
						xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["DIA_CHI"]));
						xmlWriter.WriteEndElement();
						xmlWriter.WriteElementString("MA_THE", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]));
						xmlWriter.WriteElementString("MA_DKBD", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_DKBD"]));
						xmlWriter.WriteElementString("GT_THE_TU", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_TU"]));
						xmlWriter.WriteElementString("GT_THE_DEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_DEN"]));
						xmlWriter.WriteElementString("MA_BENH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENH"]));
						xmlWriter.WriteElementString("MA_BENHKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENHKHAC"]));
						xmlWriter.WriteStartElement("TEN_BENH");
						xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TEN_BENH"]));
						xmlWriter.WriteEndElement();
						xmlWriter.WriteElementString("MA_LYDO_VVIEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LYDO_VVIEN"]));
						xmlWriter.WriteElementString("MA_NOI_CHUYEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_NOI_CHUYEN"]));
						xmlWriter.WriteElementString("MA_TAI_NAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_TAI_NAN"]));
						xmlWriter.WriteElementString("NGAY_VAO", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]));
						xmlWriter.WriteElementString("NGAY_RA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_RA"]));
						xmlWriter.WriteElementString("SO_NGAY_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["SO_NGAY_DTRI"]));
						xmlWriter.WriteElementString("KET_QUA_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["KET_QUA_DTRI"]));
						xmlWriter.WriteElementString("TINH_TRANG_RV", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TINH_TRANG_RV"]));
						xmlWriter.WriteElementString("NGAY_TTOAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_TTOAN"]));
						xmlWriter.WriteElementString("MUC_HUONG", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MUC_HUONG"]));
						xmlWriter.WriteElementString("T_THUOC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_THUOC"]));
						xmlWriter.WriteElementString("T_VTYT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_VTYT"]));
						xmlWriter.WriteElementString("T_TONGCHI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_TONGCHI"]));
						xmlWriter.WriteElementString("T_BNTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BNTT"]));
						xmlWriter.WriteElementString("T_BHTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BHTT"]));
						xmlWriter.WriteElementString("T_NGUONKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGUONKHAC"]));
						xmlWriter.WriteElementString("T_NGOAIDS", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGOAIDS"]));
						xmlWriter.WriteElementString("NAM_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NAM_QT"]));
						xmlWriter.WriteElementString("THANG_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["THANG_QT"]));
						xmlWriter.WriteElementString("MA_LOAI_KCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LOAI_KCB"]));
						xmlWriter.WriteElementString("MA_KHOA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHOA"]));
						xmlWriter.WriteElementString("MA_CSKCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]));
						xmlWriter.WriteElementString("MA_KHUVUC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHUVUC"], "_"));
						xmlWriter.WriteElementString("MA_PTTT_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_PTTT_QT"], "_"));
						xmlWriter.WriteElementString("CAN_NANG", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["CAN_NANG"]));
						xmlWriter.WriteEndElement();
						xmlWriter.Flush();
					}
					UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
					string text = Convert.ToBase64String(unicodeEncoding.GetBytes(stringBuilder.ToString()));
					UnicodeEncoding unicodeEncoding2 = new UnicodeEncoding();
					string text2 = "";
					if (this._dtXml.Tables[1].Rows.Count > 0)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						using (XmlWriter xmlWriter2 = XmlWriter.Create(stringBuilder2, this._xmlWriterSettings))
						{
							xmlWriter2.WriteStartElement("DSACH_CHI_TIET_THUOC");
							foreach (object obj in this._dtXml.Tables[1].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								xmlWriter2.WriteStartElement("CHI_TIET_THUOC");
								xmlWriter2.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
								xmlWriter2.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
								xmlWriter2.WriteElementString("MA_THUOC", Utility.sDbnull(dataRow["MA_THUOC"]));
								xmlWriter2.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
								xmlWriter2.WriteStartElement("TEN_THUOC");
								xmlWriter2.WriteCData(Utility.sDbnull(dataRow["TEN_THUOC"]));
								xmlWriter2.WriteEndElement();
								xmlWriter2.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
								xmlWriter2.WriteStartElement("HAM_LUONG");
								xmlWriter2.WriteCData(Utility.sDbnull(dataRow["HAM_LUONG"]));
								xmlWriter2.WriteEndElement();
								xmlWriter2.WriteElementString("DUONG_DUNG", Utility.sDbnull(dataRow["DUONG_DUNG"]));
								xmlWriter2.WriteStartElement("LIEU_DUNG");
								xmlWriter2.WriteCData(Utility.sDbnull(dataRow["LIEU_DUNG"]));
								xmlWriter2.WriteEndElement();
								xmlWriter2.WriteElementString("SO_DANG_KY", Utility.sDbnull(dataRow["SO_DANG_KY"]));
								xmlWriter2.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
								xmlWriter2.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
								xmlWriter2.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
								xmlWriter2.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
								xmlWriter2.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
								xmlWriter2.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
								xmlWriter2.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
								xmlWriter2.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
								xmlWriter2.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow["MA_PTTT"]));
								xmlWriter2.WriteEndElement();
							}
							xmlWriter2.WriteEndElement();
							xmlWriter2.Flush();
						}
						text2 = Convert.ToBase64String(unicodeEncoding2.GetBytes(stringBuilder2.ToString()));
					}
					UnicodeEncoding unicodeEncoding3 = new UnicodeEncoding();
					string text3 = "";
					if (this._dtXml.Tables[2].Rows.Count > 0)
					{
						StringBuilder stringBuilder3 = new StringBuilder();
						using (XmlWriter xmlWriter3 = XmlWriter.Create(stringBuilder3, this._xmlWriterSettings))
						{
							xmlWriter3.WriteStartElement("DSACH_CHI_TIET_DVKT");
							foreach (object obj2 in this._dtXml.Tables[2].Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								xmlWriter3.WriteStartElement("CHI_TIET_DVKT");
								xmlWriter3.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
								xmlWriter3.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
								xmlWriter3.WriteElementString("MA_DICH_VU", Utility.sDbnull(dataRow["MA_DICH_VU"]));
								xmlWriter3.WriteElementString("MA_VAT_TU", Utility.sDbnull(dataRow["MA_VAT_TU"]));
								xmlWriter3.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
								xmlWriter3.WriteStartElement("TEN_DICH_VU");
								xmlWriter3.WriteCData(Utility.sDbnull(dataRow["TEN_DICH_VU"]));
								xmlWriter3.WriteEndElement();
								xmlWriter3.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
								xmlWriter3.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
								xmlWriter3.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
								xmlWriter3.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
								xmlWriter3.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
								xmlWriter3.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
								xmlWriter3.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
								xmlWriter3.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
								xmlWriter3.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
								xmlWriter3.WriteElementString("NGAY_KQ", Utility.sDbnull(dataRow["NGAY_KQ"]));
								xmlWriter3.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow["MA_PTTT"]));
								xmlWriter3.WriteEndElement();
							}
							xmlWriter3.WriteEndElement();
							xmlWriter3.Flush();
						}
						text3 = Convert.ToBase64String(unicodeEncoding3.GetBytes(stringBuilder3.ToString()));
					}
					using (XmlWriter xmlWriter4 = XmlWriter.Create(this._sLocalFilePath, this._xmlWriterSettings))
					{
						xmlWriter4.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
						xmlWriter4.WriteStartElement("GIAMDINHHS");
						xmlWriter4.WriteStartElement("THONGTINDONVI");
						xmlWriter4.WriteElementString("MACSKCB", Utility.sDbnull(this._macskcb));
						xmlWriter4.WriteEndElement();
						xmlWriter4.WriteStartElement("THONGTINHOSO");
						xmlWriter4.WriteElementString("NGAYLAP", Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")));
						xmlWriter4.WriteElementString("SOLUONGHOSO", Utility.sDbnull(1));
						xmlWriter4.WriteStartElement("DANHSACHHOSO");
						xmlWriter4.WriteStartElement("HOSO");
						if (text != "")
						{
							xmlWriter4.WriteStartElement("FILEHOSO");
							xmlWriter4.WriteElementString("LOAIHOSO", Utility.sDbnull("XML1"));
							xmlWriter4.WriteElementString("NOIDUNGFILE", text);
							xmlWriter4.WriteEndElement();
						}
						if (text2 != "")
						{
							xmlWriter4.WriteStartElement("FILEHOSO");
							xmlWriter4.WriteElementString("LOAIHOSO", Utility.sDbnull("XML2"));
							xmlWriter4.WriteElementString("NOIDUNGFILE", text2);
							xmlWriter4.WriteEndElement();
						}
						if (text3 != "")
						{
							xmlWriter4.WriteStartElement("FILEHOSO");
							xmlWriter4.WriteElementString("LOAIHOSO", Utility.sDbnull("XML3"));
							xmlWriter4.WriteElementString("NOIDUNGFILE", text3);
							xmlWriter4.WriteEndElement();
						}
						xmlWriter4.WriteEndElement();
						xmlWriter4.WriteEndElement();
						xmlWriter4.WriteEndElement();
						xmlWriter4.Flush();
					}
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000075FC File Offset: 0x000057FC
		private bool ProcessXmlWrite9324()
		{
			bool result;
			try
			{
				this._sLocalPath = Utility.sDbnull(PropertyLib._xmlproperties.ChonduongdanFileChiTiet9324);
				if (!Directory.Exists(this._sLocalPath))
				{
					Directory.CreateDirectory(this._sLocalPath);
				}
				this._xmlWriterSettings = new XmlWriterSettings
				{
					Encoding = new UnicodeEncoding(false, false),
					Indent = true,
					IndentChars = "\t",
					OmitXmlDeclaration = true
				};
				if (this._dtXml.Tables[0].Rows.Count <= 0)
				{
					result = true;
				}
				else
				{
					this._sFileName = string.Concat(new string[]
					{
						Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]),
						"_",
						Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]),
						"_",
						Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]),
						"_XML1.xml"
					});
					string sLocalPath = this._sLocalPath;
					if (!Directory.Exists(sLocalPath))
					{
						Directory.CreateDirectory(sLocalPath);
					}
					this._sLocalFilePath = this._sLocalPath + "\\" + this._sFileName;
					using (XmlWriter xmlWriter = XmlWriter.Create(this._sLocalFilePath, this._xmlWriterSettings))
					{
						try
						{
							xmlWriter.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
							xmlWriter.WriteStartElement("TONG_HOP");
							xmlWriter.WriteElementString("MA_LK", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LK"]));
							xmlWriter.WriteElementString("STT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["STT"]));
							xmlWriter.WriteElementString("MA_BN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BN"]));
							xmlWriter.WriteStartElement("HO_TEN");
							xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["HO_TEN"]));
							xmlWriter.WriteEndElement();
							xmlWriter.WriteElementString("NGAY_SINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_SINH"]));
							xmlWriter.WriteElementString("GIOI_TINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GIOI_TINH"]));
							xmlWriter.WriteStartElement("DIA_CHI");
							xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["DIA_CHI"]));
							xmlWriter.WriteEndElement();
							xmlWriter.WriteElementString("MA_THE", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]));
							xmlWriter.WriteElementString("MA_DKBD", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_DKBD"]));
							xmlWriter.WriteElementString("GT_THE_TU", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_TU"]));
							xmlWriter.WriteElementString("GT_THE_DEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_DEN"]));
							xmlWriter.WriteElementString("MA_BENH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENH"]));
							xmlWriter.WriteElementString("MA_BENHKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENHKHAC"]));
							xmlWriter.WriteStartElement("TEN_BENH");
							xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TEN_BENH"]));
							xmlWriter.WriteEndElement();
							xmlWriter.WriteElementString("MA_LYDO_VVIEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LYDO_VVIEN"]));
							xmlWriter.WriteElementString("MA_NOI_CHUYEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_NOI_CHUYEN"]));
							xmlWriter.WriteElementString("MA_TAI_NAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_TAI_NAN"]));
							xmlWriter.WriteElementString("NGAY_VAO", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]));
							xmlWriter.WriteElementString("NGAY_RA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_RA"]));
							xmlWriter.WriteElementString("SO_NGAY_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["SO_NGAY_DTRI"]));
							xmlWriter.WriteElementString("KET_QUA_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["KET_QUA_DTRI"]));
							xmlWriter.WriteElementString("TINH_TRANG_RV", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TINH_TRANG_RV"]));
							xmlWriter.WriteElementString("NGAY_TTOAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_TTOAN"]));
							xmlWriter.WriteElementString("MUC_HUONG", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MUC_HUONG"]));
							xmlWriter.WriteElementString("T_THUOC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_THUOC"]));
							xmlWriter.WriteElementString("T_VTYT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_VTYT"]));
							xmlWriter.WriteElementString("T_TONGCHI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_TONGCHI"]));
							xmlWriter.WriteElementString("T_BNTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BNTT"]));
							xmlWriter.WriteElementString("T_BHTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BHTT"]));
							xmlWriter.WriteElementString("T_NGUONKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGUONKHAC"]));
							xmlWriter.WriteElementString("T_NGOAIDS", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGOAIDS"]));
							xmlWriter.WriteElementString("NAM_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NAM_QT"]));
							xmlWriter.WriteElementString("THANG_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["THANG_QT"]));
							xmlWriter.WriteElementString("MA_LOAI_KCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LOAI_KCB"]));
							xmlWriter.WriteElementString("MA_KHOA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHOA"]));
							xmlWriter.WriteElementString("MA_CSKCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]));
							xmlWriter.WriteElementString("MA_KHUVUC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHUVUC"], "_"));
							xmlWriter.WriteElementString("MA_PTTT_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_PTTT_QT"], "_"));
							xmlWriter.WriteElementString("CAN_NANG", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["CAN_NANG"]));
							xmlWriter.WriteEndElement();
							xmlWriter.Flush();
						}
						catch (Exception)
						{
							this.LogText(string.Format("Lỗi file XML1 của bệnh nhân {0}", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LK"])), Color.Red);
						}
						finally
						{
							if (xmlWriter != null)
							{
								xmlWriter.Close();
							}
						}
					}
					if (this._dtXml.Tables[1].Rows.Count > 0)
					{
						this._sFileName = string.Concat(new string[]
						{
							Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]),
							"_",
							Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]),
							"_",
							Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]),
							"_XML2.xml"
						});
						string sLocalPath2 = this._sLocalPath;
						if (!Directory.Exists(sLocalPath2))
						{
							Directory.CreateDirectory(sLocalPath2);
						}
						this._sLocalFilePath = this._sLocalPath + "\\" + this._sFileName;
						using (XmlWriter xmlWriter2 = XmlWriter.Create(this._sLocalFilePath, this._xmlWriterSettings))
						{
							try
							{
								xmlWriter2.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
								xmlWriter2.WriteStartElement("DSACH_CHI_TIET_THUOC");
								foreach (object obj in this._dtXml.Tables[1].Rows)
								{
									DataRow dataRow = (DataRow)obj;
									xmlWriter2.WriteStartElement("CHI_TIET_THUOC");
									xmlWriter2.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
									xmlWriter2.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
									xmlWriter2.WriteElementString("MA_THUOC", Utility.sDbnull(dataRow["MA_THUOC"]));
									xmlWriter2.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
									xmlWriter2.WriteStartElement("TEN_THUOC");
									xmlWriter2.WriteCData(Utility.sDbnull(dataRow["TEN_THUOC"]));
									xmlWriter2.WriteEndElement();
									xmlWriter2.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
									xmlWriter2.WriteStartElement("HAM_LUONG");
									xmlWriter2.WriteCData(Utility.sDbnull(dataRow["HAM_LUONG"]));
									xmlWriter2.WriteEndElement();
									xmlWriter2.WriteElementString("DUONG_DUNG", Utility.sDbnull(dataRow["DUONG_DUNG"]));
									xmlWriter2.WriteStartElement("LIEU_DUNG");
									xmlWriter2.WriteCData(Utility.sDbnull(dataRow["LIEU_DUNG"]));
									xmlWriter2.WriteEndElement();
									xmlWriter2.WriteElementString("SO_DANG_KY", Utility.sDbnull(dataRow["SO_DANG_KY"]));
									xmlWriter2.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
									xmlWriter2.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
									xmlWriter2.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
									xmlWriter2.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
									xmlWriter2.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
									xmlWriter2.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
									xmlWriter2.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
									xmlWriter2.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
									xmlWriter2.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow["MA_PTTT"]));
									xmlWriter2.WriteEndElement();
								}
								xmlWriter2.WriteEndElement();
								xmlWriter2.Flush();
							}
							catch (Exception ex)
							{
								this.LogText(string.Format("Lỗi file XML2 của bệnh nhân {0}", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LK"])), Color.Red);
							}
							finally
							{
								if (xmlWriter2 != null)
								{
									xmlWriter2.Close();
								}
							}
						}
					}
					if (this._dtXml.Tables[2].Rows.Count > 0)
					{
						this._sFileName = string.Concat(new string[]
						{
							Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]),
							"_",
							Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]),
							"_",
							Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]),
							"_XML3.xml"
						});
						string sLocalPath3 = this._sLocalPath;
						if (!Directory.Exists(sLocalPath3))
						{
							Directory.CreateDirectory(sLocalPath3);
						}
						this._sLocalFilePath = this._sLocalPath + "\\" + this._sFileName;
						using (XmlWriter xmlWriter3 = XmlWriter.Create(this._sLocalFilePath, this._xmlWriterSettings))
						{
							try
							{
								xmlWriter3.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
								xmlWriter3.WriteStartElement("DSACH_CHI_TIET_DVKT");
								foreach (object obj2 in this._dtXml.Tables[2].Rows)
								{
									DataRow dataRow = (DataRow)obj2;
									xmlWriter3.WriteStartElement("CHI_TIET_DVKT");
									xmlWriter3.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
									xmlWriter3.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
									xmlWriter3.WriteElementString("MA_DICH_VU", Utility.sDbnull(dataRow["MA_DICH_VU"]));
									xmlWriter3.WriteElementString("MA_VAT_TU", Utility.sDbnull(dataRow["MA_VAT_TU"]));
									xmlWriter3.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
									xmlWriter3.WriteStartElement("TEN_DICH_VU");
									xmlWriter3.WriteCData(Utility.sDbnull(dataRow["TEN_DICH_VU"]));
									xmlWriter3.WriteEndElement();
									xmlWriter3.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
									xmlWriter3.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
									xmlWriter3.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
									xmlWriter3.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
									xmlWriter3.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
									xmlWriter3.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
									xmlWriter3.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
									xmlWriter3.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
									xmlWriter3.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
									xmlWriter3.WriteElementString("NGAY_KQ", Utility.sDbnull(dataRow["NGAY_KQ"]));
									xmlWriter3.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow["MA_PTTT"]));
									xmlWriter3.WriteEndElement();
								}
								xmlWriter3.WriteEndElement();
								xmlWriter3.Flush();
							}
							catch (Exception ex)
							{
								this.LogText(string.Format("Lỗi file XML3 của bệnh nhân {0}", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LK"])), Color.Red);
							}
							finally
							{
								if (xmlWriter3 != null)
								{
									xmlWriter3.Close();
								}
							}
						}
					}
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00008B48 File Offset: 0x00006D48
		private bool CreateTempTable(string ma_lankham, long id_benhnhan)
		{
			bool result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						SPs.SpXmlThongTuBHYT917(ma_lankham, new long?(id_benhnhan)).Execute();
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00008BE0 File Offset: 0x00006DE0
		public void LogText(string sLogText, Color sActionColor)
		{
			if (base.InvokeRequired)
			{
				base.Invoke(new FrmDanhsachBenhnhanInphoiBhyt.AddLog(this.LogText), new object[]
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

		// Token: 0x06000025 RID: 37 RVA: 0x00008C44 File Offset: 0x00006E44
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

		// Token: 0x06000026 RID: 38 RVA: 0x00008CE0 File Offset: 0x00006EE0
		private void cmdTaoDuLieu_Click(object sender, EventArgs e)
		{
			try
			{
				this.rtxtLogs.Clear();
				int num = 0;
				int num2 = 0;
				Utility.ResetProgressBar(this.prgBar, this.grdList.GetCheckedRows().Count<GridEXRow>(), true);
				foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
				{
					string text = Utility.sDbnull(gridEXRow.Cells["ma_luotkham"].Value);
					long id_benhnhan = (long)Utility.Int32Dbnull(gridEXRow.Cells["id_benhnhan"].Value);
					string value = Utility.sDbnull(gridEXRow.Cells["ma_phieu_dct"].Value);
					if (!string.IsNullOrEmpty(value))
					{
						SPs.SpXmlThongTuBHYT917Reset(text).Execute();
						bool flag = this.CreateTempTable(text, id_benhnhan);
						if (flag)
						{
							num++;
							this.LogText(string.Format("{0}. Insert thành công bệnh nhân vào bảng tạm: {1}", text, DateTime.Now.ToString("HH:MM:ss")), Color.DarkBlue);
							new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml).EqualTo(1).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(text).Execute();
							gridEXRow.BeginEdit();
							gridEXRow.Cells["IsTao"].Value = "Y";
							gridEXRow.EndEdit();
						}
						else
						{
							num2++;
							this.LogText(string.Format("{0}. Insert không thành công bệnh nhân vào bảng tạm: {1} ", text, DateTime.Now.ToString("HH:MM:ss")), Color.Red);
						}
					}
					else
					{
						num2++;
						this.LogText(string.Format("{0}. Bệnh nhân chưa được in phôi BHYT ", text), Color.Red);
					}
					UIAction.SetValue4Prg(this.prgBar, 1);
					Application.DoEvents();
					gridEXRow.IsChecked = false;
				}
				this.LogText(string.Format("Tạo dữ liệu thành công {0} hồ sơ, thất bại {1} hồ sơ", num, num2), Color.DarkBlue);
			}
			catch (Exception ex)
			{
				this.LogText(string.Format("Lỗi khi tạo dữ liệu" + ex.Message, new object[0]), Color.Red);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00008F48 File Offset: 0x00007148
		private bool ProcessXmlWrite()
		{
			bool result;
			try
			{
				this._xmlWriter917.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
				this._xmlWriter917.WriteStartElement("CHECKOUT");
				if (this._dtXml.Tables[0].Rows.Count > 0)
				{
					this._xmlWriter917.WriteStartElement("THONGTINBENHNHAN");
					this._xmlWriter917.WriteElementString("MA_LK", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LK"]));
					this._xmlWriter917.WriteElementString("NGAYGIOVAO", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAYGIOVAO"]));
					this._xmlWriter917.WriteElementString("NGAYGIORA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAYGIORA"]));
					this._xmlWriter917.WriteElementString("MABENHVIEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MABENHVIEN"]));
					this._xmlWriter917.WriteElementString("CHANDOAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["CHANDOAN"]));
					this._xmlWriter917.WriteElementString("TRANGTHAI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TRANGTHAI"]));
					this._xmlWriter917.WriteElementString("KETQUA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["KETQUA"]));
					this._xmlWriter917.WriteElementString("SODIENTHOAI_LH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["SODIENTHOAI_LH"]));
					this._xmlWriter917.WriteElementString("NGUOILIENHE", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGUOILIENHE"]));
					this._xmlWriter917.WriteEndElement();
				}
				if (this._dtXml.Tables[1].Rows.Count > 0)
				{
					this._xmlWriter917.WriteStartElement("CHUYENTUYEN");
					this._xmlWriter917.WriteElementString("SOHOSO", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["SOHOSO"]));
					this._xmlWriter917.WriteElementString("SOCHUYENTUYEN", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["SOCHUYENTUYEN"]));
					this._xmlWriter917.WriteElementString("MA_BV_CHUYENDEN", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["MA_BV_CHUYENDEN"]));
					this._xmlWriter917.WriteElementString("MA_BV_KHAMBENH", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["MA_BV_KHAMBENH"]));
					this._xmlWriter917.WriteElementString("TEN_CS_KHAMBENH", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["TEN_CS_KHAMBENH"]));
					this._xmlWriter917.WriteElementString("NGHENGHIEP", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["NGHENGHIEP"]));
					this._xmlWriter917.WriteElementString("NOILAMVIEC", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["NOILAMVIEC"]));
					this._xmlWriter917.WriteElementString("LAMSANG", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["LAMSANG"]));
					this._xmlWriter917.WriteElementString("KETQUAXETNGHIEM", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["KETQUAXETNGHIEM"]));
					this._xmlWriter917.WriteElementString("CHANDOAN", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["CHANDOAN"]));
					this._xmlWriter917.WriteElementString("PHUONGPHAPDIEUTRI", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["PHUONGPHAPDIEUTRI"]));
					this._xmlWriter917.WriteElementString("LYDO_CHUYENTUYEN", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["LYDO_CHUYENTUYEN"]));
					this._xmlWriter917.WriteElementString("HUONGDIEUTRI", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["HUONGDIEUTRI"]));
					this._xmlWriter917.WriteElementString("THOIGIAN_CHUYEN", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["THOIGIAN_CHUYEN"]));
					this._xmlWriter917.WriteElementString("PHUONGTIEN", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["PHUONGTIEN"]));
					this._xmlWriter917.WriteElementString("NGUOI_HOTONG", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["NGUOI_HOTONG"]));
					this._xmlWriter917.WriteElementString("MA_QUOCTICH", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["MA_QUOCTICH"]));
					this._xmlWriter917.WriteElementString("MA_DANTOC", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["MA_DANTOC"]));
					this._xmlWriter917.WriteStartElement("DSCHUYENVIEN");
					this._xmlWriter917.WriteElementString("MA_LK", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["MA_LK"]));
					this._xmlWriter917.WriteElementString("MABV", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["MABV"]));
					this._xmlWriter917.WriteElementString("TUYEN", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["TUYEN"]));
					this._xmlWriter917.WriteElementString("TUNGAY", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["TUNGAY"]));
					this._xmlWriter917.WriteElementString("DENNGAY", Utility.sDbnull(this._dtXml.Tables[1].Rows[0]["DENNGAY"]));
					this._xmlWriter917.WriteEndElement();
					this._xmlWriter917.WriteEndElement();
				}
				if (this._dtXml.Tables[2].Rows.Count > 0)
				{
					this._xmlWriter917.WriteStartElement("THONGTINCHITIET");
					this._xmlWriter917.WriteStartElement("TONGHOP");
					this._xmlWriter917.WriteElementString("MA_LK", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_LK"]));
					this._xmlWriter917.WriteElementString("STT", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["STT"]));
					this._xmlWriter917.WriteElementString("MA_BN", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_BN"]));
					this._xmlWriter917.WriteElementString("HO_TEN", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["HO_TEN"]));
					this._xmlWriter917.WriteElementString("NGAY_SINH", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["NGAY_SINH"]));
					this._xmlWriter917.WriteElementString("GIOI_TINH", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["GIOI_TINH"]));
					this._xmlWriter917.WriteElementString("DIA_CHI", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["DIA_CHI"]));
					this._xmlWriter917.WriteElementString("MA_THE", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_THE"]));
					this._xmlWriter917.WriteElementString("MA_DKBD", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_DKBD"]));
					this._xmlWriter917.WriteElementString("GT_THE_TU", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["GT_THE_TU"]));
					this._xmlWriter917.WriteElementString("GT_THE_DEN", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["GT_THE_DEN"]));
					this._xmlWriter917.WriteElementString("MA_BENH", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_BENH"]));
					this._xmlWriter917.WriteElementString("MA_BENHKHAC", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_BENHKHAC"]));
					this._xmlWriter917.WriteElementString("TEN_BENH", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["TEN_BENH"]));
					this._xmlWriter917.WriteElementString("MA_LYDO_VVIEN", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_LYDO_VVIEN"]));
					this._xmlWriter917.WriteElementString("MA_NOI_CHUYEN", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_NOI_CHUYEN"]));
					this._xmlWriter917.WriteElementString("MA_TAI_NAN", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_TAI_NAN"]));
					this._xmlWriter917.WriteElementString("NGAY_VAO", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["NGAY_VAO"]));
					this._xmlWriter917.WriteElementString("NGAY_RA", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["NGAY_RA"]));
					this._xmlWriter917.WriteElementString("SO_NGAY_DTRI", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["SO_NGAY_DTRI"]));
					this._xmlWriter917.WriteElementString("KET_QUA_DTRI", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["KET_QUA_DTRI"]));
					this._xmlWriter917.WriteElementString("TINH_TRANG_RV", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["TINH_TRANG_RV"]));
					this._xmlWriter917.WriteElementString("NGAY_TTOAN", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["NGAY_TTOAN"]));
					this._xmlWriter917.WriteElementString("MUC_HUONG", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MUC_HUONG"]));
					this._xmlWriter917.WriteElementString("T_THUOC", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["T_THUOC"]));
					this._xmlWriter917.WriteElementString("T_VTYT", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["T_VTYT"]));
					this._xmlWriter917.WriteElementString("T_TONGCHI", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["T_TONGCHI"]));
					this._xmlWriter917.WriteElementString("T_BNTT", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["T_BNTT"]));
					this._xmlWriter917.WriteElementString("T_BHTT", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["T_BHTT"]));
					this._xmlWriter917.WriteElementString("T_NGUONKHAC", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["T_NGUONKHAC"]));
					this._xmlWriter917.WriteElementString("T_NGOAIDS", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["T_NGOAIDS"]));
					this._xmlWriter917.WriteElementString("NAM_QT", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["NAM_QT"]));
					this._xmlWriter917.WriteElementString("THANG_QT", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["THANG_QT"]));
					this._xmlWriter917.WriteElementString("MA_LOAIKCB", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_LOAIKCB"]));
					this._xmlWriter917.WriteElementString("MA_CSKCB", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_CSKCB"]));
					this._xmlWriter917.WriteElementString("MA_KHUVUC", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_KHUVUC"], "_"));
					this._xmlWriter917.WriteElementString("MA_PTTT_QT", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["MA_PTTT_QT"], "_"));
					this._xmlWriter917.WriteElementString("SO_PHIEU", Utility.sDbnull(this._dtXml.Tables[2].Rows[0]["SO_PHIEU"]));
					this._xmlWriter917.WriteEndElement();
					if (this._dtXml.Tables[3].Rows.Count > 0)
					{
						this._xmlWriter917.WriteStartElement("BANG_CTTHUOC");
						foreach (object obj in this._dtXml.Tables[3].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this._xmlWriter917.WriteStartElement("CTTHUOC");
							this._xmlWriter917.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
							this._xmlWriter917.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
							this._xmlWriter917.WriteElementString("MA_THUOC", Utility.sDbnull(dataRow["MA_THUOC"]));
							this._xmlWriter917.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
							this._xmlWriter917.WriteElementString("TEN_THUOC", Utility.sDbnull(dataRow["TEN_THUOC"]));
							this._xmlWriter917.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
							this._xmlWriter917.WriteElementString("HAM_LUONG", Utility.sDbnull(dataRow["HAM_LUONG"]));
							this._xmlWriter917.WriteElementString("DUONG_DUNG", Utility.sDbnull(dataRow["DUONG_DUNG"]));
							this._xmlWriter917.WriteElementString("SO_DANG_KY", Utility.sDbnull(dataRow["SO_DANG_KY"]));
							this._xmlWriter917.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
							this._xmlWriter917.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
							this._xmlWriter917.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
							this._xmlWriter917.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
							this._xmlWriter917.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
							this._xmlWriter917.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
							this._xmlWriter917.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
							this._xmlWriter917.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
							this._xmlWriter917.WriteElementString("TEN_KHOABV", Utility.sDbnull(dataRow["TEN_KHOABV"]));
							this._xmlWriter917.WriteEndElement();
						}
						this._xmlWriter917.WriteEndElement();
					}
					if (this._dtXml.Tables[4].Rows.Count > 0)
					{
						this._xmlWriter917.WriteStartElement("BANG_CTDV");
						foreach (object obj2 in this._dtXml.Tables[4].Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							this._xmlWriter917.WriteStartElement("CTDV");
							this._xmlWriter917.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
							this._xmlWriter917.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
							this._xmlWriter917.WriteElementString("MA_DICH_VU", Utility.sDbnull(dataRow["MA_DICH_VU"]));
							this._xmlWriter917.WriteElementString("MA_VAT_TU", Utility.sDbnull(dataRow["MA_VAT_TU"]));
							this._xmlWriter917.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
							this._xmlWriter917.WriteElementString("TEN_DICH_VU", Utility.sDbnull(dataRow["TEN_DICH_VU"]));
							this._xmlWriter917.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
							this._xmlWriter917.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
							this._xmlWriter917.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
							this._xmlWriter917.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
							this._xmlWriter917.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
							this._xmlWriter917.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
							this._xmlWriter917.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
							this._xmlWriter917.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
							this._xmlWriter917.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
							this._xmlWriter917.WriteElementString("NGAY_KQ", Utility.sDbnull(dataRow["NGAY_KQ"]));
							this._xmlWriter917.WriteElementString("TEN_KHOABV", Utility.sDbnull(dataRow["TEN_KHOABV"]));
							this._xmlWriter917.WriteEndElement();
						}
						this._xmlWriter917.WriteEndElement();
					}
					if (this._dtXml.Tables[5].Rows.Count > 0)
					{
						this._xmlWriter917.WriteStartElement("BANG_CT_CLS");
						foreach (object obj3 in this._dtXml.Tables[5].Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							this._xmlWriter917.WriteStartElement("CLS");
							this._xmlWriter917.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
							this._xmlWriter917.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
							this._xmlWriter917.WriteElementString("MA_DICH_VU", Utility.sDbnull(dataRow["MA_DICH_VU"]));
							this._xmlWriter917.WriteElementString("MA_CHI_SO", Utility.sDbnull(dataRow["MA_CHI_SO"]));
							this._xmlWriter917.WriteElementString("TEN_CHI_SO", Utility.sDbnull(dataRow["TEN_CHI_SO"]));
							this._xmlWriter917.WriteElementString("GIA_TRI", Utility.sDbnull(dataRow["GIA_TRI"]));
							this._xmlWriter917.WriteElementString("MA_MAY", Utility.sDbnull(dataRow["MA_MAY"]));
							this._xmlWriter917.WriteElementString("MO_TA", Utility.sDbnull(dataRow["MO_TA"]));
							this._xmlWriter917.WriteElementString("KET_LUAN", Utility.sDbnull(dataRow["KET_LUAN"]));
							this._xmlWriter917.WriteEndElement();
						}
						this._xmlWriter917.WriteEndElement();
					}
					if (this._dtXml.Tables[6].Rows.Count > 0)
					{
						this._xmlWriter917.WriteStartElement("BANG_DIENBIENBENH");
						foreach (object obj4 in this._dtXml.Tables[6].Rows)
						{
							DataRow dataRow = (DataRow)obj4;
							this._xmlWriter917.WriteStartElement("DIENBIENBENH");
							this._xmlWriter917.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
							this._xmlWriter917.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
							this._xmlWriter917.WriteElementString("DIENBIEN", Utility.sDbnull(dataRow["DIENBIEN"]));
							this._xmlWriter917.WriteElementString("HOI_CHAN", Utility.sDbnull(dataRow["HOI_CHAN"]));
							this._xmlWriter917.WriteElementString("PHAU_THUAT", Utility.sDbnull(dataRow["PHAU_THUAT"]));
							this._xmlWriter917.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
							this._xmlWriter917.WriteEndElement();
						}
						this._xmlWriter917.WriteEndElement();
					}
					this._xmlWriter917.WriteFullEndElement();
				}
				this._xmlWriter917.Flush();
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000AB0C File Offset: 0x00008D0C
		private void mnuDelLog_Click(object sender, EventArgs e)
		{
			this.rtxtLogs.Clear();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000AB1C File Offset: 0x00008D1C
		private void radTongHop_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radTongHop.Checked)
			{
				this.grpKieu.Visible = false;
			}
			else
			{
				this.grpKieu.Visible = true;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000AB5C File Offset: 0x00008D5C
		private void mnuTaoDuLieu_Click(object sender, EventArgs e)
		{
			this.cmdTaoDuLieu.PerformClick();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000AB6B File Offset: 0x00008D6B
		private void mnuXuatDuLieu_Click(object sender, EventArgs e)
		{
			this.cmdExportXML.PerformClick();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000AB7A File Offset: 0x00008D7A
		private void mnuXuatExcel_Click(object sender, EventArgs e)
		{
			this.cmdXuatExcel.PerformClick();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000AB8C File Offset: 0x00008D8C
		private void mnuKiemtradulieu_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtCheckError = new DataTable("dtError");
				if (!this._dtCheckError.Columns.Contains("ma_lk"))
				{
					this._dtCheckError.Columns.Add("ma_lk", typeof(string));
				}
				if (!this._dtCheckError.Columns.Contains("ho_ten"))
				{
					this._dtCheckError.Columns.Add("ho_ten", typeof(string));
				}
				if (!this._dtCheckError.Columns.Contains("ma_the"))
				{
					this._dtCheckError.Columns.Add("ma_the", typeof(string));
				}
				if (!this._dtCheckError.Columns.Contains("ma_dkkcb"))
				{
					this._dtCheckError.Columns.Add("ma_dkkcb", typeof(string));
				}
				if (!this._dtCheckError.Columns.Contains("gioi_tinh"))
				{
					this._dtCheckError.Columns.Add("gioi_tinh", typeof(string));
				}
				if (!this._dtCheckError.Columns.Contains("nam_sinh"))
				{
					this._dtCheckError.Columns.Add("nam_sinh", typeof(string));
				}
				if (!this._dtCheckError.Columns.Contains("dien_giai"))
				{
					this._dtCheckError.Columns.Add("dien_giai", typeof(string));
				}
				if (!this._dtCheckError.Columns.Contains("ma_loi"))
				{
					this._dtCheckError.Columns.Add("ma_loi", typeof(string));
				}
				Utility.ResetProgressBar(this.prgBar, this.grdList.GetDataRows().Count<GridEXRow>(), true);
				foreach (GridEXRow gridEXRow in this.grdList.GetDataRows())
				{
					string text = Utility.sDbnull(gridEXRow.Cells["ma_luotkham"].Value);
					string hoTen = Utility.sDbnull(gridEXRow.Cells["ten_benhnhan"].Value);
					string ngaySinh = Utility.sDbnull(gridEXRow.Cells["nam_sinh"].Value);
					short gioiTinh = (Utility.sDbnull(gridEXRow.Cells["ten_benhnhan"].Value) == "Nam") ? 2 : 1;
					string maThe = Utility.sDbnull(gridEXRow.Cells["mathe_bhyt"].Value);
					string maDkbd = Utility.sDbnull(gridEXRow.Cells["ma_kcbbd"].Value);
					if (!string.IsNullOrEmpty(text) && THU_VIEN_CHUNG.Laygiatrithamsohethong("XML_CHECK_STRUCTURE", "1", false) == "1")
					{
						this.CheckDataError_structure(text, hoTen, maThe, maDkbd, gioiTinh, ngaySinh, "", "");
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("XML_CHECK_DATA", "0", false) == "1")
						{
							this.CheckDataError_Data(text);
						}
					}
					gridEXRow.IsChecked = false;
					UIAction.SetValue4Prg(this.prgBar, 1);
				}
				new FrmListError
				{
					dtError = this._dtCheckError
				}.ShowDialog();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000AFF0 File Offset: 0x000091F0
		private bool CheckDataError_structure(string maLk, string hoTen, string maThe, string maDkbd, short gioiTinh, string ngaySinh, string messge, string maloi)
		{
			DataSet dataSet = SPs.XmlCheckData(maLk).GetDataSet();
			bool result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = "Tổng tiền trong XML1 không bằng tổng tiền trong XML2 và XML3";
				dataRow["ma_loi"] = "1.01";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, "Tổng tiền trong XML1 không bằng tổng tiền trong XML2 và XML3"), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[1].Rows.Count > 0)
			{
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = "Tổng tiền thuốc XML2 không bằng tiền thuốc trong XML1";
				dataRow["ma_loi"] = "1.02";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, "Tổng tiền thuốc XML2 không bằng tiền thuốc trong XML1"), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[2].Rows.Count > 0)
			{
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = "Tổng tiền VTYT nhóm (10,11) trong XML3 không bằng tiền VTYT trong XML1";
				dataRow["ma_loi"] = "1.03";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, "Tổng tiền VTYT nhóm (10,11) trong XML3 không bằng tiền VTYT trong XML1"), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[3].Rows.Count > 0)
			{
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = string.Format("Không tồn tại mã cơ sở khám chữa bệnh ({0}) trong hệ thống", dataSet.Tables[3].Rows[0]["MA_DKBD"].ToString());
				dataRow["ma_loi"] = "1.04";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, string.Format("Không tồn tại mã cơ sở khám chữa bệnh ({0}) trong hệ thống", dataSet.Tables[3].Rows[0]["MA_DKBD"].ToString())), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[4].Rows.Count > 0)
			{
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = string.Format("Mã nơi chuyển ({0}) không có trong hệ thống", dataSet.Tables[4].Rows[0]["MA_NOI_CHUYEN"].ToString());
				dataRow["ma_loi"] = "1.05";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, string.Format("Mã nơi chuyển ({0}) không có trong hệ thống", dataSet.Tables[4].Rows[0]["MA_NOI_CHUYEN"].ToString())), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[5].Rows.Count > 0)
			{
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = "Tỷ lệ chi trả BHYT không đúng với mức hưởng";
				dataRow["ma_loi"] = "1.06";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, string.Format("Tỷ lệ chi trả BHYT không đúng với mức hưởng", new object[0])), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[6].Rows.Count > 0)
			{
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = "Ngày giờ vào viện không thể lớn hơn ngày ra viện";
				dataRow["ma_loi"] = "1.07";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, string.Format("Ngày giờ vào viện không thể lớn hơn ngày ra viện", new object[0])), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[7].Rows.Count > 0)
			{
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = "Ngày thanh toán không thể nhỏ hơn ngày ra hoặc ngày vào viện";
				dataRow["ma_loi"] = "1.08";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, string.Format("Ngày thanh toán không thể nhỏ hơn ngày ra hoặc ngày vào viện", new object[0])), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[8].Rows.Count > 0)
			{
				string arg = dataSet.Tables[8].Rows.Cast<DataRow>().Aggregate("", (string current, DataRow r) => current + r["TEN_DICH_VU"].ToString() + "; ");
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = string.Format("Dịch vụ kỹ thuật {0} chưa được phê duyệt", arg);
				dataRow["ma_loi"] = "1.09";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, string.Format("Mã dịch vụ kỹ thuật {0} chưa được phê duyệt", arg)), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[9].Rows.Count > 0)
			{
				string arg2 = dataSet.Tables[9].Rows.Cast<DataRow>().Aggregate("", (string current, DataRow r) => current + r["TEN_DICH_VU"].ToString() + "; ");
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = string.Format("VTYT {0} chưa được phê duyệt", arg2);
				dataRow["ma_loi"] = "1.10";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, string.Format("VTYT {0} chưa được phê duyệt", arg2)), Color.Red);
				result = false;
			}
			else if (dataSet.Tables[10].Rows.Count > 0)
			{
				string arg3 = dataSet.Tables[10].Rows.Cast<DataRow>().Aggregate("", (string current, DataRow r) => current + r["TEN_DICH_VU"].ToString() + "; ");
				DataRow dataRow = this._dtCheckError.NewRow();
				dataRow["ma_lk"] = maLk;
				dataRow["ho_ten"] = hoTen;
				dataRow["ma_the"] = maThe;
				dataRow["ma_dkkcb"] = maDkbd;
				dataRow["gioi_tinh"] = ((gioiTinh == 2) ? "Nữ" : "Nam");
				dataRow["nam_sinh"] = ngaySinh;
				dataRow["dien_giai"] = string.Format("Thuốc {0} chưa được phê duyệt", arg3);
				dataRow["ma_loi"] = "1.05";
				this._dtCheckError.Rows.Add(dataRow);
				this.LogText(string.Format("{0}. {1}", maLk, string.Format("Thuốc {0} chưa được phê duyệt", arg3)), Color.Red);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000BBF4 File Offset: 0x00009DF4
		private bool CheckDataError_Data(string ma_lk)
		{
			DataTable dataTable = new Select().From(Xml1917.Schema).Where(Xml1917.Columns.MaLk).IsEqualTo(ma_lk).ExecuteDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				string text = dataTable.Rows[0]["ma_the"].ToString();
				string text2 = dataTable.Rows[0]["ho_ten"].ToString();
				string text3 = dataTable.Rows[0]["ngay_sinh"].ToString().Substring(0, 4);
				short num = (short)Convert.ToSByte(dataTable.Rows[0]["gioi_tinh"]);
				string text4 = dataTable.Rows[0]["ma_dkbd"].ToString();
				string ngayBD = dataTable.Rows[0]["gt_the_tu"].ToString();
				string ngayKT = dataTable.Rows[0]["gt_the_den"].ToString();
				string text5 = THU_VIEN_CHUNG.Laygiatrithamsohethong_off("BHYT_USERNAME", "27025_BV", false);
				string text6 = THU_VIEN_CHUNG.Laygiatrithamsohethong_off("BHYT_PASSWORD", "khtc2014", false);
				string text7 = "";
				ApiTheBHYT apiTheBHYT = new ApiTheBHYT();
				apiTheBHYT.maThe = text;
				apiTheBHYT.hoTen = text2;
				apiTheBHYT.ngaySinh = text3;
				apiTheBHYT.gioiTinh = num;
				apiTheBHYT.maCSKCB = text4;
				apiTheBHYT.ngayBD = ngayBD;
				apiTheBHYT.ngayKT = ngayKT;
				this.ObjLichSuKcb2018 = new CheckCard_BHYT().CheckCard366(apiTheBHYT);
				string maKetQua = this.ObjLichSuKcb2018.maKetQua;
				if (maKetQua != "000")
				{
					DataRow dataRow = this._dtCheckError.NewRow();
					dataRow["ma_lk"] = ma_lk;
					dataRow["ho_ten"] = text2;
					dataRow["ma_the"] = text;
					dataRow["ma_dkkcb"] = text4;
					dataRow["gioi_tinh"] = ((num == 2) ? "Nữ" : "Nam");
					dataRow["nam_sinh"] = text3;
					dataRow["dien_giai"] = text7;
					dataRow["ma_loi"] = maKetQua;
					this._dtCheckError.Rows.Add(dataRow);
					this.LogText(string.Format("{0}. {1}", ma_lk, text7), Color.Red);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000BE9C File Offset: 0x0000A09C
		private void cmdPath_Click(object sender, EventArgs e)
		{
			if (this.folderBrowserDialog1.ShowDialog() == DialogResult.OK)
			{
				this.txtPath.Text = this.folderBrowserDialog1.SelectedPath;
				StreamWriter streamWriter = new StreamWriter(Application.StartupPath + "\\PathXML.txt");
				streamWriter.WriteLine(this.txtPath.Text.Trim());
				streamWriter.Close();
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000BF0C File Offset: 0x0000A10C
		private void cmdOpenFolder_Click(object sender, EventArgs e)
		{
			string text = File.ReadAllText(Application.StartupPath + "\\PathXML.txt");
			if (!File.Exists(text))
			{
				Process.Start("explorer.exe", text);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000BF48 File Offset: 0x0000A148
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			string text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			string a = Utility.sDbnull(this.grdList.GetValue("IsTao"));
			if (!string.IsNullOrEmpty(text) && a != "N")
			{
				frmViewDetail frmViewDetail = new frmViewDetail(text);
				frmViewDetail.ShowDialog();
			}
			else
			{
				Utility.ShowMsg("Bệnh nhân chưa có dữ liệu XML");
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000BFC0 File Offset: 0x0000A1C0
		private void cmdkiemtradulieuthe_Click(object sender, EventArgs e)
		{
			Utility.ResetProgressBar(this.prgBar, this.grdList.GetCheckedRows().Count<GridEXRow>(), true);
			foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
			{
				ApiTheBHYT apiTheBHYT = new ApiTheBHYT();
				apiTheBHYT.maThe = Utility.sDbnull(gridEXRow.Cells["mathe_bhyt"].Value);
				string arg = Utility.sDbnull(gridEXRow.Cells["ma_luotkham"].Value);
				apiTheBHYT.hoTen = Utility.sDbnull(gridEXRow.Cells["ten_benhnhan"].Value);
				apiTheBHYT.ngaySinh = Utility.sDbnull(gridEXRow.Cells["nam_sinh"].Value);
				apiTheBHYT.gioiTinh = (short)Convert.ToSByte((Utility.sDbnull(gridEXRow.Cells["gioi_tinh"].Value) == "Nam") ? 0 : 1);
				apiTheBHYT.maCSKCB = Utility.sDbnull(gridEXRow.Cells["ma_kcbbd"].Value);
				apiTheBHYT.ngayBD = Utility.sDbnull(gridEXRow.Cells["ngaybatdau_bhyt"].Value);
				apiTheBHYT.ngayKT = Utility.sDbnull(gridEXRow.Cells["ngaybatdau_bhyt"].Value);
				this.ObjLichSuKcb2018 = new CheckCard_BHYT().CheckCard366(apiTheBHYT);
				this.maketqua = this.ObjLichSuKcb2018.maKetQua;
				if (this.ObjLichSuKcb2018.maloi == "000")
				{
					this.LogText(string.Format("{0}-{1}", arg, this.ObjLichSuKcb2018.ghiChu), Color.DarkBlue);
				}
				else
				{
					this.LogText(string.Format("{0}-{1}", arg, Utility.sDbnull(this.ObjLichSuKcb2018.ghiChu, this.ObjLichSuKcb2018.maKetQua)), Color.Red);
				}
				gridEXRow.IsChecked = false;
				UIAction.SetValue4Prg(this.prgBar, 1);
			}
		}

		// Token: 0x04000016 RID: 22
		private const string _sNewline = "\r\n";

		// Token: 0x04000017 RID: 23
		private bool _bHasloaded;

		// Token: 0x04000018 RID: 24
		private DataSet _dtXml = new DataSet();

		// Token: 0x04000019 RID: 25
		private DataTable _mDtTimKiem = new DataTable();

		// Token: 0x0400001A RID: 26
		private string _macskcb = "27025";

		// Token: 0x0400001B RID: 27
		private string _sFileName;

		// Token: 0x0400001C RID: 28
		private string _sLocalFilePath;

		// Token: 0x0400001D RID: 29
		private string _sLocalPath = Application.StartupPath + "XML";

		// Token: 0x0400001E RID: 30
		private XmlWriter _xmlWriter917;

		// Token: 0x0400001F RID: 31
		private XmlWriterSettings _xmlWriterSettings;

		// Token: 0x04000020 RID: 32
		private Logger log;

		// Token: 0x04000021 RID: 33
		private KCB_BHYT _kcbBhyt = new KCB_BHYT();

		// Token: 0x04000022 RID: 34
		private DataTable _dtCheckError = new DataTable();

		// Token: 0x04000023 RID: 35
		public KQNhanLichSuKCBBS ObjLichSuKcb2018;

		// Token: 0x04000024 RID: 36
		private string maketqua = "";

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600003C RID: 60
		public delegate void AddLog(string logText, Color sActionColor);
	}
}
