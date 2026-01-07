using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000AE RID: 174
	[Serializable]
	public class KcbBenhAnCollection : ActiveList<KcbBenhAn, KcbBenhAnCollection>
	{
		// Token: 0x0600137E RID: 4990 RVA: 0x0004500C File Offset: 0x0004320C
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
