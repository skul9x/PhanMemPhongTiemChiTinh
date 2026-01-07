using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200011E RID: 286
	[Serializable]
	public class KnChidinhChitietCollection : ActiveList<KnChidinhChitiet, KnChidinhChitietCollection>
	{
		// Token: 0x06002703 RID: 9987 RVA: 0x000959B8 File Offset: 0x00093BB8
		public KnChidinhChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KnChidinhChitiet knChidinhChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = knChidinhChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(knChidinhChitiet, null);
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
						base.Remove(knChidinhChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
