using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000142 RID: 322
	[Serializable]
	public class KskKhachhangDangkyCollection : ActiveList<KskKhachhangDangky, KskKhachhangDangkyCollection>
	{
		// Token: 0x06002B45 RID: 11077 RVA: 0x000A4AF4 File Offset: 0x000A2CF4
		public KskKhachhangDangkyCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KskKhachhangDangky kskKhachhangDangky = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kskKhachhangDangky.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kskKhachhangDangky, null);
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
						base.Remove(kskKhachhangDangky);
						break;
					}
				}
			}
			return this;
		}
	}
}
