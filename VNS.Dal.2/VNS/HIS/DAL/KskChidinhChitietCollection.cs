using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000132 RID: 306
	[Serializable]
	public class KskChidinhChitietCollection : ActiveList<KskChidinhChitiet, KskChidinhChitietCollection>
	{
		// Token: 0x0600299B RID: 10651 RVA: 0x0009F364 File Offset: 0x0009D564
		public KskChidinhChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KskChidinhChitiet kskChidinhChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kskChidinhChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kskChidinhChitiet, null);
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
						base.Remove(kskChidinhChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
