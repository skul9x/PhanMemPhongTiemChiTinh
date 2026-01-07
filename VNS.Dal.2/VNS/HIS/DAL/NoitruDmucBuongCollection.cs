using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000176 RID: 374
	[Serializable]
	public class NoitruDmucBuongCollection : ActiveList<NoitruDmucBuong, NoitruDmucBuongCollection>
	{
		// Token: 0x060032C6 RID: 12998 RVA: 0x000C1BE8 File Offset: 0x000BFDE8
		public NoitruDmucBuongCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruDmucBuong noitruDmucBuong = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruDmucBuong.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruDmucBuong, null);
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
						base.Remove(noitruDmucBuong);
						break;
					}
				}
			}
			return this;
		}
	}
}
