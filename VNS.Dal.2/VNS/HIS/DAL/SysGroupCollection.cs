using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E3 RID: 483
	[Serializable]
	public class SysGroupCollection : ActiveList<SysGroup, SysGroupCollection>
	{
		// Token: 0x06003F92 RID: 16274 RVA: 0x00109C2C File Offset: 0x00107E2C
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
