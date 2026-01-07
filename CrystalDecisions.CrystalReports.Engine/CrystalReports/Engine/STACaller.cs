using System;
using System.Threading;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000058 RID: 88
	internal class STACaller
	{
		// Token: 0x06000338 RID: 824 RVA: 0x0000F2B9 File Offset: 0x0000E2B9
		public STACaller(ThreadStart start)
		{
			this.m_Start = start;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000F2CC File Offset: 0x0000E2CC
		public void Call()
		{
			Thread thread = new Thread(new ThreadStart(this.Start));
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			thread.Join();
			if (this.m_Exception != null)
			{
				throw this.m_Exception;
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000F318 File Offset: 0x0000E318
		private void Start()
		{
			this.m_Exception = null;
			try
			{
				this.m_Start();
			}
			catch (Exception exception)
			{
				this.m_Exception = exception;
			}
		}

		// Token: 0x040000E2 RID: 226
		private Exception m_Exception;

		// Token: 0x040000E3 RID: 227
		private ThreadStart m_Start;
	}
}
