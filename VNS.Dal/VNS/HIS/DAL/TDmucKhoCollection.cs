using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AF RID: 431
	[Serializable]
	public class TDmucKhoCollection : ActiveList<TDmucKho, TDmucKhoCollection>
	{
		// Token: 0x06003328 RID: 13096 RVA: 0x000C92C0 File Offset: 0x000C74C0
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
