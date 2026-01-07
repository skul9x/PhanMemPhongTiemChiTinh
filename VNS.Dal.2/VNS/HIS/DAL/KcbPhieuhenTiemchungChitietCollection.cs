using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000101 RID: 257
	[Serializable]
	public class KcbPhieuhenTiemchungChitietCollection : ActiveList<KcbPhieuhenTiemchungChitiet, KcbPhieuhenTiemchungChitietCollection>
	{
		// Token: 0x06002324 RID: 8996 RVA: 0x00086ECC File Offset: 0x000850CC
		public KcbPhieuhenTiemchungChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbPhieuhenTiemchungChitiet kcbPhieuhenTiemchungChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbPhieuhenTiemchungChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbPhieuhenTiemchungChitiet, null);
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
						base.Remove(kcbPhieuhenTiemchungChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
