using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E6 RID: 486
	[Serializable]
	public class TPhieuXuatthuocBenhnhanChitietCollection : ActiveList<TPhieuXuatthuocBenhnhanChitiet, TPhieuXuatthuocBenhnhanChitietCollection>
	{
		// Token: 0x0600398A RID: 14730 RVA: 0x000DF4CC File Offset: 0x000DD6CC
		public TPhieuXuatthuocBenhnhanChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieuXuatthuocBenhnhanChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieuXuatthuocBenhnhanChitiet, null);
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
						base.Remove(tphieuXuatthuocBenhnhanChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
