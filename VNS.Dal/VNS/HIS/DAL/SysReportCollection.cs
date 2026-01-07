using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000177 RID: 375
	[Serializable]
	public class SysReportCollection : ActiveList<SysReport, SysReportCollection>
	{
		// Token: 0x06002DE7 RID: 11751 RVA: 0x000B9048 File Offset: 0x000B7248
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
