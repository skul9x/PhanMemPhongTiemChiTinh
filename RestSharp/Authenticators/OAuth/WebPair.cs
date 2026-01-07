using System;

namespace RestSharp.Authenticators.OAuth
{
	// Token: 0x0200000E RID: 14
	internal class WebPair
	{
		// Token: 0x0600006B RID: 107 RVA: 0x00003282 File Offset: 0x00001482
		public WebPair(string name, string value)
		{
			this.Name = name;
			this.Value = value;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003298 File Offset: 0x00001498
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000032A0 File Offset: 0x000014A0
		public string Value { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000032A9 File Offset: 0x000014A9
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000032B1 File Offset: 0x000014B1
		public string Name { get; set; }
	}
}
