using System;
using System.IO;
using Aspose.Words.NS014;

namespace Aspose.Words.NS011
{
	// Token: 0x0200011E RID: 286
	internal class c000263 : c000039
	{
		// Token: 0x06000B89 RID: 2953 RVA: 0x0002FE60 File Offset: 0x0002E060
		internal c000263() : base(enum00003a.f000073, 1)
		{
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0002FE70 File Offset: 0x0002E070
		internal c000263(int ruleId, int connectorSpid, c000034 connRule) : this()
		{
			this.f000b96 = ruleId;
			this.f000bc5 = connectorSpid;
			if (connRule != null)
			{
				this.f000bc3 = connRule.f00005a;
				this.f000bc4 = connRule.f00005b;
				this.f00005c = connRule.f00005c;
				this.f00005d = connRule.f00005d;
				return;
			}
			this.f000bc3 = 0;
			this.f000bc4 = 0;
			this.f00005c = -1;
			this.f00005d = -1;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0002FEE4 File Offset: 0x0002E0E4
		protected override void DoRead(BinaryReader reader)
		{
			this.f000b96 = reader.ReadInt32();
			this.f000bc3 = reader.ReadInt32();
			this.f000bc4 = reader.ReadInt32();
			this.f000bc5 = reader.ReadInt32();
			this.f00005c = reader.ReadInt32();
			this.f00005d = reader.ReadInt32();
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0002FF3C File Offset: 0x0002E13C
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f000b96);
			writer.Write(this.f000bc3);
			writer.Write(this.f000bc4);
			writer.Write(this.f000bc5);
			writer.Write(this.f00005c);
			writer.Write(this.f00005d);
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0002FF94 File Offset: 0x0002E194
		internal c000034 m000743()
		{
			return new c000034(this.f000bc3, this.f000bc4, this.f00005c, this.f00005d);
		}

		// Token: 0x0400090F RID: 2319
		internal int f000b96;

		// Token: 0x04000910 RID: 2320
		internal int f000bc3;

		// Token: 0x04000911 RID: 2321
		internal int f000bc4;

		// Token: 0x04000912 RID: 2322
		internal int f000bc5;

		// Token: 0x04000913 RID: 2323
		internal int f00005c;

		// Token: 0x04000914 RID: 2324
		internal int f00005d;
	}
}
