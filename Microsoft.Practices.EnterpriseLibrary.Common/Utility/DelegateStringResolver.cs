using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Utility
{
	// Token: 0x020000CA RID: 202
	public sealed class DelegateStringResolver : IStringResolver
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x0000C49F File Offset: 0x0000B49F
		public DelegateStringResolver(Func<string> resolverDelegate)
		{
			this.resolverDelegate = resolverDelegate;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0000C4AE File Offset: 0x0000B4AE
		string IStringResolver.GetString()
		{
			return this.resolverDelegate();
		}

		// Token: 0x04000146 RID: 326
		private readonly Func<string> resolverDelegate;
	}
}
