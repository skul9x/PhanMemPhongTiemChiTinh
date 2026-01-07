using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D5 RID: 213
	[Serializable]
	public class KcbDonthuocChitietCollection : ActiveList<KcbDonthuocChitiet, KcbDonthuocChitietCollection>
	{
		// Token: 0x06001C9D RID: 7325 RVA: 0x0006D2F8 File Offset: 0x0006B4F8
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
