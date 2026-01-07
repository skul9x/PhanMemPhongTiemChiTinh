using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000066 RID: 102
	[Serializable]
	public class DmucThuocCollection : ActiveList<DmucThuoc, DmucThuocCollection>
	{
		// Token: 0x06000998 RID: 2456 RVA: 0x0001FFF4 File Offset: 0x0001E1F4
		public DmucThuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucThuoc dmucThuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucThuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucThuoc, null);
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
						base.Remove(dmucThuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
