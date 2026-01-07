using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000AA RID: 170
	[Serializable]
	public class KcbBaThaovongCollection : ActiveList<KcbBaThaovong, KcbBaThaovongCollection>
	{
		// Token: 0x060012A6 RID: 4774 RVA: 0x00041570 File Offset: 0x0003F770
		public KcbBaThaovongCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbBaThaovong kcbBaThaovong = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbBaThaovong.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbBaThaovong, null);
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
						base.Remove(kcbBaThaovong);
						break;
					}
				}
			}
			return this;
		}
	}
}
