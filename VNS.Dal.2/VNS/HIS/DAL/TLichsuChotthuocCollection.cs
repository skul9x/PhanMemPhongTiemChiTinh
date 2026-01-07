using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200024B RID: 587
	[Serializable]
	public class TLichsuChotthuocCollection : ActiveList<TLichsuChotthuoc, TLichsuChotthuocCollection>
	{
		// Token: 0x0600490D RID: 18701 RVA: 0x00126408 File Offset: 0x00124608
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
