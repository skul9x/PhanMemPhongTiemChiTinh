using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using Leadtools;
using Leadtools.Demos;
using NLog;
using NLog.Config;
using NLog.Targets;
using SubSonic;
using VNS.Core.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;
using VNSCore;
using VNSCore.AWS;

namespace CIS.CoreApp
{
	// Token: 0x0200000A RID: 10
	public partial class frm_MainForm_new : Form
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00003C84 File Offset: 0x00001E84
		public frm_MainForm_new()
		{
			try
			{
				WS._AdminWS = new LoginWS();
				globalVariables.m_strPropertiesFolder = Application.StartupPath + "\\Properties\\";
				if (!new ConnectionSQL().ReadConfig())
				{
					this.Try2ExitApp();
				}
				else
				{
					this.InitializeComponent();
					if (!Support.SetLicense())
					{
						Utility.ShowMsg("SetLicense failed");
					}
					else
					{
						if (RasterSupport.IsLocked(RasterSupportType.Barcodes1D) && RasterSupport.IsLocked(RasterSupportType.Barcodes2D))
						{
							Messager.ShowError(this, DemosGlobalization.GetResxString(base.GetType(), "Resx_LEADBarcodeSupport"));
						}
						frm_MainForm_new.LogConfig();
						Utility.autoStartWServices(new List<string>
						{
							"Spooler"
						});
						this.v.MdiTabCreated += this.PanelManager_MdiTabCreated;
						base.KeyDown += this.frm_MainForm_new_KeyDown;
						this.v.MdiTabClosed += this.PanelManager_MdiTabClosed;
						this.v.MdiTabDoubleClick += this.PanelManager_MdiTabDoubleClick;
						this.v.MdiTabClick += this.PanelManager_MdiTabClick;
						this.cmdLoadSysparams.Click += this.cmdLoadSysparams_Click;
						this.cmdClose.Click += this.cmdClose_Click;
						this.cmdHelp.Click += this.cmdHelp_Click;
						this.mnureLoad.Click += this.mnureLoad_Click;
						this.InitLogs();
						try
						{
							if (Utility.DoTrim(PropertyLib._ConfigProperties.WSURL) == string.Empty)
							{
								WS._AdminWS.Url = "http://localhost:1695/AdminWS.asmx";
							}
							else
							{
								WS._AdminWS.Url = PropertyLib._ConfigProperties.WSURL;
							}
						}
						catch (Exception ex)
						{
							Utility.ShowMsg("Lỗi khởi tạo Webservice.Url" + ex.Message);
						}
						if (PropertyLib._ConfigProperties.RunUnderWS)
						{
							string dataBaseServer = "";
							string dataBaseName = "";
							string uid = "";
							string pwd = "";
							WS._AdminWS.GetConnectionString(ref dataBaseServer, ref dataBaseName, ref uid, ref pwd, frm_MainForm_new.GetIpAddress());
							PropertyLib._ConfigProperties.DataBaseServer = dataBaseServer;
							PropertyLib._ConfigProperties.DataBaseName = dataBaseName;
							PropertyLib._ConfigProperties.UID = uid;
							PropertyLib._ConfigProperties.PWD = pwd;
							globalVariables.ServerName = PropertyLib._ConfigProperties.DataBaseServer;
							globalVariables.sUName = PropertyLib._ConfigProperties.UID;
							globalVariables.sPwd = PropertyLib._ConfigProperties.PWD;
							globalVariables.sDbName = PropertyLib._ConfigProperties.DataBaseName;
						}
						Utility.InitSubSonic(new ConnectionSQL().KhoiTaoKetNoi(), "ORM");
						this.Try2ReadApp();
						Utility.KillProcess(this.AppName);
						this.CheckVersion();
						this.treeView.CollapseAll();
						if (!globalVariables.IsAdmin)
						{
							this.treeView.ExpandAll();
						}
					}
				}
			}
			catch (Exception ex2)
			{
				Utility.ShowMsg(ex2.Message);
			}
			finally
			{
				this.v.ContainerControl = null;
				base.IsMdiContainer = false;
				this.pnlHeader.Visible = false;
				Application.DoEvents();
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004120 File Offset: 0x00002320
		private static string GetIpAddress()
		{
			string result;
			try
			{
				result = Dns.Resolve(Dns.GetHostName()).AddressList[0].ToString();
			}
			catch (Exception ex)
			{
				result = "127.0.0.1";
			}
			return result;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004164 File Offset: 0x00002364
		public static void LogConfig()
		{
			try
			{
				LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
				FileTarget target = new FileTarget
				{
					FileName = "${basedir}/AppLogs/${date:format=yy}${date:format=MM}${date:format=dd}/${logger}.log",
					Layout = "${date:format=dd/MM/yyy HH\\:mm\\:ss}|${threadid}|${level}|${logger}|${message}",
					ArchiveAboveSize = 5242880L
				};
				loggingConfiguration.AddTarget("file", target);
				loggingConfiguration.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, target));
				LogManager.Configuration = loggingConfiguration;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004224 File Offset: 0x00002424
		private void mnureLoad_Click(object sender, EventArgs e)
		{
			try
			{
				globalVariables.gv_dtSysparams = new Select().From(SysSystemParameter.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtSysTieude = new Select().From(SysTieude.Schema).ExecuteDataSet().Tables[0];
				THU_VIEN_CHUNG.LoadThamSoHeThong();
				SqlQuery sqlQuery = new Select().From(SysManagementUnit.Schema).Where(SysManagementUnit.Columns.PkSBranchID).IsEqualTo(globalVariables.Branch_ID);
				SysManagementUnit sysManagementUnit = sqlQuery.ExecuteSingle<SysManagementUnit>();
				if (sysManagementUnit != null)
				{
					globalVariables.Branch_ID = sysManagementUnit.PkSBranchID;
					globalVariables.Branch_Address = sysManagementUnit.SAddress;
					globalVariables.Branch_Name = sysManagementUnit.SName;
					globalVariables.Branch_Email = sysManagementUnit.SEMAIL;
					globalVariables.Branch_Phone = sysManagementUnit.SPhone;
					globalVariables.ParentBranch_Name = sysManagementUnit.SParentBranchName;
					globalVariables.Branch_Website = sysManagementUnit.Website;
					globalVariables._NumberofBrlink = 3;
					globalVariables.SysLogo = sysManagementUnit.Logo;
				}
				Utility.LoadProperties();
				globalVariables.gv_dtDangbaoche = SPs.DmucLaydmucDangbaochethuoc().GetDataSet().Tables[0];
				globalVariables.gv_dtDanhMucThuoc = new Select().From(VDmucThuoc.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtLoaiThuoc = new Select().From(DmucLoaithuoc.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtDmucChung = new Select().From(DmucChung.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtQheDoituongThuoc = new Select().From(QheDoituongThuoc.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtDmucLoaibenh = THU_VIEN_CHUNG.LayDulieuDanhmucChung(new List<string>
				{
					"LOAIBENH"
				}, false);
				globalVariables.gv_danhmucbenhan = new Select().From(DmucBenhan.Schema).Where(DmucBenhan.Columns.Trangthai).IsEqualTo(1).OrderAsc(new string[]
				{
					DmucBenhan.Columns.SttHienthi
				}).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtDmucBenh = new Select().From(VDanhmucbenh.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtDmucDiachinh = new Select().From(VDmucDiachinh.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtDmucBenhVien = new Select().From(DmucBenhvien.Schema).ExecuteDataSet().Tables[0];
				Utility.AutoCompeleteAddress(globalVariables.gv_dtDmucDiachinh);
				globalVariables.gv_dtDmucNoiKCBBD = new Select().From(VDmucNoiKCBBD.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtDmucQheCamCLSChungPhieu = new Select().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(0).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtDmucDichvuCls = new Select().From(VDmucDichvucl.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtDmucDichvuClsChitiet = new Select().From(VDmucDichvuclsChitiet.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtNhomDichVuCLS = new Select().From(DmucNhomcanlamsang.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtQheDoituongDichvu = new Select().From(QheDoituongDichvucl.Schema).ExecuteDataSet().Tables[0];
				SysWebServicePath sysWebServicePath = new Select().From(SysWebServicePath.Schema).Where(SysWebServicePath.Columns.WebPathCode).IsEqualTo(globalVariables.BHXH_WebCode).ExecuteSingle<SysWebServicePath>();
				if (sysWebServicePath != null)
				{
					globalVariables.BHXH_WebPath = sysWebServicePath.WebPathName;
				}
				SysWebServicePath sysWebServicePath2 = new Select().From(SysWebServicePath.Schema).Where(SysWebServicePath.Columns.WebPathCode).IsEqualTo(globalVariables.Invoice_WebCode).ExecuteSingle<SysWebServicePath>();
				if (sysWebServicePath2 != null)
				{
					globalVariables.Invoice_WebPath = sysWebServicePath2.WebPathName;
				}
				globalVariables.gv_dtSysparams = new Select().From(SysSystemParameter.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtSysTieude = new Select().From(SysTieude.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtNhomInCLS = (from p in globalVariables.gv_dtDmucChung.AsEnumerable()
				where p.Field(DmucChung.Columns.Loai) == "NHOM_INPHIEU_CLS"
				select p).CopyToDataTable<DataRow>();
				globalVariables.IdKhoaNhanvien = (short)THU_VIEN_CHUNG.LayIDPhongbanTheoUser(globalVariables.UserName);
				globalVariables.gv_dtDoituong = new Select().From(DmucDoituongkcb.Schema).OrderAsc(new string[]
				{
					DmucDoituongkcb.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
				globalVariables.idKhoatheoMay = (short)THU_VIEN_CHUNG.LayIdPhongbanTheoMay(globalVariables.MA_KHOA_THIEN);
				globalVariablesPrivate.objKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID((int)globalVariables.idKhoatheoMay);
				globalVariablesPrivate.objNhanvien = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.UserName).IsEqualTo(globalVariables.UserName).ExecuteSingle<DmucNhanvien>();
				if (globalVariablesPrivate.objNhanvien != null)
				{
					globalVariablesPrivate.objKhoaphongNhanvien = ReadOnlyRecord<DmucKhoaphong>.FetchByID(globalVariablesPrivate.objNhanvien.IdKhoa);
					globalVariables.qh_NhanVienPhongKham = new Select().From(QheBacsiKhoaphong.Schema).Where(QheBacsiKhoaphong.IdBacsiColumn).IsEqualTo(globalVariablesPrivate.objNhanvien.IdNhanvien).ExecuteDataSet().Tables[0];
					globalVariables.IdPhongNhanvien = globalVariablesPrivate.objNhanvien.IdPhong;
				}
				globalVariables.g_dtMeasureUnit = THU_VIEN_CHUNG.LayDulieuDanhmucChung(new List<string>
				{
					"DONVITINH"
				}, false);
				globalVariables.gv_dtDmucPhongban = new Select().From(DmucKhoaphong.Schema).ExecuteDataSet().Tables[0];
				globalVariables.gv_dtDantoc = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo("DAN_TOC").ExecuteDataSet().Tables[0];
				globalVariables.SysDate = THU_VIEN_CHUNG.GetSysDateTime();
				globalVariables.gv_dtDmucNhanvien = new Select().From(VDmucNhanvien.Schema).ExecuteDataSet().Tables[0];
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004888 File Offset: 0x00002A88
		private void lblDepartment_Click(object sender, EventArgs e)
		{
			frm_ChuyenKhoaKCB frm_ChuyenKhoaKCB = new frm_ChuyenKhoaKCB();
			frm_ChuyenKhoaKCB._OnChangedDepartment += this._ChuyenKhoaKCB__OnChangedDepartment;
			frm_ChuyenKhoaKCB.ShowDialog();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000048B8 File Offset: 0x00002AB8
		private void _ChuyenKhoaKCB__OnChangedDepartment()
		{
			try
			{
				string openningList = string.Join(",", this.dic.Keys);
				if (PropertyLib._AppProperties == null)
				{
					PropertyLib._AppProperties = PropertyLib.GetAppPropertiess();
				}
				PropertyLib._AppProperties.AutoLogin = true;
				PropertyLib._AppProperties.OpenningList = openningList;
				PropertyLib._AppProperties.OpenOnlyCurrent = false;
				globalVariables.idKhoatheoMay = (short)THU_VIEN_CHUNG.LayIdPhongbanTheoMay(globalVariables.MA_KHOA_THIEN);
				globalVariablesPrivate.objKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID((int)globalVariables.idKhoatheoMay);
				this.ClearTab();
				Application.DoEvents();
				this.lstTab.Clear();
				this.dic.Clear();
				this.AutoOpen(true);
				PropertyLib._AppProperties.OpenningList = "";
				PropertyLib._AppProperties.AutoLogin = false;
				PropertyLib._AppProperties.CurrentOpenning = "-1";
				PropertyLib.SaveProperty(PropertyLib._AppProperties);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000049B8 File Offset: 0x00002BB8
		private void lblCopyright_Click(object sender, EventArgs e)
		{
			string appName = THU_VIEN_CHUNG.Laygiatrithamsohethong("FaceBook", "http://www.facebook.com/HIS.QLBV", true);
			Utility.OpenProcess(appName);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000049E0 File Offset: 0x00002BE0
		private void PanelManager_MdiTabDoubleClick(object sender, MdiTabEventArgs e)
		{
			if (PropertyLib._AppProperties.TabDoubleClick2Close)
			{
				e.Tab.Form.Close();
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004A10 File Offset: 0x00002C10
		private void lblUpdateVersion_Click(object sender, EventArgs e)
		{
			this.Click2Update = true;
			this.CheckVersion();
			this.Click2Update = false;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004A28 File Offset: 0x00002C28
		private void CheckVersion()
		{
			try
			{
				DataTable dataTable = SPs.SysGetversions().GetDataSet().Tables[0];
				if (dataTable == null || dataTable.Rows.Count <= 0)
				{
					if (this.Click2Update)
					{
						Utility.ShowMsg("Hệ thống vừa thực hiện kiểm tra phiên bản và xác nhận Phiên bản bạn đang dùng là mới nhất!.\nMời bạn nhấn OK để tiếp tục làm việc", "Thông báo kiểm tra cập nhật phiên bản");
					}
				}
				else
				{
					DataTable dataTable2 = dataTable.Clone();
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.log.Trace(dataTable.Rows.Count.ToString());
						string text;
						if (Utility.sDbnull(dataRow["sFolder"], "") != "")
						{
							text = string.Concat(new string[]
							{
								Application.StartupPath,
								"\\",
								Utility.sDbnull(dataRow["sFolder"], ""),
								"\\",
								Utility.sDbnull(dataRow["sFileName"], "")
							});
						}
						else
						{
							text = Application.StartupPath + "\\" + Utility.sDbnull(dataRow["sFileName"], "");
						}
						if (!File.Exists(text))
						{
							this.InsertNewRow(dataRow, dataTable, ref dataTable2);
							this.log.Trace("vao day 1");
						}
						else
						{
							FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text);
							FileInfo fileInfo = new FileInfo(text);
							long ticks = fileInfo.LastWriteTime.Ticks;
							string text2 = Utility.sDbnull(versionInfo.ProductVersion, "");
							if (!text2.Equals(dataRow["sVersion"]) || Utility.Int64Dbnull(dataRow["tick"], -1) > ticks)
							{
								this.InsertNewRow(dataRow, dataTable, ref dataTable2);
								this.log.Trace("vao day 2");
							}
						}
						this.log.Trace("chua ra1");
					}
					dataTable2.AcceptChanges();
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						if (this.Click2Update)
						{
							if (!Utility.AcceptQuestion("Hệ thống phát hiện phiên bản cần mới cần cập nhật. Bạn có chắc chắn muốn cập nhật phiên bản hay không?\nChú ý: Nếu đồng ý cập nhật, phần mềm sẽ tự động đóng lại và bật lên ngay sau khi cập nhật xong", "Thông báo cập nhật phiên bản mới", true))
							{
								return;
							}
							string openningList = string.Join(",", this.dic.Keys);
							if (PropertyLib._AppProperties == null)
							{
								PropertyLib._AppProperties = PropertyLib.GetAppPropertiess();
							}
							PropertyLib._AppProperties.AutoLogin = true;
							PropertyLib._AppProperties.OpenningList = openningList;
							PropertyLib.SaveProperty(PropertyLib._AppProperties);
						}
						Utility.OpenProcess(this.AppName);
					}
					else if (this.Click2Update)
					{
						Utility.ShowMsg("Hệ thống vừa thực hiện kiểm tra phiên bản và xác nhận Phiên bản bạn đang dùng là mới nhất!.\nMời bạn nhấn OK để tiếp tục làm việc", "Thông báo kiểm tra cập nhật phiên bản");
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004DA4 File Offset: 0x00002FA4
		public void InsertNewRow(DataRow dr, DataTable pv_SourceTable, ref DataTable pv_DS)
		{
			try
			{
				DataRow dataRow = pv_DS.NewRow();
				foreach (object obj in pv_SourceTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					dataRow[dataColumn.ColumnName] = dr[dataColumn.ColumnName];
				}
				pv_DS.Rows.Add(dataRow);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004E50 File Offset: 0x00003050
		private void Try2ReadApp()
		{
			try
			{
				string text = Application.StartupPath + "\\Startup.txt";
				if (File.Exists(text))
				{
					this.AppName = Application.StartupPath + "\\" + this.GetFirstValueFromFile(text);
				}
			}
			catch
			{
				this.AppName = Application.StartupPath + "\\HIS.exe";
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004EC8 File Offset: 0x000030C8
		private string GetFirstValueFromFile(string fileName)
		{
			string result;
			try
			{
				if (!File.Exists(fileName))
				{
					result = "";
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(fileName))
					{
						streamReader.ReadLine();
						object obj = streamReader.ReadLine();
						if (obj == null)
						{
							result = "";
						}
						else
						{
							result = obj.ToString().Trim();
						}
					}
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00004F58 File Offset: 0x00003158
		private void cmdHelp_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004F5C File Offset: 0x0000315C
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.fored2Close = true;
			if (Utility.AcceptQuestion("Bạn có thực sự muốn thoát khỏi chương trình?", "Xác nhận", true))
			{
				Application.Exit();
			}
			else
			{
				this.fored2Close = false;
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00004F98 File Offset: 0x00003198
		private void cmdLoadSysparams_Click(object sender, EventArgs e)
		{
			frm_Settings frm_Settings = new frm_Settings();
			Font menuFont = PropertyLib._AppProperties.MenuFont;
			frm_Settings.ShowDialog();
			if (this.IsFontChanged(menuFont, PropertyLib._AppProperties.MenuFont))
			{
				this.LoadMenu();
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004FE0 File Offset: 0x000031E0
		private bool IsFontChanged(Font f1, Font f2)
		{
			return f1.Name != f2.Name || f1.Size != f2.Size || f1.Style != f2.Style;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00005028 File Offset: 0x00003228
		private void frm_MainForm_new_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F12)
			{
				if (this.pnlHeader.Height == 0)
				{
					this.pnlHeader.Height = 38;
				}
				else
				{
					this.pnlHeader.Height = 0;
				}
				PropertyLib._AppProperties.AutoHideHeader = (this.pnlHeader.Height == 0);
				PropertyLib.SaveProperty(PropertyLib._AppProperties);
			}
			if (e.KeyCode == Keys.F11)
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn chuyển giao diện hiển thị về dạng " + ((globalVariables.sMenuStyle == "MENU") ? " giao diện hòm thư Outlook hay không?" : " menu truyền thống hay không?"), "Xác nhận chuyển giao diện", true))
				{
					if (globalVariables.sMenuStyle == "MENU")
					{
						globalVariables.sMenuStyle = "DOCKING";
						PropertyLib._AppProperties.MenuStype = 1;
					}
					else
					{
						if (this.pMain != null)
						{
							this.pMain.AutoHide = false;
						}
						globalVariables.sMenuStyle = "MENU";
						PropertyLib._AppProperties.MenuStype = 0;
					}
					PropertyLib.SaveProperty(PropertyLib._AppProperties);
					this.LoadMenu();
				}
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00005168 File Offset: 0x00003368
		private void InitLogs()
		{
			try
			{
				LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
				FileTarget fileTarget = new FileTarget();
				loggingConfiguration.AddTarget("file", fileTarget);
				fileTarget.FileName = "${basedir}/Mylogs/${date:format=yyyy}/${date:format=MM}/${date:format=dd}/${logger}.log";
				fileTarget.Layout = "${date:format=HH\\:mm\\:ss}|${threadid}|${level}|${logger}|${message}";
				loggingConfiguration.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, fileTarget));
				LogManager.Configuration = loggingConfiguration;
				this.log = LogManager.GetCurrentClassLogger();
			}
			catch
			{
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000051FC File Offset: 0x000033FC
		private void Try2ExitApp()
		{
			try
			{
				base.Close();
				base.Dispose();
				Application.Exit();
			}
			catch
			{
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00005238 File Offset: 0x00003438
		private void frm_MainForm_new_Load(object sender, EventArgs e)
		{
			try
			{
				this.LoadBackground();
				this.SetsyncDateTime();
				Utility.SetMsg(this.statusStrip1.Panels["lblTime"], "Bây giờ là: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
				this.ClearTab();
				this.LoadFormMain();
				if (!PropertyLib._AppProperties.AutoHideHeader)
				{
					this.pnlHeader.Height = 38;
				}
				else
				{
					this.pnlHeader.Height = 0;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000052EC File Offset: 0x000034EC
		private void SetsyncDateTime()
		{
			frm_MainForm_new.SystemTime systemTime = default(frm_MainForm_new.SystemTime);
			DateTime sysDateTime = new LoginService().GetSysDateTime();
			systemTime.DayOfWeek = (short)sysDateTime.DayOfWeek;
			systemTime.Year = (short)sysDateTime.Year;
			systemTime.Month = (short)sysDateTime.Month;
			systemTime.Day = (short)sysDateTime.Day;
			systemTime.Hour = (short)sysDateTime.Hour;
			systemTime.Minute = (short)sysDateTime.Minute;
			systemTime.Second = (short)sysDateTime.Second;
			frm_MainForm_new.SetLocalTime(ref systemTime);
		}

		// Token: 0x06000051 RID: 81
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool SetLocalTime(ref frm_MainForm_new.SystemTime theDateTime);

		// Token: 0x06000052 RID: 82
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern void GetLocalTime(ref frm_MainForm_new.SYSTEMTIME theDateTime);

		// Token: 0x06000053 RID: 83
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool SetSystemTime(ref frm_MainForm_new.SYSTEMTIME theDateTime);

		// Token: 0x06000054 RID: 84
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern void GetSystemTime(ref frm_MainForm_new.SYSTEMTIME theDateTime);

		// Token: 0x06000055 RID: 85 RVA: 0x00005380 File Offset: 0x00003580
		public void ClearTab()
		{
			try
			{
				Form[] mdiChildren = base.MdiChildren;
				foreach (Form form in mdiChildren)
				{
					form.Close();
					form.Dispose();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000053DC File Offset: 0x000035DC
		private void LoadBackground()
		{
			try
			{
				string text = "";
				string text2 = string.Format("{0}{1}Images{1}default.jpg", this.sPath, Path.DirectorySeparatorChar);
				if (File.Exists(text2))
				{
					text = text2;
				}
				text2 = string.Format("{0}{1}Images{1}default.png", this.sPath, Path.PathSeparator);
				if (File.Exists(text2))
				{
					text = text2;
				}
				text2 = string.Format("{0}{1}Images{1}default.bmp", this.sPath, Path.PathSeparator);
				if (File.Exists(text2))
				{
					text = text2;
				}
				if (!string.IsNullOrEmpty(text))
				{
					Image backgroundImage = Image.FromFile(text);
					this.BackgroundImage = backgroundImage;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000054A4 File Offset: 0x000036A4
		private void LoadFormMain()
		{
			try
			{
				this.isLoginFirstTime = false;
				if (!globalVariables.LoginSuceess)
				{
					this.CallLogin();
				}
				if (globalVariables.LoginSuceess)
				{
					this.v.ContainerControl = this;
					this.pnlHeader.Visible = true;
					base.IsMdiContainer = true;
					this.Text = THU_VIEN_CHUNG.Laygiatrithamsohethong("FORMTITLE", false);
					Application.DoEvents();
					this.SetInfor();
					this.LoadMenu();
					this.LoadBackground();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00005540 File Offset: 0x00003740
		private void LoadDataForm()
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00005544 File Offset: 0x00003744
		private void CallLogin()
		{
			Utility.WaitNow(this);
			Application.DoEvents();
			FrmLogin frmLogin = new FrmLogin();
			frmLogin.ShowDialog();
			Utility.DefaultNow(this);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005574 File Offset: 0x00003774
		private void SetInfor()
		{
			try
			{
				Utility.SetMsg(this.statusStrip1.Panels["lblHospital"], globalVariables.Branch_Name + " | Tuyến: " + THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TUYEN", "NONE", true));
				Utility.SetMsg(this.statusStrip1.Panels["lblUser"], globalVariables.UserName);
				Utility.SetMsg(this.statusStrip1.Panels["lblIP"], globalVariables.gv_strIPAddress);
				DmucKhoaphong dmucKhoaphong = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.Columns.MaKhoaphong).IsEqualTo(globalVariables.MA_KHOA_THIEN).ExecuteSingle<DmucKhoaphong>();
				if (dmucKhoaphong != null)
				{
					Utility.SetMsg(this.statusStrip1.Panels["lblDepartment"], string.Format("{0}-{1}", globalVariables.MA_KHOA_THIEN, dmucKhoaphong.TenKhoaphong));
				}
				else
				{
					Utility.SetMsg(this.statusStrip1.Panels["lblDepartment"], globalVariables.MA_KHOA_THIEN);
				}
				Utility.SetMsg(this.statusStrip1.Panels["lblCopyright"], THU_VIEN_CHUNG.Laygiatrithamsohethong("TEN_CONGTYPHANMEM", "COPYRIGHT © Công ty cổ phần CNTT VMS Việt Nam", false));
				this.label1.Text = THU_VIEN_CHUNG.Laygiatrithamsohethong("TEN_CONGTY_HIENTHI", "HỆ THỐNG QUẢN LÝ THÔNG TIN BỆNH VIỆN - VMS HIS", false);
				this.Text = THU_VIEN_CHUNG.Laygiatrithamsohethong("TEN_CONGTY_HIENTHI", "HỆ THỐNG QUẢN LÝ THÔNG TIN BỆNH VIỆN - VMS HIS", false);
				this.Text = globalVariables.FORMTITLE;
			}
			catch (Exception ex)
			{
				MessageBox.Show("SetInfor.-->Exception()" + ex.Message);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000572C File Offset: 0x0000392C
		private void LoadMenu()
		{
			string sMenuStyle = globalVariables.sMenuStyle;
			if (sMenuStyle != null)
			{
				if (sMenuStyle == "DOCKING")
				{
					this.LoadMenuStyleDocking();
					goto IL_41;
				}
				if (sMenuStyle == "MENU")
				{
					this.LoadMenuStyleNormal();
					goto IL_41;
				}
			}
			this.LoadMenuStyleNormal();
			IL_41:
			if (PropertyLib._AppProperties.AutoLogin)
			{
				this.AutoOpen(false);
				if (PropertyLib._AppProperties == null)
				{
					PropertyLib._AppProperties = PropertyLib.GetAppPropertiess();
				}
				PropertyLib._AppProperties.AutoLogin = true;
				PropertyLib._AppProperties.OpenningList = "";
				PropertyLib._AppProperties.AutoLogin = false;
				PropertyLib._AppProperties.CurrentOpenning = "-1";
				PropertyLib.SaveProperty(PropertyLib._AppProperties);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000057F4 File Offset: 0x000039F4
		private void LoadMenuStyleNormal()
		{
			try
			{
				this.pMain.Visible = false;
				this.menuStrip.Visible = true;
				this.menuStrip.Items.Clear();
				this.InitializeSystemControl();
				this.FindMenuChild(-2);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo menu hệ thống\n" + ex.Message);
			}
			finally
			{
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005880 File Offset: 0x00003A80
		private void AutoOpen(bool forced2Open)
		{
			try
			{
				if (PropertyLib._AppProperties.AutoOpen || forced2Open)
				{
					int num = Utility.Int32Dbnull(PropertyLib._AppProperties.CurrentOpenning, "-1");
					List<string> list = PropertyLib._AppProperties.OpenningList.Split(new char[]
					{
						','
					}).ToList<string>();
					if (!PropertyLib._AppProperties.OpenOnlyCurrent)
					{
						foreach (string str in list)
						{
							DataRow[] array = this.dtSysRoles.Select("iRoleID=" + str);
							if (array.Length > 0)
							{
								this.DisplaySingleFunction(array[0]);
							}
						}
					}
					if (num > 0)
					{
						DataRow[] array = this.dtSysRoles.Select("iRoleID=" + num);
						if (array.Length > 0)
						{
							this.DisplaySingleFunction(array[0]);
						}
					}
					UIMdiChildTab uimdiChildTab = this.v.FindMdiTab(this.dic[num.ToString()].Form);
					base.ActivateMdiChild(this.dic[num.ToString()].Form);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005A24 File Offset: 0x00003C24
		private void FindMenuChild(int Parent_ID)
		{
			this.dtSysRoles = SPs.SysGetroles(globalVariables.UserName, new int?(globalVariables.IsAdmin ? 1 : 0), globalVariables.Branch_ID).GetDataSet().Tables[0];
			DataRow[] array = this.dtSysRoles.Select("iParentRoleID=-2", "iOrder asc ");
			DataRow[] array2 = this.dtSysRoles.Select("PK_iID<>-1 AND PK_iID is not null", "iOrder asc ");
			foreach (DataRow dataRow in array)
			{
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
				toolStripMenuItem.Text = Utility.sDbnull(dataRow["sRoleName"], "");
				toolStripMenuItem.Name = Utility.sDbnull(dataRow["iRoleID"], "-1");
				toolStripMenuItem.ToolTipText = Utility.sDbnull(dataRow["sRoleName"], "");
				this.menuStrip.Items.Add(toolStripMenuItem);
				this.menuStrip.Font = PropertyLib._AppProperties.MenuFont;
				DataRow[] array4 = this.dtSysRoles.Select("iParentRoleID=" + Utility.sDbnull(dataRow["iRoleID"], "-1"), "iOrder asc ");
				this.AddChildMenu(toolStripMenuItem, Utility.Int32Dbnull(dataRow["iRoleID"], -1));
			}
			if (array2.Length <= 1)
			{
				if (array2.Length == 1)
				{
					this.isSingleFunction = true;
					this.DisplaySingleFunction(array2[0]);
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005BC8 File Offset: 0x00003DC8
		private void AddChildMenu(ToolStripMenuItem ParentMenuItem, int iRoleID)
		{
			DataRow[] array = this.dtSysRoles.Select("iParentRoleID=" + Utility.sDbnull(iRoleID), "iOrder asc ");
			foreach (DataRow dataRow in array)
			{
				ToolStripMenuItem parentMenuItem = this.CreateMenuChild(ParentMenuItem, dataRow);
				this.AddChildMenu(parentMenuItem, Utility.Int32Dbnull(dataRow["iRoleID"], -1));
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005C48 File Offset: 0x00003E48
		private ToolStripMenuItem CreateMenuChild(ToolStripMenuItem ParentMenuItem, DataRow drMenu)
		{
			int num = Utility.Int32Dbnull(drMenu["iRoleID"], -1);
			string text = Utility.sDbnull(drMenu["isTabView"], "0");
			string text2 = Utility.sDbnull(drMenu["sDLLName"], "");
			string text3 = Utility.sDbnull(drMenu["sFormName"], "");
			string text4 = Utility.sDbnull(drMenu["sParameterList"], "");
			string text5 = Utility.sDbnull(drMenu["sRoleName"], "");
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(text5);
			toolStripMenuItem.Text = text5.Trim().Replace("&", "");
			toolStripMenuItem.Tag = string.Concat(new object[]
			{
				text3,
				"#",
				text,
				"#",
				text4,
				"#",
				num
			});
			toolStripMenuItem.Name = string.Concat(new object[]
			{
				text2,
				"#",
				text5,
				"#",
				num
			});
			toolStripMenuItem.Font = PropertyLib._AppProperties.MenuFont;
			toolStripMenuItem.ForeColor = Color.Navy;
			toolStripMenuItem.ToolTipText = text5;
			toolStripMenuItem.ImageIndex = 2;
			ParentMenuItem.DropDownItems.Add(toolStripMenuItem);
			toolStripMenuItem.Click += this.objmenuStrip_Click;
			return toolStripMenuItem;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005E0C File Offset: 0x0000400C
		private void InitializeSystemControl()
		{
			this.SystemToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
			{
				this.cmdMenuLogin,
				this.ToolStripSeparator4,
				this.cmdMenuLogout,
				this.ToolStripSeparator1,
				this.cmdChangePassword,
				this.ToolStripSeparator3,
				this.cmdMenuDonVi_LamViec,
				this.ToolStripSeparator2,
				this.cmdMenuExit
			});
			this.SystemToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[0]);
			this.SystemToolStripMenuItem.Text = "Hệ thống";
			this.SystemToolStripMenuItem.ToolTipText = "Cấu hình hệ thống";
			this.cmdMenuLogin.ImageIndex = 0;
			this.cmdMenuLogin.Name = "LoginToolStripMenuItem";
			this.cmdMenuLogin.Size = new Size(231, 22);
			this.cmdMenuLogin.Text = "Đăng &nhập";
			this.cmdMenuLogin.Click += this.cmdLoginMenuItem_Click;
			this.cmdMenuLogout.ImageIndex = 1;
			this.cmdMenuLogout.Name = "LogoutToolStripMenuItem";
			this.cmdMenuLogout.Size = new Size(231, 22);
			this.cmdMenuLogout.Text = "Đăng &xuất";
			this.cmdMenuLogout.Click += this.cmdMenuLogout_Click;
			this.ToolStripSeparator1.Name = "ToolStripSeparator1";
			this.ToolStripSeparator1.Size = new Size(228, 6);
			this.cmdChangePassword.ImageIndex = 2;
			this.cmdChangePassword.Name = "thayĐổiMậtKhẩuToolStripMenuItem";
			this.cmdChangePassword.Size = new Size(231, 22);
			this.cmdChangePassword.Text = "Thay đổi mật khẩu";
			this.cmdChangePassword.Click += this.cmdChangePasswordMenuItem_Click;
			this.ToolStripSeparator3.Name = "ToolStripSeparator3";
			this.ToolStripSeparator3.Size = new Size(228, 6);
			this.cmdMenuDonVi_LamViec.ImageIndex = 3;
			this.cmdMenuDonVi_LamViec.Name = "cmdDonVi_LamViec";
			this.cmdMenuDonVi_LamViec.Size = new Size(231, 22);
			this.cmdMenuDonVi_LamViec.Text = "&Đơn vị làm việc";
			this.cmdMenuDonVi_LamViec.Click += this.cmdDonVi_LamViec_Click;
			this.ToolStripSeparator2.Name = "ToolStripSeparator2";
			this.ToolStripSeparator2.Size = new Size(228, 6);
			this.cmdMenuExit.ImageIndex = 4;
			this.cmdMenuExit.Name = "ExitToolStripMenuItem";
			this.cmdMenuExit.ShortcutKeys = (Keys)131140;
			this.cmdMenuExit.Size = new Size(231, 22);
			this.cmdMenuExit.Text = "Thoát";
			this.cmdMenuExit.Click += this.cmdExitMenuItem_Click;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00006124 File Offset: 0x00004324
		private void LoadMenuStyleDocking()
		{
			try
			{
				this.pMain.Visible = true;
				this.menuStrip.Items.Clear();
				this.menuStrip.Visible = false;
				this.pMain.AutoHide = true;
				this.pMain.SuspendLayout();
				this.v.ImageList = this.imageList1;
				this.dtSysRoles = SPs.SysGetroles(globalVariables.UserName, new int?(globalVariables.IsAdmin ? 1 : 0), globalVariables.Branch_ID).GetDataSet().Tables[0];
				this.pMain.Panels.Clear();
				DataRow[] array = this.dtSysRoles.Select("iParentRoleID=-2", "iOrder asc ");
				List<UIPanel> list = new List<UIPanel>();
				DataRow[] array2 = this.dtSysRoles.Select("PK_iID<>-1 AND PK_iID is not null", "iOrder asc ");
				foreach (DataRow dataRow in array)
				{
					TreeView treeView = new TreeView();
					treeView.FullRowSelect = true;
					treeView.ImageList = this.imageList;
					treeView.Dock = DockStyle.Fill;
					treeView.ImageIndex = 2;
					treeView.AutoSize = true;
					treeView.HideSelection = false;
					treeView.MouseDown += this.objTreeView_MouseDown;
					treeView.DoubleClick += this.objTreeView_DoubleClick;
					treeView.Click += this.objTreeView_Click;
					treeView.AfterSelect += this.objTreeView_AfterSelect;
					UIPanel uipanel = new UIPanel();
					uipanel.InnerContainer = new UIPanelInnerContainer
					{
						Controls = 
						{
							treeView
						}
					};
					uipanel.Location = new Point(0, 0);
					uipanel.Name = Utility.sDbnull(dataRow["iRoleID"], "");
					uipanel.Size = new Size(196, 429);
					uipanel.TabIndex = Utility.Int32Dbnull(dataRow["iOrder"], -1);
					uipanel.Text = Utility.sDbnull(dataRow["sRoleName"], "Không xác định");
					uipanel.ImageIndex = 3;
					uipanel.LargeImageIndex = 2;
					uipanel.Font = new Font("Tahoma", 10f, FontStyle.Bold);
					DataRow[] array4 = this.dtSysRoles.Select("iParentRoleID=" + Utility.sDbnull(dataRow["iRoleID"], "-1"), "iOrder asc ");
					foreach (DataRow dataRow2 in array4)
					{
						TreeNode parentNode = this.AddNewTreeNode(treeView, null, dataRow2);
						this.CreateChildNode(treeView, parentNode, Utility.Int32Dbnull(dataRow2["iRoleID"], -1));
					}
					this.pMain.Panels.Add(uipanel);
				}
				if (array2.Length > 1)
				{
					this.pMain.AutoHide = false;
				}
				else if (array2.Length == 1)
				{
					this.v.DefaultPanelSettings.CloseButtonVisible = false;
					this.pMain.AutoHide = false;
					this.isSingleFunction = true;
					this.DisplaySingleFunction(array2[0]);
				}
				if (this.isSingleFunction)
				{
					this.pMain.AutoHide = true;
				}
			}
			catch
			{
			}
			finally
			{
				this.pMain.ResumeLayout();
				this.v.VisualStyle = PropertyLib._AppProperties._PanelVisualStyle;
				this.statusStrip1.VisualStyle = PropertyLib._AppProperties._StatusVisualStyle;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00006524 File Offset: 0x00004724
		private void CreateChildNode(TreeView treeView, TreeNode parentNode, int ParentRoleID)
		{
			DataRow[] array = this.dtSysRoles.Select("iParentRoleID=" + Utility.sDbnull(ParentRoleID), "iOrder asc ");
			foreach (DataRow dataRow in array)
			{
				TreeNode parentNode2 = this.AddNewTreeNode(treeView, parentNode, dataRow);
				this.CreateChildNode(treeView, parentNode2, Utility.Int32Dbnull(dataRow["iRoleID"], -1));
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000065A4 File Offset: 0x000047A4
		private TreeNode AddNewTreeNode(TreeView objTreeView, TreeNode objParentTreeNode, DataRow drItems)
		{
			int num = Utility.Int32Dbnull(drItems["iRoleID"], -1);
			string text = Utility.sDbnull(drItems["sDLLName"], "");
			string text2 = Utility.sDbnull(drItems["sFormName"], "");
			string text3 = Utility.sDbnull(drItems["sParameterList"], "");
			string text4 = Utility.sDbnull(drItems["sRoleName"], "");
			TreeNode treeNode = new TreeNode(text4);
			treeNode.Text = text4.Trim().Replace("&", "");
			treeNode.Tag = string.Concat(new object[]
			{
				text2,
				"#",
				Utility.sDbnull(drItems["isTabView"], "0"),
				"#",
				text3,
				"#",
				num
			});
			treeNode.Name = string.Concat(new object[]
			{
				text,
				"#",
				text4,
				"#",
				num
			});
			treeNode.NodeFont = new Font("Tahoma", 9f, FontStyle.Regular);
			treeNode.ForeColor = Color.Navy;
			treeNode.ToolTipText = text4;
			treeNode.ImageIndex = 2;
			if (objParentTreeNode == null)
			{
				objTreeView.Nodes.Add(treeNode);
			}
			else
			{
				objParentTreeNode.Nodes.Add(treeNode);
			}
			return treeNode;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00006770 File Offset: 0x00004970
		private void DisplaySingleFunction(DataRow drSingle)
		{
			int num = Utility.Int32Dbnull(drSingle["iRoleID"], -1);
			string text = Utility.sDbnull(drSingle["isTabView"], "0");
			string text2 = Utility.sDbnull(drSingle["sDLLName"], "");
			string text3 = Utility.sDbnull(drSingle["sFormName"], "");
			string text4 = Utility.sDbnull(drSingle["sParameterList"], "");
			string text5 = Utility.sDbnull(drSingle["sRoleName"], "");
			string text6 = string.Concat(new object[]
			{
				text3,
				"#",
				text,
				"#",
				text4,
				"#",
				num
			});
			string text7 = string.Concat(new object[]
			{
				text2,
				"#",
				text5,
				"#",
				num
			});
			string[] array = text6.Split(new char[]
			{
				'#'
			});
			string text8 = array[0];
			string[] array2 = text7.Split(new char[]
			{
				'#'
			});
			string path = Application.StartupPath + "\\" + array2[0] + ".DLL";
			string text9 = array[3];
			if (File.Exists(path))
			{
				if (Utility.Int32Dbnull(array2[2], -1) > -1)
				{
					new Delete().From(SysScreen.Schema).Where(SysScreen.Columns.UserId).IsEqualTo(globalVariables.UserName).And(SysScreen.Columns.RoleId).IsEqualTo(Utility.Int32Dbnull(array2[2], -1)).Execute();
					SysScreen.Insert(new int?(Utility.Int32Dbnull(array2[2], -1)), globalVariables.UserName, new DateTime?(DateTime.Now));
				}
				Assembly assembly = Assembly.LoadFile(path);
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					if (type.Name.ToUpper() == text8.ToUpper())
					{
						if (!this.ExistsObject(array2[1]))
						{
							if (string.IsNullOrEmpty(text4))
							{
								object obj = new DynamicInitializer().NewInstance(type);
								Form form = obj as Form;
								if (form != null)
								{
									if (!this.dic.ContainsKey(text9))
									{
										form.Tag = text9;
										if (text.Equals("1"))
										{
											form.MdiParent = this;
										}
										form.Text = text5;
										form.ShowIcon = false;
										form.ShowInTaskbar = false;
										if (text.Equals("1"))
										{
											form.Show();
										}
										else
										{
											form.ShowDialog();
										}
									}
									if (this.dic.ContainsKey(text9))
									{
										UIMdiChildTab uimdiChildTab = this.v.FindMdiTab(this.dic[text9].Form);
										base.ActivateMdiChild(this.dic[text9].Form);
										globalVariables.FunctionID = Utility.Int32Dbnull(this.dic[text9].Form.Tag, -1);
										globalVariables.FunctionName = this.dic[text9].Text;
									}
								}
							}
							else
							{
								object obj = new DynamicInitializer().CreateInstance(type, new object[]
								{
									text4
								});
								Form form = obj as Form;
								if (form != null)
								{
									if (!this.dic.ContainsKey(text9))
									{
										form.Tag = text9;
										if (text.Equals("1"))
										{
											form.MdiParent = this;
										}
										form.Text = text5;
										form.ShowIcon = false;
										form.ShowInTaskbar = false;
										if (text.Equals("1"))
										{
											form.Show();
										}
										else
										{
											form.ShowDialog();
										}
									}
									else if (this.dic.ContainsKey(text9))
									{
										UIMdiChildTab uimdiChildTab = this.v.FindMdiTab(this.dic[text9].Form);
										base.ActivateMdiChild(this.dic[text9].Form);
										globalVariables.FunctionID = Utility.Int32Dbnull(this.dic[text9].Form.Tag, -1);
										globalVariables.FunctionName = this.dic[text9].Text;
									}
								}
							}
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00006CB4 File Offset: 0x00004EB4
		private void objTreeView_AfterSelect(object sender, TreeViewEventArgs e)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006CB8 File Offset: 0x00004EB8
		private void objTreeView_MouseDown(object sender, MouseEventArgs e)
		{
			TreeView treeView = (TreeView)sender;
			if (treeView.SelectedNode == null || !treeView.SelectedNode.Equals(treeView.GetNodeAt(e.X, e.Y)))
			{
				treeView.SelectedNode = treeView.GetNodeAt(e.X, e.Y);
			}
			if (e.Button == MouseButtons.Left)
			{
				if (PropertyLib._AppProperties.Click)
				{
					try
					{
						Utility.WaitNow(this);
						TreeNode selectedNode = treeView.SelectedNode;
						string[] array = selectedNode.Tag.ToString().Split(new char[]
						{
							'#'
						});
						string text = array[0];
						string text2 = array[1];
						string text3 = array[2];
						string[] array2 = selectedNode.Name.Split(new char[]
						{
							'#'
						});
						string path = Application.StartupPath + "\\" + array2[0] + ".DLL";
						string text4 = array[3];
						if (File.Exists(path))
						{
							if (Utility.Int32Dbnull(array2[2], -1) > -1)
							{
								new Delete().From(SysScreen.Schema).Where(SysScreen.Columns.UserId).IsEqualTo(globalVariables.UserName).And(SysScreen.Columns.RoleId).IsEqualTo(Utility.Int32Dbnull(array2[2], -1)).Execute();
								SysScreen.Insert(new int?(Utility.Int32Dbnull(array2[2], -1)), globalVariables.UserName, new DateTime?(DateTime.Now));
							}
							Assembly assembly = Assembly.LoadFile(path);
							Type[] types = assembly.GetTypes();
							foreach (Type type in types)
							{
								if (type.Name.ToUpper() == text.ToUpper())
								{
									if (!this.ExistsObject(array2[1]))
									{
										if (string.IsNullOrEmpty(text3))
										{
											object obj = new DynamicInitializer().NewInstance(type);
											Form form = obj as Form;
											if (form != null)
											{
												if (!this.dic.ContainsKey(text4))
												{
													form.Tag = text4;
													if (text2.Equals("1"))
													{
														form.MdiParent = this;
													}
													form.ShowInTaskbar = false;
													form.ShowIcon = false;
													form.Text = selectedNode.Text;
													if (text2.Equals("1"))
													{
														form.Show();
													}
													else
													{
														form.ShowDialog();
													}
												}
												if (this.dic.ContainsKey(text4))
												{
													UIMdiChildTab uimdiChildTab = this.v.FindMdiTab(this.dic[text4].Form);
													base.ActivateMdiChild(this.dic[text4].Form);
													globalVariables.FunctionID = Utility.Int32Dbnull(this.dic[text4].Form.Tag, -1);
													globalVariables.FunctionName = this.dic[text4].Text;
												}
											}
										}
										else
										{
											object obj = new DynamicInitializer().CreateInstance(type, new object[]
											{
												text3
											});
											Form form = obj as Form;
											if (form != null)
											{
												if (!this.dic.ContainsKey(text4))
												{
													form.Tag = text4;
													if (text2.Equals("1"))
													{
														form.MdiParent = this;
													}
													form.Text = selectedNode.Text;
													form.ShowIcon = false;
													form.ShowInTaskbar = false;
													if (text2.Equals("1"))
													{
														form.Show();
													}
													else
													{
														form.ShowDialog();
													}
												}
												else if (this.dic.ContainsKey(text4))
												{
													UIMdiChildTab uimdiChildTab = this.v.FindMdiTab(this.dic[text4].Form);
													base.ActivateMdiChild(this.dic[text4].Form);
													globalVariables.FunctionID = Utility.Int32Dbnull(this.dic[text4].Form.Tag, -1);
													globalVariables.FunctionName = this.dic[text4].Text;
												}
											}
										}
										break;
									}
								}
							}
						}
					}
					catch
					{
						Utility.DefaultNow(this);
					}
					finally
					{
						Utility.DefaultNow(this);
					}
				}
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000071D8 File Offset: 0x000053D8
		private void objTreeView_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000071DC File Offset: 0x000053DC
		private void CallForm(string pv_sDLLName, string pv_sAssemblyName, string gv_sAnnouncement)
		{
			if (!(pv_sAssemblyName == "-1"))
			{
				string text = Application.StartupPath + string.Format("\\{0}.dll", pv_sAssemblyName);
				if (File.Exists(text))
				{
					MessageBox.Show("Không tồn tại phân hệ " + pv_sDLLName + ".DLL", gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					Assembly pv_objAss = Assembly.LoadFrom(Application.StartupPath + "\\CommonLibrary.DLL");
					Utility.LoadParamsValues(pv_objAss);
					Assembly assembly = Assembly.LoadFrom(Application.StartupPath + string.Format("\\{0}.DLL", pv_sDLLName));
					Assembly assembly2 = Assembly.LoadFrom(text);
					Type type = assembly2.GetType(Application.StartupPath + string.Format("\\{0}.DLL", pv_sDLLName));
					Form form = (Form)Activator.CreateInstance(type);
					form.ShowDialog();
				}
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000072BC File Offset: 0x000054BC
		private void cmdLogin_Click(object sender, EventArgs e)
		{
			FrmLogin frmLogin = new FrmLogin();
			frmLogin.BlnRelogin = !this.isLoginFirstTime;
			frmLogin.ShowDialog();
			if (!frmLogin.BCancel)
			{
				if (globalVariables.LoginSuceess)
				{
					this.ClearTab();
					this.LoadFormMain();
				}
			}
			else if (!this.isLoginFirstTime)
			{
				globalVariables.LoginSuceess = true;
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00007320 File Offset: 0x00005520
		private void cmdMenuLogout_Click(object sender, EventArgs e)
		{
			if (Utility.AcceptQuestion("Bạn muốn thoát chương trình đang chạy không ?", "Thông báo", true))
			{
				Application.Exit();
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00007350 File Offset: 0x00005550
		private void objTreeView_DoubleClick(object sender, EventArgs eventArgs)
		{
			if (!PropertyLib._AppProperties.Click)
			{
				TreeView treeView = (TreeView)sender;
				try
				{
					Utility.WaitNow(this);
					TreeNode selectedNode = treeView.SelectedNode;
					string[] array = selectedNode.Tag.ToString().Split(new char[]
					{
						'#'
					});
					string text = array[0];
					string text2 = array[1];
					string text3 = array[2];
					string[] array2 = selectedNode.Name.Split(new char[]
					{
						'#'
					});
					string path = Application.StartupPath + "\\" + array2[0] + ".DLL";
					string text4 = array[3];
					if (File.Exists(path))
					{
						if (Utility.Int32Dbnull(array2[2], -1) > -1)
						{
							new Delete().From(SysScreen.Schema).Where(SysScreen.Columns.UserId).IsEqualTo(globalVariables.UserName).And(SysScreen.Columns.RoleId).IsEqualTo(Utility.Int32Dbnull(array2[2], -1)).Execute();
							SysScreen.Insert(new int?(Utility.Int32Dbnull(array2[2], -1)), globalVariables.UserName, new DateTime?(DateTime.Now));
						}
						Assembly assembly = Assembly.LoadFile(path);
						Type[] types = assembly.GetTypes();
						foreach (Type type in types)
						{
							if (type.Name.ToUpper() == text.ToUpper())
							{
								if (!this.ExistsObject(array2[1]))
								{
									if (string.IsNullOrEmpty(text3))
									{
										object obj = new DynamicInitializer().NewInstance(type);
										Form form = obj as Form;
										if (form != null)
										{
											if (!this.dic.ContainsKey(text4))
											{
												form.Tag = text4;
												if (text2.Equals("1"))
												{
													form.MdiParent = this;
												}
												form.ShowInTaskbar = false;
												form.ShowIcon = false;
												form.Text = selectedNode.Text;
												if (text2.Equals("1"))
												{
													form.Show();
												}
												else
												{
													form.ShowDialog();
												}
											}
											if (this.dic.ContainsKey(text4))
											{
												UIMdiChildTab uimdiChildTab = this.v.FindMdiTab(this.dic[text4].Form);
												base.ActivateMdiChild(this.dic[text4].Form);
												globalVariables.FunctionID = Utility.Int32Dbnull(this.dic[text4].Form.Tag, -1);
												globalVariables.FunctionName = this.dic[text4].Text;
											}
										}
									}
									else
									{
										object obj = new DynamicInitializer().CreateInstance(type, new object[]
										{
											text3
										});
										Form form = obj as Form;
										if (form != null)
										{
											if (!this.dic.ContainsKey(text4))
											{
												form.Tag = text4;
												if (text2.Equals("1"))
												{
													form.MdiParent = this;
												}
												form.Text = selectedNode.Text;
												form.ShowIcon = false;
												form.ShowInTaskbar = false;
												if (text2.Equals("1"))
												{
													form.Show();
												}
												else
												{
													form.ShowDialog();
												}
											}
											else if (this.dic.ContainsKey(text4))
											{
												UIMdiChildTab uimdiChildTab = this.v.FindMdiTab(this.dic[text4].Form);
												base.ActivateMdiChild(this.dic[text4].Form);
												globalVariables.FunctionID = Utility.Int32Dbnull(this.dic[text4].Form.Tag, -1);
												globalVariables.FunctionName = this.dic[text4].Text;
											}
										}
									}
									break;
								}
							}
						}
					}
				}
				catch
				{
					Utility.DefaultNow(this);
				}
				finally
				{
					Utility.DefaultNow(this);
				}
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00007814 File Offset: 0x00005A14
		private void objmenuStrip_Click(object sender, EventArgs eventArgs)
		{
			try
			{
				Utility.WaitNow(this);
				ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
				string[] array = toolStripMenuItem.Tag.ToString().Split(new char[]
				{
					'#'
				});
				string text = array[0];
				string text2 = array[1];
				string text3 = array[2];
				string[] array2 = toolStripMenuItem.Name.Split(new char[]
				{
					'#'
				});
				string path = Application.StartupPath + "\\" + array2[0] + ".DLL";
				string text4 = array[3];
				if (File.Exists(path))
				{
					if (Utility.Int32Dbnull(array2[2], -1) > -1)
					{
						new Delete().From(SysScreen.Schema).Where(SysScreen.Columns.UserId).IsEqualTo(globalVariables.UserName).And(SysScreen.Columns.RoleId).IsEqualTo(Utility.Int32Dbnull(array2[2], -1)).Execute();
						SysScreen.Insert(new int?(Utility.Int32Dbnull(array2[2], -1)), globalVariables.UserName, new DateTime?(DateTime.Now));
					}
					Assembly assembly = Assembly.LoadFile(path);
					Type[] types = assembly.GetTypes();
					foreach (Type type in types)
					{
						if (type.Name.ToUpper() == text.ToUpper())
						{
							if (!this.ExistsObject(array2[1]))
							{
								if (string.IsNullOrEmpty(text3))
								{
									object obj = new DynamicInitializer().NewInstance(type);
									Form form = obj as Form;
									if (form != null)
									{
										if (!this.dic.ContainsKey(text4))
										{
											form.Tag = text4;
											if (text2.Equals("1"))
											{
												form.MdiParent = this;
											}
											form.Text = toolStripMenuItem.Text;
											form.ShowIcon = false;
											form.ShowInTaskbar = false;
											if (text2.Equals("1"))
											{
												form.Show();
											}
											else
											{
												form.ShowDialog();
											}
										}
										UIMdiChildTab uimdiChildTab = this.v.FindMdiTab(this.dic[text4].Form);
										Form form2 = this.dic[text4].Form;
										base.ActivateMdiChild(this.dic[text4].Form);
										globalVariables.FunctionID = Utility.Int32Dbnull(text4, -1);
										globalVariables.FunctionName = this.dic[text4].Text;
									}
								}
								else
								{
									object obj = new DynamicInitializer().CreateInstance(type, new object[]
									{
										text3
									});
									Form form = obj as Form;
									if (form != null)
									{
										if (!this.dic.ContainsKey(text4))
										{
											form.Tag = text4;
											if (text2.Equals("1"))
											{
												form.MdiParent = this;
											}
											form.Text = toolStripMenuItem.Text;
											form.ShowIcon = false;
											form.ShowInTaskbar = false;
											if (text2.Equals("1"))
											{
												form.Show();
											}
											else
											{
												form.ShowDialog();
											}
										}
										else
										{
											base.ActivateMdiChild(this.dic[text4].Form);
											Form form2 = this.dic[text4].Form;
											base.ActivateMdiChild(this.dic[text4].Form);
											globalVariables.FunctionID = Utility.Int32Dbnull(text4, -1);
											globalVariables.FunctionName = this.dic[text4].Text;
										}
									}
								}
								break;
							}
						}
					}
				}
			}
			catch
			{
				Utility.DefaultNow(this);
				Utility.ShowMsgBox("Lỗi không thể khởi động được Form");
			}
			finally
			{
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00007C84 File Offset: 0x00005E84
		public bool ExistsObject(string sFormName)
		{
			bool result = false;
			for (int i = 0; i <= base.MdiChildren.Length - 1; i++)
			{
				Form form = base.MdiChildren[i];
				if (form.Name == sFormName)
				{
					form.Activate();
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00007CE3 File Offset: 0x00005EE3
		private void frm_MainForm_new_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00007CE6 File Offset: 0x00005EE6
		private void ntfSystemInfo_DoubleClick(object sender, EventArgs e)
		{
			base.Show();
			this.ntfSystemInfo.Visible = false;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00007D00 File Offset: 0x00005F00
		private void cmdChangePass_Click(object sender, EventArgs e)
		{
			frm_ChangePass frm_ChangePass = new frm_ChangePass();
			frm_ChangePass.ShowDialog();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00007D1B File Offset: 0x00005F1B
		private void PanelManager_PanelAutoHideChanged(object sender, PanelActionEventArgs e)
		{
			this.WriteHideForm();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00007D28 File Offset: 0x00005F28
		private void WriteHideForm()
		{
			if (File.Exists(this.sFileName))
			{
				File.WriteAllText(this.sFileName, this.pMain.AutoHide ? "1" : "0");
			}
			else
			{
				File.WriteAllText(this.sFileName, this.pMain.AutoHide ? "1" : "0");
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00007D9A File Offset: 0x00005F9A
		private void StatusBar_PanelClick(object sender, StatusBarEventArgs e)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00007D9D File Offset: 0x00005F9D
		private void cmdManHinhGhiNho_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00007DA0 File Offset: 0x00005FA0
		private void IntialDateTime()
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007DA4 File Offset: 0x00005FA4
		private void cmdNoiDKBD_Click(object sender, EventArgs e)
		{
			frm_DonVi_LamViec frm_DonVi_LamViec = new frm_DonVi_LamViec();
			frm_DonVi_LamViec.ShowDialog();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00007DC0 File Offset: 0x00005FC0
		private void cmdLogout_Click(object sender, EventArgs e)
		{
			if (Utility.AcceptQuestion("Bạn muốn thoát chương trình đang chạy không ?", "Thông báo", true))
			{
				Application.Exit();
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00007DF0 File Offset: 0x00005FF0
		private void PanelManager_MdiTabCreated(object sender, MdiTabEventArgs e)
		{
			PropertyLib._AppProperties.CurrentOpenning = Utility.sDbnull(e.Tab.Form.Tag, "-1");
			globalVariables.FunctionID = Utility.Int32Dbnull(e.Tab.Form.Tag, -1);
			globalVariables.FunctionName = e.Tab.Text;
			if (!this.lstTab.Contains(e.Tab.Form.Tag.ToString()))
			{
				this.lstTab.Add(e.Tab.Form.Tag.ToString());
			}
			if (!this.dic.ContainsKey(e.Tab.Form.Tag.ToString()))
			{
				this.dic.Add(e.Tab.Form.Tag.ToString(), e.Tab);
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00007EE4 File Offset: 0x000060E4
		private void PanelManager_MdiTabClosed(object sender, MdiTabClosedEventArgs e)
		{
			if (this.lstTab.Contains(e.Tab.Form.Tag.ToString()))
			{
				this.lstTab.Remove(e.Tab.Form.Tag.ToString());
			}
			if (this.dic.ContainsKey(e.Tab.Form.Tag.ToString()))
			{
				this.dic.Remove(e.Tab.Form.Tag.ToString());
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00007F84 File Offset: 0x00006184
		private void PanelManager_MdiTabClick(object sender, MdiTabEventArgs e)
		{
			try
			{
				PropertyLib._AppProperties.CurrentOpenning = Utility.sDbnull(e.Tab.Form.Tag, "-1");
				globalVariables.FunctionID = Utility.Int32Dbnull(e.Tab.Form.Tag, -1);
				globalVariables.FunctionName = e.Tab.Text;
			}
			catch
			{
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00008004 File Offset: 0x00006204
		private void cmdrelogin_Click(object sender, EventArgs e)
		{
			FrmLogin frmLogin = new FrmLogin();
			frmLogin.BlnRelogin = !this.isLoginFirstTime;
			frmLogin.ShowDialog();
			if (!frmLogin.BCancel)
			{
				if (globalVariables.LoginSuceess)
				{
					this.ClearTab();
					this.LoadFormMain();
				}
			}
			else if (!this.isLoginFirstTime)
			{
				globalVariables.LoginSuceess = true;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00008068 File Offset: 0x00006268
		private void cmdChangePWD_Click(object sender, EventArgs e)
		{
			frm_ChangePass frm_ChangePass = new frm_ChangePass();
			frm_ChangePass.ShowDialog();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00008084 File Offset: 0x00006284
		private void timer1_Tick(object sender, EventArgs e)
		{
			try
			{
				this._timeCount += 1000;
				if (this._timeCount == 60000)
				{
					this._timeCount = 0;
					globalVariables.SysDate = THU_VIEN_CHUNG.GetSysDateTime();
				}
				Utility.SetMsg(this.statusStrip1.Panels["lblTime"], "Bây giờ là: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000811C File Offset: 0x0000631C
		private void cmdDonVi_LamViec_Click(object sender, EventArgs e)
		{
			frm_DonVi_LamViec frm_DonVi_LamViec = new frm_DonVi_LamViec();
			frm_DonVi_LamViec.ShowDialog();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00008138 File Offset: 0x00006338
		private void cmdExitMenuItem_Click(object sender, EventArgs e)
		{
			if (Utility.AcceptQuestion("Bạn có muốn thoát khỏi chương trình không ?", "Thông báo", true))
			{
				Application.Exit();
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00008168 File Offset: 0x00006368
		private void cmdLoginMenuItem_Click(object sender, EventArgs e)
		{
			FrmLogin frmLogin = new FrmLogin();
			frmLogin.ShowDialog();
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00008184 File Offset: 0x00006384
		private void cmdChangePasswordMenuItem_Click(object sender, EventArgs e)
		{
			frm_ChangePass frm_ChangePass = new frm_ChangePass();
			frm_ChangePass.ShowDialog();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000819F File Offset: 0x0000639F
		private void lblupdateVersion_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.Click2Update = true;
			this.CheckVersion();
			this.Click2Update = false;
		}

		// Token: 0x0400001B RID: 27
		private readonly Dictionary<string, UIMdiChildTab> dic = new Dictionary<string, UIMdiChildTab>();

		// Token: 0x0400001C RID: 28
		private readonly List<string> lstTab = new List<string>();

		// Token: 0x0400001D RID: 29
		private readonly string sPath = Application.StartupPath;

		// Token: 0x0400001E RID: 30
		private string AppName = Application.StartupPath + "\\UpdateVer.exe";

		// Token: 0x0400001F RID: 31
		private bool Click2Update;

		// Token: 0x04000020 RID: 32
		private int _timeCount;

		// Token: 0x04000021 RID: 33
		private bool b_Hasloaded = false;

		// Token: 0x04000022 RID: 34
		private DataTable dtSysRoles = new DataTable();

		// Token: 0x04000023 RID: 35
		private bool fored2Close;

		// Token: 0x04000024 RID: 36
		private bool isLoginFirstTime = true;

		// Token: 0x04000025 RID: 37
		private bool isSingleFunction;

		// Token: 0x04000026 RID: 38
		private Logger log;

		// Token: 0x04000027 RID: 39
		private string sFileName = "File_Config/autoHie.txt";

		// Token: 0x04000028 RID: 40
		private string sFileNameScreen = Application.StartupPath + "/File_Config/defaultscreen.txt";

		// Token: 0x04000029 RID: 41
		private Thread t = null;

		// Token: 0x0400002A RID: 42
		private Thread t1 = null;

		// Token: 0x0400002B RID: 43
		private readonly ToolStripMenuItem SystemToolStripMenuItem = new ToolStripMenuItem();

		// Token: 0x0400002C RID: 44
		private readonly ToolStripSeparator ToolStripSeparator1 = new ToolStripSeparator();

		// Token: 0x0400002D RID: 45
		private readonly ToolStripSeparator ToolStripSeparator2 = new ToolStripSeparator();

		// Token: 0x0400002E RID: 46
		private readonly ToolStripSeparator ToolStripSeparator3 = new ToolStripSeparator();

		// Token: 0x0400002F RID: 47
		private readonly ToolStripSeparator ToolStripSeparator4 = new ToolStripSeparator();

		// Token: 0x04000030 RID: 48
		private readonly ToolStripMenuItem cmdChangePassword = new ToolStripMenuItem();

		// Token: 0x04000031 RID: 49
		private readonly ToolStripMenuItem cmdMenuDonVi_LamViec = new ToolStripMenuItem();

		// Token: 0x04000032 RID: 50
		private readonly ToolStripMenuItem cmdMenuExit = new ToolStripMenuItem();

		// Token: 0x04000033 RID: 51
		private readonly ToolStripMenuItem cmdMenuLogin = new ToolStripMenuItem();

		// Token: 0x04000034 RID: 52
		private readonly ToolStripMenuItem cmdMenuLogout = new ToolStripMenuItem();

		// Token: 0x0200000B RID: 11
		public struct SYSTEMTIME
		{
			// Token: 0x04000053 RID: 83
			public ushort wDay;

			// Token: 0x04000054 RID: 84
			public ushort wDayOfWeek;

			// Token: 0x04000055 RID: 85
			public ushort wHour;

			// Token: 0x04000056 RID: 86
			public ushort wMilliseconds;

			// Token: 0x04000057 RID: 87
			public ushort wMinute;

			// Token: 0x04000058 RID: 88
			public ushort wMonth;

			// Token: 0x04000059 RID: 89
			public ushort wSecond;

			// Token: 0x0400005A RID: 90
			public ushort wYear;
		}

		// Token: 0x0200000C RID: 12
		public struct SystemTime
		{
			// Token: 0x0400005B RID: 91
			public short Day;

			// Token: 0x0400005C RID: 92
			public short DayOfWeek;

			// Token: 0x0400005D RID: 93
			public short Hour;

			// Token: 0x0400005E RID: 94
			public short Millisecond;

			// Token: 0x0400005F RID: 95
			public short Minute;

			// Token: 0x04000060 RID: 96
			public short Month;

			// Token: 0x04000061 RID: 97
			public short Second;

			// Token: 0x04000062 RID: 98
			public short Year;
		}
	}
}
