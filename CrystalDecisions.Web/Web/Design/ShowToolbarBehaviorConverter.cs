using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000023 RID: 35
	public class ShowToolbarBehaviorConverter : BooleanConverter
	{
		// Token: 0x0600026C RID: 620 RVA: 0x00010010 File Offset: 0x0000F010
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
