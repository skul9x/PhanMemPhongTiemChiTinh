using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A7 RID: 423
	[Serializable]
	public class TBiendongThuocCollection : ActiveList<TBiendongThuoc, TBiendongThuocCollection>
	{
		// Token: 0x06003208 RID: 12808 RVA: 0x000C4D98 File Offset: 0x000C2F98
		public TBiendongThuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TBiendongThuoc tbiendongThuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tbiendongThuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tbiendongThuoc, null);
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
						base.Remove(tbiendongThuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
