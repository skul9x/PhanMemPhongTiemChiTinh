using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace xvect
{
	// Token: 0x02000007 RID: 7
	public class Encrypt
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002220 File Offset: 0x00000620
		public Encrypt(string strCryptoName)
		{
			this.f = new Form1();
			this.sPwd = this.f.Tag.ToString();
			this.Fam_PWD = this.f.Tag.ToString();
			this.DBPWD = this.f.lbldbpwd.Tag.ToString();
			this.pSum = this.f.lblpSum.Tag.ToString();
			this.Sum = this.f.lblSum.Tag.ToString();
			this.AlgName = this.f.lblAlgorithsm.Tag.ToString();
			this.ZAP = this.f.lblWYSIWYG.Tag.ToString();
			this.CAM = this.f.lblCropAndMark.Tag.ToString();
			this.MOC = this.f.lblFreeMemoryOnCell.Tag.ToString();
			this.B16 = this.f.lblAllowBurn.Tag.ToString();
			this.BPath = this.f.lblBurnPath.Tag.ToString();
			this.CamPath = this.f.lblCam.Tag.ToString();
			this.MOCPath = this.f.lblFMOC.Tag.ToString();
			this.ZapPath = this.f.lblZap.Tag.ToString();
			this.AllowSum = this.f.lblAllowSum.Tag.ToString();
			this.AllowPSum = this.f.lblAllowpSum.Tag.ToString();
			this.strPassword = this.f.Tag.ToString();
			this.strSaltIVFile = "";
			this.strSourceFile = "";
			this.DBPWD = this.f.lbldbpwd.Tag.ToString();
			this.crpSym = SymmetricAlgorithm.Create(strCryptoName);
			this.ReDimByteArrays();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002444 File Offset: 0x00000844
		public Encrypt()
		{
			this.f = new Form1();
			this.sPwd = this.f.Tag.ToString();
			this.Fam_PWD = this.f.Tag.ToString();
			this.DBPWD = this.f.lbldbpwd.Tag.ToString();
			this.pSum = this.f.lblpSum.Tag.ToString();
			this.Sum = this.f.lblSum.Tag.ToString();
			this.AlgName = this.f.lblAlgorithsm.Tag.ToString();
			this.ZAP = this.f.lblWYSIWYG.Tag.ToString();
			this.CAM = this.f.lblCropAndMark.Tag.ToString();
			this.MOC = this.f.lblFreeMemoryOnCell.Tag.ToString();
			this.B16 = this.f.lblAllowBurn.Tag.ToString();
			this.BPath = this.f.lblBurnPath.Tag.ToString();
			this.CamPath = this.f.lblCam.Tag.ToString();
			this.MOCPath = this.f.lblFMOC.Tag.ToString();
			this.ZapPath = this.f.lblZap.Tag.ToString();
			this.AllowSum = this.f.lblAllowSum.Tag.ToString();
			this.AllowPSum = this.f.lblAllowpSum.Tag.ToString();
			this.strPassword = this.f.Tag.ToString();
			this.strSaltIVFile = "";
			this.strSourceFile = "";
			this.DBPWD = this.f.lbldbpwd.Tag.ToString();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002654 File Offset: 0x00000A54
		public void UpdateAlgName(string strCryptoName)
		{
			this.crpSym = SymmetricAlgorithm.Create(strCryptoName);
			this.ReDimByteArrays();
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000014 RID: 20 RVA: 0x0000266C File Offset: 0x00000A6C
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002684 File Offset: 0x00000A84
		public string Password
		{
			get
			{
				return this.strPassword;
			}
			set
			{
				this.strPassword = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002690 File Offset: 0x00000A90
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000026A8 File Offset: 0x00000AA8
		public string SaltIVFile
		{
			get
			{
				return this.strSaltIVFile;
			}
			set
			{
				bool flag = File.Exists(value);
				if (flag)
				{
					this.strSaltIVFile = value;
					return;
				}
				throw new FileNotFoundException("Không tìm thấy file data.dat");
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000026D8 File Offset: 0x00000AD8
		public string DecryptString(string strCipherText)
		{
			bool flag = Operators.CompareString(this.strPassword, "", false) != 0;
			if (flag)
			{
				this.OpenSaltIVFileAndSetKeyIV();
			}
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			byte[] buffer = Convert.FromBase64String(strCipherText);
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream stream = new MemoryStream(buffer);
			CryptoStream cryptoStream = new CryptoStream(stream, this.crpSym.CreateDecryptor(), CryptoStreamMode.Read);
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			StreamReader streamReader = new StreamReader(cryptoStream);
			try
			{
				streamWriter.Write(streamReader.ReadToEnd());
			}
			catch (CryptographicException ex)
			{
				throw new CryptographicException();
			}
			finally
			{
				streamWriter.Close();
				cryptoStream.Close();
			}
			return unicodeEncoding.GetString(memoryStream.ToArray());
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000027BC File Offset: 0x00000BBC
		public string EncryptString(string strPlainText)
		{
			bool flag = Operators.CompareString(this.strPassword, "", false) != 0;
			if (flag)
			{
				this.OpenSaltIVFileAndSetKeyIV();
			}
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			byte[] bytes = unicodeEncoding.GetBytes(strPlainText);
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, this.crpSym.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000284C File Offset: 0x00000C4C
		private void OpenSaltIVFileAndSetKeyIV()
		{
			this.ReDimByteArrays();
			FileStream fileStream = new FileStream(this.strSaltIVFile, FileMode.Open, FileAccess.Read);
			fileStream.Read(this.abytSalt, 0, this.abytSalt.Length);
			fileStream.Read(this.abytIV, 0, this.abytIV.Length);
			fileStream.Close();
			PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(this.strPassword, this.abytSalt);
			this.abytKey = passwordDeriveBytes.GetBytes(this.abytKey.Length);
			this.crpSym.Key = this.abytKey;
			this.crpSym.IV = this.abytIV;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000028F0 File Offset: 0x00000CF0
		private void ReDimByteArrays()
		{
			bool flag = this.crpSym.GetType() == typeof(RijndaelManaged);
			if (flag)
			{
				this.abytKey = new byte[32];
				this.abytSalt = new byte[16];
				this.abytIV = new byte[16];
			}
			else
			{
				this.abytKey = new byte[24];
				this.abytSalt = new byte[12];
				this.abytIV = new byte[8];
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000296C File Offset: 0x00000D6C
		public string Mahoa(string chuoi)
		{
			string result;
			try
			{
				Encrypt encrypt = new Encrypt(this.AlgName);
				string saltIVFile = Application.StartupPath + "\\data.dat";
				Encrypt encrypt2 = encrypt;
				encrypt2.SaltIVFile = saltIVFile;
				encrypt2.Password = this.sPwd;
				result = encrypt.EncryptString(chuoi).Replace("'", "0");
			}
			catch (Exception ex)
			{
				result = "Exception";
			}
			return result;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002A00 File Offset: 0x00000E00
		public string GiaiMa(string chuoi)
		{
			string result;
			try
			{
				Encrypt encrypt = new Encrypt(this.AlgName);
				string saltIVFile = Application.StartupPath + "\\data.dat";
				Encrypt encrypt2 = encrypt;
				encrypt2.SaltIVFile = saltIVFile;
				encrypt2.Password = this.sPwd;
				result = encrypt.DecryptString(chuoi).Replace("'", "0");
			}
			catch (Exception ex)
			{
				result = "Exception";
			}
			return result;
		}

		// Token: 0x04000006 RID: 6
		private Form1 f;

		// Token: 0x04000007 RID: 7
		public string sPwd;

		// Token: 0x04000008 RID: 8
		public string Fam_PWD;

		// Token: 0x04000009 RID: 9
		public string DBPWD;

		// Token: 0x0400000A RID: 10
		public string pSum;

		// Token: 0x0400000B RID: 11
		public string Sum;

		// Token: 0x0400000C RID: 12
		public string AlgName;

		// Token: 0x0400000D RID: 13
		public string ZAP;

		// Token: 0x0400000E RID: 14
		public string CAM;

		// Token: 0x0400000F RID: 15
		public string MOC;

		// Token: 0x04000010 RID: 16
		public string B16;

		// Token: 0x04000011 RID: 17
		public string BPath;

		// Token: 0x04000012 RID: 18
		public string CamPath;

		// Token: 0x04000013 RID: 19
		public string MOCPath;

		// Token: 0x04000014 RID: 20
		public string ZapPath;

		// Token: 0x04000015 RID: 21
		public string AllowSum;

		// Token: 0x04000016 RID: 22
		public string AllowPSum;

		// Token: 0x04000017 RID: 23
		private byte[] abytIV;

		// Token: 0x04000018 RID: 24
		private byte[] abytKey;

		// Token: 0x04000019 RID: 25
		private byte[] abytSalt;

		// Token: 0x0400001A RID: 26
		private SymmetricAlgorithm crpSym;

		// Token: 0x0400001B RID: 27
		private string strPassword;

		// Token: 0x0400001C RID: 28
		private string strSaltIVFile;

		// Token: 0x0400001D RID: 29
		private string strSourceFile;
	}
}
