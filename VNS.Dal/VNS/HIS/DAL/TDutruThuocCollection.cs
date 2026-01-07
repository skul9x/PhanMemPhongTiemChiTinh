using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B3 RID: 435
	[Serializable]
	public class TDutruThuocCollection : ActiveList<TDutruThuoc, TDutruThuocCollection>
	{
		// Token: 0x060033A6 RID: 13222 RVA: 0x000CAF30 File Offset: 0x000C9130
		public TDutruThuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TDutruThuoc tdutruThuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tdutruThuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tdutruThuoc, null);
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
						base.Remove(tdutruThuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
