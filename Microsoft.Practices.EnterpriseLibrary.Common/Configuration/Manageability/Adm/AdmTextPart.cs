using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x0200003C RID: 60
	public class AdmTextPart : AdmPart
	{
		// Token: 0x06000185 RID: 389 RVA: 0x00005980 File Offset: 0x00004980
		public AdmTextPart(string partName) : base(partName, null, null)
		{
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000598B File Offset: 0x0000498B
		protected override string PartTypeTemplate
		{
			get
			{
				return "\t\t\tTEXT";
			}
		}

		// Token: 0x0400007E RID: 126
		internal const string TextTemplate = "\t\t\tTEXT";
	}
}
