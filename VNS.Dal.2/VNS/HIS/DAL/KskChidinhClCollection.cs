using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000136 RID: 310
	[Serializable]
	public class KskChidinhClCollection : ActiveList<KskChidinhCl, KskChidinhClCollection>
	{
		// Token: 0x060029E0 RID: 10720 RVA: 0x0009FCC4 File Offset: 0x0009DEC4
		public KskChidinhClCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KskChidinhCl kskChidinhCl = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kskChidinhCl.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kskChidinhCl, null);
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
						base.Remove(kskChidinhCl);
						break;
					}
				}
			}
			return this;
		}
	}
}
