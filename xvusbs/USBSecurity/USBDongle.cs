using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using AppType;
using SecureDongle;
using xvect;

namespace USBSecurity
{
	// Token: 0x02000004 RID: 4
	public class USBDongle
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002134 File Offset: 0x00000334
		public USBDongle(AppEnum.HIDReaderType _HIDReaderType)
		{
			this._HIDReaderType = _HIDReaderType;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002188 File Offset: 0x00000388
		private List<string> getAllUSBDongleSerialsFromFile()
		{
			List<string> list = new List<string>();
			List<string> result;
			try
			{
				if (!File.Exists(this.m_strUSBSerialConfigPath))
				{
					result = list;
				}
				else
				{
					this.m_ect.sPwd = new fUSBDongle().Tag.ToString();
					using (StreamReader streamReader = new StreamReader(this.m_strUSBSerialConfigPath))
					{
						string chuoi = streamReader.ReadToEnd();
						string text = this.m_ect.GiaiMa(chuoi);
						string[] array = text.Split(new char[]
						{
							'@'
						});
						foreach (string item in array)
						{
							list.Add(item);
						}
						result = list;
					}
				}
			}
			catch
			{
				result = list;
			}
			return result;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002274 File Offset: 0x00000474
		private List<string> getAllUSBDongleSerials()
		{
			List<string> list = new List<string>();
			List<string> result;
			try
			{
				if (this.m_strEncryptedSerial.Trim() == "")
				{
					result = list;
				}
				else
				{
					this.m_ect.sPwd = this._fUSBDongle.Tag.ToString();
					string text = this.m_ect.GiaiMa(this.m_strEncryptedSerial);
					string[] array = text.Split(new char[]
					{
						'@'
					});
					foreach (string item in array)
					{
						list.Add(item);
					}
					result = list;
				}
			}
			catch
			{
				result = list;
			}
			return result;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000233C File Offset: 0x0000053C
		public bool IsValidUSBDongle(string SecurityPWD, ref string ErrMsg)
		{
			bool result;
			try
			{
				ErrMsg = "";
				byte[] array = new byte[1000];
				object obj = new object();
				ushort num = 0;
				ushort num2 = 0;
				ushort num3 = 0;
				ushort num4 = 0;
				ushort num5 = 0;
				uint num6 = 0U;
				uint num7 = 0U;
				int num8 = 0;
				uint[] array2 = new uint[32];
				if (SecurityPWD.Trim() != this._fUSBDongle.Tag.ToString().Trim())
				{
					ErrMsg = "Bạn chưa được phép sử dụng thư viện USBSecurity";
					result = false;
				}
				else
				{
					this.pass1 = 47918;
					this.pass2 = 20824;
					this.pass3 = 33094;
					this.pass4 = 25105;
					num2 = this.pass1;
					num3 = this.pass2;
					num4 = this.pass3;
					num5 = this.pass4;
					SecureDonglecom secureDonglecom = new SecureDonglecomClass();
					obj = array;
					ulong num9 = (ulong)secureDonglecom.SecureDongle(1, ref num, ref num6, ref num7, ref num2, ref num3, ref num4, ref num5, ref obj);
					if (0UL != num9)
					{
						ErrMsg = "Không tìm thấy khóa cứng USB cắm vào máy tính. Đề nghị cắm khóa cứng USB vào máy tính và khởi động lại phần mềm";
						result = false;
					}
					else
					{
						array2[num8] = num6;
						num8++;
						ulong num10 = 0UL;
						while (num10 == 0UL)
						{
							num10 = (ulong)secureDonglecom.SecureDongle(2, ref num, ref num6, ref num7, ref num2, ref num3, ref num4, ref num5, ref obj);
							if (num10 == 0UL)
							{
								array2[num8] = num6;
								num8++;
							}
						}
						List<string> list = new List<string>();
						if (this._HIDReaderType == AppEnum.HIDReaderType.FromFile)
						{
							list = this.getAllUSBDongleSerialsFromFile();
						}
						else
						{
							list = this.getAllUSBDongleSerials();
						}
						if (list.Count <= 0)
						{
							ErrMsg = "HID data file not Found!";
							result = false;
						}
						else
						{
							bool flag = false;
							string text = "";
							for (int i = 0; i < num8; i++)
							{
								string text2 = array2[i].ToString().Trim();
								if (text2.Trim() == "")
								{
									text2 = "-1-2-3-4-5-6-7-8-9-10";
								}
								if (list.Contains(text2))
								{
									flag = true;
									break;
								}
								text = text + text2 + ";";
							}
							if (text.Trim().Length > 0)
							{
								text = text.Substring(0, text.Trim().Length - 1);
							}
							if (!flag)
							{
								ErrMsg = "Khóa cứng USB bạn đang cắm chưa được đăng ký sử dụng cho phần mềm này. Liên hệ với nhà cung cấp phần mềm để biết thêm chi tiết:\n" + text;
								result = false;
							}
							else
							{
								result = true;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ErrMsg = "Exception happend when checking USBDongle:\n" + ex.ToString();
				result = false;
			}
			return result;
		}

		// Token: 0x04000002 RID: 2
		private ushort pass1;

		// Token: 0x04000003 RID: 3
		private ushort pass2;

		// Token: 0x04000004 RID: 4
		private ushort pass3;

		// Token: 0x04000005 RID: 5
		private ushort pass4;

		// Token: 0x04000006 RID: 6
		private string m_strUSBSerialConfigPath = Application.StartupPath + "\\HID.dat";

		// Token: 0x04000007 RID: 7
		private string m_strEncryptedSerial = "kbQhwxqT5kzkfnlRZg5pPJuDZNXdGME4HJe49ZNUiEM=";

		// Token: 0x04000008 RID: 8
		private Encrypt m_ect = new Encrypt();

		// Token: 0x04000009 RID: 9
		private fUSBDongle _fUSBDongle = new fUSBDongle();

		// Token: 0x0400000A RID: 10
		private AppEnum.HIDReaderType _HIDReaderType;

		// Token: 0x02000005 RID: 5
		private enum SDCmd : ushort
		{
			// Token: 0x0400000C RID: 12
			SD_FIND = 1,
			// Token: 0x0400000D RID: 13
			SD_FIND_NEXT,
			// Token: 0x0400000E RID: 14
			SD_OPEN,
			// Token: 0x0400000F RID: 15
			SD_CLOSE,
			// Token: 0x04000010 RID: 16
			SD_READ,
			// Token: 0x04000011 RID: 17
			SD_WRITE,
			// Token: 0x04000012 RID: 18
			SD_RANDOM,
			// Token: 0x04000013 RID: 19
			SD_SEED,
			// Token: 0x04000014 RID: 20
			SD_READ_USERID = 10,
			// Token: 0x04000015 RID: 21
			SD_CHECK_MODULE = 12,
			// Token: 0x04000016 RID: 22
			SD_CALCULATE1 = 14,
			// Token: 0x04000017 RID: 23
			SD_CALCULATE2,
			// Token: 0x04000018 RID: 24
			SD_CALCULATE3
		}

		// Token: 0x02000006 RID: 6
		private enum SDErrCode : uint
		{
			// Token: 0x0400001A RID: 26
			ERR_SUCCESS,
			// Token: 0x0400001B RID: 27
			ERR_NO_PARALLEL_PORT = 2150629377U,
			// Token: 0x0400001C RID: 28
			ERR_NO_DRIVER,
			// Token: 0x0400001D RID: 29
			ERR_NO_DONGLE,
			// Token: 0x0400001E RID: 30
			ERR_INVALID_PASSWORD,
			// Token: 0x0400001F RID: 31
			ERR_INVALID_PASSWORD_OR_ID,
			// Token: 0x04000020 RID: 32
			ERR_SETID,
			// Token: 0x04000021 RID: 33
			ERR_INVALID_ADDR_OR_SIZE,
			// Token: 0x04000022 RID: 34
			ERR_UNKNOWN_COMMAND,
			// Token: 0x04000023 RID: 35
			ERR_NOTBELEVEL3,
			// Token: 0x04000024 RID: 36
			ERR_READ,
			// Token: 0x04000025 RID: 37
			ERR_WRITE,
			// Token: 0x04000026 RID: 38
			ERR_RANDOM,
			// Token: 0x04000027 RID: 39
			ERR_SEED,
			// Token: 0x04000028 RID: 40
			ERR_CALCULATE,
			// Token: 0x04000029 RID: 41
			ERR_NO_OPEN,
			// Token: 0x0400002A RID: 42
			ERR_OPEN_OVERFLOW,
			// Token: 0x0400002B RID: 43
			ERR_NOMORE,
			// Token: 0x0400002C RID: 44
			ERR_NEED_FIND,
			// Token: 0x0400002D RID: 45
			ERR_DECREASE,
			// Token: 0x0400002E RID: 46
			ERR_AR_BADCOMMAND,
			// Token: 0x0400002F RID: 47
			ERR_AR_UNKNOWN_OPCODE,
			// Token: 0x04000030 RID: 48
			ERR_AR_WRONGBEGIN,
			// Token: 0x04000031 RID: 49
			ERR_AR_WRONG_END,
			// Token: 0x04000032 RID: 50
			ERR_AR_VALUEOVERFLOW,
			// Token: 0x04000033 RID: 51
			ERR_UNKNOWN = 2150694911U,
			// Token: 0x04000034 RID: 52
			ERR_RECEIVE_NULL = 2150629632U,
			// Token: 0x04000035 RID: 53
			ERR_PRNPORT_BUSY
		}
	}
}
