using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200022B RID: 555
	[Serializable]
	public class SysUserCollection : ActiveList<SysUser, SysUserCollection>
	{
		// Token: 0x060045B6 RID: 17846 RVA: 0x0011B370 File Offset: 0x00119570
		public SysUserCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysUser sysUser = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysUser.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysUser, null);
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
						base.Remove(sysUser);
						break;
					}
				}
			}
			return this;
		}
	}
}
