using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000090 RID: 144
	public static class ConfigurationNameProvider
	{
		// Token: 0x0600036A RID: 874 RVA: 0x00009C50 File Offset: 0x00008C50
		public static string MakeUpName()
		{
			return Guid.NewGuid().ToString() + "___";
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00009C7A File Offset: 0x00008C7A
		public static bool IsMadeUpName(string name)
		{
			return name != null && name.EndsWith("___");
		}

		// Token: 0x040000FD RID: 253
		private const string nameSuffix = "___";
	}
}
