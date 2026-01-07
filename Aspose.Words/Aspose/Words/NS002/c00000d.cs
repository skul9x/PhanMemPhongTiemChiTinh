using System;
using System.IO;

namespace Aspose.Words.NS002
{
	// Token: 0x02000085 RID: 133
	internal class c00000d
	{
		// Token: 0x060006F1 RID: 1777 RVA: 0x00011118 File Offset: 0x0000F318
		internal c00000d(int id, int propertyCount)
		{
			this.f000012 = id;
			this.f000013 = new int[propertyCount];
			this.f000014 = new int[propertyCount];
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00011140 File Offset: 0x0000F340
		internal c00000d(BinaryReader reader)
		{
			this.f000012 = (int)reader.ReadUInt16();
			int num = (int)reader.ReadUInt16();
			this.f000013 = new int[num];
			this.f000014 = new int[num];
			reader.ReadUInt16();
			for (int i = 0; i < num; i++)
			{
				this.f000013[i] = reader.ReadInt32();
				this.f000014[i] = reader.ReadInt32();
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x000111B0 File Offset: 0x0000F3B0
		internal void m000006(BinaryWriter p0)
		{
			p0.Write((ushort)this.f000012);
			p0.Write((ushort)this.f000013.Length);
			p0.Write(0);
			for (int i = 0; i < this.f000013.Length; i++)
			{
				p0.Write(this.f000013[i]);
				p0.Write(this.f000014[i]);
			}
		}

		// Token: 0x04000423 RID: 1059
		internal int f000012;

		// Token: 0x04000424 RID: 1060
		internal readonly int[] f000013;

		// Token: 0x04000425 RID: 1061
		internal readonly int[] f000014;
	}
}
