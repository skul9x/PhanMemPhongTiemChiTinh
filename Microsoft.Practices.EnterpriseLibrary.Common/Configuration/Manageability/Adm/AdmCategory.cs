using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000030 RID: 48
	public class AdmCategory
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00004691 File Offset: 0x00003691
		public AdmCategory(string categoryName)
		{
			this.name = categoryName;
			this.categories = new List<AdmCategory>();
			this.policies = new List<AdmPolicy>();
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000046B6 File Offset: 0x000036B6
		public IEnumerable<AdmCategory> Categories
		{
			get
			{
				return this.categories;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000125 RID: 293 RVA: 0x000046BE File Offset: 0x000036BE
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000046C6 File Offset: 0x000036C6
		public IEnumerable<AdmPolicy> Policies
		{
			get
			{
				return this.policies;
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000046CE File Offset: 0x000036CE
		internal void AddCategory(AdmCategory category)
		{
			this.categories.Add(category);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000046DC File Offset: 0x000036DC
		internal void AddPolicy(AdmPolicy policy)
		{
			this.policies.Add(policy);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000046EC File Offset: 0x000036EC
		internal void Write(TextWriter writer)
		{
			writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "CATEGORY \"{0}\"", new object[]
			{
				this.name
			}));
			foreach (AdmCategory admCategory in this.categories)
			{
				admCategory.Write(writer);
			}
			foreach (AdmPolicy admPolicy in this.policies)
			{
				admPolicy.Write(writer);
			}
			writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "END CATEGORY\t; \"{0}\"", new object[]
			{
				this.name
			}));
		}

		// Token: 0x0400003E RID: 62
		internal const string CategoryEndTemplate = "END CATEGORY\t; \"{0}\"";

		// Token: 0x0400003F RID: 63
		internal const string CategoryStartTemplate = "CATEGORY \"{0}\"";

		// Token: 0x04000040 RID: 64
		private List<AdmCategory> categories;

		// Token: 0x04000041 RID: 65
		private string name;

		// Token: 0x04000042 RID: 66
		private List<AdmPolicy> policies;
	}
}
