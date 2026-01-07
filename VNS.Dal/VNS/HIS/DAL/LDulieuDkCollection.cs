using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E6 RID: 230
	[Serializable]
	public class LDulieuDkCollection : ActiveList<LDulieuDk, LDulieuDkCollection>
	{
		// Token: 0x06001E78 RID: 7800 RVA: 0x00074858 File Offset: 0x00072A58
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
