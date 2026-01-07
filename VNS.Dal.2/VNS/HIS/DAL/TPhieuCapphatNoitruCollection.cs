using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200025F RID: 607
	[Serializable]
	public class TPhieuCapphatNoitruCollection : ActiveList<TPhieuCapphatNoitru, TPhieuCapphatNoitruCollection>
	{
		// Token: 0x06004AC4 RID: 19140 RVA: 0x0012B25C File Offset: 0x0012945C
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
