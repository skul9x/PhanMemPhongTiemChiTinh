using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Utility
{
	// Token: 0x020000C9 RID: 201
	public sealed class ConstantStringResolver : IStringResolver
	{
		// Token: 0x0600045D RID: 1117 RVA: 0x0000C488 File Offset: 0x0000B488
		public ConstantStringResolver(string value)
		{
			this.value = value;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0000C497 File Offset: 0x0000B497
		string IStringResolver.GetString()
		{
			return this.value;
		}

		// Token: 0x04000145 RID: 325
		private readonly string value;
	}
}
