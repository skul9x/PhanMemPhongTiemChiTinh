using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000193 RID: 403
	[Serializable]
	public class SysTraceCollection : ActiveList<SysTrace, SysTraceCollection>
	{
		// Token: 0x0600303E RID: 12350 RVA: 0x000BF8D0 File Offset: 0x000BDAD0
		public SysTraceCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysTrace sysTrace = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysTrace.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysTrace, null);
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
						base.Remove(sysTrace);
						break;
					}
				}
			}
			return this;
		}
	}
}
