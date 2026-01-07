using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000CE RID: 206
	[Serializable]
	public class KcbDmucLuotkhamCollection : ActiveList<KcbDmucLuotkham, KcbDmucLuotkhamCollection>
	{
		// Token: 0x06001B70 RID: 7024 RVA: 0x00068B98 File Offset: 0x00066D98
		public KcbDmucLuotkhamCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbDmucLuotkham kcbDmucLuotkham = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbDmucLuotkham.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbDmucLuotkham, null);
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
						base.Remove(kcbDmucLuotkham);
						break;
					}
				}
			}
			return this;
		}
	}
}
