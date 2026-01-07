using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200024F RID: 591
	[Serializable]
	public class TLichsuHieuchinhDonthuocCollection : ActiveList<TLichsuHieuchinhDonthuoc, TLichsuHieuchinhDonthuocCollection>
	{
		// Token: 0x06004958 RID: 18776 RVA: 0x00126F5C File Offset: 0x0012515C
		public TLichsuHieuchinhDonthuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TLichsuHieuchinhDonthuoc tlichsuHieuchinhDonthuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tlichsuHieuchinhDonthuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tlichsuHieuchinhDonthuoc, null);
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
						base.Remove(tlichsuHieuchinhDonthuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
