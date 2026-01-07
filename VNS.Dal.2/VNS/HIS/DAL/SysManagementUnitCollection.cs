using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001FB RID: 507
	[Serializable]
	public class SysManagementUnitCollection : ActiveList<SysManagementUnit, SysManagementUnitCollection>
	{
		// Token: 0x0600416C RID: 16748 RVA: 0x0010E874 File Offset: 0x0010CA74
		public SysManagementUnitCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysManagementUnit sysManagementUnit = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysManagementUnit.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysManagementUnit, null);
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
						base.Remove(sysManagementUnit);
						break;
					}
				}
			}
			return this;
		}
	}
}
