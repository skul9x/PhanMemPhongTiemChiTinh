using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A3 RID: 419
	[Serializable]
	public class SysVersionCollection : ActiveList<SysVersion, SysVersionCollection>
	{
		// Token: 0x0600319F RID: 12703 RVA: 0x000C3824 File Offset: 0x000C1A24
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
