using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS072
{
	// Token: 0x020005A6 RID: 1446
	internal class c000620
	{
		// Token: 0x060037E6 RID: 14310 RVA: 0x0012F544 File Offset: 0x0012D744
		public c000620(string fileName, c00061b options)
		{
			c0001c3.m000651(fileName, "fileName");
			this.m001134(File.Create(fileName), options, true);
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x0012F568 File Offset: 0x0012D768
		public c000620(Stream stream, c00061b options)
		{
			this.m001134(stream, options, false);
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x0012F57C File Offset: 0x0012D77C
		public c000620(c00061b options) : this(new MemoryStream(), options)
		{
		}

		// Token: 0x060037E9 RID: 14313 RVA: 0x0012F58C File Offset: 0x0012D78C
		public void m000707()
		{
			this.f001bad.m00118e(this.f0000c2);
			this.f001bab.WriteToPdf(this.f0000c2);
			this.f001bac.WriteToPdf(this.f0000c2);
			int p = this.f0000c2.m0013e6();
			this.m001135(p);
			this.f0000c2.m0007c7("%%EOF");
			if (this.f001baa)
			{
				this.f0000c2.m000011();
			}
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x0012F604 File Offset: 0x0012D804
		public void m001132(float p0, float p1)
		{
			if (this.f001a4d != null)
			{
				throw new InvalidOperationException(string.Intern("Cannot start a new page while another page is not finished."));
			}
			this.f001a4d = new c000653(this.f000129, p0, p1);
			this.f001bac.p0004e2.m00118d(this.f001a4d.p0004e4);
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x0012F65C File Offset: 0x0012D85C
		public void m001132(SizeF p0)
		{
			this.m001132(p0.Width, p0.Height);
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x0012F674 File Offset: 0x0012D874
		public void m001133()
		{
			if (this.f001a4d == null)
			{
				throw new InvalidOperationException(string.Intern("No page to end."));
			}
			this.f001a4d.m001133();
			this.f001a4d.WriteToPdf(this.f0000c2);
			this.f001a4d = null;
		}

		// Token: 0x060037ED RID: 14317 RVA: 0x0012F6B4 File Offset: 0x0012D8B4
		private void m001134(Stream p0, c00061b p1, bool p2)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (p1 == null)
			{
				throw new ArgumentNullException("options");
			}
			this.f001baa = p2;
			this.f000129 = new c000624(this, p1);
			this.f0000c2 = new c000621(p0);
			this.f001bad = new c000657();
			this.f001bab = new c000650(this.f000129);
			this.f001bac = new c000644(this.f000129);
			if (this.f000129.p0004ea)
			{
				this.f0000c2.m0007c7("%PDF-1.4");
				this.f0000c2.m000006(new byte[]
				{
					37,
					200,
					201,
					202,
					203
				}, 0, 5);
				this.f0000c2.m0007c7("");
				return;
			}
			this.f0000c2.m0007c7("%PDF-1.5");
		}

		// Token: 0x060037EE RID: 14318 RVA: 0x0012F788 File Offset: 0x0012D988
		private void m001135(int p0)
		{
			this.f0000c2.m0007c7("trailer");
			this.f0000c2.m001138();
			this.f0000c2.m00113a("/Size", this.f0000c2.p00069d);
			this.f0000c2.m00113a("/Info", this.f001bab.p0004e4);
			this.f0000c2.m00113a("/Root", this.f001bac.p0004e4);
			if (this.f000129.p0004ea)
			{
				this.f0000c2.m00113a("/ID", string.Format("[<{0}><{0}>]", this.m001136()));
			}
			this.f0000c2.m001139();
			this.f0000c2.m0007c7();
			this.f0000c2.m0007c7("startxref");
			this.f0000c2.m0007c7(p0.ToString());
		}

		// Token: 0x060037EF RID: 14319 RVA: 0x0012F868 File Offset: 0x0012DA68
		internal string m001136()
		{
			string s = string.Format("{0}/{1}/{2}/{3}/{4}/{5}/{6}/{7}/{8}", new object[]
			{
				this.p000264.p0000a8,
				this.p000264.p00051c,
				this.p000264.p00051b,
				this.p000264.p00051d,
				this.p000264.p00051a,
				this.p000264.p000230,
				this.p000264.p00051e,
				this.p000264.p00051f,
				DateTime.Now
			});
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			byte[] bytes = utf8Encoding.GetBytes(s);
			MD5 md = new MD5CryptoServiceProvider();
			return BitConverter.ToString(md.ComputeHash(bytes)).Replace("-", "");
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x060037F0 RID: 14320 RVA: 0x0012F944 File Offset: 0x0012DB44
		public Stream p0000a4
		{
			get
			{
				return this.f0000c2.p000110;
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x060037F1 RID: 14321 RVA: 0x0012F954 File Offset: 0x0012DB54
		public c000650 p000264
		{
			get
			{
				return this.f001bab;
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x060037F2 RID: 14322 RVA: 0x0012F95C File Offset: 0x0012DB5C
		internal c000624 p000275
		{
			get
			{
				return this.f000129;
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x060037F3 RID: 14323 RVA: 0x0012F964 File Offset: 0x0012DB64
		// (set) Token: 0x060037F4 RID: 14324 RVA: 0x0012F974 File Offset: 0x0012DB74
		public enum000645 p0004dc
		{
			get
			{
				return this.f001bac.p0004dc;
			}
			set
			{
				this.f001bac.p0004dc = value;
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x060037F5 RID: 14325 RVA: 0x0012F984 File Offset: 0x0012DB84
		// (set) Token: 0x060037F6 RID: 14326 RVA: 0x0012F994 File Offset: 0x0012DB94
		public enum000646 p0004dd
		{
			get
			{
				return this.f001bac.p0004dd;
			}
			set
			{
				this.f001bac.p0004dd = value;
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x060037F7 RID: 14327 RVA: 0x0012F9A4 File Offset: 0x0012DBA4
		internal c000651 p0004de
		{
			get
			{
				return this.f001bac.p0004de;
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x060037F8 RID: 14328 RVA: 0x0012F9B4 File Offset: 0x0012DBB4
		public c000653 p000231
		{
			get
			{
				return this.f001a4d;
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x060037F9 RID: 14329 RVA: 0x0012F9BC File Offset: 0x0012DBBC
		internal c00062a p0004df
		{
			get
			{
				return this.p0004e2.p0004df;
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x060037FA RID: 14330 RVA: 0x0012F9CC File Offset: 0x0012DBCC
		internal c000657 p0004e0
		{
			get
			{
				return this.f001bad;
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x060037FB RID: 14331 RVA: 0x0012F9D4 File Offset: 0x0012DBD4
		internal c00064b p0004e1
		{
			get
			{
				return this.f001bac.p0004e1;
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x060037FC RID: 14332 RVA: 0x0012F9E4 File Offset: 0x0012DBE4
		internal c000642 p0004e2
		{
			get
			{
				return this.f001bac.p0004e2;
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x060037FD RID: 14333 RVA: 0x0012F9F4 File Offset: 0x0012DBF4
		public c000647 p0004e3
		{
			get
			{
				return this.f001bac.p0004e3;
			}
		}

		// Token: 0x0400286E RID: 10350
		private c000621 f0000c2;

		// Token: 0x0400286F RID: 10351
		private bool f001baa;

		// Token: 0x04002870 RID: 10352
		private c000650 f001bab;

		// Token: 0x04002871 RID: 10353
		private c000644 f001bac;

		// Token: 0x04002872 RID: 10354
		private c000653 f001a4d;

		// Token: 0x04002873 RID: 10355
		private c000624 f000129;

		// Token: 0x04002874 RID: 10356
		private c000657 f001bad;
	}
}
