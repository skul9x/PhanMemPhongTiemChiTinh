using System;
using System.Collections;
using System.Configuration.Install;
using System.Reflection;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000C5 RID: 197
	public class ReflectionInstaller<TInstallerBuilder> : Installer where TInstallerBuilder : AbstractInstallerBuilder
	{
		// Token: 0x06000452 RID: 1106 RVA: 0x0000C2CF File Offset: 0x0000B2CF
		public override void Install(IDictionary stateSaver)
		{
			this.PrepareInstaller();
			base.Install(stateSaver);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0000C2DE File Offset: 0x0000B2DE
		public override void Uninstall(IDictionary stateSaver)
		{
			this.PrepareInstaller();
			base.Uninstall(stateSaver);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0000C2F0 File Offset: 0x0000B2F0
		private void PrepareInstaller()
		{
			string path = base.Context.Parameters["assemblypath"];
			Type[] types = Assembly.LoadFile(path).GetTypes();
			TInstallerBuilder tinstallerBuilder = (TInstallerBuilder)((object)Activator.CreateInstance(typeof(TInstallerBuilder), new object[]
			{
				types
			}));
			tinstallerBuilder.Fill(this);
		}
	}
}
