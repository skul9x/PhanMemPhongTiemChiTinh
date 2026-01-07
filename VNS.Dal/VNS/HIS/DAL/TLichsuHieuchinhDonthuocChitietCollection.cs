using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001BE RID: 446
	[Serializable]
	public class TLichsuHieuchinhDonthuocChitietCollection : ActiveList<TLichsuHieuchinhDonthuocChitiet, TLichsuHieuchinhDonthuocChitietCollection>
	{
		// Token: 0x06003482 RID: 13442 RVA: 0x000CD0D8 File Offset: 0x000CB2D8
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
