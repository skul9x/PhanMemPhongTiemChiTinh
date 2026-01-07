using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT
{
	// Token: 0x02000007 RID: 7
	public class Encrypt
	{
		// Token: 0x06000011 RID: 17 RVA: 0x000021D0 File Offset: 0x000011D0
		public Encrypt(string strCryptoName)
		{
			this.sPwd = "DVC@COMPANY";
			this.strPassword = "";
			this.strSaltIVFile = "";
			this.strSourceFile = "";
			this.crpSym = SymmetricAlgorithm.Create(strCryptoName);
			this.ReDimByteArrays();
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002224 File Offset: 0x00001224
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002238 File Offset: 0x00001238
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
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002244 File Offset: 0x00001244
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002258 File Offset: 0x00001258
		public string SaltIVFile
		{
			get
			{
				return this.strSaltIVFile;
			}
			set
			{
				if (File.Exists(value))
				{
					this.strSaltIVFile = value;
					return;
				}
				throw new FileNotFoundException("Không tìm thấy file data.dat");
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002278 File Offset: 0x00001278
		protected internal string DecryptString(string strCipherText, string strEncPass)
		{
			if (Operators.CompareString(this.strPassword, "", false) != 0)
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

		// Token: 0x06000017 RID: 23 RVA: 0x00002340 File Offset: 0x00001340
		protected internal string EncryptString(string strPlainText, string strEncPass)
		{
			if (Operators.CompareString(this.strPassword, "", false) != 0)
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

		// Token: 0x06000018 RID: 24 RVA: 0x000023BC File Offset: 0x000013BC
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

		// Token: 0x06000019 RID: 25 RVA: 0x00002458 File Offset: 0x00001458
		private void ReDimByteArrays()
		{
			if (this.crpSym.GetType() == typeof(RijndaelManaged))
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

		// Token: 0x0600001A RID: 26 RVA: 0x000024CC File Offset: 0x000014CC
		public string Mahoa(string chuoi)
		{
			string result;
			try
			{
				Encrypt encrypt = new Encrypt("Rijndael");
				string saltIVFile = Application.StartupPath + "\\data.dat";
				Encrypt encrypt2 = encrypt;
				encrypt2.SaltIVFile = saltIVFile;
				encrypt2.Password = this.sPwd;
				result = encrypt.EncryptString(chuoi, this.Password).Replace("'", "0");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000255C File Offset: 0x0000155C
		public string GiaiMa(string chuoi)
		{
			string result;
			try
			{
				Encrypt encrypt = new Encrypt("Rijndael");
				string saltIVFile = Application.StartupPath + "\\data.dat";
				Encrypt encrypt2 = encrypt;
				encrypt2.SaltIVFile = saltIVFile;
				encrypt2.Password = this.sPwd;
				result = encrypt.DecryptString(chuoi, this.Password).Replace("'", "0");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return result;
		}

		// Token: 0x04000006 RID: 6
		public string sPwd;

		// Token: 0x04000007 RID: 7
		private byte[] abytIV;

		// Token: 0x04000008 RID: 8
		private byte[] abytKey;

		// Token: 0x04000009 RID: 9
		private byte[] abytSalt;

		// Token: 0x0400000A RID: 10
		private SymmetricAlgorithm crpSym;

		// Token: 0x0400000B RID: 11
		private string strPassword;

		// Token: 0x0400000C RID: 12
		private string strSaltIVFile;

		// Token: 0x0400000D RID: 13
		private string strSourceFile;
	}
}
