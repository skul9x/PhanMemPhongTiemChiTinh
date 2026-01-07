using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000207 RID: 519
	[Serializable]
	public class SysReportCollection : ActiveList<SysReport, SysReportCollection>
	{
		// Token: 0x060042AD RID: 17069 RVA: 0x00112AB0 File Offset: 0x00110CB0
		public SysReportCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysReport sysReport = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysReport.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysReport, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(sysReport);
						break;
					}
				}
			}
			return this;
		}
	}
}
