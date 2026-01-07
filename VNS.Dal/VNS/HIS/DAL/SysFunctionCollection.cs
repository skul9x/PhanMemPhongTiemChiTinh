using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000157 RID: 343
	[Serializable]
	public class SysFunctionCollection : ActiveList<SysFunction, SysFunctionCollection>
	{
		// Token: 0x06002B22 RID: 11042 RVA: 0x000B10D4 File Offset: 0x000AF2D4
		public SysFunctionCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysFunction sysFunction = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysFunction.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysFunction, null);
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
						base.Remove(sysFunction);
						break;
					}
				}
			}
			return this;
		}
	}
}
