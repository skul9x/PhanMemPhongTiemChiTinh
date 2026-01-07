using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace log4net.Util
{
	// Token: 0x020000DF RID: 223
	public sealed class NativeError
	{
		// Token: 0x06000669 RID: 1641 RVA: 0x00013230 File Offset: 0x00012230
		private NativeError(int number, string message)
		{
			this.m_number = number;
			this.m_message = message;
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00013246 File Offset: 0x00012246
		public int Number
		{
			get
			{
				return this.m_number;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0001324E File Offset: 0x0001224E
		public string Message
		{
			get
			{
				return this.m_message;
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00013258 File Offset: 0x00012258
		public static NativeError GetLastError()
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			return new NativeError(lastWin32Error, NativeError.GetErrorMessage(lastWin32Error));
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00013277 File Offset: 0x00012277
		public static NativeError GetError(int number)
		{
			return new NativeError(number, NativeError.GetErrorMessage(number));
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00013288 File Offset: 0x00012288
		public static string GetErrorMessage(int messageId)
		{
			int num = 256;
			int num2 = 512;
			int num3 = 4096;
			string text = "";
			IntPtr intPtr = 0;
			IntPtr arguments = 0;
			if (messageId != 0)
			{
				int num4 = NativeError.FormatMessage(num | num3 | num2, ref intPtr, messageId, 0, ref text, 255, arguments);
				if (num4 > 0)
				{
					text = text.TrimEnd(new char[]
					{
						'\r',
						'\n'
					});
				}
				else
				{
					text = null;
				}
			}
			else
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00013304 File Offset: 0x00012304
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "0x{0:x8}", new object[]
			{
				this.Number
			}) + ((this.Message != null) ? (": " + this.Message) : "");
		}

		// Token: 0x06000670 RID: 1648
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int FormatMessage(int dwFlags, ref IntPtr lpSource, int dwMessageId, int dwLanguageId, ref string lpBuffer, int nSize, IntPtr Arguments);

		// Token: 0x04000241 RID: 577
		private int m_number;

		// Token: 0x04000242 RID: 578
		private string m_message;
	}
}
