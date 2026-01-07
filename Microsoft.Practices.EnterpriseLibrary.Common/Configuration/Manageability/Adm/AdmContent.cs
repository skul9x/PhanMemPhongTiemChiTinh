using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000035 RID: 53
	public class AdmContent
	{
		// Token: 0x06000141 RID: 321 RVA: 0x00004ACF File Offset: 0x00003ACF
		public AdmContent()
		{
			this.categories = new List<AdmCategory>();
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00004AE2 File Offset: 0x00003AE2
		public IEnumerable<AdmCategory> Categories
		{
			get
			{
				return this.categories;
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00004AEA File Offset: 0x00003AEA
		public void AddCategory(AdmCategory category)
		{
			this.categories.Add(category);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00004AF8 File Offset: 0x00003AF8
		public void Write(TextWriter writer)
		{
			foreach (AdmCategory admCategory in this.categories)
			{
				admCategory.Write(writer);
			}
		}

		// Token: 0x0400005C RID: 92
		private List<AdmCategory> categories;
	}
}
