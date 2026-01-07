using System;

namespace Microsoft.QualityTools.Testing.Fakes
{
	// Token: 0x0200000F RID: 15
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
	public sealed class FakesAssemblyAttribute : Attribute
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002A93 File Offset: 0x00000C93
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002A9B File Offset: 0x00000C9B
		public string FakedAssemblyName { get; private set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002AA4 File Offset: 0x00000CA4
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002AAC File Offset: 0x00000CAC
		public bool DisableShims { get; private set; }

		// Token: 0x0600002F RID: 47 RVA: 0x00002AB5 File Offset: 0x00000CB5
		public FakesAssemblyAttribute(string fakedAssemblyName, bool disabledShims)
		{
			if (string.IsNullOrEmpty(fakedAssemblyName))
			{
				throw new ArgumentNullException("fakedAssemblyName");
			}
			this.FakedAssemblyName = fakedAssemblyName;
			this.DisableShims = disabledShims;
		}
	}
}
