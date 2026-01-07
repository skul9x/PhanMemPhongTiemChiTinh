using System;
using System.Drawing;
using System.IO;
using Aspose.Words.NS013;
using Aspose.Words.NS038;

namespace Aspose.Words.NS039
{
	// Token: 0x02000360 RID: 864
	internal class c000179
	{
		// Token: 0x06001EB9 RID: 7865 RVA: 0x000A6938 File Offset: 0x000A4B38
		public c000179(byte[] imageBytes) : this(new MemoryStream(imageBytes))
		{
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000A6948 File Offset: 0x000A4B48
		public c000179(Stream stream)
		{
			this.f000560 = stream;
			this.f000738 = c0001c1.m00061b(stream);
			this.m0004ad();
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000A69A0 File Offset: 0x000A4BA0
		private void m0004ad()
		{
			this.f000560.Position = 0L;
			BinaryReader p = new BinaryReader(this.f000560);
			if (this.p0000f3)
			{
				this.f00073b = new c00017b();
				this.f00073b.m00001a(p);
			}
			else
			{
				if (this.p0000ee)
				{
					this.f00073a = new c0001bc();
					this.f00073a.m00001a(p);
				}
				this.f000739 = new c000177();
				this.f000739.m00001a(p);
			}
			this.f00073c = (int)this.f000560.Position;
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001EBD RID: 7869 RVA: 0x000A6A30 File Offset: 0x000A4C30
		internal Stream p0000a4
		{
			get
			{
				return this.f000560;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001EBE RID: 7870 RVA: 0x000A6A38 File Offset: 0x000A4C38
		internal int p0000ec
		{
			get
			{
				return this.f00073c;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001EBF RID: 7871 RVA: 0x000A6A40 File Offset: 0x000A4C40
		internal enum00017a p0000ed
		{
			get
			{
				return this.f000738;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x000A6A48 File Offset: 0x000A4C48
		internal bool p0000ee
		{
			get
			{
				return this.f000738 == enum00017a.f000742;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x000A6A54 File Offset: 0x000A4C54
		internal bool p0000ef
		{
			get
			{
				return this.f000738 == enum00017a.f000743;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001EC2 RID: 7874 RVA: 0x000A6A60 File Offset: 0x000A4C60
		internal bool p0000f0
		{
			get
			{
				return this.f000738 == enum00017a.f000745;
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x000A6A6C File Offset: 0x000A4C6C
		internal bool p0000f1
		{
			get
			{
				return this.f000738 == enum00017a.f000744;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x000A6A78 File Offset: 0x000A4C78
		internal bool p0000f2
		{
			get
			{
				return this.p0000f0 || this.p0000f1;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x000A6A8C File Offset: 0x000A4C8C
		internal bool p0000f3
		{
			get
			{
				return this.p0000ef || this.p0000f2;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001EC6 RID: 7878 RVA: 0x000A6AA0 File Offset: 0x000A4CA0
		internal float p0000f4
		{
			get
			{
				switch (this.f000738)
				{
				case enum00017a.f000741:
				case enum00017a.f000742:
					return this.m0004ae();
				case enum00017a.f000743:
				case enum00017a.f000744:
				case enum00017a.f000745:
					return this.f00073b.p0000f4;
				default:
					throw new InvalidOperationException("Unknown metafile type.");
				}
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x000A6AF0 File Offset: 0x000A4CF0
		internal float p0000f5
		{
			get
			{
				switch (this.f000738)
				{
				case enum00017a.f000741:
				case enum00017a.f000742:
					return this.m0004ae();
				case enum00017a.f000743:
				case enum00017a.f000744:
				case enum00017a.f000745:
					return this.f00073b.p0000f5;
				default:
					throw new InvalidOperationException("Unknown metafile type.");
				}
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001EC8 RID: 7880 RVA: 0x000A6B40 File Offset: 0x000A4D40
		public RectangleF p0000f6
		{
			get
			{
				switch (this.f000738)
				{
				case enum00017a.f000741:
					return this.m0004af();
				case enum00017a.f000742:
					if (this.f00073a.p000131)
					{
						return this.f00073a.p000132;
					}
					return c000179.f00073e;
				case enum00017a.f000743:
				case enum00017a.f000744:
				case enum00017a.f000745:
					return this.f00073b.p0000fa;
				default:
					throw new InvalidOperationException("Unknown metafile type.");
				}
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x000A6BB8 File Offset: 0x000A4DB8
		public SizeF p0000f7
		{
			get
			{
				return this.p0000f6.Size;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001ECA RID: 7882 RVA: 0x000A6BD4 File Offset: 0x000A4DD4
		public SizeF p0000f8
		{
			get
			{
				return new SizeF((float)c00026e.m0007f8((double)this.p0000f7.Width, (double)this.p0000f4), (float)c00026e.m0007f8((double)this.p0000f7.Height, (double)this.p0000f5));
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001ECB RID: 7883 RVA: 0x000A6C20 File Offset: 0x000A4E20
		internal int p0000eb
		{
			get
			{
				if (this.p0000f3)
				{
					return 0;
				}
				return this.f000739.p0000eb;
			}
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x000A6C38 File Offset: 0x000A4E38
		private float m0004ae()
		{
			if (this.p0000ee)
			{
				return (float)this.f00073a.p000133;
			}
			return 96f;
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x000A6C54 File Offset: 0x000A4E54
		private RectangleF m0004af()
		{
			if (this.f00073d.IsEmpty)
			{
				c00017e c00017e = new c00017e();
				c000288 c = new c000288(c00017e);
				c00017e.m0004d1(this, c);
				this.f00073d = c.p000132;
			}
			return this.f00073d;
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x000A6C98 File Offset: 0x000A4E98
		public byte[] m0004b0()
		{
			if (this.p0000f3)
			{
				return null;
			}
			c00018d c00018d = new c00018d();
			c00018d.m0004d1(this, null);
			return c00018d.p000580;
		}

		// Token: 0x040019F3 RID: 6643
		public const float f000737 = 96f;

		// Token: 0x040019F4 RID: 6644
		private readonly Stream f000560;

		// Token: 0x040019F5 RID: 6645
		private readonly enum00017a f000738;

		// Token: 0x040019F6 RID: 6646
		private c000177 f000739;

		// Token: 0x040019F7 RID: 6647
		private c0001bc f00073a;

		// Token: 0x040019F8 RID: 6648
		private c00017b f00073b;

		// Token: 0x040019F9 RID: 6649
		private int f00073c;

		// Token: 0x040019FA RID: 6650
		private RectangleF f00073d;

		// Token: 0x040019FB RID: 6651
		public static readonly RectangleF f00073e = new RectangleF(0f, 0f, 1280f, 1024f);

		// Token: 0x040019FC RID: 6652
		public static SizeF f00073f = new SizeF(1280f, 1024f);
	}
}
