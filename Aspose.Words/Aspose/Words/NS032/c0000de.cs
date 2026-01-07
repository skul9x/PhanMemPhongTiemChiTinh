using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS032
{
	// Token: 0x0200033E RID: 830
	internal class c0000de
	{
		// Token: 0x06001CE0 RID: 7392 RVA: 0x00097A48 File Offset: 0x00095C48
		public c0000de(string name) : this(name, new MemoryStream())
		{
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x00097A58 File Offset: 0x00095C58
		public c0000de(string name, MemoryStream ms)
		{
			c0001c3.m000651(name, "PackagePart.Name");
			this.f00055e = name;
			this.f000560 = ms;
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x00097A7C File Offset: 0x00095C7C
		public void m000268(string p0)
		{
			using (Stream stream = File.Create(p0))
			{
				this.f000560.Position = 0L;
				c0001c3.m000646(this.f000560, stream);
				this.f000560.Position = 0L;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x00097AD4 File Offset: 0x00095CD4
		public string p0000a1
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x00097ADC File Offset: 0x00095CDC
		public string p0000a3
		{
			get
			{
				return Path.GetExtension(this.f00055e);
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x00097AEC File Offset: 0x00095CEC
		public MemoryStream p0000a4
		{
			get
			{
				return this.f000560;
			}
		}

		// Token: 0x04001920 RID: 6432
		private readonly string f00055e;

		// Token: 0x04001921 RID: 6433
		private readonly MemoryStream f000560;
	}
}
