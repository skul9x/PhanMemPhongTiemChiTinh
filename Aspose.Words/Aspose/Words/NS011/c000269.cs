using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000124 RID: 292
	internal abstract class c000269 : c000265
	{
		// Token: 0x06000BA8 RID: 2984 RVA: 0x000304AC File Offset: 0x0002E6AC
		protected c000269(int id, int dataLength) : base(id)
		{
			this.f000bc7 = dataLength;
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x000304BC File Offset: 0x0002E6BC
		internal override bool p0001c8
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x000304C0 File Offset: 0x0002E6C0
		internal override int p0001c9
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000BAB RID: 2987
		internal abstract void m0006c4(BinaryReader p0);

		// Token: 0x06000BAC RID: 2988
		internal abstract void m00075d(BinaryWriter p0);

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x000304C4 File Offset: 0x0002E6C4
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x000304CC File Offset: 0x0002E6CC
		internal int p0001ca
		{
			get
			{
				return this.f000bc7;
			}
			set
			{
				this.f000bc7 = value;
			}
		}

		// Token: 0x04000919 RID: 2329
		private int f000bc7;
	}
}
