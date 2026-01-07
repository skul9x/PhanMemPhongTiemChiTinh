using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013E RID: 318
	[Serializable]
	public class KskDmucKhachhangCollection : ActiveList<KskDmucKhachhang, KskDmucKhachhangCollection>
	{
		// Token: 0x06002AD9 RID: 10969 RVA: 0x000A348C File Offset: 0x000A168C
		public KskDmucKhachhangCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KskDmucKhachhang kskDmucKhachhang = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kskDmucKhachhang.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kskDmucKhachhang, null);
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
						base.Remove(kskDmucKhachhang);
						break;
					}
				}
			}
			return this;
		}
	}
}
