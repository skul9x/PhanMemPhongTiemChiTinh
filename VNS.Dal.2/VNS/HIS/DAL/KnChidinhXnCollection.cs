using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000122 RID: 290
	[Serializable]
	public class KnChidinhXnCollection : ActiveList<KnChidinhXn, KnChidinhXnCollection>
	{
		// Token: 0x06002790 RID: 10128 RVA: 0x00097B2C File Offset: 0x00095D2C
		public KnChidinhXnCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KnChidinhXn knChidinhXn = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = knChidinhXn.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(knChidinhXn, null);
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
						base.Remove(knChidinhXn);
						break;
					}
				}
			}
			return this;
		}
	}
}
