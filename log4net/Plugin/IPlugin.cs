using System;
using log4net.Repository;

namespace log4net.Plugin
{
	// Token: 0x020000C2 RID: 194
	public interface IPlugin
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600058E RID: 1422
		string Name { get; }

		// Token: 0x0600058F RID: 1423
		void Attach(ILoggerRepository repository);

		// Token: 0x06000590 RID: 1424
		void Shutdown();
	}
}
