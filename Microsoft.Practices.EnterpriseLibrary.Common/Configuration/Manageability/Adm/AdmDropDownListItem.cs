using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000037 RID: 55
	public struct AdmDropDownListItem
	{
		// Token: 0x0600016F RID: 367 RVA: 0x0000558E File Offset: 0x0000458E
		public AdmDropDownListItem(string name, string value)
		{
			this.name = name;
			this.value = value;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000559E File Offset: 0x0000459E
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000171 RID: 369 RVA: 0x000055A6 File Offset: 0x000045A6
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x04000066 RID: 102
		private string name;

		// Token: 0x04000067 RID: 103
		private string value;
	}
}
