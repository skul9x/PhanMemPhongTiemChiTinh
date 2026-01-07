using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class DmucBenhvienCollection : ActiveList<DmucBenhvien, DmucBenhvienCollection>
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x00004A84 File Offset: 0x00002C84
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
