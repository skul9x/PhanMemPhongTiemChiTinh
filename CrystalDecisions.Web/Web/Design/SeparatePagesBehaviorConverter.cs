using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000021 RID: 33
	public class SeparatePagesBehaviorConverter : BooleanConverter
	{
		// Token: 0x06000268 RID: 616 RVA: 0x0000FF6C File Offset: 0x0000EF6C
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			bool result;
			if (context != null)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)context.Instance;
				result = crystalReportViewer.DisplayPage;
			}
			else
			{
				result = base.GetStandardValuesSupported(context);
			}
			return result;
		}
	}
}
