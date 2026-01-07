using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x020000FE RID: 254
	internal class c00003b
	{
		// Token: 0x06000A74 RID: 2676 RVA: 0x000292A4 File Offset: 0x000274A4
		internal c00003b()
		{
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x000292AC File Offset: 0x000274AC
		internal c00003b(BinaryReader reader)
		{
			this.m00001a(reader);
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x000292BC File Offset: 0x000274BC
		public override string ToString()
		{
			return string.Format(string.Intern("EsHeader, Type:{0:X}, Version:{1}, Instance:{2}, Length:{3}"), new object[]
			{
				this.f000041,
				this.f000085,
				this.f000086,
				this.f000087
			});
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0002931C File Offset: 0x0002751C
		internal void m00001a(BinaryReader p0)
		{
			int num = p0.ReadInt32();
			this.f000085 = (num & 15);
			this.f000086 = (num & 65520) >> 4;
			this.f000041 = (enum00003a)(((long)num & (long)((ulong)-65536)) >> 16);
			this.f000087 = p0.ReadInt32();
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00029368 File Offset: 0x00027568
		internal void m000006(BinaryWriter p0)
		{
			int num = 0;
			num |= this.f000085;
			num |= this.f000086 << 4;
			num |= (int)((int)this.f000041 << 16);
			p0.Write(num);
			p0.Write(this.f000087);
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x000293AC File Offset: 0x000275AC
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x000293B8 File Offset: 0x000275B8
		internal bool p000018
		{
			get
			{
				return this.f000085 == 15;
			}
			set
			{
				this.f000085 = (value ? 15 : 0);
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x000293C8 File Offset: 0x000275C8
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x000293D0 File Offset: 0x000275D0
		internal int p000019
		{
			get
			{
				return this.f000085;
			}
			set
			{
				this.f000085 = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000293DC File Offset: 0x000275DC
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x000293E4 File Offset: 0x000275E4
		internal int p00001a
		{
			get
			{
				return this.f000086;
			}
			set
			{
				this.f000086 = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x000293F0 File Offset: 0x000275F0
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x000293F8 File Offset: 0x000275F8
		internal enum00003a p00000a
		{
			get
			{
				return this.f000041;
			}
			set
			{
				this.f000041 = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00029404 File Offset: 0x00027604
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x0002940C File Offset: 0x0002760C
		internal int p00001b
		{
			get
			{
				return this.f000087;
			}
			set
			{
				this.f000087 = value;
			}
		}

		// Token: 0x040008A7 RID: 2215
		private int f000085;

		// Token: 0x040008A8 RID: 2216
		private int f000086;

		// Token: 0x040008A9 RID: 2217
		private enum00003a f000041;

		// Token: 0x040008AA RID: 2218
		private int f000087;
	}
}
