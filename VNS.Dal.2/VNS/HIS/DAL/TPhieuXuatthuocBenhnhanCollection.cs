using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000277 RID: 631
	[Serializable]
	public class TPhieuXuatthuocBenhnhanCollection : ActiveList<TPhieuXuatthuocBenhnhan, TPhieuXuatthuocBenhnhanCollection>
	{
		// Token: 0x06004DFD RID: 19965 RVA: 0x00137460 File Offset: 0x00135660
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
