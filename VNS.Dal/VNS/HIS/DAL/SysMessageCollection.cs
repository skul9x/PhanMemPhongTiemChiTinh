using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000173 RID: 371
	[Serializable]
	public class SysMessageCollection : ActiveList<SysMessage, SysMessageCollection>
	{
		// Token: 0x06002D8D RID: 11661 RVA: 0x000B7FE0 File Offset: 0x000B61E0
		public SysMessageCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysMessage sysMessage = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysMessage.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysMessage, null);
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
						base.Remove(sysMessage);
						break;
					}
				}
			}
			return this;
		}
	}
}
