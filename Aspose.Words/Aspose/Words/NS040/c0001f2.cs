using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS040
{
	// Token: 0x0200039C RID: 924
	internal class c0001f2
	{
		// Token: 0x060020F1 RID: 8433 RVA: 0x000AE598 File Offset: 0x000AC798
		public c0001f2(string partName, string contentType)
		{
			c0001c3.m000651(partName, "name");
			this.f00055e = partName;
			this.f000aa4 = contentType;
			this.f000560 = new MemoryStream();
			this.f000949 = new c0001cd(partName);
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x000AE5D0 File Offset: 0x000AC7D0
		public void m000268(string p0)
		{
			using (Stream stream = File.Create(p0))
			{
				this.f000560.Position = 0L;
				c0001c3.m000646(this.f000560, stream);
				this.f000560.Position = 0L;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060020F3 RID: 8435 RVA: 0x000AE628 File Offset: 0x000AC828
		public string p0000a1
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060020F4 RID: 8436 RVA: 0x000AE630 File Offset: 0x000AC830
		public string p0000a3
		{
			get
			{
				return Path.GetExtension(this.f00055e).TrimStart(new char[]
				{
					'.'
				});
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060020F5 RID: 8437 RVA: 0x000AE65C File Offset: 0x000AC85C
		// (set) Token: 0x060020F6 RID: 8438 RVA: 0x000AE664 File Offset: 0x000AC864
		public string p00016a
		{
			get
			{
				return this.f000aa4;
			}
			set
			{
				this.f000aa4 = value;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060020F7 RID: 8439 RVA: 0x000AE670 File Offset: 0x000AC870
		// (set) Token: 0x060020F8 RID: 8440 RVA: 0x000AE678 File Offset: 0x000AC878
		public MemoryStream p0000a4
		{
			get
			{
				return this.f000560;
			}
			set
			{
				this.f000560 = value;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060020F9 RID: 8441 RVA: 0x000AE684 File Offset: 0x000AC884
		public c0001cd p000137
		{
			get
			{
				return this.f000949;
			}
		}

		// Token: 0x04001CB8 RID: 7352
		private readonly string f00055e;

		// Token: 0x04001CB9 RID: 7353
		private string f000aa4;

		// Token: 0x04001CBA RID: 7354
		private MemoryStream f000560;

		// Token: 0x04001CBB RID: 7355
		private readonly c0001cd f000949;
	}
}
