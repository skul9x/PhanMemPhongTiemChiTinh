using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000163 RID: 355
	[Serializable]
	public class SysGroupUserCollection : ActiveList<SysGroupUser, SysGroupUserCollection>
	{
		// Token: 0x06002C15 RID: 11285 RVA: 0x000B38EC File Offset: 0x000B1AEC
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
