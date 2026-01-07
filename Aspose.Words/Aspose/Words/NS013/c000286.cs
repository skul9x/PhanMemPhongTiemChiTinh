using System;

namespace Aspose.Words.NS013
{
	// Token: 0x020001BD RID: 445
	internal class c000286
	{
		// Token: 0x06001078 RID: 4216 RVA: 0x0003DEAC File Offset: 0x0003C0AC
		public static bool m000861(string p0)
		{
			return 0 <= p0.IndexOf("Symbol") || 0 <= p0.IndexOf("Webdings") || 0 <= p0.IndexOf("Wingdings") || 0 <= p0.IndexOf("Dingbats");
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0003DEEC File Offset: 0x0003C0EC
		public static string m000862(string p0)
		{
			if (p0 == "Helv")
			{
				return "Arial";
			}
			if (p0 == "Tms Rmn")
			{
				return "Times New Roman";
			}
			if (p0 == "Courier")
			{
				return "Courier New";
			}
			return p0;
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x0003DF28 File Offset: 0x0003C128
		public static char m000863(char p0)
		{
			if (p0 < '' || p0 > '')
			{
				return p0;
			}
			return p0 - '';
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x0003DF44 File Offset: 0x0003C144
		public static char m000864(char p0)
		{
			return p0 + '';
		}
	}
}
