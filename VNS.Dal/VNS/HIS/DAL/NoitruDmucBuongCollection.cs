using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000EE RID: 238
	[Serializable]
	public class NoitruDmucBuongCollection : ActiveList<NoitruDmucBuong, NoitruDmucBuongCollection>
	{
		// Token: 0x06001F44 RID: 8004 RVA: 0x00077130 File Offset: 0x00075330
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
