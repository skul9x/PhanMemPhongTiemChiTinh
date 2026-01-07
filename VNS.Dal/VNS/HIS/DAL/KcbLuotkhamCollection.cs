using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000BE RID: 190
	[Serializable]
	public class KcbLuotkhamCollection : ActiveList<KcbLuotkham, KcbLuotkhamCollection>
	{
		// Token: 0x06001880 RID: 6272 RVA: 0x0005D1B0 File Offset: 0x0005B3B0
		public KcbLuotkhamCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbLuotkham kcbLuotkham = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbLuotkham.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbLuotkham, null);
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
						base.Remove(kcbLuotkham);
						break;
					}
				}
			}
			return this;
		}
	}
}
