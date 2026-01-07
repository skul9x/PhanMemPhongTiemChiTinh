using System;
using System.IO;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS011
{
	// Token: 0x02000117 RID: 279
	internal class c00025b : c000039
	{
		// Token: 0x06000B1B RID: 2843 RVA: 0x0002B454 File Offset: 0x00029654
		internal c00025b() : base(enum00003a.f00006d, 2)
		{
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0002B464 File Offset: 0x00029664
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}\n", base.ToString());
			stringBuilder.AppendFormat(string.Intern("ShapeId:{0:X}, ShapeRecordFlags:{1:X}\n"), this.f000ba6, this.f000ba7);
			return stringBuilder.ToString();
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0002B4B8 File Offset: 0x000296B8
		protected override void DoRead(BinaryReader reader)
		{
			this.f000ba6 = reader.ReadInt32();
			this.f000ba7 = reader.ReadInt32();
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0002B4D4 File Offset: 0x000296D4
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f000ba6);
			writer.Write(this.f000ba7);
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x0002B4F0 File Offset: 0x000296F0
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x0002B4F8 File Offset: 0x000296F8
		internal int p0001b6
		{
			get
			{
				return this.f000ba6;
			}
			set
			{
				this.f000ba6 = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x0002B504 File Offset: 0x00029704
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x0002B514 File Offset: 0x00029714
		internal bool p0001b7
		{
			get
			{
				return (this.f000ba7 & 1) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 1, value);
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0002B52C File Offset: 0x0002972C
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x0002B53C File Offset: 0x0002973C
		internal bool p0001b8
		{
			get
			{
				return (this.f000ba7 & 2) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 2, value);
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x0002B554 File Offset: 0x00029754
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x0002B564 File Offset: 0x00029764
		internal bool p0001b9
		{
			get
			{
				return (this.f000ba7 & 4) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 4, value);
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0002B57C File Offset: 0x0002977C
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x0002B58C File Offset: 0x0002978C
		internal bool p0001ba
		{
			get
			{
				return (this.f000ba7 & 8) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 8, value);
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x0002B5A4 File Offset: 0x000297A4
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x0002B5B8 File Offset: 0x000297B8
		internal bool p0001bb
		{
			get
			{
				return (this.f000ba7 & 16) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 16, value);
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x0002B5D0 File Offset: 0x000297D0
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x0002B5E4 File Offset: 0x000297E4
		internal bool p0001bc
		{
			get
			{
				return (this.f000ba7 & 32) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 32, value);
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0002B5FC File Offset: 0x000297FC
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x0002B610 File Offset: 0x00029810
		internal bool p0001bd
		{
			get
			{
				return (this.f000ba7 & 64) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 64, value);
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x0002B628 File Offset: 0x00029828
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x0002B63C File Offset: 0x0002983C
		internal bool p0001be
		{
			get
			{
				return (this.f000ba7 & 128) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 128, value);
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x0002B658 File Offset: 0x00029858
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x0002B66C File Offset: 0x0002986C
		internal bool p0001bf
		{
			get
			{
				return (this.f000ba7 & 256) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 256, value);
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x0002B688 File Offset: 0x00029888
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x0002B69C File Offset: 0x0002989C
		internal bool p0001c0
		{
			get
			{
				return (this.f000ba7 & 1024) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 1024, value);
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x0002B6B8 File Offset: 0x000298B8
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x0002B6CC File Offset: 0x000298CC
		internal bool p0001c1
		{
			get
			{
				return (this.f000ba7 & 512) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 512, value);
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0002B6E8 File Offset: 0x000298E8
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x0002B6FC File Offset: 0x000298FC
		internal bool p0001c2
		{
			get
			{
				return (this.f000ba7 & 2048) != 0;
			}
			set
			{
				this.f000ba7 = c0001c3.m000178(this.f000ba7, 2048, value);
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0002B718 File Offset: 0x00029918
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x0002B728 File Offset: 0x00029928
		internal ShapeType p0001c3
		{
			get
			{
				return (ShapeType)base.p000017.p00001a;
			}
			set
			{
				base.p000017.p00001a = (int)value;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0002B738 File Offset: 0x00029938
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x0002B764 File Offset: 0x00029964
		internal FlipOrientation p0001c4
		{
			get
			{
				if (this.p0001bd && this.p0001be)
				{
					return FlipOrientation.Both;
				}
				if (this.p0001bd)
				{
					return FlipOrientation.Horizontal;
				}
				if (this.p0001be)
				{
					return FlipOrientation.Vertical;
				}
				return FlipOrientation.None;
			}
			set
			{
				switch (value)
				{
				case FlipOrientation.None:
					this.p0001bd = false;
					this.p0001be = false;
					return;
				case FlipOrientation.Horizontal:
					this.p0001bd = true;
					this.p0001be = false;
					return;
				case FlipOrientation.Vertical:
					this.p0001bd = false;
					this.p0001be = true;
					return;
				case FlipOrientation.Both:
					this.p0001bd = true;
					this.p0001be = true;
					return;
				default:
					throw new InvalidOperationException(string.Intern("Unknown flip type."));
				}
			}
		}

		// Token: 0x040008EC RID: 2284
		private int f000ba6;

		// Token: 0x040008ED RID: 2285
		private int f000ba7;
	}
}
