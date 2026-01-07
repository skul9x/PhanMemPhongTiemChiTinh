using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000BE RID: 190
	[Serializable]
	public class KcbChidinhclsChitietCollection : ActiveList<KcbChidinhclsChitiet, KcbChidinhclsChitietCollection>
	{
		// Token: 0x0600183D RID: 6205 RVA: 0x0005B198 File Offset: 0x00059398
		public KcbChidinhclsChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbChidinhclsChitiet kcbChidinhclsChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbChidinhclsChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbChidinhclsChitiet, null);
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
						base.Remove(kcbChidinhclsChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
