using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Storage
{
	// Token: 0x0200009A RID: 154
	public interface IConfigurationChangeWatcher : IDisposable
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000384 RID: 900
		// (remove) Token: 0x06000385 RID: 901
		event ConfigurationChangedEventHandler ConfigurationChanged;

		// Token: 0x06000386 RID: 902
		void StartWatching();

		// Token: 0x06000387 RID: 903
		void StopWatching();

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000388 RID: 904
		string SectionName { get; }
	}
}
