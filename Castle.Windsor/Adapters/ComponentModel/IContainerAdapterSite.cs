using System;
using System.ComponentModel;

namespace Castle.Windsor.Adapters.ComponentModel
{
	// Token: 0x02000006 RID: 6
	public interface IContainerAdapterSite : ISite, IServiceProvider
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002B RID: 43
		string EffectiveName { get; }
	}
}
