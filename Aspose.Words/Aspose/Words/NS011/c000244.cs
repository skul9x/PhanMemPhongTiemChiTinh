using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000106 RID: 262
	internal class c000244 : c000039
	{
		// Token: 0x06000AB5 RID: 2741 RVA: 0x0002A540 File Offset: 0x00028740
		internal c000244() : base(enum00003a.f00006a, 2)
		{
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0002A550 File Offset: 0x00028750
		internal void m00077b(BinaryReader p0)
		{
			if (this.f000b7e == 4294967295U || this.f000b7d == 0 || this.f000b78 == 0)
			{
				return;
			}
			p0.BaseStream.Position = (long)((ulong)this.f000b7e);
			this.f000b83 = (c000032.m000074(p0) as c00024d);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0002A590 File Offset: 0x00028790
		internal void m00077c(BinaryWriter p0)
		{
			this.f000b7e = (uint)p0.BaseStream.Position;
			this.f000b7c = this.f000b83.m000006(p0);
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x0002A5B8 File Offset: 0x000287B8
		// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x0002A5C0 File Offset: 0x000287C0
		internal bool p0001ab
		{
			get
			{
				return this.f000b84;
			}
			set
			{
				this.f000b84 = value;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x0002A5CC File Offset: 0x000287CC
		// (set) Token: 0x06000ABB RID: 2747 RVA: 0x0002A5D4 File Offset: 0x000287D4
		internal c00024d p0001ac
		{
			get
			{
				return this.f000b83;
			}
			set
			{
				this.f000b83 = value;
			}
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0002A5E0 File Offset: 0x000287E0
		protected override void DoRead(BinaryReader reader)
		{
			int num = (int)(reader.BaseStream.Position + (long)base.p000017.p00001b);
			this.m00077d(reader);
			while (reader.BaseStream.Position < (long)num)
			{
				this.f000b84 = true;
				this.f000b83 = (c00024d)c000032.m000074(reader);
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0002A638 File Offset: 0x00028838
		protected override void DoWrite(BinaryWriter writer)
		{
			int num = (int)writer.BaseStream.Position;
			this.m00077e(writer);
			if (this.f000b84)
			{
				this.f000b7c = this.f000b83.m000006(writer);
				int num2 = (int)writer.BaseStream.Position;
				writer.BaseStream.Position = (long)num;
				this.m00077e(writer);
				writer.BaseStream.Position = (long)num2;
			}
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0002A6A4 File Offset: 0x000288A4
		private void m00077d(BinaryReader p0)
		{
			this.f000b78 = (int)p0.ReadByte();
			this.f000b79 = (int)p0.ReadByte();
			this.f000b7a = p0.ReadBytes(16);
			this.f000b7b = (int)p0.ReadInt16();
			this.f000b7c = p0.ReadInt32();
			this.f000b7d = p0.ReadInt32();
			this.f000b7e = p0.ReadUInt32();
			this.f000b7f = (int)p0.ReadByte();
			this.f000b80 = (int)p0.ReadByte();
			this.f000b81 = (int)p0.ReadByte();
			this.f000b82 = (int)p0.ReadByte();
			if (this.f000b80 > 0)
			{
				throw new InvalidOperationException(string.Intern("Found a BLIP with a name and this is not yet supported."));
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0002A754 File Offset: 0x00028954
		private void m00077e(BinaryWriter p0)
		{
			p0.Write((byte)this.f000b78);
			p0.Write((byte)this.f000b79);
			p0.Write(this.f000b7a);
			p0.Write((short)this.f000b7b);
			p0.Write(this.f000b7c);
			p0.Write(this.f000b7d);
			p0.Write(this.f000b7e);
			p0.Write((byte)this.f000b7f);
			p0.Write((byte)this.f000b80);
			p0.Write((byte)this.f000b81);
			p0.Write((byte)this.f000b82);
		}

		// Token: 0x040008BE RID: 2238
		internal const int f000b77 = 36;

		// Token: 0x040008BF RID: 2239
		internal int f000b78;

		// Token: 0x040008C0 RID: 2240
		internal int f000b79;

		// Token: 0x040008C1 RID: 2241
		internal byte[] f000b7a;

		// Token: 0x040008C2 RID: 2242
		internal int f000b7b;

		// Token: 0x040008C3 RID: 2243
		internal int f000b7c;

		// Token: 0x040008C4 RID: 2244
		internal int f000b7d;

		// Token: 0x040008C5 RID: 2245
		internal uint f000b7e;

		// Token: 0x040008C6 RID: 2246
		internal int f000b7f;

		// Token: 0x040008C7 RID: 2247
		internal int f000b80;

		// Token: 0x040008C8 RID: 2248
		internal int f000b81;

		// Token: 0x040008C9 RID: 2249
		internal int f000b82;

		// Token: 0x040008CA RID: 2250
		private c00024d f000b83;

		// Token: 0x040008CB RID: 2251
		private bool f000b84;
	}
}
