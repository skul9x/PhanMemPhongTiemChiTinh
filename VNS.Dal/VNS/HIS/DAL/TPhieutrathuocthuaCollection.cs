using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001DF RID: 479
	[Serializable]
	public class TPhieutrathuocthuaCollection : ActiveList<TPhieutrathuocthua, TPhieutrathuocthuaCollection>
	{
		// Token: 0x0600387C RID: 14460 RVA: 0x000DB6E8 File Offset: 0x000D98E8
		public TPhieutrathuocthuaCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieutrathuocthua tphieutrathuocthua = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieutrathuocthua.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieutrathuocthua, null);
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
						base.Remove(tphieutrathuocthua);
						break;
					}
				}
			}
			return this;
		}
	}
}
