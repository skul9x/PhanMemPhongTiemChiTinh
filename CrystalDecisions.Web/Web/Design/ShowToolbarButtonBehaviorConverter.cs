using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000024 RID: 36
	public class ShowToolbarButtonBehaviorConverter : BooleanConverter
	{
		// Token: 0x0600026E RID: 622 RVA: 0x00010050 File Offset: 0x0000F050
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			if (context != null)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)context.Instance;
				if (!crystalReportViewer.DisplayToolbar || !crystalReportViewer.DisplayPage)
				{
					return false;
				}
			}
			return base.GetStandardValuesSupported(context);
		}
	}
}
