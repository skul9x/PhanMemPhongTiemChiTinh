using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000146 RID: 326
	[Serializable]
	public class KskLuotkhamCollection : ActiveList<KskLuotkham, KskLuotkhamCollection>
	{
		// Token: 0x06002BC3 RID: 11203 RVA: 0x000A6770 File Offset: 0x000A4970
		public KskLuotkhamCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KskLuotkham kskLuotkham = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kskLuotkham.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kskLuotkham, null);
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
						base.Remove(kskLuotkham);
						break;
					}
				}
			}
			return this;
		}
	}
}
