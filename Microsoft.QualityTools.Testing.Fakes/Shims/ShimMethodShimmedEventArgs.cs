using System;
using System.Reflection;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x02000016 RID: 22
	public sealed class ShimMethodShimmedEventArgs : EventArgs
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00002EBC File Offset: 0x000010BC
		internal ShimMethodShimmedEventArgs(Delegate optionalShim, object optionalReceiver, MethodBase method)
		{
			this._shim = optionalShim;
			this._receiver = optionalReceiver;
			this.method = method;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002ED9 File Offset: 0x000010D9
		public Delegate Shim
		{
			get
			{
				return this._shim;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002EE1 File Offset: 0x000010E1
		public object Receiver
		{
			get
			{
				return this._receiver;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002EE9 File Offset: 0x000010E9
		public MethodBase Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x0400001A RID: 26
		private readonly Delegate _shim;

		// Token: 0x0400001B RID: 27
		private readonly object _receiver;

		// Token: 0x0400001C RID: 28
		private readonly MethodBase method;
	}
}
