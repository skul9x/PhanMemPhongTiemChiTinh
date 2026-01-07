using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C2 RID: 194
	[Serializable]
	public class KcbDangkyKcbCollection : ActiveList<KcbDangkyKcb, KcbDangkyKcbCollection>
	{
		// Token: 0x0600192A RID: 6442 RVA: 0x0005F35C File Offset: 0x0005D55C
		public KcbDangkyKcbCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbDangkyKcb kcbDangkyKcb = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbDangkyKcb.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbDangkyKcb, null);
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
						base.Remove(kcbDangkyKcb);
						break;
					}
				}
			}
			return this;
		}
	}
}
