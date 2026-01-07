using System;
using System.Collections;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000E0 RID: 224
	internal sealed class ProvisionNode : ArrayList
	{
		// Token: 0x06000671 RID: 1649 RVA: 0x0001335A File Offset: 0x0001235A
		internal ProvisionNode(Logger log)
		{
			this.Add(log);
		}
	}
}
