using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C7 RID: 455
	[Serializable]
	public class TPhieuCapphatChitietCollection : ActiveList<TPhieuCapphatChitiet, TPhieuCapphatChitietCollection>
	{
		// Token: 0x06003537 RID: 13623 RVA: 0x000CF0CC File Offset: 0x000CD2CC
		public TPhieuCapphatChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieuCapphatChitiet tphieuCapphatChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieuCapphatChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieuCapphatChitiet, null);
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
						base.Remove(tphieuCapphatChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
