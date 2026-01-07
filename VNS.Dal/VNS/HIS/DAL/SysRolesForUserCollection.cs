using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200017F RID: 383
	[Serializable]
	public class SysRolesForUserCollection : ActiveList<SysRolesForUser, SysRolesForUserCollection>
	{
		// Token: 0x06002EB7 RID: 11959 RVA: 0x000BBA8C File Offset: 0x000B9C8C
		public SysRolesForUserCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysRolesForUser sysRolesForUser = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysRolesForUser.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysRolesForUser, null);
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
						base.Remove(sysRolesForUser);
						break;
					}
				}
			}
			return this;
		}
	}
}
