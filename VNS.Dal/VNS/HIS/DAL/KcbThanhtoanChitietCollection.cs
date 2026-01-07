using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000DD RID: 221
	[Serializable]
	public class KcbThanhtoanChitietCollection : ActiveList<KcbThanhtoanChitiet, KcbThanhtoanChitietCollection>
	{
		// Token: 0x06001D51 RID: 7505 RVA: 0x0006FEE4 File Offset: 0x0006E0E4
		public KcbThanhtoanChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbThanhtoanChitiet kcbThanhtoanChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbThanhtoanChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbThanhtoanChitiet, null);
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
						base.Remove(kcbThanhtoanChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
