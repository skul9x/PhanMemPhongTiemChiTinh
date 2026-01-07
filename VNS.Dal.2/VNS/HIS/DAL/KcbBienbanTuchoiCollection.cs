using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B2 RID: 178
	[Serializable]
	public class KcbBienbanTuchoiCollection : ActiveList<KcbBienbanTuchoi, KcbBienbanTuchoiCollection>
	{
		// Token: 0x060015F7 RID: 5623 RVA: 0x000517D8 File Offset: 0x0004F9D8
		public KcbBienbanTuchoiCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbBienbanTuchoi kcbBienbanTuchoi = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbBienbanTuchoi.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbBienbanTuchoi, null);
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
						base.Remove(kcbBienbanTuchoi);
						break;
					}
				}
			}
			return this;
		}
	}
}
