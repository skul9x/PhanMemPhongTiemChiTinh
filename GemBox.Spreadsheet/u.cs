using System;
using System.Runtime.Serialization;

// Token: 0x0200000E RID: 14
[Serializable]
internal class u : Exception
{
	// Token: 0x06000085 RID: 133 RVA: 0x00005A66 File Offset: 0x00004A66
	public u()
	{
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00005A6E File Offset: 0x00004A6E
	public u(string A_0) : base(A_0)
	{
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00005A77 File Offset: 0x00004A77
	public u(string A_0, Exception A_1) : base(A_0, A_1)
	{
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00005A81 File Offset: 0x00004A81
	protected u(SerializationInfo A_0, StreamingContext A_1) : base(A_0, A_1)
	{
	}
}
