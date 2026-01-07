using System;

namespace Castle.Core.Logging
{
	// Token: 0x02000033 RID: 51
	public interface IContextStacks
	{
		// Token: 0x17000043 RID: 67
		IContextStack this[string key]
		{
			get;
		}
	}
}
