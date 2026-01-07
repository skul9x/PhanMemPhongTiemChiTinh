using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D2 RID: 466
	[Serializable]
	public class TPhieuNhapxuatthuocChitietCollection : ActiveList<TPhieuNhapxuatthuocChitiet, TPhieuNhapxuatthuocChitietCollection>
	{
		// Token: 0x060036E4 RID: 14052 RVA: 0x000D5628 File Offset: 0x000D3828
		public TPhieuNhapxuatthuocChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieuNhapxuatthuocChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieuNhapxuatthuocChitiet, null);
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
						base.Remove(tphieuNhapxuatthuocChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
