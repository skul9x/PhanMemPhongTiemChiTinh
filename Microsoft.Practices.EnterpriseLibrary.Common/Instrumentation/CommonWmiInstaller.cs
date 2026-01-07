using System;
using System.ComponentModel;
using System.Management.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x02000054 RID: 84
	[RunInstaller(true)]
	public class CommonWmiInstaller : DefaultManagementProjectInstaller
	{
		// Token: 0x06000206 RID: 518 RVA: 0x00006B4C File Offset: 0x00005B4C
		public CommonWmiInstaller()
		{
			this.InitializeComponent();
			base.Installers.Add(new ReflectionInstaller<EventLogInstallerBuilder>());
			base.Installers.Add(new DefaultManagementInstaller());
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00006B7C File Offset: 0x00005B7C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00006B9B File Offset: 0x00005B9B
		private void InitializeComponent()
		{
			this.components = new Container();
		}

		// Token: 0x040000A7 RID: 167
		private IContainer components;
	}
}
