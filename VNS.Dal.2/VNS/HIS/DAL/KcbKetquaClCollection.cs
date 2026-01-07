using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000DA RID: 218
	[Serializable]
	public class KcbKetquaClCollection : ActiveList<KcbKetquaCl, KcbKetquaClCollection>
	{
		// Token: 0x06001DD2 RID: 7634 RVA: 0x00072EF0 File Offset: 0x000710F0
		public KcbKetquaClCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbKetquaCl kcbKetquaCl = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbKetquaCl.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbKetquaCl, null);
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
						base.Remove(kcbKetquaCl);
						break;
					}
				}
			}
			return this;
		}
	}
}
