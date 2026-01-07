using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

// Token: 0x02000004 RID: 4
public class EnDec
{
	// Token: 0x06000009 RID: 9 RVA: 0x000022A0 File Offset: 0x000004A0
	public static byte[] Encrypt(byte[] clearData, byte[] Key, byte[] IV)
	{
		MemoryStream memoryStream = new MemoryStream();
		Rijndael rijndael = Rijndael.Create();
		rijndael.Key = Key;
		rijndael.IV = IV;
		CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(clearData, 0, clearData.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002310 File Offset: 0x00000510
	public static string Encrypt(string clearText, string Password)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(clearText);
		PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(Password, new byte[]
		{
			73,
			118,
			97,
			110,
			32,
			77,
			101,
			100,
			118,
			101,
			100,
			101,
			118
		});
		byte[] inArray = EnDec.Encrypt(bytes, passwordDeriveBytes.GetBytes(32), passwordDeriveBytes.GetBytes(16));
		return Convert.ToBase64String(inArray);
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002378 File Offset: 0x00000578
	public static byte[] Encrypt(byte[] clearData, string Password)
	{
		PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(Password, new byte[]
		{
			73,
			118,
			97,
			110,
			32,
			77,
			101,
			100,
			118,
			101,
			100,
			101,
			118
		});
		return EnDec.Encrypt(clearData, passwordDeriveBytes.GetBytes(32), passwordDeriveBytes.GetBytes(16));
	}

	// Token: 0x0600000C RID: 12 RVA: 0x000023D0 File Offset: 0x000005D0
	public static void Encrypt(string fileIn, string fileOut, string Password)
	{
		FileStream fileStream = new FileStream(fileIn, FileMode.Open, FileAccess.Read);
		FileStream stream = new FileStream(fileOut, FileMode.OpenOrCreate, FileAccess.Write);
		PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(Password, new byte[]
		{
			73,
			118,
			97,
			110,
			32,
			77,
			101,
			100,
			118,
			101,
			100,
			101,
			118
		});
		Rijndael rijndael = Rijndael.Create();
		rijndael.Key = passwordDeriveBytes.GetBytes(32);
		rijndael.IV = passwordDeriveBytes.GetBytes(16);
		CryptoStream cryptoStream = new CryptoStream(stream, rijndael.CreateEncryptor(), CryptoStreamMode.Write);
		int num = 4096;
		byte[] buffer = new byte[num];
		int num2;
		do
		{
			num2 = fileStream.Read(buffer, 0, num);
			cryptoStream.Write(buffer, 0, num2);
		}
		while (num2 != 0);
		cryptoStream.Close();
		fileStream.Close();
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002488 File Offset: 0x00000688
	public static byte[] Decrypt(byte[] cipherData, byte[] Key, byte[] IV)
	{
		MemoryStream memoryStream = new MemoryStream();
		Rijndael rijndael = Rijndael.Create();
		rijndael.Key = Key;
		rijndael.IV = IV;
		CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(cipherData, 0, cipherData.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	// Token: 0x0600000E RID: 14 RVA: 0x000024F8 File Offset: 0x000006F8
	public static string Decrypt(string cipherText, string Password)
	{
		byte[] cipherData = Convert.FromBase64String(cipherText);
		PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(Password, new byte[]
		{
			73,
			118,
			97,
			110,
			32,
			77,
			101,
			100,
			118,
			101,
			100,
			101,
			118
		});
		byte[] bytes = EnDec.Decrypt(cipherData, passwordDeriveBytes.GetBytes(32), passwordDeriveBytes.GetBytes(16));
		return Encoding.Unicode.GetString(bytes);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002560 File Offset: 0x00000760
	public static byte[] Decrypt(byte[] cipherData, string Password)
	{
		PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(Password, new byte[]
		{
			73,
			118,
			97,
			110,
			32,
			77,
			101,
			100,
			118,
			101,
			100,
			101,
			118
		});
		return EnDec.Decrypt(cipherData, passwordDeriveBytes.GetBytes(32), passwordDeriveBytes.GetBytes(16));
	}

	// Token: 0x06000010 RID: 16 RVA: 0x000025B8 File Offset: 0x000007B8
	public static void Decrypt(string fileIn, string fileOut, string Password)
	{
		FileStream fileStream = new FileStream(fileIn, FileMode.Open, FileAccess.Read);
		FileStream stream = new FileStream(fileOut, FileMode.OpenOrCreate, FileAccess.Write);
		PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(Password, new byte[]
		{
			73,
			118,
			97,
			110,
			32,
			77,
			101,
			100,
			118,
			101,
			100,
			101,
			118
		});
		Rijndael rijndael = Rijndael.Create();
		rijndael.Key = passwordDeriveBytes.GetBytes(32);
		rijndael.IV = passwordDeriveBytes.GetBytes(16);
		CryptoStream cryptoStream = new CryptoStream(stream, rijndael.CreateDecryptor(), CryptoStreamMode.Write);
		int num = 4096;
		byte[] buffer = new byte[num];
		int num2;
		do
		{
			num2 = fileStream.Read(buffer, 0, num);
			cryptoStream.Write(buffer, 0, num2);
		}
		while (num2 != 0);
		cryptoStream.Close();
		fileStream.Close();
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002670 File Offset: 0x00000870
	public static string Md5(string originalPassword)
	{
		MD5 md = new MD5CryptoServiceProvider();
		byte[] bytes = Encoding.Default.GetBytes(originalPassword);
		byte[] value = md.ComputeHash(bytes);
		return BitConverter.ToString(value);
	}
}
