using System;
using Aspose.Words.NS013;

namespace Aspose.Words.Markup
{
	// Token: 0x02000070 RID: 112
	public class CustomXmlProperty
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x0000F024 File Offset: 0x0000D224
		public CustomXmlProperty(string name, string uri, string value)
		{
			c0001c3.m000650(name, "name");
			this.f00055e = name;
			this.Uri = uri;
			this.Value = value;
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0000F078 File Offset: 0x0000D278
		public string Name
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0000F080 File Offset: 0x0000D280
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x0000F088 File Offset: 0x0000D288
		public string Uri
		{
			get
			{
				return this.f000aeb;
			}
			set
			{
				c0001c3.m000650(value, "uri");
				this.f000aeb = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0000F09C File Offset: 0x0000D29C
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x0000F0A4 File Offset: 0x0000D2A4
		public string Value
		{
			get
			{
				return this.f000a82;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f000a82 = value;
			}
		}

		// Token: 0x040003C8 RID: 968
		private readonly string f00055e = "";

		// Token: 0x040003C9 RID: 969
		private string f000aeb = "";

		// Token: 0x040003CA RID: 970
		private string f000a82 = "";
	}
}
