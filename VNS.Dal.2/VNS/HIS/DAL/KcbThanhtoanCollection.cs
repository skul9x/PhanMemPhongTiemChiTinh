using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000112 RID: 274
	[Serializable]
	public class KcbThanhtoanCollection : ActiveList<KcbThanhtoan, KcbThanhtoanCollection>
	{
		// Token: 0x06002510 RID: 9488 RVA: 0x0008DBB4 File Offset: 0x0008BDB4
		public KcbThanhtoanCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbThanhtoan kcbThanhtoan = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbThanhtoan.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbThanhtoan, null);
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
						base.Remove(kcbThanhtoan);
						break;
					}
				}
			}
			return this;
		}
	}
}
