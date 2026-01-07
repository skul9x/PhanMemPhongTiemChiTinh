using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E7 RID: 487
	[Serializable]
	public class SysGroupRoleCollection : ActiveList<SysGroupRole, SysGroupRoleCollection>
	{
		// Token: 0x06003FE1 RID: 16353 RVA: 0x0010A8C4 File Offset: 0x00108AC4
		public SysGroupRoleCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysGroupRole sysGroupRole = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysGroupRole.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysGroupRole, null);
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
						base.Remove(sysGroupRole);
						break;
					}
				}
			}
			return this;
		}
	}
}
