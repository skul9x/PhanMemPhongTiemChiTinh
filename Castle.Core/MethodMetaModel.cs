using System;
using Castle.Core.Configuration;

namespace Castle.Core
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class MethodMetaModel
	{
		// Token: 0x060001DD RID: 477 RVA: 0x000040CF File Offset: 0x000030CF
		public MethodMetaModel(IConfiguration configNode)
		{
			this.configNode = configNode;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001DE RID: 478 RVA: 0x000040DE File Offset: 0x000030DE
		public IConfiguration ConfigNode
		{
			get
			{
				return this.configNode;
			}
		}

		// Token: 0x0400006A RID: 106
		private readonly IConfiguration configNode;
	}
}
