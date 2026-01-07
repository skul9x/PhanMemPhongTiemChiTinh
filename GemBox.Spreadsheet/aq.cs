using System;
using System.IO;

// Token: 0x02000094 RID: 148
internal class aq
{
	// Token: 0x06000539 RID: 1337 RVA: 0x000274B9 File Offset: 0x000264B9
	public aq(uint A_0, uint A_1)
	{
		this.a = A_0;
		this.b = A_1;
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x000274CF File Offset: 0x000264CF
	public aq(BinaryReader A_0)
	{
		this.a = A_0.ReadUInt32();
		this.b = A_0.ReadUInt32();
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x000274F0 File Offset: 0x000264F0
	public byte[] a()
	{
		byte[] array = new byte[8];
		BitConverter.GetBytes(this.a).CopyTo(array, 0);
		BitConverter.GetBytes(this.b).CopyTo(array, 4);
		return array;
	}

	// Token: 0x040003A9 RID: 937
	private uint a;

	// Token: 0x040003AA RID: 938
	private uint b;
}
