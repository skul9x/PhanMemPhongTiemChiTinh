using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A2 RID: 162
	[Serializable]
	public class KcbBaDatdungcuCollection : ActiveList<KcbBaDatdungcu, KcbBaDatdungcuCollection>
	{
		// Token: 0x060010AE RID: 4270 RVA: 0x00038834 File Offset: 0x00036A34
		public KcbBaDatdungcuCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbBaDatdungcu kcbBaDatdungcu = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbBaDatdungcu.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbBaDatdungcu, null);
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
						base.Remove(kcbBaDatdungcu);
						break;
					}
				}
			}
			return this;
		}
	}
}
