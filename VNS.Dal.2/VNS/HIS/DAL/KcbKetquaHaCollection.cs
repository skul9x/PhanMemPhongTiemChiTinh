using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000DE RID: 222
	[Serializable]
	public class KcbKetquaHaCollection : ActiveList<KcbKetquaHa, KcbKetquaHaCollection>
	{
		// Token: 0x06001E77 RID: 7799 RVA: 0x00075880 File Offset: 0x00073A80
		public KcbKetquaHaCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbKetquaHa kcbKetquaHa = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbKetquaHa.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbKetquaHa, null);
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
						base.Remove(kcbKetquaHa);
						break;
					}
				}
			}
			return this;
		}
	}
}
