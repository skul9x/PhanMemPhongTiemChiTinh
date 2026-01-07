using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000CD RID: 205
	[Serializable]
	public class KcbPhieuhenTiemchungChitietCollection : ActiveList<KcbPhieuhenTiemchungChitiet, KcbPhieuhenTiemchungChitietCollection>
	{
		// Token: 0x06001B29 RID: 6953 RVA: 0x00067FF0 File Offset: 0x000661F0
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
