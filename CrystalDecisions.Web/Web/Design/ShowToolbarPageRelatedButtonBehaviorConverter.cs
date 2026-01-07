using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000026 RID: 38
	public class ShowToolbarPageRelatedButtonBehaviorConverter : BooleanConverter
	{
		// Token: 0x06000272 RID: 626 RVA: 0x000100F4 File Offset: 0x0000F0F4
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			if (context != null)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)context.Instance;
				if (!crystalReportViewer.DisplayToolbar || !crystalReportViewer.DisplayPage || !crystalReportViewer.SeparatePages)
				{
					return false;
				}
			}
			return base.GetStandardValuesSupported(context);
		}
	}
}
