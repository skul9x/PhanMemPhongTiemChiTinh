using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000DA RID: 218
	[Serializable]
	public class KcbThanhtoanCollection : ActiveList<KcbThanhtoan, KcbThanhtoanCollection>
	{
		// Token: 0x06001C88 RID: 7304 RVA: 0x0006CB54 File Offset: 0x0006AD54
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
