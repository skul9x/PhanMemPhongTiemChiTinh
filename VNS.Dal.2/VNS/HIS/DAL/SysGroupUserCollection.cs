using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001EB RID: 491
	[Serializable]
	public class SysGroupUserCollection : ActiveList<SysGroupUser, SysGroupUserCollection>
	{
		// Token: 0x0600402D RID: 16429 RVA: 0x0010B494 File Offset: 0x00109694
		public SysGroupUserCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysGroupUser sysGroupUser = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysGroupUser.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysGroupUser, null);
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
						base.Remove(sysGroupUser);
						break;
					}
				}
			}
			return this;
		}
	}
}
