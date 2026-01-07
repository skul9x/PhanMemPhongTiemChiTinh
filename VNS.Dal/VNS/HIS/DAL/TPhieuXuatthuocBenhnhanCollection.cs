using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E3 RID: 483
	[Serializable]
	public class TPhieuXuatthuocBenhnhanCollection : ActiveList<TPhieuXuatthuocBenhnhan, TPhieuXuatthuocBenhnhanCollection>
	{
		// Token: 0x060038E8 RID: 14568 RVA: 0x000DCD58 File Offset: 0x000DAF58
		public TPhieuXuatthuocBenhnhanCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieuXuatthuocBenhnhan.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieuXuatthuocBenhnhan, null);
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
						base.Remove(tphieuXuatthuocBenhnhan);
						break;
					}
				}
			}
			return this;
		}
	}
}
