using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000022 RID: 34
	public class PageToTreeRatioBehaviorConverter : DoubleConverter
	{
		// Token: 0x0600026A RID: 618 RVA: 0x0000FFAC File Offset: 0x0000EFAC
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (context != null)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)context.Instance;
				if (ClientTargetValues.AreEqual(crystalReportViewer.ClientTarget, "Downlevel") || !crystalReportViewer.DisplayGroupTree || !crystalReportViewer.DisplayPage)
				{
					return false;
				}
			}
			return base.CanConvertFrom(context, sourceType);
		}
	}
}
