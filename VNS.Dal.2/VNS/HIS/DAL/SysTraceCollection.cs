using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000223 RID: 547
	[Serializable]
	public class SysTraceCollection : ActiveList<SysTrace, SysTraceCollection>
	{
		// Token: 0x06004504 RID: 17668 RVA: 0x00119338 File Offset: 0x00117538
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
