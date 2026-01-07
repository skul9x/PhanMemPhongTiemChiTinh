using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000243 RID: 579
	[Serializable]
	public class TDmucKhoCollection : ActiveList<TDmucKho, TDmucKhoCollection>
	{
		// Token: 0x0600483A RID: 18490 RVA: 0x001238C4 File Offset: 0x00121AC4
		public TDmucKhoCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TDmucKho tdmucKho = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tdmucKho.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tdmucKho, null);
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
						base.Remove(tdmucKho);
						break;
					}
				}
			}
			return this;
		}
	}
}
