using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009A RID: 154
	[Serializable]
	public class KcbDangkySokhamCollection : ActiveList<KcbDangkySokham, KcbDangkySokhamCollection>
	{
		// Token: 0x060012DC RID: 4828 RVA: 0x00046978 File Offset: 0x00044B78
		public KcbDangkySokhamCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbDangkySokham kcbDangkySokham = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbDangkySokham.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbDangkySokham, null);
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
						base.Remove(kcbDangkySokham);
						break;
					}
				}
			}
			return this;
		}
	}
}
