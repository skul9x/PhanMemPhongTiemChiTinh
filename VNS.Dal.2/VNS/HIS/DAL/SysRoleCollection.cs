using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200020B RID: 523
	[Serializable]
	public class SysRoleCollection : ActiveList<SysRole, SysRoleCollection>
	{
		// Token: 0x0600430D RID: 17165 RVA: 0x00113D2C File Offset: 0x00111F2C
		public SysRoleCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysRole sysRole = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysRole.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysRole, null);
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
						base.Remove(sysRole);
						break;
					}
				}
			}
			return this;
		}
	}
}
