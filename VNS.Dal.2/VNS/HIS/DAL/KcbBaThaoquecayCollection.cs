using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A6 RID: 166
	[Serializable]
	public class KcbBaThaoquecayCollection : ActiveList<KcbBaThaoquecay, KcbBaThaoquecayCollection>
	{
		// Token: 0x060011A7 RID: 4519 RVA: 0x0003CDCC File Offset: 0x0003AFCC
		public KcbBaThaoquecayCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbBaThaoquecay kcbBaThaoquecay = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbBaThaoquecay.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbBaThaoquecay, null);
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
						base.Remove(kcbBaThaoquecay);
						break;
					}
				}
			}
			return this;
		}
	}
}
