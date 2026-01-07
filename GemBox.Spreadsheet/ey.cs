using System;
using System.Runtime.Serialization;

// Token: 0x020000C0 RID: 192
[Serializable]
internal class ey : Exception
{
	// Token: 0x06000747 RID: 1863 RVA: 0x0003703A File Offset: 0x0003603A
	public ey()
	{
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x00037042 File Offset: 0x00036042
	public ey(string A_0) : base(A_0)
	{
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x0003704B File Offset: 0x0003604B
	public ey(string A_0, Exception A_1) : base(A_0, A_1)
	{
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x00037055 File Offset: 0x00036055
	protected ey(SerializationInfo A_0, StreamingContext A_1) : base(A_0, A_1)
	{
	}
}
