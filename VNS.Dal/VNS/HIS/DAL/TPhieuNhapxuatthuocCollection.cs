using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001CF RID: 463
	[Serializable]
	public class TPhieuNhapxuatthuocCollection : ActiveList<TPhieuNhapxuatthuoc, TPhieuNhapxuatthuocCollection>
	{
		// Token: 0x0600363C RID: 13884 RVA: 0x000D2CDC File Offset: 0x000D0EDC
		public TPhieuNhapxuatthuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieuNhapxuatthuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieuNhapxuatthuoc, null);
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
						base.Remove(tphieuNhapxuatthuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
