using System;
using System.Diagnostics;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000673 RID: 1651
	public class TextColumnCollection
	{
		// Token: 0x0600400E RID: 16398 RVA: 0x001481B8 File Offset: 0x001463B8
		internal TextColumnCollection(PageSetup pageSetup)
		{
			this.f0016c7 = pageSetup;
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x001481C8 File Offset: 0x001463C8
		public void SetCount(int newCount)
		{
			if (newCount < 1 || newCount > 45)
			{
				throw new ArgumentOutOfRangeException("newCount");
			}
			this.m000c46(2350, newCount);
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x001481F0 File Offset: 0x001463F0
		// (set) Token: 0x06004011 RID: 16401 RVA: 0x00148204 File Offset: 0x00146404
		public bool EvenlySpaced
		{
			get
			{
				return (bool)this.m0006a1(2360);
			}
			set
			{
				this.m000c46(2360, value);
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06004012 RID: 16402 RVA: 0x00148218 File Offset: 0x00146418
		// (set) Token: 0x06004013 RID: 16403 RVA: 0x00148230 File Offset: 0x00146430
		public double Spacing
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(2370));
			}
			set
			{
				this.m000c46(2370, c00026e.m00040b(value));
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06004014 RID: 16404 RVA: 0x00148248 File Offset: 0x00146448
		public double Width
		{
			get
			{
				double num = (double)this.f0016c7.p000239 - this.Spacing * (double)(this.Count - 1);
				return num / (double)this.Count;
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06004015 RID: 16405 RVA: 0x0014827C File Offset: 0x0014647C
		// (set) Token: 0x06004016 RID: 16406 RVA: 0x00148290 File Offset: 0x00146490
		public bool LineBetween
		{
			get
			{
				return (bool)this.m0006a1(2060);
			}
			set
			{
				this.f0016c7.p000212.m000539(2060, value);
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06004017 RID: 16407 RVA: 0x001482B0 File Offset: 0x001464B0
		public int Count
		{
			get
			{
				return this.p00034e;
			}
		}

		// Token: 0x17000F4F RID: 3919
		public TextColumn this[int index]
		{
			get
			{
				return this.p00034f.get_p000013(index);
			}
		}

		// Token: 0x06004019 RID: 16409 RVA: 0x001482C8 File Offset: 0x001464C8
		private object m0006a1(int p0)
		{
			object obj = this.f0016c7.p000212.m000537(p0);
			if (obj == null)
			{
				return this.f0016c7.p000212.m000538(p0);
			}
			return obj;
		}

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x0600401A RID: 16410 RVA: 0x00148300 File Offset: 0x00146500
		// (set) Token: 0x0600401B RID: 16411 RVA: 0x00148314 File Offset: 0x00146514
		private int p00034e
		{
			get
			{
				return (int)this.m0006a1(2350);
			}
			set
			{
				this.f0016c7.p000212.m000539(2350, value);
			}
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x0600401C RID: 16412 RVA: 0x00148334 File Offset: 0x00146534
		private c0001df p00034f
		{
			get
			{
				c0001df c0001df = (c0001df)this.f0016c7.p000212.m000537(2380);
				if (c0001df == null)
				{
					c0001df = new c0001df();
					c0001df.m0012e0(this.p00034e);
					this.f0016c7.p000212.m000539(2380, c0001df);
				}
				return c0001df;
			}
		}

		// Token: 0x0600401D RID: 16413 RVA: 0x00148388 File Offset: 0x00146588
		[Conditional("ASPOSE_EDITOR")]
		private static void m000c78()
		{
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x0014838C File Offset: 0x0014658C
		[Conditional("ASPOSE_EDITOR")]
		private static void m000c79()
		{
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x00148390 File Offset: 0x00146590
		[Conditional("ASPOSE_EDITOR")]
		internal static void m000c7a(c0001df p0, TextColumnCollection p1)
		{
		}

		// Token: 0x06004020 RID: 16416 RVA: 0x00148394 File Offset: 0x00146594
		[Conditional("ASPOSE_EDITOR")]
		internal static void m000c7b(TextColumnCollection p0)
		{
		}

		// Token: 0x06004021 RID: 16417 RVA: 0x00148398 File Offset: 0x00146598
		private void m000c46(int p0, object p1)
		{
			if (p0 == 2350)
			{
				int num = (int)p1;
				this.p00034e = num;
				this.p00034f.m0012e0(num);
				return;
			}
			this.f0016c7.p000212.m000539(p0, p1);
		}

		// Token: 0x04002E58 RID: 11864
		private const int f0016c6 = 45;

		// Token: 0x04002E59 RID: 11865
		private readonly PageSetup f0016c7;
	}
}
