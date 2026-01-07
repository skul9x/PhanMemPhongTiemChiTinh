using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web.Services;
using AppLogger;
using Security;

namespace AdminWS
{
	// Token: 0x02000002 RID: 2
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class LoginWS : WebService
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[WebMethod]
		public string GetConnectionString(ref string dataBaseServer, ref string dataBaseName, ref string uid, ref string pwd, string ipAddress)
		{
			string result;
			try
			{
				DataSet dsConfigXml = new DataSet();
				string sPathXml = "C:\\Configs\\HisConfig\\Properties\\ConfigProperties.XML";
				if (File.Exists(sPathXml))
				{
					dsConfigXml.ReadXml(sPathXml);
					if (dsConfigXml.Tables[0].Rows.Count > 0)
					{
						dataBaseServer = dsConfigXml.Tables[0].Rows[0]["DataBaseServer"].ToString();
						uid = dsConfigXml.Tables[0].Rows[0]["UID"].ToString();
						pwd = dsConfigXml.Tables[0].Rows[0]["PWD"].ToString();
						dataBaseName = dsConfigXml.Tables[0].Rows[0]["DataBaseName"].ToString();
					}
				}
				string strSQL = string.Format("workstation id={0};packet size=4096;data source={0};persist security info=False;initial catalog={1};uid={2};pwd={3}", new object[]
				{
					dataBaseServer,
					dataBaseName,
					uid,
					pwd
				});
				LogAction.LogSCPService(string.Format("{0}", strSQL));
				LogAction.LogSCPService(string.Format(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "-IP đăng nhập: {0}-{1}", ipAddress, "Đăng nhập thành công!"));
				result = strSQL;
			}
			catch (Exception ex)
			{
				LogAction.LogSCPService(string.Format(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " -IP đăng nhập: {0}-{1}", ipAddress, "Đăng nhập không thành công!" + ex.Message));
				result = "GetConnectionString:" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002234 File Offset: 0x00000434
		[WebMethod]
		public bool IsValidLicense()
		{
			return this.IsValidSoftKey();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000224C File Offset: 0x0000044C
		private string getRegKeyBasedOnSCPLicense()
		{
			string result;
			try
			{
				string fileName = "C:\\Configs\\HISConfig\\license.lic";
				if (!File.Exists(fileName))
				{
					result = "";
				}
				else
				{
					using (StreamReader _streamR = new StreamReader(fileName))
					{
						result = _streamR.ReadLine();
					}
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000022BC File Offset: 0x000004BC
		private string GetRegKeyBasedOnScpLicenseType()
		{
			string result;
			try
			{
				string fileName = "C:\\Configs\\HISConfig\\deadline.lic";
				if (!File.Exists(fileName))
				{
					result = "";
				}
				else
				{
					using (StreamReader streamR = new StreamReader(fileName))
					{
						result = streamR.ReadLine();
					}
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000232C File Offset: 0x0000052C
		[WebMethod]
		public bool IsValidLicenseType()
		{
			bool result;
			try
			{
				string sRegKey = this.GetRegKeyBasedOnScpLicenseType();
				byte[] bytes = Convert.FromBase64String(sRegKey);
				string str = Encoding.UTF8.GetString(bytes);
				if (!(DateTime.ParseExact(str, "ddMMyyyy", CultureInfo.GetCultureInfo("tr-TR")).Date > DateTime.Now.Date))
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
			catch (Exception ex)
			{
				LogAction.LogSCPService(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "-->Lỗi khi kiểm tra hạn dùng phần mềm-->" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002430 File Offset: 0x00000630
		public string Md5(string data)
		{
			return BitConverter.ToString(this.EncryptData(data)).Replace("-", "").ToLower();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002464 File Offset: 0x00000664
		public byte[] EncryptData(string data)
		{
			MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
			UTF8Encoding encoder = new UTF8Encoding();
			return md5Hasher.ComputeHash(encoder.GetBytes(data));
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002494 File Offset: 0x00000694
		private bool IsValidSoftKey()
		{
			bool result;
			try
			{
				string sRegKey = this.getRegKeyBasedOnSCPLicense();
				string GenKey = HardWare.Value("XFW");
				string RegKey = HardWare.GetKey(GenKey);
				if (!(sRegKey == RegKey))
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
			catch (Exception ex)
			{
				LogAction.LogSCPService(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "-->Lỗi khi kiểm tra khóa mềm-->" + ex.Message);
				result = false;
			}
			return result;
		}
	}
}
