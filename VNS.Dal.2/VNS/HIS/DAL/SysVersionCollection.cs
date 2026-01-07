using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000233 RID: 563
	[Serializable]
	public class SysVersionCollection : ActiveList<SysVersion, SysVersionCollection>
	{
		// Token: 0x06004665 RID: 18021 RVA: 0x0011D28C File Offset: 0x0011B48C
		public SysVersionCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysVersion sysVersion = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysVersion.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysVersion, null);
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
						base.Remove(sysVersion);
						break;
					}
				}
			}
			return this;
		}
	}
}
