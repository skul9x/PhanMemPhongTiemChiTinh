using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000025 RID: 37
	public class BestFitPageBehaviorConverter : BooleanConverter
	{
		// Token: 0x06000270 RID: 624 RVA: 0x000100A0 File Offset: 0x0000F0A0
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			if (context != null)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)context.Instance;
				if (ClientTargetValues.AreEqual(crystalReportViewer.ClientTarget, "Downlevel"))
				{
					return false;
				}
			}
			return base.GetStandardValuesSupported(context);
		}
	}
}
