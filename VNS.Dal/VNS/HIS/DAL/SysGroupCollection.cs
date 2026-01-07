using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015B RID: 347
	[Serializable]
	public class SysGroupCollection : ActiveList<SysGroup, SysGroupCollection>
	{
		// Token: 0x06002B7A RID: 11130 RVA: 0x000B2084 File Offset: 0x000B0284
		public SysGroupCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysGroup sysGroup = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysGroup.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysGroup, null);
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
						base.Remove(sysGroup);
						break;
					}
				}
			}
			return this;
		}
	}
}
