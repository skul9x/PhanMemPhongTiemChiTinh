using System;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x02000010 RID: 16
	public class DeviceHelper
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00003DF0 File Offset: 0x00001FF0
		static DeviceHelper()
		{
			new DeviceHelper();
		}

		// Token: 0x04000037 RID: 55
		public const char NULL = '\0';

		// Token: 0x04000038 RID: 56
		public const char STX = '\u0002';

		// Token: 0x04000039 RID: 57
		public const char ETX = '\u0003';

		// Token: 0x0400003A RID: 58
		public const char EOT = '\u0004';

		// Token: 0x0400003B RID: 59
		public const char ENQ = '\u0005';

		// Token: 0x0400003C RID: 60
		public const char ACK = '\u0006';

		// Token: 0x0400003D RID: 61
		public const char CR = '\r';

		// Token: 0x0400003E RID: 62
		public const char LF = '\n';

		// Token: 0x0400003F RID: 63
		public const char VT = '\v';

		// Token: 0x04000040 RID: 64
		public const char NAK = '\u0015';

		// Token: 0x04000041 RID: 65
		public const char ETB = '\u0017';

		// Token: 0x04000042 RID: 66
		public const char FS = '\u001c';

		// Token: 0x04000043 RID: 67
		public const char GS = '\u001d';

		// Token: 0x04000044 RID: 68
		public const char RS = '\u001e';

		// Token: 0x04000045 RID: 69
		public const char SOH = '\u0001';

		// Token: 0x04000046 RID: 70
		public const char SYN = '\u0016';

		// Token: 0x04000047 RID: 71
		public const char DC1 = '\u0011';

		// Token: 0x04000048 RID: 72
		public const char DC2 = '\u0012';

		// Token: 0x04000049 RID: 73
		public const char DC3 = '\u0013';

		// Token: 0x0400004A RID: 74
		public const char DC4 = '\u0014';

		// Token: 0x0400004B RID: 75
		private static readonly string[] VietnameseSigns = new string[]
		{
			"aAeEoOuUiIdDyY",
			"áàạảãâấầậẩẫăắằặẳẵ",
			"ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
			"éèẹẻẽêếềệểễ",
			"ÉÈẸẺẼÊẾỀỆỂỄ",
			"óòọỏõôốồộổỗơớờợởỡ",
			"ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
			"úùụủũưứừựửữ",
			"ÚÙỤỦŨƯỨỪỰỬỮ",
			"íìịỉĩ",
			"ÍÌỊỈĨ",
			"đ",
			"Đ",
			"ýỳỵỷỹ",
			"ÝỲỴỶỸ"
		};

		// Token: 0x0400004C RID: 76
		private static readonly string _barcodeType = string.Empty;

		// Token: 0x0400004D RID: 77
		public static readonly string CRLF = string.Format("{0}{1}", '\r', '\n');
	}
}
