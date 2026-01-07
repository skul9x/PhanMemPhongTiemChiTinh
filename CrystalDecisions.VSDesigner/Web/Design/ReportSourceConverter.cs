using System;
using System.ComponentModel;
using System.Web.UI.Design;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000027 RID: 39
	public class ReportSourceConverter : DataSourceConverter
	{
		// Token: 0x06000187 RID: 391 RVA: 0x0000C168 File Offset: 0x0000B168
		protected override bool IsValidDataSource(IComponent component)
		{
			return component is CrystalReportSource;
		}
	}
}
