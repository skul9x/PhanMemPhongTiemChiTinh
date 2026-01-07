using System;
using System.IO;
using System.Text;

namespace Aspose.Words.NS016
{
	// Token: 0x02000257 RID: 599
	internal abstract class c00021b
	{
		// Token: 0x0600141B RID: 5147 RVA: 0x000527E4 File Offset: 0x000509E4
		protected c00021b(Encoding textEncoding, string contentType, string uri)
		{
			this.f000aea = textEncoding;
			this.f000aa4 = contentType;
			this.f000aeb = uri;
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x00052804 File Offset: 0x00050A04
		internal bool p000182
		{
			get
			{
				return this.f000aea != null;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x00052814 File Offset: 0x00050A14
		internal Encoding p000183
		{
			get
			{
				return this.f000aea;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x0005281C File Offset: 0x00050A1C
		internal string p00016a
		{
			get
			{
				return this.f000aa4;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x0600141F RID: 5151 RVA: 0x00052824 File Offset: 0x00050A24
		internal string p000184
		{
			get
			{
				return this.f000aeb;
			}
		}

		// Token: 0x06001420 RID: 5152
		internal abstract MemoryStream m000705();

		// Token: 0x040014DF RID: 5343
		private readonly Encoding f000aea;

		// Token: 0x040014E0 RID: 5344
		private readonly string f000aa4;

		// Token: 0x040014E1 RID: 5345
		private readonly string f000aeb;
	}
}
