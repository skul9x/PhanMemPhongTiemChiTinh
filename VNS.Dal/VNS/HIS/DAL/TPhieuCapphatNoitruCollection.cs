using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001CB RID: 459
	[Serializable]
	public class TPhieuCapphatNoitruCollection : ActiveList<TPhieuCapphatNoitru, TPhieuCapphatNoitruCollection>
	{
		// Token: 0x060035AF RID: 13743 RVA: 0x000D0B50 File Offset: 0x000CED50
		public TPhieuCapphatNoitruCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieuCapphatNoitru tphieuCapphatNoitru = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieuCapphatNoitru.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieuCapphatNoitru, null);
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
						base.Remove(tphieuCapphatNoitru);
						break;
					}
				}
			}
			return this;
		}
	}
}
