using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015F RID: 351
	[Serializable]
	public class SysGroupRoleCollection : ActiveList<SysGroupRole, SysGroupRoleCollection>
	{
		// Token: 0x06002BC9 RID: 11209 RVA: 0x000B2D1C File Offset: 0x000B0F1C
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
