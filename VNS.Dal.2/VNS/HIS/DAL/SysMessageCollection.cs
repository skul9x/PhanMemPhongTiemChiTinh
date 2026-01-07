using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001FF RID: 511
	[Serializable]
	public class SysMessageCollection : ActiveList<SysMessage, SysMessageCollection>
	{
		// Token: 0x060041FC RID: 16892 RVA: 0x00110AE8 File Offset: 0x0010ECE8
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
