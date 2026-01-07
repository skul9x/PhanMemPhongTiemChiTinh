using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Encrypt
{
	// Token: 0x02000002 RID: 2
	public class Encrypt
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000450
		public Encrypt(string strCryptoName)
		{
			this.sPwd = "DVC@COMPANY";
			this.strPassword = "";
			this.strSaltIVFile = "";
			this.strSourceFile = "";
			this.crpSym = SymmetricAlgorithm.Create(strCryptoName);
			this.ReDimByteArrays();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020A8 File Offset: 0x000004A8
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000020C0 File Offset: 0x000004C0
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020CC File Offset: 0x000004CC
		// (set) Token: 0x06000005 RID: 5 RVA: 0x000020E4 File Offset: 0x000004E4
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

		// Token: 0x06000006 RID: 6 RVA: 0x00002108 File Offset: 0x00000508
		protected internal string DecryptString(string strCipherText, string strEncPass)
		{
			if (StringType.StrCmp(this.strPassword, "", false) != 0)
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
				CryptographicException ex2 = (CryptographicException)ex;
				throw new CryptographicException();
			}
			finally
			{
				streamWriter.Close();
				cryptoStream.Close();
			}
			return unicodeEncoding.GetString(memoryStream.ToArray());
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021E8 File Offset: 0x000005E8
		protected internal string EncryptString(string strPlainText, string strEncPass)
		{
			if (StringType.StrCmp(this.strPassword, "", false) != 0)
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

		// Token: 0x06000008 RID: 8 RVA: 0x00002270 File Offset: 0x00000670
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

		// Token: 0x06000009 RID: 9 RVA: 0x0000231C File Offset: 0x0000071C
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

		// Token: 0x0600000A RID: 10 RVA: 0x00002394 File Offset: 0x00000794
		public string Mahoa(string chuoi)
		{
			string result;
			try
			{
				Encrypt encrypt = new Encrypt("Rijndael");
				Encrypt encrypt2 = encrypt;
				encrypt2.SaltIVFile = Environment.CurrentDirectory + "\\data.dat";
				encrypt2.Password = this.sPwd;
				result = encrypt.EncryptString(chuoi, this.Password).Replace("'", "0");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002424 File Offset: 0x00000824
		public string GiaiMa(string chuoi)
		{
			string result;
			try
			{
				Encrypt encrypt = new Encrypt("Rijndael");
				Encrypt encrypt2 = encrypt;
				encrypt2.SaltIVFile = Environment.CurrentDirectory + "\\data.dat";
				encrypt2.Password = this.sPwd;
				result = encrypt.DecryptString(chuoi, this.Password).Replace("'", "0");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return result;
		}

		// Token: 0x04000001 RID: 1
		public string sPwd;

		// Token: 0x04000002 RID: 2
		private byte[] abytIV;

		// Token: 0x04000003 RID: 3
		private byte[] abytKey;

		// Token: 0x04000004 RID: 4
		private byte[] abytSalt;

		// Token: 0x04000005 RID: 5
		private SymmetricAlgorithm crpSym;

		// Token: 0x04000006 RID: 6
		private string strPassword;

		// Token: 0x04000007 RID: 7
		private string strSaltIVFile;

		// Token: 0x04000008 RID: 8
		private string strSourceFile;
	}
}
