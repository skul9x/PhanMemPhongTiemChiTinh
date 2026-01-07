using System;

namespace System.Web.Hosting
{
	// Token: 0x02000781 RID: 1921
	public interface IApplicationMonitor : IDisposable
	{
		// Token: 0x06005C37 RID: 23607
		void Start();

		// Token: 0x06005C38 RID: 23608
		void Stop();
	}
}
