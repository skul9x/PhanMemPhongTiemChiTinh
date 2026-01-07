using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000247 RID: 583
	[Serializable]
	public class TDutruThuocCollection : ActiveList<TDutruThuoc, TDutruThuocCollection>
	{
		// Token: 0x060048BB RID: 18619 RVA: 0x0012563C File Offset: 0x0012383C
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
