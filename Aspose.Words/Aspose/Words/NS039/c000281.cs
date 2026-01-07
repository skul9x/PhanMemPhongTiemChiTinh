using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS038;

namespace Aspose.Words.NS039
{
	// Token: 0x02000371 RID: 881
	internal class c000281 : i0001d7
	{
		// Token: 0x06001FE5 RID: 8165 RVA: 0x000A9F5C File Offset: 0x000A815C
		internal c000281()
		{
			this.f0006f4 = enum00027f.f0008e8;
			this.f000c25 = Color.White;
			this.f000c26 = Color.Empty;
			this.f000c27 = enum0001ce.f00094c;
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x000A9F88 File Offset: 0x000A8188
		internal void m000697(c000197 p0)
		{
			this.f0006f4 = (enum00027f)p0.ReadInt16();
			this.f000c25 = p0.m0002c7();
			this.f000c27 = (enum0001ce)p0.ReadInt16();
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x000A9FB0 File Offset: 0x000A81B0
		internal void m00081b(c000197 p0)
		{
			this.f0006f4 = enum00027f.f000c1b;
			this.f000c28 = WrapMode.Tile;
			this.f000ac0 = (Image.FromStream(p0.BaseStream) as Bitmap);
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x000A9FDC File Offset: 0x000A81DC
		internal void m00081c(c000197 p0)
		{
			this.f0006f4 = enum00027f.f000c1b;
			this.f000c28 = WrapMode.Tile;
			int p = (int)(p0.BaseStream.Length - p0.BaseStream.Position);
			this.f000ac0 = c0001c1.m00061d(p0, p);
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x000AA024 File Offset: 0x000A8224
		internal void m000698(c000198 p0)
		{
			this.f000925 = p0.ReadUInt32();
			this.f0006f4 = (enum00027f)p0.ReadUInt32();
			this.f000c25 = p0.m0002c7();
			this.f000c27 = (enum0001ce)p0.ReadInt32();
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x000AA058 File Offset: 0x000A8258
		internal void m00081d(c000198 p0)
		{
			this.f000925 = p0.ReadUInt32();
			this.f0006f4 = enum00027f.f000c1b;
			this.f000c28 = WrapMode.Tile;
			p0.ReadInt32();
			p0.ReadInt32();
			int p = p0.ReadInt32();
			p0.ReadInt32();
			int p2 = p0.ReadInt32();
			p0.ReadInt32();
			this.f000ac0 = c0001c1.m00061d(p0, p, p2);
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x000AA0BC File Offset: 0x000A82BC
		internal Brush m00081e(Matrix p0)
		{
			enum00027f enum00027f = this.f0006f4;
			switch (enum00027f)
			{
			case enum00027f.f0008e8:
				this.f0008ce = new SolidBrush(this.f000c25);
				break;
			case enum00027f.f0007ca:
				return null;
			case enum00027f.f000ad4:
				this.f0008ce = new HatchBrush((HatchStyle)this.f000c27, this.f000c25, this.f000c26);
				break;
			case enum00027f.f0008e9:
			case enum00027f.f000c15:
			case enum00027f.f000c16:
			case enum00027f.f000c17:
			case enum00027f.f000c18:
			case enum00027f.f000c19:
			case enum00027f.f000c1a:
				break;
			default:
				if (enum00027f == enum00027f.f000c1b)
				{
					this.f0008ce = new TextureBrush(this.f000ac0);
					((TextureBrush)this.f0008ce).Transform = p0;
					((TextureBrush)this.f0008ce).WrapMode = this.f000c28;
				}
				break;
			}
			return this.f0008ce;
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001FEC RID: 8172 RVA: 0x000AA17C File Offset: 0x000A837C
		enum00018a i0001d7.p000145
		{
			get
			{
				return enum00018a.f0007bf;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001FED RID: 8173 RVA: 0x000AA180 File Offset: 0x000A8380
		// (set) Token: 0x06001FEE RID: 8174 RVA: 0x000AA188 File Offset: 0x000A8388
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

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001FEF RID: 8175 RVA: 0x000AA194 File Offset: 0x000A8394
		// (set) Token: 0x06001FF0 RID: 8176 RVA: 0x000AA19C File Offset: 0x000A839C
		internal enum00027f p0000ce
		{
			get
			{
				return this.f0006f4;
			}
			set
			{
				this.f0006f4 = value;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x000AA1A8 File Offset: 0x000A83A8
		// (set) Token: 0x06001FF2 RID: 8178 RVA: 0x000AA1B0 File Offset: 0x000A83B0
		internal Color p0001cc
		{
			get
			{
				return this.f000c25;
			}
			set
			{
				this.f000c25 = value;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x000AA1BC File Offset: 0x000A83BC
		// (set) Token: 0x06001FF4 RID: 8180 RVA: 0x000AA1C4 File Offset: 0x000A83C4
		internal Color p0001cd
		{
			get
			{
				return this.f000c26;
			}
			set
			{
				this.f000c26 = value;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x000AA1D0 File Offset: 0x000A83D0
		// (set) Token: 0x06001FF6 RID: 8182 RVA: 0x000AA1D8 File Offset: 0x000A83D8
		internal enum0001ce p0001ce
		{
			get
			{
				return this.f000c27;
			}
			set
			{
				this.f000c27 = value;
			}
		}

		// Token: 0x04001A56 RID: 6742
		private uint f000925;

		// Token: 0x04001A57 RID: 6743
		private enum00027f f0006f4;

		// Token: 0x04001A58 RID: 6744
		private Color f000c25;

		// Token: 0x04001A59 RID: 6745
		private Color f000c26;

		// Token: 0x04001A5A RID: 6746
		private enum0001ce f000c27;

		// Token: 0x04001A5B RID: 6747
		private Brush f0008ce;

		// Token: 0x04001A5C RID: 6748
		private Image f000ac0;

		// Token: 0x04001A5D RID: 6749
		private WrapMode f000c28;
	}
}
