using System;
using System.Drawing;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002CF RID: 719
	internal class c0002c7
	{
		// Token: 0x06001936 RID: 6454 RVA: 0x00075B44 File Offset: 0x00073D44
		internal c0002c7(c00057e part)
		{
			this.f000f20 = part;
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x00075B54 File Offset: 0x00073D54
		internal virtual void m0005dd(c0002d0 p0)
		{
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x00075B58 File Offset: 0x00073D58
		// (set) Token: 0x06001939 RID: 6457 RVA: 0x00075B6C File Offset: 0x00073D6C
		internal virtual PointF p0001ed
		{
			get
			{
				return new PointF(this.p000171, this.p000172);
			}
			set
			{
				this.p000171 = value.X;
				this.p000172 = value.Y;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x0600193A RID: 6458 RVA: 0x00075B88 File Offset: 0x00073D88
		// (set) Token: 0x0600193B RID: 6459 RVA: 0x00075BB0 File Offset: 0x00073DB0
		internal virtual float p000171
		{
			get
			{
				if (this.f000926 == null)
				{
					return c000603.m00109b(this.f000f20.p0003ed);
				}
				return (float)this.f000926;
			}
			set
			{
				this.f000926 = value;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x00075BC0 File Offset: 0x00073DC0
		// (set) Token: 0x0600193D RID: 6461 RVA: 0x00075BE8 File Offset: 0x00073DE8
		internal virtual float p000172
		{
			get
			{
				if (this.f000927 == null)
				{
					return c000603.m00109b(this.f000f20.p0003ee);
				}
				return (float)this.f000927;
			}
			set
			{
				this.f000927 = value;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x00075BF8 File Offset: 0x00073DF8
		internal virtual float p0000e9
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0000e9);
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x00075C0C File Offset: 0x00073E0C
		internal virtual float p0000b3
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0000b3);
			}
		}

		// Token: 0x040017B8 RID: 6072
		internal c00057e f0001cb;

		// Token: 0x040017B9 RID: 6073
		internal readonly c00057e f000f20;

		// Token: 0x040017BA RID: 6074
		private object f000926;

		// Token: 0x040017BB RID: 6075
		private object f000927;
	}
}
