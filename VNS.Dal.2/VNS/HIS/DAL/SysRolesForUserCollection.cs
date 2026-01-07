using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200020F RID: 527
	[Serializable]
	public class SysRolesForUserCollection : ActiveList<SysRolesForUser, SysRolesForUserCollection>
	{
		// Token: 0x0600437D RID: 17277 RVA: 0x001154F4 File Offset: 0x001136F4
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
