using System;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS057;

namespace Aspose.Words.NS032
{
	// Token: 0x0200033C RID: 828
	internal class c0000d4
	{
		// Token: 0x06001CD1 RID: 7377 RVA: 0x000977D4 File Offset: 0x000959D4
		public c0000d4()
		{
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x000977E8 File Offset: 0x000959E8
		public c0000d4(string filename)
		{
			using (Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read))
			{
				this.m00024c(stream);
			}
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x00097834 File Offset: 0x00095A34
		public c0000d4(Stream stream)
		{
			this.m00024c(stream);
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x00097850 File Offset: 0x00095A50
		private void m00024c(Stream p0)
		{
			c000510 c = new c000510(p0);
			c00050d c00050d;
			while ((c00050d = c.m000d67()) != null)
			{
				c0000de c0000de = new c0000de(c0000d4.m000251(c00050d.p0000a1));
				c0001c3.m000646(c, c0000de.p0000a4);
				c0000de.p0000a4.Position = 0L;
				this.f00053a.m000063(c0000de);
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x000978A8 File Offset: 0x00095AA8
		public c0000dd p000089
		{
			get
			{
				return this.f00053a;
			}
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x000978B0 File Offset: 0x00095AB0
		public c0000de m00024d(string p0)
		{
			return this.f00053a.get_p000013(p0);
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x000978C0 File Offset: 0x00095AC0
		public void m00024e(Stream p0, string p1, long p2)
		{
			c00050c c00050c = new c00050c(p0);
			c00050c.m000963(5);
			c0000d4.m00024f(c00050c, p1, p2);
			foreach (object obj in this.f00053a)
			{
				c0000de c0000de = (c0000de)obj;
				c00050d p3 = new c00050d(c0000d4.m000250(c0000de.p0000a1));
				c00050c.m0013b3(p3);
				c0000de.p0000a4.Position = 0L;
				c0001c3.m000646(c0000de.p0000a4, c00050c);
			}
			c00050c.Flush();
			c00050c.Finish();
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x00097968 File Offset: 0x00095B68
		internal static void m00024f(c00050c p0, string p1, long p2)
		{
			byte[] bytes = new ASCIIEncoding().GetBytes(p1);
			p0.m0013b3(new c00050d("mimetype")
			{
				p0003a4 = enum00050a.f0017ff,
				p00013c = (long)bytes.Length,
				p0003a3 = p2
			});
			p0.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x000979B8 File Offset: 0x00095BB8
		private static string m000250(string p0)
		{
			return p0.TrimStart(new char[]
			{
				'/'
			});
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x000979D8 File Offset: 0x00095BD8
		private static string m000251(string p0)
		{
			return "/" + p0;
		}

		// Token: 0x0400191E RID: 6430
		private readonly c0000dd f00053a = new c0000dd();
	}
}
