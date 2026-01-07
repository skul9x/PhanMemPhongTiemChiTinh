using System;
using Microsoft.Win32;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000069 RID: 105
	internal class RegistryKeyWrapper : RegistryKeyBase, IRegistryKey, IDisposable
	{
		// Token: 0x060002B0 RID: 688 RVA: 0x000081FC File Offset: 0x000071FC
		public RegistryKeyWrapper(RegistryKey registryKey)
		{
			this.registryKey = registryKey;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000820B File Offset: 0x0000720B
		protected override object DoGetValue(string name)
		{
			return this.registryKey.GetValue(name);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00008219 File Offset: 0x00007219
		public override void Close()
		{
			this.registryKey.Close();
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00008226 File Offset: 0x00007226
		public override string[] GetValueNames()
		{
			return this.registryKey.GetValueNames();
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00008234 File Offset: 0x00007234
		public override IRegistryKey DoOpenSubKey(string name)
		{
			RegistryKey registryKey = this.registryKey.OpenSubKey(name, RegistryKeyPermissionCheck.ReadSubTree);
			if (registryKey != null)
			{
				return new RegistryKeyWrapper(registryKey);
			}
			return null;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000825A File Offset: 0x0000725A
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00008262 File Offset: 0x00007262
		public override string Name
		{
			get
			{
				return this.registryKey.Name;
			}
		}

		// Token: 0x040000C7 RID: 199
		private RegistryKey registryKey;
	}
}
