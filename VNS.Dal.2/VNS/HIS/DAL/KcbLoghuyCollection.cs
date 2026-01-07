using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000EE RID: 238
	[Serializable]
	public class KcbLoghuyCollection : ActiveList<KcbLoghuy, KcbLoghuyCollection>
	{
		// Token: 0x06002024 RID: 8228 RVA: 0x0007B130 File Offset: 0x00079330
		public KcbLoghuyCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbLoghuy kcbLoghuy = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbLoghuy.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbLoghuy, null);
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
						base.Remove(kcbLoghuy);
						break;
					}
				}
			}
			return this;
		}
	}
}
