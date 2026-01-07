using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013A RID: 314
	[Serializable]
	public class KskDanhsachNhanvienCollection : ActiveList<KskDanhsachNhanvien, KskDanhsachNhanvienCollection>
	{
		// Token: 0x06002A5E RID: 10846 RVA: 0x000A1928 File Offset: 0x0009FB28
		public KskDanhsachNhanvienCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KskDanhsachNhanvien kskDanhsachNhanvien = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kskDanhsachNhanvien.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kskDanhsachNhanvien, null);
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
						base.Remove(kskDanhsachNhanvien);
						break;
					}
				}
			}
			return this;
		}
	}
}
