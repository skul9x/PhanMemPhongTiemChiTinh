using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000287 RID: 647
	[Serializable]
	public class TThongtinRavienCollection : ActiveList<TThongtinRavien, TThongtinRavienCollection>
	{
		// Token: 0x06004FD2 RID: 20434 RVA: 0x0013DAD4 File Offset: 0x0013BCD4
		public TThongtinRavienCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TThongtinRavien tthongtinRavien = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tthongtinRavien.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tthongtinRavien, null);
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
						base.Remove(tthongtinRavien);
						break;
					}
				}
			}
			return this;
		}
	}
}
