using System;
using System.ComponentModel;
using System.Management.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200002F RID: 47
	[RunInstaller(true)]
	public class DataInstrumentationInstaller : DefaultManagementProjectInstaller
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00005716 File Offset: 0x00004716
		public DataInstrumentationInstaller()
		{
			base.Installers.Add(new ReflectionInstaller<PerformanceCounterInstallerBuilder>());
			base.Installers.Add(new ReflectionInstaller<EventLogInstallerBuilder>());
			base.Installers.Add(new DefaultManagementInstaller());
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005751 File Offset: 0x00004751
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005770 File Offset: 0x00004770
		private void InitializeComponent()
		{
			this.components = new Container();
		}

		// Token: 0x04000043 RID: 67
		private IContainer components;
	}
}
