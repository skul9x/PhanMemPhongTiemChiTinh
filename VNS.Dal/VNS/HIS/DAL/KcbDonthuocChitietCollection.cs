using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A9 RID: 169
	[Serializable]
	public class KcbDonthuocChitietCollection : ActiveList<KcbDonthuocChitiet, KcbDonthuocChitietCollection>
	{
		// Token: 0x06001550 RID: 5456 RVA: 0x000502D0 File Offset: 0x0004E4D0
		public KcbDonthuocChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbDonthuocChitiet kcbDonthuocChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbDonthuocChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbDonthuocChitiet, null);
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
						base.Remove(kcbDonthuocChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
