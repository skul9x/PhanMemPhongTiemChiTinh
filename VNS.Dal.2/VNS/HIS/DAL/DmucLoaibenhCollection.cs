using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200005E RID: 94
	[Serializable]
	public class DmucLoaibenhCollection : ActiveList<DmucLoaibenh, DmucLoaibenhCollection>
	{
		// Token: 0x0600096D RID: 2413 RVA: 0x00020414 File Offset: 0x0001E614
		public DmucLoaibenhCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucLoaibenh dmucLoaibenh = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucLoaibenh.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucLoaibenh, null);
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
						base.Remove(dmucLoaibenh);
						break;
					}
				}
			}
			return this;
		}
	}
}
