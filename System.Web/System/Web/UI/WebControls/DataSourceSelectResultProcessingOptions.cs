using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000365 RID: 869
	public class DataSourceSelectResultProcessingOptions
	{
		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x00082051 File Offset: 0x00080251
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x00082059 File Offset: 0x00080259
		public bool AutoPage { get; set; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x00082062 File Offset: 0x00080262
		// (set) Token: 0x06002847 RID: 10311 RVA: 0x0008206A File Offset: 0x0008026A
		public bool AutoSort { get; set; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06002848 RID: 10312 RVA: 0x00082073 File Offset: 0x00080273
		// (set) Token: 0x06002849 RID: 10313 RVA: 0x0008207B File Offset: 0x0008027B
		public Type ModelType { get; set; }
	}
}
