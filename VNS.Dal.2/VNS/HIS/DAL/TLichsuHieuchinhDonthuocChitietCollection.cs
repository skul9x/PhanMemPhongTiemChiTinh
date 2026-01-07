using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000252 RID: 594
	[Serializable]
	public class TLichsuHieuchinhDonthuocChitietCollection : ActiveList<TLichsuHieuchinhDonthuocChitiet, TLichsuHieuchinhDonthuocChitietCollection>
	{
		// Token: 0x06004997 RID: 18839 RVA: 0x001277E4 File Offset: 0x001259E4
		public TLichsuHieuchinhDonthuocChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TLichsuHieuchinhDonthuocChitiet tlichsuHieuchinhDonthuocChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tlichsuHieuchinhDonthuocChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tlichsuHieuchinhDonthuocChitiet, null);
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
						base.Remove(tlichsuHieuchinhDonthuocChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
