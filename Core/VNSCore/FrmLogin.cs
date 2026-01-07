using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using CIS.CoreApp;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using SubSonic;
using VNS.Core.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppLogger;
using VNS.Libs.AppType;
using VNS.Libs.AppUI;
using VNS.Properties;
using VNS.UCs;

namespace VNSCore
{
	// Token: 0x02000014 RID: 20
	public partial class FrmLogin : Form
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x0000BDF4 File Offset: 0x00009FF4
		public FrmLogin()
		{
			this.InitializeComponent();
			this.cmdSettings.Click += this.cmdSettings_Click;
			this.txtUserName.LostFocus += this.txtUserName_LostFocus;
			this.cbogiaodien.SelectedIndex = ((globalVariables.sMenuStyle == "MENU") ? 0 : 1);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000BE84 File Offset: 0x0000A084
		private void cmdSettings_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._ConfigProperties)
			{
				TopMost = true
			};
			frm_Properties.ShowDialog();
			if (PropertyLib._ConfigProperties.RunUnderWS)
			{
				string dataBaseServer = "";
				string dataBaseName = "";
				string uid = "";
				string pwd = "";
				WS._AdminWS.GetConnectionString(ref dataBaseServer, ref dataBaseName, ref uid, ref pwd, globalVariables.gv_strIPAddress);
				PropertyLib._ConfigProperties.DataBaseServer = dataBaseServer;
				PropertyLib._ConfigProperties.DataBaseName = dataBaseName;
				PropertyLib._ConfigProperties.UID = uid;
				PropertyLib._ConfigProperties.PWD = pwd;
				globalVariables.ServerName = PropertyLib._ConfigProperties.DataBaseServer;
				globalVariables.sUName = PropertyLib._ConfigProperties.UID;
				globalVariables.sPwd = PropertyLib._ConfigProperties.PWD;
				globalVariables.sDbName = PropertyLib._ConfigProperties.DataBaseName;
			}
			else
			{
				globalVariables.ServerName = PropertyLib._ConfigProperties.DataBaseServer;
				globalVariables.sUName = PropertyLib._ConfigProperties.UID;
				globalVariables.sPwd = PropertyLib._ConfigProperties.PWD;
				globalVariables.sDbName = PropertyLib._ConfigProperties.DataBaseName;
				globalVariables.sMenuStyle = "DOCKING";
				globalVariables.MA_KHOA_THIEN = PropertyLib._ConfigProperties.MaKhoa;
				globalVariables.MA_PHONG_THIEN = PropertyLib._ConfigProperties.Maphong;
				globalVariables.SOMAYLE = PropertyLib._ConfigProperties.Somayle;
				globalVariables.MIN_STT = PropertyLib._ConfigProperties.Min;
				globalVariables.MAX_STT = PropertyLib._ConfigProperties.Max;
			}
			Utility.InitSubSonic(new ConnectionSQL().KhoiTaoKetNoi(), "ORM");
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000C014 File Offset: 0x0000A214
		public string Encrypt(string toEncrypt, bool useHashing)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(toEncrypt);
			byte[] key;
			if (useHashing)
			{
				MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
				key = md5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("hoidapit.com.vn"));
			}
			else
			{
				key = Encoding.UTF8.GetBytes("hoidapit.com.vn");
			}
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider
			{
				Key = key,
				Mode = CipherMode.ECB,
				Padding = PaddingMode.PKCS7
			};
			ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider.CreateEncryptor();
			byte[] array = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
			return Convert.ToBase64String(array, 0, array.Length);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public string Decrypt(string toDecrypt, bool useHashing)
		{
			byte[] array = Convert.FromBase64String(toDecrypt);
			byte[] key;
			if (useHashing)
			{
				MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
				key = md5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("hoidapit.com.vn"));
			}
			else
			{
				key = Encoding.UTF8.GetBytes("hoidapit.com.vn");
			}
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider
			{
				Key = key,
				Mode = CipherMode.ECB,
				Padding = PaddingMode.PKCS7
			};
			ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider.CreateDecryptor();
			byte[] bytes = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
			return Encoding.UTF8.GetString(bytes);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000C154 File Offset: 0x0000A354
		private void frm_Login_Load(object sender, EventArgs e)
		{
			try
			{
				globalVariables.StringLicense = FrmLogin.GetRequestLicenseCode() + THU_VIEN_CHUNG.GetMACAddress();
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", 0);
				DataBinding.BindDataCombobox(this.cboKhoaKCB, dataTable, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Khoa làm việc---", false);
				PropertyLib._AppProperties = PropertyLib.GetAppPropertiess();
				PropertyLib._ConfigProperties = PropertyLib.GetConfigProperties();
				this.cbogiaodien.SelectedIndex = PropertyLib._AppProperties.MenuStype;
				this.txtUserName.Text = PropertyLib._AppProperties.UID;
				this._oldUid = this.txtUserName.Text;
				this.chkRemember.Checked = PropertyLib._AppProperties.REM;
				this.lblMsg.Text = "";
				this.cboKhoaKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaKCB, PropertyLib._ConfigProperties.MaKhoa);
				if (this.cboKhoaKCB.SelectedIndex <= 0)
				{
					this.cboKhoaKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaKCB, PropertyLib._AppProperties.Makhoathien);
				}
				if (PropertyLib._AppProperties.AutoLogin)
				{
					this.txtPassWord.Text = PropertyLib._AppProperties.PWD;
					this.cmdLogin_Click(this.cmdLogin, e);
				}
			}
			catch (Exception arg)
			{
				Utility.ShowMsg("Lỗi:" + arg);
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000C2DC File Offset: 0x0000A4DC
		public static string ConvertStringToSecureCode(string input1)
		{
			MD5 md = MD5.Create();
			byte[] array = md.ComputeHash(Encoding.Default.GetBytes(input1));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i <= array.Length - 1; i++)
			{
				stringBuilder.Append(array[i].ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000C348 File Offset: 0x0000A548
		public static string GetRequestLicenseCode()
		{
			string input = FrmLogin.HardDiskSeriesNumber();
			string text = FrmLogin.ConvertStringToSecureCode(input);
			return text.Substring(24).ToUpper();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000C378 File Offset: 0x0000A578
		private static string HardDiskSeriesNumber()
		{
			string text = FrmLogin.ExecuteCommandSync("vol");
			string text2 = text.Split(new char[]
			{
				'.'
			})[text.Split(new char[]
			{
				'.'
			}).Length - 1];
			string text3 = text2.Split(new char[]
			{
				' '
			})[text2.Split(new char[]
			{
				' '
			}).Length - 1];
			return text3.ToUpper();
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000C400 File Offset: 0x0000A600
		public static string ExecuteCommandSync(object command)
		{
			string result;
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd", "/c " + command);
				processStartInfo.RedirectStandardOutput = true;
				processStartInfo.UseShellExecute = false;
				processStartInfo.CreateNoWindow = true;
				Process process = new Process();
				process.StartInfo = processStartInfo;
				process.Start();
				string text = process.StandardOutput.ReadToEnd();
				result = text;
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000C47C File Offset: 0x0000A67C
		private void txtUserName_LostFocus(object sender, EventArgs eventArgs)
		{
			try
			{
				if (this._oldUid != Utility.sDbnull(this.txtUserName.Text))
				{
					this._oldUid = Utility.sDbnull(this.txtUserName.Text);
					globalVariables.UserName = this._oldUid;
					bool obj = new LoginService().isAdmin(Utility.sDbnull(this._oldUid));
					DataBinding.BindDataCombobox(this.cboKhoaKCB, THU_VIEN_CHUNG.LaydanhsachKhoaKhidangnhap(globalVariables.UserName, Utility.Bool2byte(obj)), DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Khoa làm việc---", false);
					this.cboKhoaKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaKCB, PropertyLib._AppProperties.Makhoathien);
				}
			}
			catch (Exception arg)
			{
				Utility.ShowMsg("Lỗi:" + arg);
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000C560 File Offset: 0x0000A760
		private void frm_Login_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
		private void cmdExit_Click(object sender, EventArgs e)
		{
			try
			{
				this.BCancel = true;
				if (!this.BlnRelogin)
				{
					if (Utility.AcceptQuestion("Bạn có thực sự muốn thoát khỏi chương trình?", "Xác nhận", true))
					{
						Application.Exit();
					}
				}
			}
			catch (Exception arg)
			{
				Utility.ShowMsg("Lỗi:" + arg);
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000C610 File Offset: 0x0000A810
		private void cmdLogin_Click(object sender, EventArgs e)
		{
			try
			{
				Application.DoEvents();
				Utility.WaitNow(this);
				this.cmdLogin.Enabled = false;
				if (!this.IsValid())
				{
					this.cmdLogin.Enabled = true;
					Utility.DefaultNow(this);
				}
				else
				{
					if (this.chkRemember.Checked)
					{
						PropertyLib._AppProperties.UID = Utility.sDbnull(this.txtUserName.Text);
						PropertyLib._AppProperties.REM = true;
						PropertyLib._AppProperties.MenuStype = this.cbogiaodien.SelectedIndex;
						PropertyLib.SaveProperty(PropertyLib._AppProperties);
					}
					PropertyLib._AppProperties.PWD = Utility.sDbnull(this.txtPassWord.Text);
					base.Close();
					Utility.DefaultNow(this);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				this.cmdLogin.Enabled = true;
				Utility.DefaultNow(this);
				string text = THU_VIEN_CHUNG.thamkham_soluong_khambenh_theobacsy(globalVariables.SysDate, (int)globalVariables.gv_intIDNhanvien);
				if (text != "")
				{
					Utility.ShowMsg(text, "Cảnh báo", MessageBoxIcon.Exclamation);
				}
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000C760 File Offset: 0x0000A960
		private bool IsValid()
		{
			UIAction.SetTextStatus(this.lblMsg, "", false);
			bool result;
			if (string.IsNullOrEmpty(this.txtUserName.Text))
			{
				UIAction.SetTextStatus(this.lblMsg, "Bạn phải nhập tên đăng nhập", true);
				this.cmdLogin.Enabled = true;
				UIAction.FocusEditbox(this.txtUserName);
				result = false;
			}
			else if (this.cboKhoaKCB.Items.Count == 0 || this.cboKhoaKCB.SelectedValue == null || this.cboKhoaKCB.SelectedValue.ToString() == "-1" || this.cboKhoaKCB.SelectedIndex < 0)
			{
				UIAction.SetTextStatus(this.lblMsg, "Bạn cần chọn khoa làm việc", true);
				this.cboKhoaKCB.Focus();
				result = false;
			}
			else if (new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.MaNhanvien).IsEqualTo(this.txtUserName.Text.Trim()).And(DmucNhanvien.Columns.TrangThai).IsEqualTo(1).ExecuteSingle<DmucNhanvien>() == null && this.txtUserName.Text != "ADMIN")
			{
				UIAction.SetTextStatus(this.lblMsg, "Tài khoản không được hoạt động", true);
				this.cmdLogin.Enabled = true;
				UIAction.FocusEditbox(this.txtUserName);
				result = false;
			}
			else
			{
				PropertyLib._AppProperties.Makhoathien = Utility.sDbnull(this.cboKhoaKCB.SelectedValue, "KKB");
				globalVariables.MA_KHOA_THIEN = PropertyLib._AppProperties.Makhoathien;
				string obj = Utility.sDbnull(Utility.GetPropertyValue(this.txtUserName, "Text"));
				string text = Utility.sDbnull(Utility.GetPropertyValue(this.txtPassWord, "Text"));
				this.BCancel = true;
				globalVariables.LoginSuceess = new LoginService().isAdmin(Utility.sDbnull(obj), Utility.sDbnull(text));
				if (!globalVariables.LoginSuceess)
				{
					globalVariables.LoginSuceess = new LoginService().KiemTraUserName(Utility.sDbnull(obj));
					if (!globalVariables.LoginSuceess)
					{
						UIAction.SetTextStatus(this.lblMsg, "Sai tên đăng nhập. Mời bạn nhập lại", true);
						globalVariables._NumberofBrlink = 0;
						UIAction.FocusEditbox(this.txtUserName);
						return false;
					}
					globalVariables.LoginSuceess = new LoginService().KiemTraPassword(Utility.sDbnull(obj), Utility.sDbnull(text));
					if (!globalVariables.LoginSuceess)
					{
						UIAction.SetTextStatus(this.lblMsg, "Sai mật khẩu đăng nhập. Mời bạn nhập lại mật khẩu", true);
						globalVariables._NumberofBrlink = 0;
						UIAction.FocusEditbox(this.txtPassWord);
						return false;
					}
					globalVariables.LoginSuceess = new LoginService().DangNhap(Utility.sDbnull(obj), Utility.sDbnull(text.Trim()));
					if (!globalVariables.LoginSuceess)
					{
						Utility.ShowMsg("Thông tin đăng nhập không đúng, Mời bạn nhập lại User hoặc Password", "Thông báo", MessageBoxIcon.Exclamation);
						globalVariables._NumberofBrlink = 0;
						UIAction.FocusEditbox(this.txtUserName);
						return false;
					}
				}
				this.BCancel = false;
				globalVariables.sMenuStyle = ((this.cbogiaodien.SelectedIndex == 0) ? "MENU" : "DOCKING");
				if (!this.BlnRelogin && PropertyLib._ConfigProperties.HIS_AppMode != AppEnum.AppMode.Demo)
				{
					UIAction.SetTextStatus(this.lblMsg, "Đang kiểm tra giấy phép sử dụng phần mềm...", false);
					if (PropertyLib._ConfigProperties.RunUnderWS)
					{
						if (!WS._AdminWS.IsValidLicense())
						{
							globalVariables.LoginSuceess = false;
							UIAction.SetTextStatus(this.lblMsg, "Phần mềm chưa đăng ký license. Đề nghị liên hệ nhà sản xuất phần mềm để được trợ giúp: 0977994312 (Mr.Ánh)", true);
							return false;
						}
						if (!WS._AdminWS.IsValidLicenseType())
						{
							Utility.ShowMsg("Phần mềm đã hết hạn sử dụng. Đề nghị liên hệ nhà sản xuất phần mềm để được trợ giúp:  0977994312 (Mr.Ánh)");
							UIAction.SetTextStatus(this.lblMsg, "Phần mềm đã hết hạn sử dụng. Đề nghị liên hệ nhà sản xuất phần mềm để được trợ giúp:  0977994312 (Mr.Ánh)", true);
							return false;
						}
					}
					else
					{
						if (!this.IsValidSoftKey())
						{
							globalVariables.LoginSuceess = false;
							Utility.ShowMsg("Phần mềm chưa đăng ký license. Đề nghị liên hệ nhà sản xuất phần mềm để được trợ giúp:  0977994312 (Mr.Ánh)");
							UIAction.SetTextStatus(this.lblMsg, "Phần mềm chưa đăng ký license. Đề nghị liên hệ nhà sản xuất phần mềm để được trợ giúp:  0977994312 (Mr.Ánh)", true);
							return false;
						}
						if (!this.IsValidLicenseType())
						{
							Utility.ShowMsg("Phần mềm đã hết hạn sử dụng. Đề nghị liên hệ nhà sản xuất phần mềm để được trợ giúp:  0977994312 (Mr.Ánh)");
							UIAction.SetTextStatus(this.lblMsg, "Phần mềm đã hết hạn sử dụng. Đề nghị liên hệ nhà sản xuất phần mềm để được trợ giúp:  0977994312 (Mr.Ánh)", true);
							return false;
						}
					}
				}
				this.LoadDataForm();
				result = true;
			}
			return result;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000CBB8 File Offset: 0x0000ADB8
		private bool IsValidLicenseType()
		{
			bool result;
			try
			{
				if (globalVariables.IsValidLicenseType)
				{
					result = true;
				}
				else
				{
					string regKeyBasedOnScpLicenseType = this.GetRegKeyBasedOnScpLicenseType();
					byte[] bytes = Convert.FromBase64String(regKeyBasedOnScpLicenseType);
					string @string = Encoding.UTF8.GetString(bytes);
					string text = DateTime.Now.ToString("ddMMyyyy");
					globalVariables.IsValidLicenseType = (DateTime.ParseExact(@string, "ddMMyyyy", CultureInfo.GetCultureInfo("tr-TR")).Date > DateTime.Now.Date);
					if (!globalVariables.IsValidLicenseType)
					{
						LogAction.LogSCPService(string.Format(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "-->Hạn sử dụng phần mềm đã hết.", new object[0]));
						result = false;
					}
					else
					{
						LogAction.LogSCPService(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "-->Kiểm tra hạn sử dụng phần mềm hợp lệ...");
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				LogAction.LogSCPService(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "-->Lỗi khi kiểm tra hạn dùng phần mềm-->" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		public static string Md5(string data)
		{
			return BitConverter.ToString(FrmLogin.EncryptData(data)).Replace("-", "").ToLower();
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000CD24 File Offset: 0x0000AF24
		public static byte[] EncryptData(string data)
		{
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			return md5CryptoServiceProvider.ComputeHash(utf8Encoding.GetBytes(data));
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000CD54 File Offset: 0x0000AF54
		private bool IsValidSoftKey()
		{
			bool result;
			try
			{
				if (globalVariables.IsValidLicense)
				{
					result = true;
				}
				else
				{
					string regKeyBasedOnSCPLicense = this.getRegKeyBasedOnSCPLicense();
					string value = FrmLogin.HardWare.Value("XFW");
					string key = FrmLogin.HardWare.GetKey(value);
					globalVariables.IsValidLicense = (regKeyBasedOnSCPLicense == key);
					if (!globalVariables.IsValidLicense)
					{
						LogAction.LogSCPService(string.Format(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "-->Kiểm tra khóa mềm không hợp lệ.", new object[0]));
						result = false;
					}
					else
					{
						LogAction.LogSCPService(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "-->Kiểm tra khóa mềm hợp lệ...");
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				LogAction.LogSCPService(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "-->Lỗi khi kiểm tra khóa mềm-->" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000CE48 File Offset: 0x0000B048
		private string GetRegKeyBasedOnScpLicenseType()
		{
			string result;
			try
			{
				string path = Application.StartupPath + "\\deadline.lic";
				if (!File.Exists(path))
				{
					result = "";
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(path))
					{
						result = streamReader.ReadLine();
					}
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000CEC4 File Offset: 0x0000B0C4
		private string getRegKeyBasedOnSCPLicense()
		{
			string result;
			try
			{
				string path = Application.StartupPath + "\\license.lic";
				if (!File.Exists(path))
				{
					result = "";
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(path))
					{
						result = streamReader.ReadLine();
					}
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000CF40 File Offset: 0x0000B140
		private void LoadDataForm()
		{
			Application.DoEvents();
			this.LoadList();
			Application.DoEvents();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000CF58 File Offset: 0x0000B158
		private void Try2SaveXML()
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(Application.StartupPath + "\\Config.xml");
			dataSet.Tables[0].Rows[0]["INTERFACEDISPLAY"] = globalVariables.sMenuStyle;
			dataSet.WriteXml(Application.StartupPath + "\\Config.xml", XmlWriteMode.IgnoreSchema);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000CFE8 File Offset: 0x0000B1E8
		public void LoadList()
		{
			try
			{
				this.Try2SaveXML();
				UIAction.SetTextStatus(this.lblMsg, "Nạp thông tin cấu hình...", false);
				Utility.LoadProperties();
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục dạng bào chế...", false);
				globalVariables.gv_dtDangbaoche = SPs.DmucLaydmucDangbaochethuoc().GetDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục thuốc...", false);
				globalVariables.gv_dtDanhMucThuoc = new Select().From(VDmucThuoc.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục loại thuốc...", false);
				globalVariables.gv_dtLoaiThuoc = new Select().From(DmucLoaithuoc.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục chung...", false);
				globalVariables.gv_dtDmucChung = new Select().From(DmucChung.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục quan hệ giá thuốc...", false);
				globalVariables.gv_dtQheDoituongThuoc = new Select().From(QheDoituongThuoc.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục bệnh...", false);
				globalVariables.gv_dtDmucLoaibenh = THU_VIEN_CHUNG.LayDulieuDanhmucChung(new List<string>
				{
					"LOAIBENH"
				}, false);
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục bệnh án...", false);
				globalVariables.gv_danhmucbenhan = new Select().From(DmucBenhan.Schema).Where(DmucBenhan.Columns.Trangthai).IsEqualTo(1).OrderAsc(new string[]
				{
					DmucBenhan.Columns.SttHienthi
				}).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục bệnh...", false);
				globalVariables.gv_dtDmucBenh = new Select().From(VDanhmucbenh.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục địa chính...", false);
				globalVariables.gv_dtDmucDiachinh = new Select().From(VDmucDiachinh.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục bệnh viện...", false);
				globalVariables.gv_dtDmucBenhVien = new Select().From(DmucBenhvien.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Ghép dữ liệu địa chính...", false);
				Utility.AutoCompeleteAddress(globalVariables.gv_dtDmucDiachinh);
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu danh mục nơi KCBBĐ...", false);
				globalVariables.gv_dtDmucNoiKCBBD = new Select().From(VDmucNoiKCBBD.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu dịch vụ cấm kê chỉ định...", false);
				globalVariables.gv_dtDmucQheCamCLSChungPhieu = new Select().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(0).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu dịch vụ cận lâm sàng...", false);
				globalVariables.gv_dtDmucDichvuCls = new Select().From(VDmucDichvucl.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu dịch vụ cận lâm sàng chi tiết...", false);
				globalVariables.gv_dtDmucDichvuClsChitiet = new Select().From(VDmucDichvuclsChitiet.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu dịch vụ nhóm cận lâm sàng...", false);
				globalVariables.gv_dtNhomDichVuCLS = new Select().From(DmucNhomcanlamsang.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu quan hệ giá cận lâm sàngt...", false);
				globalVariables.gv_dtQheDoituongDichvu = new Select().From(QheDoituongDichvucl.Schema).ExecuteDataSet().Tables[0];
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu cấu hình webservices ...", false);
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
				SysWebServicePath sysWebServicePath3 = new Select().From(SysWebServicePath.Schema).Where(SysWebServicePath.Columns.WebPathCode).IsEqualTo(globalVariables.pharmacy_WebCode).ExecuteSingle<SysWebServicePath>();
				if (sysWebServicePath3 != null)
				{
					globalVariables.pharmacy_WebPath = sysWebServicePath3.WebPathName;
				}
				UIAction.SetTextStatus(this.lblMsg, "Nạp dữ liệu hệ thống khác...", false);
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
				UIAction.SetTextStatus(this.lblMsg, "Kiểm tra phiên bản người dùng ......", false);
				Utility.LoadImageLogo();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				THU_VIEN_CHUNG.GetIP4Address();
				THU_VIEN_CHUNG.GetMACAddress();
				THU_VIEN_CHUNG.LoadThamSoHeThong();
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000D75C File Offset: 0x0000B95C
		private void chkRemember_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000D760 File Offset: 0x0000B960
		private void txtPassWord_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdLogin_Click(this.cmdLogin, new EventArgs());
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000D791 File Offset: 0x0000B991
		private void lnkHelp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Utility.ShowMsg("Liên hệ với quản trị phần mềm : \n Phạm Ngọc Ánh - SĐT: 0977994312");
			Utility.OpenProcess("http://www.facebook.com/HIS.QLBV");
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000D7AA File Offset: 0x0000B9AA
		private void txtUserName_TextChanged(object sender, EventArgs e)
		{
			this.cmdSettings.Visible = (this.txtUserName.Text.Trim() == "ADMIN");
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000D7D3 File Offset: 0x0000B9D3
		private void cmdSettings_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x04000082 RID: 130
		public bool BCancel = true;

		// Token: 0x04000083 RID: 131
		public bool BlnRelogin = false;

		// Token: 0x04000084 RID: 132
		private string _oldUid = "";

		// Token: 0x02000015 RID: 21
		public class HardWare
		{
			// Token: 0x060000D0 RID: 208 RVA: 0x0000E97C File Offset: 0x0000CB7C
			public static string Value(string AppName)
			{
				FrmLogin.HardWare.fingerPrint = string.Empty;
				if (string.IsNullOrEmpty(FrmLogin.HardWare.fingerPrint))
				{
					string text = FrmLogin.HardWare.cpuId();
					string text2 = FrmLogin.HardWare.biosId();
					string text3 = FrmLogin.HardWare.baseId();
					string s = string.Concat(new string[]
					{
						AppName,
						">>AppName\nCPU >> ",
						text,
						"\nBIOS >> ",
						text2,
						"\nBASE >> ",
						text3
					});
					FrmLogin.HardWare.fingerPrint = FrmLogin.HardWare.GetHash(s);
				}
				return FrmLogin.HardWare.fingerPrint.Replace("-", "");
			}

			// Token: 0x060000D1 RID: 209 RVA: 0x0000EA20 File Offset: 0x0000CC20
			public static string GetKey(string Value)
			{
				string s = "YOURHARDKEY:" + Value;
				return FrmLogin.HardWare.GetHash(s);
			}

			// Token: 0x060000D2 RID: 210 RVA: 0x0000EA44 File Offset: 0x0000CC44
			private static string GetHash(string s)
			{
				MD5 md = new MD5CryptoServiceProvider();
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				byte[] bytes = asciiencoding.GetBytes(s);
				return FrmLogin.HardWare.GetHexString(md.ComputeHash(bytes));
			}

			// Token: 0x060000D3 RID: 211 RVA: 0x0000EA78 File Offset: 0x0000CC78
			private static string GetHexString(byte[] bt)
			{
				string text = string.Empty;
				for (int i = 0; i < bt.Length; i++)
				{
					byte b = bt[i];
					int num = (int)b;
					int num2 = num & 15;
					int num3 = num >> 4 & 15;
					if (num3 > 9)
					{
						text += ((char)(num3 - 10 + 65)).ToString();
					}
					else
					{
						text += num3.ToString();
					}
					if (num2 > 9)
					{
						text += ((char)(num2 - 10 + 65)).ToString();
					}
					else
					{
						text += num2.ToString();
					}
					if (i + 1 != bt.Length && (i + 1) % 2 == 0)
					{
						text += "-";
					}
				}
				return text;
			}

			// Token: 0x060000D4 RID: 212 RVA: 0x0000EB5C File Offset: 0x0000CD5C
			private static string identifier(string wmiClass, string wmiProperty, string wmiMustBeTrue)
			{
				string text = "";
				ManagementClass managementClass = new ManagementClass(wmiClass);
				ManagementObjectCollection instances = managementClass.GetInstances();
				foreach (ManagementBaseObject managementBaseObject in instances)
				{
					ManagementObject managementObject = (ManagementObject)managementBaseObject;
					if (managementObject[wmiMustBeTrue].ToString() == "True")
					{
						if (text == "")
						{
							try
							{
								text = managementObject[wmiProperty].ToString();
								break;
							}
							catch
							{
							}
						}
					}
				}
				return text;
			}

			// Token: 0x060000D5 RID: 213 RVA: 0x0000EC30 File Offset: 0x0000CE30
			private static string identifier(string wmiClass, string wmiProperty)
			{
				string text = "";
				ManagementClass managementClass = new ManagementClass(wmiClass);
				ManagementObjectCollection instances = managementClass.GetInstances();
				foreach (ManagementBaseObject managementBaseObject in instances)
				{
					ManagementObject managementObject = (ManagementObject)managementBaseObject;
					if (text == "")
					{
						try
						{
							text = managementObject[wmiProperty].ToString();
							break;
						}
						catch
						{
						}
					}
				}
				return text;
			}

			// Token: 0x060000D6 RID: 214 RVA: 0x0000ECE0 File Offset: 0x0000CEE0
			private static string cpuId()
			{
				string text = FrmLogin.HardWare.identifier("Win32_Processor", "UniqueId");
				if (text == "")
				{
					text = FrmLogin.HardWare.identifier("Win32_Processor", "ProcessorId");
					if (text == "")
					{
						text = FrmLogin.HardWare.identifier("Win32_Processor", "Name");
						if (text == "")
						{
							text = FrmLogin.HardWare.identifier("Win32_Processor", "Manufacturer");
						}
						text += FrmLogin.HardWare.identifier("Win32_Processor", "MaxClockSpeed");
					}
				}
				return text;
			}

			// Token: 0x060000D7 RID: 215 RVA: 0x0000ED88 File Offset: 0x0000CF88
			private static string biosId()
			{
				return string.Concat(new string[]
				{
					FrmLogin.HardWare.identifier("Win32_BIOS", "Manufacturer"),
					FrmLogin.HardWare.identifier("Win32_BIOS", "SMBIOSBIOSVersion"),
					FrmLogin.HardWare.identifier("Win32_BIOS", "IdentificationCode"),
					FrmLogin.HardWare.identifier("Win32_BIOS", "SerialNumber"),
					FrmLogin.HardWare.identifier("Win32_BIOS", "ReleaseDate"),
					FrmLogin.HardWare.identifier("Win32_BIOS", "Version")
				});
			}

			// Token: 0x060000D8 RID: 216 RVA: 0x0000EE14 File Offset: 0x0000D014
			private static string diskId()
			{
				return FrmLogin.HardWare.identifier("Win32_DiskDrive", "Model") + FrmLogin.HardWare.identifier("Win32_DiskDrive", "Manufacturer") + FrmLogin.HardWare.identifier("Win32_DiskDrive", "Signature") + FrmLogin.HardWare.identifier("Win32_DiskDrive", "TotalHeads");
			}

			// Token: 0x060000D9 RID: 217 RVA: 0x0000EE68 File Offset: 0x0000D068
			private static string baseId()
			{
				return FrmLogin.HardWare.identifier("Win32_BaseBoard", "Model") + FrmLogin.HardWare.identifier("Win32_BaseBoard", "Manufacturer") + FrmLogin.HardWare.identifier("Win32_BaseBoard", "Name") + FrmLogin.HardWare.identifier("Win32_BaseBoard", "SerialNumber");
			}

			// Token: 0x060000DA RID: 218 RVA: 0x0000EEBC File Offset: 0x0000D0BC
			private static string videoId()
			{
				return FrmLogin.HardWare.identifier("Win32_VideoController", "DriverVersion") + FrmLogin.HardWare.identifier("Win32_VideoController", "Name");
			}

			// Token: 0x060000DB RID: 219 RVA: 0x0000EEF4 File Offset: 0x0000D0F4
			private static string macId()
			{
				return FrmLogin.HardWare.identifier("Win32_NetworkAdapterConfiguration", "MACAddress", "IPEnabled");
			}

			// Token: 0x0400009C RID: 156
			private static string fingerPrint = string.Empty;
		}
	}
}
