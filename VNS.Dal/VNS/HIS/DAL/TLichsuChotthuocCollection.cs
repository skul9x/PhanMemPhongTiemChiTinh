using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B7 RID: 439
	[Serializable]
	public class TLichsuChotthuocCollection : ActiveList<TLichsuChotthuoc, TLichsuChotthuocCollection>
	{
		// Token: 0x060033F8 RID: 13304 RVA: 0x000CBCFC File Offset: 0x000C9EFC
		public TLichsuChotthuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TLichsuChotthuoc tlichsuChotthuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tlichsuChotthuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tlichsuChotthuoc, null);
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
						base.Remove(tlichsuChotthuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
