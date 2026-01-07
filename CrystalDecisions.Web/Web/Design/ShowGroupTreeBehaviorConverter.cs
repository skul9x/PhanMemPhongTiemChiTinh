using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000020 RID: 32
	public class ShowGroupTreeBehaviorConverter : BooleanConverter
	{
		// Token: 0x06000266 RID: 614 RVA: 0x0000FF20 File Offset: 0x0000EF20
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			bool result;
			if (context != null)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)context.Instance;
				result = !ClientTargetValues.AreEqual(crystalReportViewer.ClientTarget, "Downlevel");
			}
			else
			{
				result = base.GetStandardValuesSupported(context);
			}
			return result;
		}
	}
}
