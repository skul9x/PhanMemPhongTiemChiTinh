using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200014A RID: 330
	[Serializable]
	public class LDulieuDkCollection : ActiveList<LDulieuDk, LDulieuDkCollection>
	{
		// Token: 0x06002C86 RID: 11398 RVA: 0x000A9B04 File Offset: 0x000A7D04
		public LDulieuDkCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				LDulieuDk ldulieuDk = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = ldulieuDk.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(ldulieuDk, null);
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
						base.Remove(ldulieuDk);
						break;
					}
				}
			}
			return this;
		}
	}
}
