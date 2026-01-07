using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.Design.WebControls;
using CrystalDecisions.VSDesigner;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000028 RID: 40
	public class ReportSourceIDConverter : DataSourceIDConverter
	{
		// Token: 0x06000189 RID: 393 RVA: 0x0000C18C File Offset: 0x0000B18C
		protected override bool IsValidDataSource(IComponent component)
		{
			return component is CrystalReportSource;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000C1A8 File Offset: 0x0000B1A8
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			TypeConverter.StandardValuesCollection standardValues = base.GetStandardValues(context);
			ArrayList arrayList = new ArrayList(standardValues.Count);
			arrayList.Add(VSShellSys.GetString("ID_NONE"));
			for (int i = 1; i < standardValues.Count - 1; i++)
			{
				arrayList.Add(standardValues[i]);
			}
			arrayList.Add(VSShellSys.GetString("ID_NEW_REPORTSOURCE"));
			return new TypeConverter.StandardValuesCollection(arrayList);
		}
	}
}
