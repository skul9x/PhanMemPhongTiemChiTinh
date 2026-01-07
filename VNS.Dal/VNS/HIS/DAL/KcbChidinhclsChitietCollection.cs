using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000092 RID: 146
	[Serializable]
	public class KcbChidinhclsChitietCollection : ActiveList<KcbChidinhclsChitiet, KcbChidinhclsChitietCollection>
	{
		// Token: 0x060010FC RID: 4348 RVA: 0x0003E3FC File Offset: 0x0003C5FC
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
