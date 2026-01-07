using System;
using System.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS039
{
	// Token: 0x0200036E RID: 878
	internal class c0001d8 : i0001d7
	{
		// Token: 0x06001FCA RID: 8138 RVA: 0x000A9950 File Offset: 0x000A7B50
		internal c0001d8()
		{
			this.f0006b6 = 0;
			this.f000a19 = 0;
			this.f000a1a = 0;
			this.f0001a7 = FontStyle.Regular;
			this.f0000f7 = false;
			this.f000a1b = false;
			this.f000a1c = false;
			this.f000a1e = "Microsoft Sans Serif";
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x000A99A0 File Offset: 0x000A7BA0
		internal void m000697(c000197 p0)
		{
			this.f0006b6 = (int)p0.ReadInt16();
			p0.ReadInt16();
			this.f000a19 = (int)p0.ReadInt16();
			p0.ReadInt16();
			this.f000a1a = (int)p0.ReadInt16();
			this.f0000f7 = p0.ReadBoolean();
			this.f000a1b = p0.ReadBoolean();
			this.f000a1c = p0.ReadBoolean();
			this.f000a1d = (int)p0.ReadByte();
			p0.ReadByte();
			p0.ReadByte();
			p0.ReadByte();
			p0.ReadByte();
			this.f000a1e = p0.m000545(32);
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x000A9A3C File Offset: 0x000A7C3C
		internal void m000698(c000198 p0)
		{
			this.f000925 = p0.ReadUInt32();
			this.f0006b6 = p0.ReadInt32();
			p0.ReadInt32();
			this.f000a19 = p0.ReadInt32();
			p0.ReadInt32();
			this.f000a1a = p0.ReadInt32();
			this.f0000f7 = p0.ReadBoolean();
			this.f000a1b = p0.ReadBoolean();
			this.f000a1c = p0.ReadBoolean();
			this.f000a1d = (int)p0.ReadByte();
			p0.ReadByte();
			p0.ReadByte();
			p0.ReadByte();
			p0.ReadByte();
			this.f000a1e = p0.m000545(32);
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x000A9AE4 File Offset: 0x000A7CE4
		internal c0001d4 m000699()
		{
			return c0001d4.m000694(this.f000a1e, this.m00069b(), this.m00069a());
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x000A9B00 File Offset: 0x000A7D00
		private FontStyle m00069a()
		{
			if (this.f0001a7 != FontStyle.Regular)
			{
				return this.f0001a7;
			}
			if (this.f000a1a >= 700)
			{
				this.f0001a7 |= FontStyle.Bold;
			}
			if (this.f0000f7)
			{
				this.f0001a7 |= FontStyle.Italic;
			}
			if (this.f000a1b)
			{
				this.f0001a7 |= FontStyle.Underline;
			}
			if (this.f000a1c)
			{
				this.f0001a7 |= FontStyle.Strikeout;
			}
			return this.f0001a7;
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x000A9B80 File Offset: 0x000A7D80
		private float m00069b()
		{
			if (this.f0006b6 != 0)
			{
				return (float)Math.Abs(this.f0006b6);
			}
			return 12f;
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x000A9B9C File Offset: 0x000A7D9C
		enum00018a i0001d7.p000145
		{
			get
			{
				return enum00018a.f0007c4;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x000A9BA0 File Offset: 0x000A7DA0
		// (set) Token: 0x06001FD2 RID: 8146 RVA: 0x000A9BA8 File Offset: 0x000A7DA8
		public uint p000144
		{
			get
			{
				return this.f000925;
			}
			set
			{
				this.f000925 = value;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x000A9BB4 File Offset: 0x000A7DB4
		internal float p000146
		{
			get
			{
				return (float)this.f000a19 / 10f;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x000A9BC4 File Offset: 0x000A7DC4
		// (set) Token: 0x06001FD5 RID: 8149 RVA: 0x000A9BCC File Offset: 0x000A7DCC
		internal string p000147
		{
			get
			{
				return this.f000a1e;
			}
			set
			{
				this.f000a1e = value;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x000A9BD8 File Offset: 0x000A7DD8
		internal int p000148
		{
			get
			{
				return this.f000a1d;
			}
		}

		// Token: 0x04001A3E RID: 6718
		public const string f000a17 = "Microsoft Sans Serif";

		// Token: 0x04001A3F RID: 6719
		public const float f000a18 = 12f;

		// Token: 0x04001A40 RID: 6720
		private uint f000925;

		// Token: 0x04001A41 RID: 6721
		private FontStyle f0001a7;

		// Token: 0x04001A42 RID: 6722
		private int f0006b6;

		// Token: 0x04001A43 RID: 6723
		private int f000a19;

		// Token: 0x04001A44 RID: 6724
		private int f000a1a;

		// Token: 0x04001A45 RID: 6725
		private bool f0000f7;

		// Token: 0x04001A46 RID: 6726
		private bool f000a1b;

		// Token: 0x04001A47 RID: 6727
		private bool f000a1c;

		// Token: 0x04001A48 RID: 6728
		private int f000a1d;

		// Token: 0x04001A49 RID: 6729
		private string f000a1e;
	}
}
