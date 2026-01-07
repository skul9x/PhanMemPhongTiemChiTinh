using System;

namespace HttpWebAdapters
{
	// Token: 0x02000007 RID: 7
	public class HttpWebRequestMethod
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x000028C2 File Offset: 0x00000AC2
		private HttpWebRequestMethod(string m)
		{
			this.method = m;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000028D4 File Offset: 0x00000AD4
		public override string ToString()
		{
			return this.method;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000028EC File Offset: 0x00000AEC
		public static HttpWebRequestMethod Parse(string s)
		{
			HttpWebRequestMethod result;
			if (s == HttpWebRequestMethod.SGET)
			{
				result = HttpWebRequestMethod.GET;
			}
			else
			{
				result = HttpWebRequestMethod.POST;
			}
			return result;
		}

		// Token: 0x04000004 RID: 4
		private string method;

		// Token: 0x04000005 RID: 5
		private static readonly string SGET = "GET";

		// Token: 0x04000006 RID: 6
		private static readonly string SPOST = "POST";

		// Token: 0x04000007 RID: 7
		public static readonly HttpWebRequestMethod GET = new HttpWebRequestMethod(HttpWebRequestMethod.SGET);

		// Token: 0x04000008 RID: 8
		public static readonly HttpWebRequestMethod POST = new HttpWebRequestMethod(HttpWebRequestMethod.SPOST);
	}
}
