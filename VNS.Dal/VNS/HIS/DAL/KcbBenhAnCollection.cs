using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000086 RID: 134
	[Serializable]
	public class KcbBenhAnCollection : ActiveList<KcbBenhAn, KcbBenhAnCollection>
	{
		// Token: 0x06000CD6 RID: 3286 RVA: 0x0002A7E8 File Offset: 0x000289E8
		public KcbBenhAnCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbBenhAn kcbBenhAn = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbBenhAn.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbBenhAn, null);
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
						base.Remove(kcbBenhAn);
						break;
					}
				}
			}
			return this;
		}
	}
}
