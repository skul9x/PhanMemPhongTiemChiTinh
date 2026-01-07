using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class DmucBenhvienCollection : ActiveList<DmucBenhvien, DmucBenhvienCollection>
	{
		// Token: 0x06000188 RID: 392 RVA: 0x00006424 File Offset: 0x00004624
		public DmucBenhvienCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucBenhvien dmucBenhvien = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucBenhvien.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucBenhvien, null);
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
						base.Remove(dmucBenhvien);
						break;
					}
				}
			}
			return this;
		}
	}
}
